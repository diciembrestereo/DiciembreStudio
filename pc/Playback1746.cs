using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiciembreStudio;

static class V1746Policy
{
    // A command is a boundary, not a failed music file.
    public static IEnumerable<T> Order<T>(IReadOnlyList<T> list,int first,bool wrap)
    {
        int count=list.Count;
        if(count==0||first<0||first>count||(!wrap&&first==count))yield break;
        int attempts=wrap?count:count-first;
        for(int i=0;i<attempts;i++)yield return list[(first+i)%count];
    }
    public static float MonitorGain(float air,int baseVolume,int monitorBackground,bool isolate,bool automatic,bool manualOrMic,bool separatorDuck)
    {
        if(!isolate||!automatic||manualOrMic)return air;
        float value=Math.Min(Math.Clamp(baseVolume,0,100),Math.Clamp(monitorBackground,0,100))/100f;
        return separatorDuck?Math.Min(value,.35f):value;
    }
}

partial class Studio
{
    const long V1746RetryMs=300000; // transient disk errors can be retried; manual PLAY can retry immediately.
    readonly Dictionary<string,long> v1746Failed=new(StringComparer.OrdinalIgnoreCase);
    int v1746Failures;
    string v1746LastFailure="";
    bool v1746AutoStart;
    Song v1746Preparing;
    Task<Track> v1746Preparation;

    string V1746Report()=> $"Proteccion musical: {v1746Failures} fallos omitidos"+
        (string.IsNullOrEmpty(v1746LastFailure)?"":" | ultimo: "+v1746LastFailure);

    bool V1746Eligible(Song song)
    {
        if(song==null)return false;
        if(V15IsCommand(song))return true;
        if(string.IsNullOrWhiteSpace(song.Path))return false;
        if(!v1746Failed.TryGetValue(song.Path,out long until))return true;
        if(Environment.TickCount64<until)return false;
        v1746Failed.Remove(song.Path);return true;
    }
    Song V1746First()=>V1746Policy.Order(songs,0,false).FirstOrDefault(V1746Eligible);
    Song V1746Successor()
    {
        int index=songs.IndexOf(currentSong);
        return V1746Policy.Order(songs,index+1,!endAfterPlaylist).FirstOrDefault(V1746Eligible);
    }
    void V1746Failure(Song song,string reason)
    {
        if(song==null||V15IsCommand(song))return;
        if(!string.IsNullOrWhiteSpace(song.Path))v1746Failed[song.Path]=Environment.TickCount64+V1746RetryMs;
        v1746Failures++;
        v1746LastFailure=song+" ("+reason+")";
        notice="Pista omitida: "+v1746LastFailure;
    }
    void V1746RetrySong(Song song)
    {
        if(song!=null&&!string.IsNullOrWhiteSpace(song.Path))v1746Failed.Remove(song.Path);
    }
    static Track V1746Open(string path,double start,bool speculative=false)
    {
        if(string.IsNullOrWhiteSpace(path))
            throw new FileNotFoundException("Archivo no disponible");
        string ext=Path.GetExtension(path);
        int timeout=speculative?45000:(ext.Equals(".ogg",StringComparison.OrdinalIgnoreCase)||ext.Equals(".opus",StringComparison.OrdinalIgnoreCase)?25000:8000);
        return new Track(path,start,timeout,true);
    }
    // One speculative decoder at a time. Prepared audio is never added to the mixer
    // until the exact requested playlist entry is still next.
    void V1746DiscardPreparation()
    {
        var task=v1746Preparation;
        v1746Preparation=null;v1746Preparing=null;
        if(task==null)return;
        _=task.ContinueWith(t=>{
            if(t.Status==TaskStatus.RanToCompletion)t.Result.Dispose();
            else if(t.IsFaulted)_=t.Exception;
        },CancellationToken.None,TaskContinuationOptions.ExecuteSynchronously,TaskScheduler.Default);
    }
    bool V1746Prepare(Song song)
    {
        if(closing||song==null||V15IsCommand(song)||!V1746Eligible(song))return false;
        if(v1746Preparation!=null&&!ReferenceEquals(v1746Preparing,song))
        {
            // If the playlist changed during I/O, do not launch an unbounded queue of new decoders.
            if(!v1746Preparation.IsCompleted)return false;
            V1746DiscardPreparation();
        }
        if(v1746Preparation==null)
        {
            string path=song.Path;double start=StartAt(path);
            v1746Preparing=song;
            v1746Preparation=Task.Run(()=>V1746Open(path,start,true));
            return false;
        }
        if(!v1746Preparation.IsCompleted)return false;
        if(v1746Preparation.Status==TaskStatus.RanToCompletion)return true;
        var error=v1746Preparation.Exception?.GetBaseException().Message??"Preparacion cancelada";
        V1746Failure(song,error);
        V1746DiscardPreparation();
        return false;
    }
    Track V1746TakeReady(Song song)
    {
        if(!ReferenceEquals(v1746Preparing,song)||v1746Preparation?.Status!=TaskStatus.RanToCompletion)return null;
        var track=v1746Preparation.Result;
        v1746Preparation=null;v1746Preparing=null;
        return track;
    }
    void V1746WarmNext(double remaining)
    {
        if(v1747Requested!=null||paused||adRunning||v152Busy||next!=null||pending||V152BoundaryPending()||V172SwitchDue()||
            EndCommandPending()||remaining>Math.Max(45,fade.Value+30))return;
        var song=Successor();
        if(song!=null&&!V15IsCommand(song))V1746Prepare(song);
    }
    void V1746AdvanceNatural()
    {
        if(v152Busy||V152TryBoundary())return;
        if(v1747Requested!=null)return;
        if(EndCommandPending()){AdvanceMusic();return;}
        var candidate=Successor();
        if(candidate==null||V15IsCommand(candidate))
        {
            AdvanceMusic();
            return;
        }
        if(V1746Prepare(candidate))
            StartSong(candidate,V1746TakeReady(candidate));
        // While preparing, retain the finished track as the playlist anchor.
        // The next timer tick will try the next eligible file if this preparation failed.
    }
    void V1746RejectBrokenDecks()
    {
        if(next!=null&&next.V1746Broken)
        {
            V1746Failure(nextSong,"decoder no entrega audio");
            audio.Remove(next);next=null;nextSong=null;
            if(current!=null)V1746SetMusicGains(current);
        }
        if(current!=null&&current.V1746Broken)
        {
            if(V1746Eligible(currentSong))V1746Failure(currentSong,"decoder no entrega audio");
            current.Ended=true;
        }
    }
    void V1746ArmOnConnect()
    {
        if(v1747Requested!=null||!config.V1746PlayOnConnect||!radio.Active||current!=null||paused||adRunning||v152Busy||pending||v152Pending.Count>0)return;
        if(songs.Count==0){notice="Servidor iniciado: lista vacia";return;}
        v1746AutoStart=true;
        V1746AutoStartTick();
    }
    void V1746AutoStartTick()
    {
        if(!v1746AutoStart)return;
        if(closing||!radio.Active||current!=null||paused||adRunning||v152Busy||pending||v152Pending.Count>0)
        {v1746AutoStart=false;V1746DiscardPreparation();return;}
        var song=V1746First();
        if(song==null||V15IsCommand(song))
        {
            v1746AutoStart=false;
            notice=song==null?"Servidor iniciado: sin canciones disponibles":"Servidor iniciado: la lista comienza con un comando; espera PLAY";
            return;
        }
        if(V1746Prepare(song))
        {
            v1746AutoStart=false;
            StartSong(song,V1746TakeReady(song));
        }
    }
    float V1746MusicMonitorGain(float air)
    {
        bool automatic=config.AutoDuck&&WhatsAppAudio()&&!waManualOverride;
        // Legacy loopback sources cannot guarantee a separate on-air signal.
        return V1746Policy.MonitorGain(air,gain.Value,config.V1746WaMonitorBackground,V173Mode(),automatic,duck||v173MicOpen,v142SepTrack!=null&&config.V142Duck);
    }
    void V1746SetMusicGains(Track track,float fraction=1)
    {
        float air=MusicGain();
        track.Gain=air*fraction;
        track.V1746MonitorGain=V1746MusicMonitorGain(air)*fraction;
    }
}

