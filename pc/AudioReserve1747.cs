using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Diagnostics;
using System.Collections.Concurrent;

namespace DiciembreStudio;

// Only background workers may wait here. The audio callback and UI never wait for indexing.
static class V1747IoGuard
{
    public const int MusicSeconds=30;
    public const int OtherSeconds=4;
    public const int LowSeconds=12;
    public const int ResumeSeconds=20;
    static readonly ConcurrentDictionary<Track,byte> music=new();
    static long waits,waitMs;
    static int suspended;
    public static void Register(Track t)=>music.TryAdd(t,0);
    public static void Unregister(Track t)=>music.TryRemove(t,out _);
    static bool Needs(int seconds)=>music.Keys.Any(t=>t.V1747NeedsReserve(seconds));
    static bool Playing()=>music.Keys.Any(t=>t.V1747Protecting);

    public static void Checkpoint(CancellationToken token=default,int delay=0,IProgress<string> progress=null)
    {
        token.ThrowIfCancellationRequested();
        if(Needs(LowSeconds))
        {
            long start=Environment.TickCount64;
            Interlocked.Increment(ref waits);
            Interlocked.Increment(ref suspended);
            try
            {
                progress?.Report("Analisis en espera: prioridad a la reproduccion musical...");
                while(Needs(ResumeSeconds))Wait(token,75);
                progress?.Report("Reserva musical recuperada. Analisis reanudado.");
            }
            finally
            {
                Interlocked.Decrement(ref suspended);
                Interlocked.Add(ref waitMs,Environment.TickCount64-start);
            }
        }
        if(delay>0&&Playing())Wait(token,delay);
    }
    static void Wait(CancellationToken token,int ms)
    {
        if(token.CanBeCanceled)
        {
            if(token.WaitHandle.WaitOne(ms))token.ThrowIfCancellationRequested();
        }
        else Thread.Sleep(ms);
    }

    public static IDisposable Background()=>new PriorityScope();
    sealed class PriorityScope:IDisposable
    {
        readonly Thread thread=Thread.CurrentThread;
        readonly ThreadPriority previous;
        readonly bool changed;
        public PriorityScope()
        {
            previous=thread.Priority;
            try{thread.Priority=ThreadPriority.BelowNormal;changed=true;}catch{}
        }
        public void Dispose(){if(changed)try{thread.Priority=previous;}catch{}}
    }
    public static string Report()
    {
        var tracks=music.Keys.Where(t=>t.V1747Protecting).ToArray();
        string reserves=tracks.Length==0?"sin pistas":string.Join(" / ",tracks.Select(t=>t.V1747BufferedSeconds.ToString("F1")+" s"));
        return "RESERVA MUSICAL: "+reserves+
            $" | analisis en espera: {(Volatile.Read(ref suspended)>0?"SI":"NO")}"+
            $" | pausas de analisis: {Interlocked.Read(ref waits)} | espera acumulada: {Interlocked.Read(ref waitMs)/1000.0:F1} s";
    }
}

// Tests use generated WAV and no physical audio device; ordinary EOF is not starvation.
static class V1747Smoke
{
    public static int Run()
    {
        string log=Path.Combine(Path.GetTempPath(),"DiciembreReserveSelfTest.txt");
        string wav=Path.Combine(Path.GetTempPath(),"ds-reserve-"+Guid.NewGuid().ToString("N")+".wav");
        try
        {
            void Assert(bool ok,string message){if(!ok)throw new Exception(message);}
            const int frames=44100*36;
            using(var w=new BinaryWriter(File.Create(wav)))
            {
                void Tag(string x)=>w.Write(System.Text.Encoding.ASCII.GetBytes(x));
                Tag("RIFF");w.Write(36+frames*4);Tag("WAVE");Tag("fmt ");w.Write(16);
                w.Write((short)1);w.Write((short)2);w.Write(44100);w.Write(176400);
                w.Write((short)4);w.Write((short)16);Tag("data");w.Write(frames*4);
                var block=new byte[4096];
                for(int i=0;i<block.Length;i+=2){block[i]=0;block[i+1]=32;}
                int remaining=frames*4;
                while(remaining>0){int n=Math.Min(block.Length,remaining);w.Write(block,0,n);remaining-=n;}
            }
            using(var t=new Track(wav,0,30000,true))
            {
                var watch=Stopwatch.StartNew();
                while(t.V1747BufferedSeconds<29.9&&watch.ElapsedMilliseconds<15000)Thread.Sleep(10);
                Assert(t.V1747BufferedSeconds>=29.9&&t.V1747BufferedSeconds<=30.001,"Reserva musical de 30 s");
                Assert(!t.V1747NeedsReserve(12),"Reserva llena no bloquea analisis");
                var pcm=new float[8192];
                long consumed=0;int target=44100*2*21;
                while(consumed<target)
                {
                    int n=t.Read(pcm,0,Math.Min(pcm.Length,target-(int)consumed));
                    Assert(n>0&&Math.Abs(pcm[0]-.25f)<.01,"PCM insuficiente o datos alterados");
                    consumed+=n;
                }
                Assert(Math.Abs(t.Position-21)<.001,"Posicion sigue consumo");
                t.Paused=true;Assert(t.Read(pcm,0,pcm.Length)==0,"Pausa");
                Assert(!t.V1747NeedsReserve(20),"Pausa voluntaria no frena analisis");
                t.Paused=false;
                Assert(t.Seek(34),"Seek");
                watch.Restart();
                int count=0;
                while(!t.Ended&&watch.ElapsedMilliseconds<10000)
                {
                    int n=t.Read(pcm,0,pcm.Length);count+=n;if(n==0)Thread.Sleep(5);
                }
                Assert(t.Ended&&!t.V1746Broken&&count==44100*2*2,"EOF de pista corta tras seek");
            }
            using(var pad=new Track(wav))
            {
                var watch=Stopwatch.StartNew();
                while(pad.V1747BufferedSeconds<3.9&&watch.ElapsedMilliseconds<10000)Thread.Sleep(10);
                Assert(pad.V1747BufferedSeconds>=3.9&&pad.V1747BufferedSeconds<=4.001,"Efectos conservan 4 s");
            }
            using(var cancel=new CancellationTokenSource())
            {cancel.Cancel();bool stopped=false;try{V1747IoGuard.Checkpoint(cancel.Token);}catch(OperationCanceledException){stopped=true;}Assert(stopped,"Cancelacion");}
            File.WriteAllText(log,"OK: reserva 30 s musical, 21 s PCM, pausa, seek/EOF, 4 s efectos y cancelacion.");
            return 0;
        }
        catch(Exception e){File.WriteAllText(log,e.ToString());return 1;}
        finally{for(int i=0;i<20;i++){try{File.Delete(wav);break;}catch{Thread.Sleep(50);}}}
    }
}

// Explicit PLAY/NEXT and normal event resume use the same single prefetch job as on-air rotation.
// Keep the current deck sounding while a selected file opens, rather than waiting in WinForms.
partial class Studio
{
    Song v1747Requested;
    void V1747RequestPlay(Song song)
    {
        if(song==null||closing||adRunning||v152Busy)return;
        if(V15IsCommand(song)){StartSong(song);return;}
        v1746AutoStart=false;
        v1747Requested=song;
        notice="Preparando pista: "+song;
        V1747RequestTick();
    }
    void V1747RequestTick()
    {
        if(v1747Requested==null)return;
        if(closing||adRunning||v152Busy)
        {
            v1747Requested=null;V1746DiscardPreparation();return;
        }
        if(!songs.Contains(v1747Requested))
        {
            v1747Requested=null;V1746DiscardPreparation();return;
        }
        if(!V1746Eligible(v1747Requested))
        {
            int start=songs.IndexOf(v1747Requested)+1;
            v1747Requested=V1746Policy.Order(songs,start,!endAfterPlaylist).FirstOrDefault(V1746Eligible);
            if(v1747Requested==null)
            {
                V1746DiscardPreparation();
                notice="No hay pistas disponibles; verifica archivos y pulsa PLAY";
                return;
            }
        }
        var song=v1747Requested;
        if(V15IsCommand(song))
        {
            v1747Requested=null;StartSong(song);return;
        }
        if(V1746Prepare(song))
        {
            v1747Requested=null;
            StartSong(song,V1746TakeReady(song));
        }
    }
}