static class V1746Smoke
{
    public static int Run()
    {
        string report=Path.Combine(Path.GetTempPath(),"DiciembrePlaybackSelfTest.txt");
        try
        {
            void Assert(bool ok,string why){if(!ok)throw new Exception(why);}
            string[] list={"a","bad","HORA","c"};
            Assert(V1746Policy.Order(list,1,true).First(x=>x!="bad")=="HORA","No debe saltar comandos");
            Assert(V1746Policy.Order(list,3,false).SequenceEqual(new[]{"c"}),"FIN no puede envolver");
            Assert(V1746Policy.Order(list,4,true).SequenceEqual(list),"Rotacion");
            Assert(!V1746Policy.Order(list,4,false).Any(),"FIN en ultima pista");
            Assert(!V1746Policy.Order(Array.Empty<string>(),0,true).Any(),"Lista vacia");
            Assert(Math.Abs(V1746Policy.MonitorGain(.16f,60,30,true,true,false,false)-.30f)<.001,"Fondo local");
            Assert(Math.Abs(V1746Policy.MonitorGain(.16f,60,30,false,true,false,false)-.16f)<.001,"Proteger fuentes loopback");
            Assert(Math.Abs(V1746Policy.MonitorGain(.16f,60,30,true,true,true,false)-.16f)<.001,"Proteger MIC/atenuacion manual");
            Assert(Math.Abs(V1746Policy.MonitorGain(.60f,60,30,true,false,false,false)-.60f)<.001,"Volumen normal");
            bool bad=false;
            try{using var invalid=new Track(Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".mp3"),0,2000);}
            catch{bad=true;}
            Assert(bad,"Una pista inexistente debe fallar sin dispositivo");
            File.WriteAllText(report,"OK: orden, comandos, FIN, fondo exclusivo de monitor, archivo inexistente.");
            return 0;
        }
        catch(Exception e){File.WriteAllText(report,e.ToString());return 1;}
    }
}
