using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using NAudio.CoreAudioApi;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Data.Sqlite;

namespace DiciembreStudio;

// 1.7.0: paint only the unused native tab chrome, never page content.
sealed class V170DarkTabs : TabControl
{
    static readonly Color Surface=Color.FromArgb(19,32,48);
    public V170DarkTabs()
    {
        BackColor=Surface;
        ForeColor=Color.White;
        ShowToolTips=true;
    }
    protected override void WndProc(ref Message m)
    {
        int message=m.Msg;
        base.WndProc(ref m);
        if((message!=0x000F && message!=0x0318)||!IsHandleCreated||IsDisposed||Disposing)return;
        if(ClientSize.Width<=0||ClientSize.Height<=0)return;
        try
        {
            using var g=message==0x0318&&m.WParam!=IntPtr.Zero?Graphics.FromHdc(m.WParam):Graphics.FromHwnd(Handle);
            using var unused=new Region(ClientRectangle);
            unused.Exclude(DisplayRectangle);
            for(int i=0;i<TabCount;i++)unused.Exclude(GetTabRect(i));
            using var brush=new SolidBrush(Surface);
            g.FillRegion(brush,unused);
        }
        catch(System.ArgumentException){}
        catch(System.Runtime.InteropServices.ExternalException){}
    }
}

static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        if(args.Length==1&&args[0]=="--audio-engine-test")return V1744Smoke.Run();
        if(args.Length==1&&args[0]=="--audio-output-test")return V1745Smoke.Run();
        if(args.Length==1&&args[0]=="--playback-pro-test")return V1746Smoke.Run();
        if(args.Length==1&&args[0]=="--audio-reserve-test")return V1747Smoke.Run();
        if(args.Length==1&&args[0]=="--encoder-pro-test")return V1748EncoderSmoke.Run();
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Studio());
        return 0;
    }
}


    public sealed class V152Ad
    {
        public string Id {get;set;}=
            Guid.NewGuid().ToString("N");

        public string Name {get;set;}=
            "Nueva tanda";

        public bool Enabled {get;set;}=true;

        public int Start {get;set;}=420;

        public int End {get;set;}=1380;

        public int Every {get;set;}=60;

        public int Days {get;set;}=127;

        public int Volume {get;set;}=100;

        public bool Shuffle {get;set;}=false;

        public List<string> Files
            {get;set;}=new();
    }

    public sealed class V168PadBank
    {
        public string Name {get;set;}="Efectos 1";
        public string[] Files {get;set;}=new string[20];
        public string[] Names {get;set;}=new string[20];
        public int[] Colors {get;set;}=new int[20];
    }
    public sealed class V168AuxInfo
    {
        public string Id {get;set;}=Guid.NewGuid().ToString("N");
        public string Name {get;set;}="Auxiliar";
        public int ColorArgb {get;set;}=0;
    }
    public class V1750PadFolderRule
    {
        public string MusicFolder {get;set;} = "";
        public string PadsFolder {get;set;} = "";
    }

    public class Settings
{
    public List<string> Music {get;set;} = new();
    public List<int> V1722RequestPositions {get;set;}=new();
    public int V1722HourPosition {get;set;}=-1;
    public List<string> Ads {get;set;} = new();
    public string[] Pads {get;set;} = new string[12];
    public List<V168PadBank> V168Banks {get;set;}=new();
    public int V168BankIndex {get;set;}=0;
    public List<V168AuxInfo> V168Auxiliaries {get;set;}=new();
    public string Host {get;set;} = "";
    public int Port {get;set;} = 9027;
    public string Mount {get;set;} = "/live";
    public string User {get;set;} = "source";
    public bool V162RememberPassword {get;set;} = true;
    public string V162PasswordProtected {get;set;} = "";
    public string V162PasswordServer {get;set;} = "";
    public string MusicRoot {get;set;} = "";
    public bool AutoDuck {get;set;} = true;
    public bool SmartTrim {get;set;} = true;
    public bool AutoReconnect {get;set;} = true;
    public int DuckPercent {get;set;} = 25;
    public int WaAbsolute {get;set;} = 16;
    public int WaZoom {get;set;} = 80;
    public string SourceKey {get;set;} = "mixer173";
    public V1748EncoderOptions V1748Encoder {get;set;}=new();
    public List<V1748ServerAccount> V1748Accounts {get;set;}=new();
    
    public bool V142Separators {get;set;}=false;
    public bool V142Shuffle {get;set;}=true;
    public bool V142Duck {get;set;}=false;
    public bool V142AutoIntro {get;set;}=false;
    public bool V142Follow {get;set;}=false;
    public double V166LeftRatio {get;set;}=0.72;
    public int V166EffectsWidth {get;set;}=210;
    public double V166DurationRatio {get;set;}=0.76;
    public bool V166ToolsHidden {get;set;}=false;

    public int V142Every {get;set;}=3;

    public string V142Folder {get;set;}="";
    // 1.7.5.0: carpetas musicales que usan pisadores exclusivos.
    public List<V1750PadFolderRule> V1750PadFolderRules {get;set;}=new();
    public int V1750PadsPerSong {get;set;}=1;


    public Dictionary<string,int> V142Marks
        {get;set;}=new();

    
    public int V15PadVolume {get;set;}=100;

    public int V15SeparatorVolume
        {get;set;}=100;

    public int V15PreVolume {get;set;}=60;
    public bool V1743Cabina {get;set;}=false;
    public int V173Monitor {get;set;}=100;
    public int V173Master {get;set;}=100;
    public int V173Mic {get;set;}=70;
    public int V173Aux {get;set;}=70;
    public int V1731WaVolume {get;set;}=65;
    public bool V1731PreviewDuck {get;set;}=true;
    public int V1731PreviewLevel {get;set;}=20;
    public string V1731MonitorDevice {get;set;}="";
    public string V1745OutputMode {get;set;}="WASAPI";
    public int V1745BufferMs {get;set;}=200;
    public string V1745WaIsolatedDevice {get;set;}="";
    public bool V1745WaReturnEnabled {get;set;}=false;
    public bool V1746PlayOnConnect {get;set;}=true;
    public int V1746WaMonitorBackground {get;set;}=30;

    public string V15PreDevice
        {get;set;}="";

    public bool V15AutoDj {get;set;}=false;

    public string V15Genre
        {get;set;}="Parrandera";

    public Dictionary<string,string>
        V15Folders {get;set;}=new();

    
    public bool V172Enabled {get;set;}=false;
    public string V172MotherProfile {get;set;}="";
    public List<V172Event> V172Events {get;set;}=new();
    public bool V152Hour
        {get;set;}=false;

    public int V152HourEvery
        {get;set;}=60;

    public int V152HourVolume
        {get;set;}=100;

    public string V152HourFolder
        {get;set;}="";

    public string V152Zone
        {get;set;}="Colombia";

    public bool V152Identification
        {get;set;}=true;

    public bool V152UseAds
        {get;set;}=false;

    public int V171AdWarningSeconds {get;set;}=15;

    public List<V152Ad> V152Ads
        {get;set;}=new();

    public bool V152Emergency
        {get;set;}=false;

    public string V152EmergencyFolder
        {get;set;}="";

    public int V152SilenceSeconds
        {get;set;}=15;

    // 1.7.2.1: 0 = legacy, 1 = AUDIO PRO, 2 = safety limiter only.
    public int AudioProMode {get;set;}=0;
    public int[] AudioProEq {get;set;}=new int[]{1,0,0,1,0};
    public bool AudioProLeveler {get;set;}=false;
    public bool AudioProCompressor {get;set;}=true;
    public int AudioProDrive {get;set;}=2;
    public int AudioProOutput {get;set;}=0;
    public int AirGain {get;set;} = 6;

    public bool AirComp {get;set;} = true;

    public bool AirEq {get;set;} = true;

    public int Gain {get;set;} = 85;
    public int Fade {get;set;} = 3;
    public bool AutoAds {get;set;} = false;
    public bool ShuffleAds {get;set;} = false;
    public int AdStart {get;set;} = 420;
    public int AdEnd {get;set;} = 1380;
    public int Interval {get;set;} = 60;
}

class Song
{
    public string Path;
    public bool V1722Request;
    public Song(string path) { Path = path; }
    public override string ToString()
        => System.IO.Path.GetFileNameWithoutExtension(Path);
}

static class AudioFiles
    {
        public static string Ffmpeg()
        {
            string local=Path.Combine(
                AppContext.BaseDirectory,
                "ffmpeg.exe");

            if(File.Exists(local))return local;

            string link=Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder
                        .LocalApplicationData),
                "Microsoft","WinGet","Links",
                "ffmpeg.exe");

            return File.Exists(link)
                ?link:"ffmpeg.exe";
        }

        public static AudioFileReader Open(string path)
        {
            string ext=
                Path.GetExtension(path).ToLowerInvariant();

            if(ext!=".ogg"&&ext!=".opus")
                return new AudioFileReader(path);

            var file=new FileInfo(path);

            string key=file.FullName+"|"+
                file.Length+"|"+
                file.LastWriteTimeUtc.Ticks;

            string hash=Convert.ToHexString(
                System.Security.Cryptography.SHA256
                .HashData(
                    System.Text.Encoding.UTF8
                    .GetBytes(key)));

            string dir=Path.Combine(
                Path.GetTempPath(),
                "DiciembreStudioAudio");

            Directory.CreateDirectory(dir);

            string target=Path.Combine(dir,hash+".wav");

            if(!File.Exists(target))
            {
                string tmp=Path.Combine(
                    dir,Guid.NewGuid()+".wav");

                try
                {
                    var info=new ProcessStartInfo
                    {
                        FileName=Ffmpeg(),
                        UseShellExecute=false,
                        CreateNoWindow=true,
                        RedirectStandardError=true
                    };

                    string[] args={
                        "-nostdin","-v","error",
                        "-y","-i",path,
                        "-vn","-ac","2",
                        "-ar","44100",
                        "-c:a","pcm_s16le",tmp
                    };

                    foreach(string arg in args)
                        info.ArgumentList.Add(arg);

                    using var proc=Process.Start(info);

                    if(proc==null)
                        throw new Exception(
                            "No se pudo abrir FFmpeg");

                    var errors=proc.StandardError
                        .ReadToEndAsync();

                    if(!proc.WaitForExit(20000))
                    {
                        try{proc.Kill(true);}catch{}
                        throw new Exception(
                            "Conversion de audio agotada");
                    }

                    if(proc.ExitCode!=0)
                        throw new Exception(
                            "No se pudo decodificar audio");

                    try{File.Move(tmp,target);}
                    catch(IOException)
                    {
                        if(!File.Exists(target))throw;
                    }
                }
                finally
                {
                    try{File.Delete(tmp);}catch{}
                }
            }

            return new AudioFileReader(target);
        }
    }

    sealed class TrimPoints
    {
        public double Start;
        public double End;
    }

    static class SilenceAnalysis
    {
        static bool Audible(float[] buffer,int count)
        {
            double energy=0;
            float peak=0;

            for(int i=0;i<count;i++)
            {
                float x=Math.Abs(buffer[i]);

                peak=Math.Max(peak,x);
                energy+=x*x;
            }

            double rms=Math.Sqrt(
                energy/Math.Max(1,count));

            return rms>=0.00398||peak>=0.0158;
        }

        public static TrimPoints Scan(string path)
        {
            using var background=V1747IoGuard.Background();
            V1747IoGuard.Checkpoint(delay:15);
            int blocks=0;
            using var reader=AudioFiles.Open(path);

            double total=reader.TotalTime.TotalSeconds;

            var result=new TrimPoints
            {
                Start=0,
                End=total
            };

            if(total<12)return result;

            int channels=reader.WaveFormat.Channels;

            int size=Math.Max(channels,
                reader.WaveFormat.SampleRate/20*channels);

            var buffer=new float[size];

            double first=-1;

            while(reader.CurrentTime.TotalSeconds<20)
            {
                double position=
                    reader.CurrentTime.TotalSeconds;

                if(++blocks%16==0)V1747IoGuard.Checkpoint(delay:5);
                int n=reader.Read(buffer,0,buffer.Length);

                if(n<=0)break;

                if(Audible(buffer,n))
                {
                    first=position;
                    break;
                }
            }

            if(first>=0.7)
                result.Start=Math.Max(0,first-0.20);

            reader.CurrentTime=TimeSpan.FromSeconds(
                Math.Max(0,total-30));

            double last=-1;

            while(true)
            {
                if(++blocks%16==0)V1747IoGuard.Checkpoint(delay:5);
                int n=reader.Read(buffer,0,buffer.Length);

                if(n<=0)break;

                if(Audible(buffer,n))
                    last=reader.CurrentTime.TotalSeconds;
            }

            if(last>0&&total-last>=0.85)
                result.End=Math.Min(total,last+0.35);

            if(result.End-result.Start<10)
            {
                result.Start=0;
                result.End=total;
            }

            return result;
        }
    }

// 1.7.4.4: each decoder owns its file and resampler on a background MTA thread.
// The render callback only copies already decoded PCM; a temporary shortage is not EOF.
class Track : IDisposable
{
    const int SamplesPerSecond=44100*2;
    readonly bool musicCache;
    readonly int Capacity,Prime,RecoveryPrime;
    readonly object gate=new();
    readonly float[] ring;
    bool hasRead;
    public double V1747BufferedSeconds=>Volatile.Read(ref used)/(double)SamplesPerSecond;
    public bool V1747Protecting=>musicCache&&!stopped&&!Ended&&!Paused;
    public bool V1747NeedsReserve(int seconds)=>V1747Protecting&&!Volatile.Read(ref eof)&&V1747BufferedSeconds<seconds;
    readonly TaskCompletionSource<bool> ready=new(TaskCreationOptions.RunContinuationsAsynchronously);
    int readAt,writeAt,used,generation;
    bool eof,primed,decoderFailed;
    volatile bool stopped;
    double requestedSeek;
    long positionSamples;
    public volatile float Gain=1f,ActualGain=0f;
    public volatile float V1746MonitorGain=float.NaN;
    public float V1746MonitorActual;
    long v1746StarvedSince,v1746LastRead;
    public bool V1746Broken
    {
        get
        {
            long now=Environment.TickCount64,since=Interlocked.Read(ref v1746StarvedSince);
            return (Ended&&Volatile.Read(ref decoderFailed))||
                (since!=0&&now-since>=45000&&now-Interlocked.Read(ref v1746LastRead)<1500);
        }
    }
    public void V1746ResetStarvation()
    {
        Interlocked.Exchange(ref v1746StarvedSince,0);
        Interlocked.Exchange(ref v1746LastRead,0);
    }
    void V1746ObserveRead(int n,bool exhausted)
    {
        long now=Environment.TickCount64;
        Interlocked.Exchange(ref v1746LastRead,now);
        if(n>0||exhausted)Interlocked.Exchange(ref v1746StarvedSince,0);
        else Interlocked.CompareExchange(ref v1746StarvedSince,now,0);
    }
    public void V1746MarkRenderFailure(){Volatile.Write(ref decoderFailed,true);Ended=true;}
    public volatile bool Paused,Ended,V173Music;
    public double Duration {get;private set;}
    public bool CanSeek {get;private set;}
    public double Position=>Interlocked.Read(ref positionSamples)/(double)SamplesPerSecond;
    static long shortages,missingSamples,decodeErrors,readMaxUs;
    public static string V1744Report()=>
        $"CACHE PCM: musica 30 s, otros 4 s (RAM); inicio musical 8 s, recuperacion 12 s\n"+
        V1747IoGuard.Report()+"\n"+
        $"Faltas de PCM: {Interlocked.Read(ref shortages)} | audio faltante: {Interlocked.Read(ref missingSamples)*1000.0/SamplesPerSecond:F0} ms\n"+
        $"Errores de decodificacion: {Interlocked.Read(ref decodeErrors)} | lectura/decodificacion maxima: {Interlocked.Read(ref readMaxUs)/1000.0:F1} ms (desde inicio del programa)";
    static void Max(ref long field,long value)
    {
        long old=Interlocked.Read(ref field);
        while(value>old){long seen=Interlocked.CompareExchange(ref field,value,old);if(seen==old)break;old=seen;}
    }
    public Track(string path,double start=0,int timeoutMs=30000,bool musicCache=false)
    {
        this.musicCache=musicCache;
        Capacity=SamplesPerSecond*(musicCache?V1747IoGuard.MusicSeconds:V1747IoGuard.OtherSeconds);
        Prime=musicCache?SamplesPerSecond*8:SamplesPerSecond/4;
        RecoveryPrime=musicCache?SamplesPerSecond*12:Prime;
        ring=new float[Capacity];
        var worker=new Thread(()=>Decode(path,start)){IsBackground=true,Name="Diciembre PCM decoder"};
        if(musicCache)V1747IoGuard.Register(this);
        try
        {
            worker.SetApartmentState(ApartmentState.MTA);
            if(musicCache)try{worker.Priority=ThreadPriority.AboveNormal;}catch{}
            worker.Start();
            ready.Task.WaitAsync(TimeSpan.FromMilliseconds(Math.Clamp(timeoutMs,1000,45000))).GetAwaiter().GetResult();
        }
        catch{Dispose();throw;}
    }
    static ISampleProvider BuildSource(AudioFileReader reader)
    {
        ISampleProvider source=reader;
        if(source.WaveFormat.Channels==1)source=new MonoToStereoSampleProvider(source);
        if(source.WaveFormat.Channels!=2)throw new Exception("Audio multicanal no compatible");
        if(source.WaveFormat.SampleRate!=44100)source=new WdlResamplingSampleProvider(source,44100);
        return source;
    }
    void Decode(string path,double start)
    {
        try
        {
            using var reader=AudioFiles.Open(path);
            Duration=reader.TotalTime.TotalSeconds;
            CanSeek=reader.CanSeek;
            if(start>0&&start<Duration-5)reader.CurrentTime=TimeSpan.FromSeconds(start);
            Interlocked.Exchange(ref positionSamples,(long)(reader.CurrentTime.TotalSeconds*44100)*2);
            var source=BuildSource(reader);
            var block=new float[8192];
            int activeGeneration=0;
            while(true)
            {
                int wanted,jobGeneration;double seek=0;bool needsSeek;
                lock(gate)
                {
                    while(!stopped&&generation==activeGeneration&&(eof||Capacity-used<2))
                        Monitor.Wait(gate);
                    if(stopped)return;
                    jobGeneration=generation;
                    needsSeek=jobGeneration!=activeGeneration;
                    if(needsSeek)seek=requestedSeek;
                    wanted=Math.Min(block.Length,Capacity-used)&~1;
                }
                if(needsSeek)
                {
                    reader.CurrentTime=TimeSpan.FromSeconds(seek);
                    source=BuildSource(reader); // discard the previous resampler state
                    activeGeneration=jobGeneration;
                }
                long begin=Stopwatch.GetTimestamp();
                int n=source.Read(block,0,wanted)&~1;
                Max(ref readMaxUs,(long)(Stopwatch.GetElapsedTime(begin).TotalMilliseconds*1000));
                lock(gate)
                {
                    if(stopped)return;
                    if(generation!=jobGeneration)continue; // stale PCM from before a seek
                    if(n==0)
                    {
                        eof=true;
                        if(!ready.Task.IsCompleted&&used==0)throw new InvalidDataException("Archivo sin audio decodificable");
                    }
                    else
                    {
                        int first=Math.Min(n,Capacity-writeAt);
                        Array.Copy(block,0,ring,writeAt,first);
                        if(n>first)Array.Copy(block,first,ring,0,n-first);
                        writeAt=(writeAt+n)%Capacity;
                        used+=n;
                    }
                    if(used>=Prime||eof)ready.TrySetResult(true);
                }
            }
        }
        catch(Exception ex)
        {
            Interlocked.Increment(ref decodeErrors);
            lock(gate){eof=decoderFailed=true;ready.TrySetException(ex);}
        }
    }
    public int Read(float[] dst,int offset,int count)
    {
        lock(gate)
        {
            if(stopped||Ended||Paused)return 0;
            if(!primed)
            {
                if(used<Math.Min(Capacity,Math.Max(hasRead?RecoveryPrime:Prime,count))&&!eof)
                {
                    Interlocked.Increment(ref shortages);
                    Interlocked.Add(ref missingSamples,count);
                    V1746ObserveRead(0,false);
                    return 0;
                }
                primed=true;
            }
            int n=Math.Min(used,count)&~1;
            if(n>0)hasRead=true;
            int first=Math.Min(n,Capacity-readAt);
            Array.Copy(ring,readAt,dst,offset,first);
            if(n>first)Array.Copy(ring,0,dst,offset+first,n-first);
            readAt=(readAt+n)%Capacity;
            used-=n;
            Interlocked.Add(ref positionSamples,n);
            V1746ObserveRead(n,eof);
            if(eof&&used==0)Ended=true;
            else if(n<count)
            {
                Interlocked.Increment(ref shortages);
                Interlocked.Add(ref missingSamples,count-n);
                primed=false;
            }
            Monitor.Pulse(gate);
            return n;
        }
    }
    public bool Seek(double seconds)
    {
        lock(gate)
        {
            if(stopped||Ended||decoderFailed||!CanSeek||!double.IsFinite(seconds))return false;
            requestedSeek=Math.Clamp(seconds,0,Math.Max(0,Duration-.25));
            generation++;
            readAt=writeAt=used=0;
            eof=primed=hasRead=false;
            V1746ResetStarvation();
            Interlocked.Exchange(ref positionSamples,(long)(requestedSeek*44100)*2);
            Monitor.PulseAll(gate);
            return true;
        }
    }
    public void Dispose()
    {
        // Never join a decoder or dispose its file from the audio callback/UI lock.
        lock(gate){stopped=true;Monitor.PulseAll(gate);}
        if(musicCache)V1747IoGuard.Unregister(this);
    }
}

// Headless smoke test used by GitHub Actions. Does not open any audio device or network.
static class V1744Smoke
{
    public static int Run()
    {
        string report=Path.Combine(Path.GetTempPath(),"DiciembreAudioEngineSelfTest.txt");
        string wav=Path.Combine(Path.GetTempPath(),"ds-engine-"+Guid.NewGuid().ToString("N")+".wav");
        try
        {
            const int frames=44100*6;
            using(var writer=new BinaryWriter(File.Create(wav)))
            {
                void Tag(string tag)=>writer.Write(System.Text.Encoding.ASCII.GetBytes(tag));
                Tag("RIFF");writer.Write(36+frames*4);Tag("WAVE");Tag("fmt ");writer.Write(16);
                writer.Write((short)1);writer.Write((short)2);writer.Write(44100);writer.Write(176400);
                writer.Write((short)4);writer.Write((short)16);Tag("data");writer.Write(frames*4);
                for(int i=0;i<frames;i++){short value=(short)(i<44100*3?8192:-8192);writer.Write(value);writer.Write(value);}
            }
            using(var track=new Track(wav))
            {
                var data=new float[4096];
                void Assert(bool condition,string message){if(!condition)throw new Exception(message);}
                int Get()
                {
                    var watch=Stopwatch.StartNew();
                    while(watch.ElapsedMilliseconds<5000)
                    {
                        int n=track.Read(data,0,data.Length);
                        if(n>0||track.Ended)return n;
                        Thread.Sleep(5);
                    }
                    throw new TimeoutException("PCM no disponible");
                }
                Assert(Math.Abs(track.Duration-6)<.02,"Duracion incorrecta");
                int n=Get();Assert(n>0&&Math.Abs(data[0]-.25f)<.01,"PCM inicial incorrecto");
                Assert(Math.Abs(track.Position-n/88200.0)<.001,"Posicion debe seguir consumo, no decodificacion");
                track.Paused=true;double paused=track.Position;
                Assert(track.Read(data,0,data.Length)==0&&track.Position==paused,"Pausa incorrecta");track.Paused=false;
                Assert(track.Seek(4),"Seek rechazado");
                int remaining=Get();Assert(remaining>0&&Math.Abs(data[0]+.25f)<.01,"Seek conserva PCM anterior");
                while(!track.Ended)remaining+=Get();
                Assert(remaining==44100*2*2,"EOF o cantidad de PCM incorrecta: "+remaining);
                Assert(Math.Abs(track.Position-6)<.001,"Posicion final incorrecta");
            }
            File.WriteAllText(report,"OK: PCM, duracion, posicion, pausa, seek y EOF; sin dispositivo de audio.");
            return 0;
        }
        catch(Exception ex){File.WriteAllText(report,ex.ToString());return 1;}
        finally{for(int i=0;i<20;i++){try{File.Delete(wav);break;}catch{Thread.Sleep(50);}}}
    }
}

class AudioEngine : ISampleProvider, IDisposable
{
    public readonly object Sync = new();
    public WaveFormat WaveFormat {get;} =
        WaveFormat.CreateIeeeFloatWaveFormat(44100,2);

    readonly List<Track> tracks = new();
    // Published only after the UI transaction releases Sync. Never wait for the UI on render.
    sealed class V1744Snapshot { public Track[] Items=Array.Empty<Track>(); public long Version=-1; }
    readonly V1744Snapshot v1744Snapshot=new();
    long v1744Version,v1744UiBusy;
    public string V1744EngineReport()=>Track.V1744Report()+
        $"\nBloques render sin esperar interfaz: {Interlocked.Read(ref v1744UiBusy)} (desde inicio; no son cortes)";
    Track[] V1744RenderTracks()
    {
        if(Monitor.TryEnter(Sync))
        {
            try
            {
                if(v1744Snapshot.Version!=v1744Version)
                {
                    v1744Snapshot.Items=tracks.ToArray();
                    v1744Snapshot.Version=v1744Version;
                }
            }
            finally{Monitor.Exit(Sync);}
        }
        else Interlocked.Increment(ref v1744UiBusy);
        return v1744Snapshot.Items;
    }
    readonly MMDeviceEnumerator devices = new();
    readonly V1745Output output;
    string v1745FallbackReason="";
    public string V1745OutputReport()=>output.Report()+
        (string.IsNullOrEmpty(v1745FallbackReason)?"":"\nFallback: "+v1745FallbackReason);
    public string V1745OutputFailure=>output.Failure;

    public MMDevice Device {get;}

    float[] scratch = new float[8192];
    float[] v173MonitorBuffer=new float[8192];
    public volatile float V173Monitor=1,V173Master=1,V173MicGain=.7f,V173AuxGain=.7f;
    public volatile float V173MusicPeak,V173MonitorPeak;
    public volatile V173Capture V173Mic,V173Wa,V173Aux;
    public volatile float V1731WaGain=.65f;
    public volatile bool V1731ReturnWa,V1731ReturnAux;
    public long V1731WaUntil;
    float[] v1731External=new float[8192];
    float v1731MonitorActual=1;
    public bool V1731UsingFallback {get;private set;}

    public float Peak {get;private set;}

    public event Action<float[],int,int> MixReady;
    // 1.7.4.2: measurements only, no disk or UI work on the render thread.
    long v1742LockMaxUs,v1742RenderMaxUs,v1742LockSlow,v1742RenderSlow;
    public volatile bool V1743Cabina;
    long v1743RetryAt,v1743LastRead,v1743GapMaxUs,v1743Gap250;
    long v1743PriorityOk,v1743PriorityFailed,v1743RevertFailed;
    int v1743LastPriorityError;
    [System.Runtime.InteropServices.DllImport("avrt.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode,SetLastError=true,ExactSpelling=true)]
    static extern IntPtr AvSetMmThreadCharacteristicsW(string task,ref uint taskIndex);
    [System.Runtime.InteropServices.DllImport("avrt.dll",SetLastError=true,ExactSpelling=true)]
    [return:System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
    static extern bool AvRevertMmThreadCharacteristics(IntPtr handle);
    // Scope is synchronous on the real render thread; never register UI or thread-pool workers.
    readonly struct V1743AudioScope : IDisposable
    {
        readonly AudioEngine owner;
        readonly IntPtr handle;
        public V1743AudioScope(AudioEngine owner,IntPtr handle){this.owner=owner;this.handle=handle;}
        public void Dispose()
        {
            if(handle==IntPtr.Zero)return;
            try{if(!AvRevertMmThreadCharacteristics(handle))Interlocked.Increment(ref owner.v1743RevertFailed);}
            catch{Interlocked.Increment(ref owner.v1743RevertFailed);}
        }
    }
    V1743AudioScope V1743EnterAudio()
    {
        if(!V1743Cabina||Environment.TickCount64<Interlocked.Read(ref v1743RetryAt))return default;
        try
        {
            uint index=0;
            IntPtr handle=AvSetMmThreadCharacteristicsW("Audio",ref index);
            if(handle!=IntPtr.Zero){Interlocked.Increment(ref v1743PriorityOk);return new V1743AudioScope(this,handle);}
            Volatile.Write(ref v1743LastPriorityError,System.Runtime.InteropServices.Marshal.GetLastWin32Error());
        }
        catch{Volatile.Write(ref v1743LastPriorityError,-1);}
        Interlocked.Increment(ref v1743PriorityFailed);
        Interlocked.Exchange(ref v1743RetryAt,Environment.TickCount64+5000);
        return default;
    }
    public string V1743CabinaReport()=>
        $"Modo cabina: {(V1743Cabina?"ON":"OFF")} | registros MMCSS Audio OK: {Interlocked.Read(ref v1743PriorityOk)} | fallos: {Interlocked.Read(ref v1743PriorityFailed)} | ultimo error: {Volatile.Read(ref v1743LastPriorityError)} | fallos restauracion: {Interlocked.Read(ref v1743RevertFailed)}\n"+
        $"Intervalo maximo entre lecturas de audio: {Interlocked.Read(ref v1743GapMaxUs)/1000.0:F1} ms | intervalos >=250 ms: {Interlocked.Read(ref v1743Gap250)} (no equivalen necesariamente a cortes)";

    static void V1742Max(ref long field,long value)
    {
        long old=Interlocked.Read(ref field);
        while(value>old){long seen=Interlocked.CompareExchange(ref field,value,old);if(seen==old)break;old=seen;}
    }
    public string V1742RenderReport()=>
        $"Preparacion de bloque maxima: {Interlocked.Read(ref v1742LockMaxUs)/1000.0:F1} ms (>=20 ms: {Interlocked.Read(ref v1742LockSlow)})\n"+
        $"Render maximo: {Interlocked.Read(ref v1742RenderMaxUs)/1000.0:F1} ms (sobre duracion del bloque: {Interlocked.Read(ref v1742RenderSlow)})";
    public void V1742ResetRender(){Interlocked.Exchange(ref v1742LockMaxUs,0);Interlocked.Exchange(ref v1742RenderMaxUs,0);Interlocked.Exchange(ref v1742LockSlow,0);Interlocked.Exchange(ref v1742RenderSlow,0);Interlocked.Exchange(ref v1743LastRead,0);Interlocked.Exchange(ref v1743GapMaxUs,0);Interlocked.Exchange(ref v1743Gap250,0);Interlocked.Exchange(ref v1743PriorityOk,0);Interlocked.Exchange(ref v1743PriorityFailed,0);Interlocked.Exchange(ref v1743RevertFailed,0);Volatile.Write(ref v1743LastPriorityError,0);Interlocked.Exchange(ref v1743RetryAt,0);}

    

    public AudioEngine(string preferredDevice="",string mode="WASAPI",int bufferMs=200)
    {
        MMDevice chosen=null;
        V1745Output player=null;
        string requested=V1745Output.NormalizeMode(mode);
        int latency=V1745Output.NormalizeBuffer(bufferMs);
        void Record(Exception ex)
        {
            V1731UsingFallback=true;
            if(v1745FallbackReason.Length>0)v1745FallbackReason+=" | ";
            v1745FallbackReason+=ex.GetBaseException().Message;
        }
        V1745Output Open(MMDevice device)
        {
            try{return new V1745Output(device,this,requested,latency);}
            catch(Exception ex) when(requested!="WASAPI"||latency!=200)
            {
                Record(ex);
                return new V1745Output(device,this,"WASAPI",200);
            }
        }
        if(!string.IsNullOrWhiteSpace(preferredDevice))
        {
            try
            {
                chosen=devices.GetDevice(preferredDevice);
                if(chosen.State!=DeviceState.Active||chosen.DataFlow!=DataFlow.Render)
                    throw new InvalidOperationException("Salida guardada no disponible");
                player=Open(chosen);
            }
            catch(Exception ex)
            {
                Record(ex);
                try{chosen?.Dispose();}catch{}
                chosen=null;
            }
        }
        if(player==null)
        {
            try
            {
                chosen=devices.GetDefaultAudioEndpoint(DataFlow.Render,Role.Multimedia);
                player=Open(chosen);
            }
            catch{chosen?.Dispose();devices.Dispose();throw;}
        }
        Device=chosen;output=player;
    }

    public Track V1746Attach(Track t)
    {
        lock(Sync){tracks.Add(t);v1744Version++;return t;}
    }

    public Track Add(string path,double start=0)
    {
        lock(Sync)
        {
            var t = new Track(path,start);
            tracks.Add(t);
            v1744Version++;
            return t;
        }
    }

    public void Remove(Track t)
    {
        if(t == null) return;

        lock(Sync)
        {
            if(tracks.Remove(t)){v1744Version++;t.Dispose();}
        }
    }

    public int Read(float[] buffer,int offset,int count)
    {
        long requested=Stopwatch.GetTimestamp();
        long previous=Interlocked.Exchange(ref v1743LastRead,requested);
        if(previous>0&&requested>=previous)
        {
            long gap=(long)(Stopwatch.GetElapsedTime(previous,requested).TotalMilliseconds*1000);
            V1742Max(ref v1743GapMaxUs,gap);
            if(gap>=250000)Interlocked.Increment(ref v1743Gap250);
        }
        using var cabina=V1743EnterAudio();
        var renderTracks=V1744RenderTracks();
        {
            long acquired=Stopwatch.GetTimestamp();
            long waited=(long)(Stopwatch.GetElapsedTime(requested,acquired).TotalMilliseconds*1000);
            V1742Max(ref v1742LockMaxUs,waited);
            if(waited>=20000)Interlocked.Increment(ref v1742LockSlow);
            Array.Clear(buffer,offset,count);

            if(scratch.Length < count)
                scratch = new float[count];

            if(v173MonitorBuffer.Length<count)v173MonitorBuffer=new float[count];
            Array.Clear(v173MonitorBuffer,0,count);
            float musicPeak=0;
            foreach(var t in renderTracks)
            {
                if(t.Paused || t.Ended) continue;

                int n = 0;

                try
                {
                    n = t.Read(scratch,0,count);
                }
                catch
                {
                    t.V1746MarkRenderFailure();
                }

                for(int i=0;i<n;i++)
                {
                    t.ActualGain +=
                        (t.Gain-t.ActualGain)*0.001f;

                    float sample=scratch[i]*t.ActualGain;
                    buffer[offset+i]+=sample;
                    if(t.V173Music)
                    {
                        musicPeak=Math.Max(musicPeak,Math.Abs(sample));
                        float localTarget=t.V1746MonitorGain;
                        if(!float.IsFinite(localTarget))localTarget=t.Gain;
                        t.V1746MonitorActual+=(localTarget-t.V1746MonitorActual)*.001f;
                        v173MonitorBuffer[i]+=scratch[i]*t.V1746MonitorActual;
                    }
                    else v173MonitorBuffer[i]+=sample;
                }

                // Temporary PCM shortage is not end-of-file; Track owns EOF.
            }

            // Each captured source is consumed exactly once; local return is opt-in only.
            if(v1731External.Length<count)v1731External=new float[count];
            V173MusicPeak=musicPeak;
            void External(V173Capture source,float level,bool local)
            {
                if(source==null)return;
                Array.Clear(v1731External,0,count);
                source.Mix(v1731External,0,count,level);
                for(int i=0;i<count;i++)
                {
                    buffer[offset+i]+=v1731External[i];
                    if(local)v173MonitorBuffer[i]+=v1731External[i];
                }
            }
            var wa=V173Wa;
            External(wa,V1731WaGain,V1731ReturnWa);
            if(wa!=null&&ReferenceEquals(wa,V173Wa)&&wa.RawPeak>.012f)
                Interlocked.Exchange(ref V1731WaUntil,Environment.TickCount64+600);
            External(V173Aux,V173AuxGain,V1731ReturnAux);
            V173Mic?.Mix(buffer,offset,count,V173MicGain);
            float peak=0,monitorPeak=0;
            for(int i=0;i<count;i++){
                buffer[offset+i]=Math.Clamp(buffer[offset+i]*V173Master,-.98f,.98f);
                peak=Math.Max(peak,Math.Abs(buffer[offset+i]));
            }
            Peak=peak;
            MixReady?.Invoke(buffer,offset,count);
            for(int i=0;i<count;i++){
                // Smooth only the local bus; MASTER and encoder are already fed above.
                v1731MonitorActual+=(V173Monitor-v1731MonitorActual)*.001f;
                if(Math.Abs(V173Monitor-v1731MonitorActual)<.0001f)v1731MonitorActual=V173Monitor;
                buffer[offset+i]=Math.Clamp(v173MonitorBuffer[i]*v1731MonitorActual,-.98f,.98f);
                monitorPeak=Math.Max(monitorPeak,Math.Abs(buffer[offset+i]));
            }
            V173MonitorPeak=monitorPeak;
            long elapsed=(long)(Stopwatch.GetElapsedTime(acquired).TotalMilliseconds*1000);
            V1742Max(ref v1742RenderMaxUs,elapsed);
            if(elapsed>count*1000000L/(44100*2))Interlocked.Increment(ref v1742RenderSlow);
            return count;
        }
    }

    public void Dispose()
    {
        output.Dispose();

        lock(Sync)
        {
            

            foreach(var t in tracks) t.Dispose();

            tracks.Clear();
            v1744Version++;
            v1744Snapshot.Items=Array.Empty<Track>();
        }

        Device.Dispose();
        devices.Dispose();
    }
}

class RadioStream : IDisposable
{
    He1749 he1749;
    Process process;
    WasapiCapture capture;

    AudioEngine mixEngine;

    Action<float[],int,int> mixHandler;

    // Per connection: no counters shared with a previous encoder worker.
    sealed class V1742StreamStats
    {
        public BufferedWaveProvider Queue;
        public long Underflows,Overflows,WriteSlow,WriteMaxUs;
        public volatile bool Priming=true;
    }
    volatile V1742StreamStats v1742Stats;
    public string V1742Report()
    {
        var s=v1742Stats;
        if(s==null)return "Encoder: sin sesion de mezcla interna medida.";
        var q=s.Queue;
        return $"Encoder (mezcla interna): {(s.Priming?"llenando reserva":"en marcha")}\n"+
            $"Cola PCM: {q.BufferedDuration.TotalMilliseconds:F0} ms | capacidad {q.BufferDuration.TotalMilliseconds:F0} ms\n"+
            $"Faltas de datos: {Interlocked.Read(ref s.Underflows)} | bloques descartados por cola llena: {Interlocked.Read(ref s.Overflows)}\n"+
            $"Escrituras a FFmpeg >=50 ms: {Interlocked.Read(ref s.WriteSlow)} | maxima: {Interlocked.Read(ref s.WriteMaxUs)/1000.0:F1} ms";
    }
    volatile float signalPeak;

    long signalAt;

    public float Signal =>
        Environment.TickCount64-
        Interlocked.Read(ref signalAt)<700
        ?signalPeak:0;

    public static float Measure(
        byte[] data,int count,WaveFormat format)
    {
        bool floating=
            format.Encoding==
                WaveFormatEncoding.IeeeFloat;

        if(format is WaveFormatExtensible ext)
            floating=ext.SubFormat==
                new Guid(
                    "00000003-0000-0010-8000-00aa00389b71");

        int bytes=format.BitsPerSample/8;

        if(bytes<=0)return 0;

        float peak=0;

        for(int i=0;i+bytes<=count;i+=bytes)
        {
            float sample=0;

            if(floating&&bytes==4)
                sample=BitConverter.ToSingle(data,i);

            else if(floating&&bytes==8)
                sample=(float)BitConverter.ToDouble(data,i);

            else if(bytes==2)
                sample=BitConverter.ToInt16(data,i)/32768f;

            else if(bytes==3)
            {
                int n=data[i]|
                    data[i+1]<<8|
                    data[i+2]<<16;

                if((n&0x800000)!=0)
                    n|=unchecked((int)0xff000000);

                sample=n/8388608f;
            }
            else if(bytes==4)
                sample=BitConverter.ToInt32(
                    data,i)/2147483648f;

            if(float.IsFinite(sample))
                peak=Math.Max(peak,Math.Abs(sample));
        }

        return Math.Clamp(peak,0,1);
    }
    CancellationTokenSource cancel;

    public volatile string Status = "FUERA DEL AIRE";

    public bool Active
    {
        get
        {
            try
            {
                return process != null && !process.HasExited;
            }
            catch { return false; }
        }
    }

    public void Start(
        MMDevice device,string host,int port,
        string mount,string user,string password,
        bool loopback=true,
        AudioEngine internalMix=null,
        string filters="anull", V1748EncoderOptions encoder=null, bool resetStats=true)
    {
        Stop();

        if(string.IsNullOrWhiteSpace(host) ||
           string.IsNullOrWhiteSpace(password))
            throw new Exception("Completa servidor y contraseña");

        var options=(encoder??new V1748EncoderOptions()).Clean();
        host=V1748EncoderOptions.ServerHost(host);
        options.SourcePort(port);
        if(options.Shout)V1748Shoutcast.Login(password,options.StreamId);
        string url=options.Shout?null:V1748EncoderOptions.IceUrl(host,port,mount,user,password);

        try
        {
            if(internalMix==null)
            {
                capture=loopback
                    ?new WasapiLoopbackCapture(device)
                    :new WasapiCapture(device);
            }

            var format=internalMix!=null
                ?internalMix.WaveFormat
                :capture.WaveFormat;

            bool floating =
                format.Encoding == WaveFormatEncoding.IeeeFloat;

            if(format is WaveFormatExtensible ext)
                floating = ext.SubFormat ==
                    new Guid("00000003-0000-0010-8000-00aa00389b71");

            string sampleFormat = floating
                ? (format.BitsPerSample == 64 ? "f64le" : "f32le")
                : format.BitsPerSample switch
                {
                    16 => "s16le",
                    24 => "s24le",
                    32 => "s32le",
                    _ => throw new Exception(
                        "Formato de salida no compatible")
                };

            var buffer = new BufferedWaveProvider(format)
            {
                ReadFully = internalMix==null,
                DiscardOnBufferOverflow = true,
                BufferDuration = TimeSpan.FromSeconds(internalMix!=null?5:3)
            };
            var stats=internalMix!=null?new V1742StreamStats{Queue=buffer}:null;
            v1742Stats=stats;
            if(internalMix!=null&&resetStats)internalMix.V1742ResetRender();

            if(internalMix!=null)
            {
                mixEngine=internalMix;

                byte[] pcm=Array.Empty<byte>();

                mixHandler=(samples,offset,count)=>{
                    int length=count*4;

                    if(pcm.Length<length)
                        pcm=new byte[length];

                    Buffer.BlockCopy(
                        samples,offset*4,pcm,0,length);

                    // Single producer, single consumer. Drop a complete block rather than
                    // silently truncate it when the encoder cannot keep up.
                    if(length<=buffer.BufferLength-buffer.BufferedBytes)
                        buffer.AddSamples(pcm,0,length);
                    else Interlocked.Increment(ref stats.Overflows);

                    signalPeak=internalMix.Peak;

                    Interlocked.Exchange(
                        ref signalAt,
                        Environment.TickCount64);
                };
            }
            else
            {
                capture.DataAvailable+=(_,e)=>{
                    buffer.AddSamples(
                        e.Buffer,0,e.BytesRecorded);

                    signalPeak=Measure(
                        e.Buffer,e.BytesRecorded,format);

                    Interlocked.Exchange(
                        ref signalAt,
                        Environment.TickCount64);
                };
            }

            // The installer/portable contains the independent FFmpeg binary. It is never
            // installed system-wide; a development build can still use the existing fallback.
            var info = new ProcessStartInfo
            {
                FileName = AudioFiles.Ffmpeg(),
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = options.Shout || options.He,
                RedirectStandardError = true
            };

            var args=new List<string>{
                "-hide_banner","-loglevel","error",
                "-f",sampleFormat,"-ar",format.SampleRate.ToString(),"-ac",format.Channels.ToString(),
                "-i","pipe:0","-vn","-af",filters
            };
            if(options.He)args.AddRange(new[]{"-ar","44100","-ac","2","-f","s16le","pipe:1"});
            else args.AddRange(options.OutputArgs(url));

            foreach(string a in args)
                info.ArgumentList.Add(a);

            process = Process.Start(info);

            if(process == null)
                throw new Exception("No se pudo iniciar FFmpeg");

            var current = process;
            if(options.He)he1749=new He1749(current,url,options);

            current.ErrorDataReceived += (_,e) =>
            {
                if(ReferenceEquals(process,current)&&!string.IsNullOrEmpty(e.Data)&&
                    !Status.StartsWith("SHOUTcast:"))
                    Status = "Revisar conexión o codificador";
            };

            current.BeginErrorReadLine();

            cancel = new CancellationTokenSource();

            var token = cancel.Token;
            Status=options.Shout?"CONECTANDO SHOUTcast...":"ENVIANDO "+options.Codec+" "+options.Bitrate+"K - verificar señal";
            if(options.Shout)
            {
                // Redirected stdout contains encoded MP3. Authentication and network I/O
                // happen here, not in the UI thread or audio render callback.
                _=Task.Run(async ()=>{
                    try
                    {
                        await V1748Shoutcast.Run(current.StandardOutput.BaseStream,host,port,password,options,()=>{
                            if(ReferenceEquals(process,current)&&!token.IsCancellationRequested)
                                Status="SHOUTcast: FUENTE ACEPTADA | MP3 "+options.Bitrate+"K";
                        },token);
                    }
                    catch(OperationCanceledException) when(token.IsCancellationRequested){}
                    catch(Exception ex)
                    {
                        if(ReferenceEquals(process,current)&&!token.IsCancellationRequested)
                            Status="SHOUTcast: "+(ex is IOException?ex.Message:"Conexion SOURCE fallida o tiempo agotado");
                    }
                    finally
                    {
                        if(ReferenceEquals(process,current)&&!token.IsCancellationRequested)
                            try{if(!current.HasExited)current.Kill();}catch{}
                    }
                },token);
            }
            if(mixEngine!=null)
                mixEngine.MixReady+=mixHandler;
            else
                capture.StartRecording();

            int bytes = format.AverageBytesPerSecond / 50;

            bytes -= bytes % format.BlockAlign;

            _ = Task.Run(async () =>
            {
                byte[] data = new byte[bytes];

                using var timer =
                    new PeriodicTimer(
                        TimeSpan.FromMilliseconds(20));

                try
                {
                    while(await timer.WaitForNextTickAsync(token))
                    {
                        if(current.HasExited) break;

                        if(stats==null)
                        {
                            // Keep the previous Windows capture source unchanged.
                            buffer.Read(data,0,data.Length);
                            await current.StandardInput.BaseStream.WriteAsync(data.AsMemory(),token);
                            continue;
                        }
                        // 400 ms reservoir absorbs the normal burst pattern of WASAPI
                        // and short scheduling delays. No fabricated silence on underrun.
                        int target=bytes*20;
                        if(stats.Priming)
                        {
                            if(buffer.BufferedBytes<target)continue;
                            stats.Priming=false;
                        }
                        if(buffer.BufferedBytes<bytes)
                        {
                            Interlocked.Increment(ref stats.Underflows);
                            stats.Priming=true;
                            continue;
                        }
                        // Catch up gently after a late timer tick; never drain the reserve.
                        int blocks=Math.Clamp(1+(buffer.BufferedBytes-target-bytes*8)/bytes,1,5);
                        for(int block=0;block<blocks;block++)
                        {
                            if(buffer.BufferedBytes<bytes)break;
                            if(buffer.Read(data,0,bytes)!=bytes)break;
                            long started=Stopwatch.GetTimestamp();
                            await current.StandardInput.BaseStream.WriteAsync(data.AsMemory(),token);
                            long us=(long)(Stopwatch.GetElapsedTime(started).TotalMilliseconds*1000);
                            if(us>=50000)Interlocked.Increment(ref stats.WriteSlow);
                            // Only this connection's writer updates this maximum.
                            if(us>Interlocked.Read(ref stats.WriteMaxUs))Interlocked.Exchange(ref stats.WriteMaxUs,us);
                        }
                    }
                }
                catch(OperationCanceledException) {}
                catch
                {
                    if(!token.IsCancellationRequested&&ReferenceEquals(process,current)&&!options.Shout)
                        Status = "Transmisión interrumpida";
                }
                finally
                {
                    if(!token.IsCancellationRequested&&
                        ReferenceEquals(process,current))
                    {
                        if(!options.Shout||Status.StartsWith("SHOUTcast: FUENTE ACEPTADA"))
                            Status = "Transmisión detenida";
                        try { current.Kill(); } catch {}
                    }
                }
            },token);
        }
        catch
        {
            Stop();
            throw;
        }
    }

    public void Stop()
    {
        try { cancel?.Cancel(); } catch {}
        he1749?.Dispose();he1749=null;

        if(mixEngine!=null&&mixHandler!=null)
            mixEngine.MixReady-=mixHandler;

        mixEngine=null;
        mixHandler=null;

        signalPeak=0;

        if(capture != null)
        {
            try { capture.StopRecording(); } catch {}
            capture.Dispose();
            capture = null;
        }

        if(process != null)
        {
            try
            {
                if(!process.HasExited) process.Kill();
            }
            catch {}

            process.Dispose();
            process = null;
        }

        cancel?.Dispose();
        cancel = null;

        Status = "FUERA DEL AIRE";
    }

    public void Dispose() => Stop();
}

partial class Studio : Form
{
    readonly Color dark = Color.FromArgb(15,23,32);
    readonly Color panel = Color.FromArgb(29,40,52);
    readonly Color blue = Color.FromArgb(37,79,121);
    readonly Color green = Color.FromArgb(32,110,82);
    readonly Color gold = Color.FromArgb(255,203,104);
    readonly Color red = Color.FromArgb(147,49,58);

    readonly string dataDir = Path.Combine(
        Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData),
        "DiciembreStudio");

    readonly AudioEngine audio;
    readonly RadioStream radio = new();
    readonly Settings config;

    readonly List<Song> songs = new();
    readonly List<string> commercials = new();
    readonly Queue<string> adBlock = new();
    const int V168PadCount=20;
    readonly Button[] padButtons = new Button[V168PadCount];
    readonly Dictionary<V168PadBank,Track[]> v168PadTracks=new();
    V168PadBank V168Bank=>config.V168Banks[config.V168BankIndex];
    ComboBox v168BankPicker;

    Song currentSong,nextSong;
    Track current,next,ad;

    bool paused,duck,pending,adRunning,resumeAfterAds;
    bool closing;

    readonly Dictionary<string,double>
        playlistDurations=
        new(StringComparer.OrdinalIgnoreCase);

    readonly Queue<string>
        durationJobs=new();

    
    
    
    bool durationBusy=false;

    const string V152HourCommand=
        "DICIEMBRE_CMD_HORA";

    sealed class V152Job
    {
        public string Id;
        public string Name;
        public bool Hour;
        public int Volume=100;

        public List<string> Files=new();
    }

    readonly List<V152Job>
        v152Pending=new();

    readonly Queue<string>
        v152Clips=new();

    readonly Dictionary<string,string>
        v152Slots=new();

    readonly Dictionary<Button,bool>
        v152DisabledButtons=new();

    Track v152Track;

    Song v152Resume;

    bool v152Busy;
    bool v171EventHour;
    int v171EventTotal,v171EventStarted,v171EventCompleted;
    int v171LegacyTotal,v171LegacyStarted,v171LegacyCompleted;
    long v171AdFailureUntil;
    string v171AdFailure="";
    Label v171AdClock;
    long v171AdClockTick;

    void V171AdFailure(string text)
    {
        v171AdFailure=text;
        v171AdFailureUntil=Environment.TickCount64+30000;
        notice=text;
    }


    int v152EventVolume=100;

    long v152LastCheck=0;

    long v152SilentSince=0;

    long v152LastRecovery=0;

    int v152EmergencyVersion=0;

    List<string> v152EmergencyFiles=new();

    Label v152Status;

    Label v152ClockLabel;

    Label v152EmergencyStatus;

    Label v152HourFolderLabel;
    

    Label v15TimeA;
    Label v15TimeB;
    Label v15DjStatus;
    Label v15PreStatus;

    V15Meter v15Meter;

    float v15PeakL;
    float v15PeakR;

    long v15LastMeter;
    long v15LastDj;

    Form v15Floating;

    bool v15FullScreen;

    FormBorderStyle v15OldBorder;
    FormWindowState v15OldState;

    Rectangle v15OldBounds;

    ComboBox v15PreDevices;

    WasapiOut v15PreOutput;

    AudioFileReader v15PreReader;

    MMDevice v15PreEndpoint;

    
    bool v15PreConfirmed;

    Form v151PreviewForm;

    Label v151PreviewTitle;

    CheckBox v151GlobalCheck;

    V151Hotkeys v151HotkeyWindow;

    readonly HashSet<Keys>
        v151Pressed=new();
    

    List<string> v15DjFiles=new();

    int v15ScanVersion;

    readonly HashSet<Song>
        v15AutomaticSongs=new();

    readonly Dictionary<Track,float>
        v15PadTracks=new();

    const string V15StopCommand=
        "DICIEMBRE_CMD_STOP";

    const string V15EndCommand=
        "DICIEMBRE_CMD_FIN_STREAM";
    

    Label v142Stats;
    Label v142FolderLabel;
    Label v142AutoStatus;
    Label v142MarkLabel;

    NumericUpDown v142IntroNumber;

    Track v142SepTrack;
    Track v142LastTrack;

    int v142Count=0;
    int v142Sequence=0;
    int v142ScanVersion=0;

    string v142LastSeparator="";

    long v142LastStats=0;
    long v142LastInteraction=0;
    long v142CpuAt=0;

    double v142CpuSeconds=0;

    List<(string Path,double Seconds)>
        v142Files=new();
    

    Song playlistPaintCurrent;
    Song playlistPaintNext;

    bool endAfterPlaylist=false;

    int playlistDragIndex=-1;

    Point playlistDragOrigin;

    long lastScheduleRefresh=0;

    DateTime?[] playlistHours=
        Array.Empty<DateTime?>();

    SplitContainer studioSplit;

    int oldSplitDistance=-1;

    readonly Stack<string> folderHistory=new();

    bool searchView=false;

    ComboBox sourceCombo;

    ProgressBar inputMeter;

    Button probeButton;

    bool probeOn=false;

    MMDevice probeDevice,streamDevice;

    WasapiCapture probeCapture;

    volatile float probePeak;

    long probeAt;
    double mixBegin=0;
    double mixSeconds=1;

    bool waPlaying;

    CoreWebView2 waCore;

    bool waPollBusy=false;
    bool waManualOverride=false;

    DateTime waPollAt=DateTime.MinValue;
    DateTime waHold=DateTime.MinValue;

    bool reconnectWanted;
    DateTime reconnectAt=DateTime.MinValue;
    DateTime stableSince=DateTime.MinValue;
    int retryCount;

    Label clockLabel,remainingLabel;
    ProgressBar progressA,progressB;

    TextBox searchBox;
    ListBox historyList;

    CancellationTokenSource searchCancel;

    readonly Dictionary<string,TrimPoints> trimCache=
        new(StringComparer.OrdinalIgnoreCase);

    readonly HashSet<string> analyzing=
        new(StringComparer.OrdinalIgnoreCase);

    readonly SemaphoreSlim analyzerGate=new(1,1);

    string HistoryFile =>
        Path.Combine(dataDir,"history.txt");

    string adClockKey="";
    string adClockText="";

    string notice = "Sistema listo";
    long lastMinute = -1;

    ListBox musicList,adList,folderList;
    Label folderLabel;
    string folderRoot="";
    string folderPath="";
    Label deckA,deckB,status,adStatus;
    Label musicLevel;
    ProgressBar meter;
    TrackBar gain,fade;

    TextBox host,mount,user,password;
    CheckBox v162RememberPassword;
    CheckBox v162PreSafe;
    NumericUpDown port,interval;
    DateTimePicker startTime,endTime;
    CheckBox automatic,shuffle;
    

    readonly System.Windows.Forms.Timer timer =
        new() { Interval = 100 };

    string SettingsFile =>
        Path.Combine(dataDir,"settings.json");

    public Studio()
    {
        Directory.CreateDirectory(dataDir);

        config = LoadSettings();

        foreach(string path in config.Music)
            songs.Add(new Song(path));
        foreach(int pos in config.V1722RequestPositions??new List<int>())
            if(pos>=0&&pos<songs.Count&&!V15IsCommand(songs[pos]))songs[pos].V1722Request=true;
        if(config.V1722HourPosition>=0&&config.V1722HourPosition<songs.Count&&songs[config.V1722HourPosition].Path==V152HourCommand)
            v1722QuickHour=songs[config.V1722HourPosition];

        commercials.AddRange(config.Ads);

        if(config.Pads == null ||
           config.Pads.Length != 12)
            config.Pads = new string[12];

        V168InitBanks();
        audio = config.SourceKey=="mixer173"
            ?new AudioEngine(config.V1731MonitorDevice,config.V1745OutputMode,config.V1745BufferMs)
            :new AudioEngine();

        Text = "DICIEMBRE STUDIO PRO PC 1.7.4.9 MULTI STREAM PRO BETA";
        BackColor = dark;
        ForeColor = Color.White;
        Font = new Font("Segoe UI",10);
        Size = new Size(1280,820);
        MinimumSize = new Size(1000,650);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState=FormWindowState.Maximized;

        Build();
        V173Apply();
        RefreshLists();

        timer.Tick += (_,_) => TickStudio();
        timer.Start();
    }

    Settings LoadSettings()
    {
        try
        {
            if(File.Exists(SettingsFile))
                return JsonSerializer.Deserialize<Settings>(
                    File.ReadAllText(SettingsFile))
                    ?? new Settings();
        }
        catch {}

        return new Settings();
    }

    void Save()
    {
        try { V162SaveSettingsCore(); } catch {}
    }

    void V162SaveSettingsCore()
    {
            config.Pads=config.V168Banks[0].Files.Take(12).ToArray();
        config.Music = V172SavedMusic();
        var savedList=v172MotherResume??songs;
        config.V1722RequestPositions=Enumerable.Range(0,savedList.Count).Where(i=>savedList[i].V1722Request).ToList();
        config.V1722HourPosition=v1722QuickHour==null?-1:savedList.IndexOf(v1722QuickHour);
        config.MusicRoot = folderRoot;
            config.Ads = commercials.ToList();

            config.Host = host.Text;
            config.Port = (int)port.Value;
            config.Mount = mount.Text;
            config.User = user.Text;
            config.V1748Encoder=V1748ReadEncoder();
            config.Gain = gain.Value;
            config.Fade = fade.Value;
            config.AutoAds = automatic.Checked;
            config.ShuffleAds = shuffle.Checked;
            config.Interval = (int)interval.Value;

            config.AdStart =
                startTime.Value.Hour*60+startTime.Value.Minute;

            config.AdEnd =
                endTime.Value.Hour*60+endTime.Value.Minute;

            V160WriteJson(SettingsFile,config);
    }

    static string V162ServerKey(string server,int number,string point,string login)
    {
        return JsonSerializer.Serialize(new[]{server.Trim(),number.ToString(),point.Trim(),login.Trim()});
    }

    string V162LoadPassword()
    {
        if(!config.V162RememberPassword || string.IsNullOrEmpty(config.V162PasswordProtected))
            return "";
        if(config.V162PasswordServer!=V162ServerKey(config.Host,config.Port,config.Mount,config.User))
            return "";
        try
        {
            byte[] clear=System.Security.Cryptography.ProtectedData.Unprotect(
                Convert.FromBase64String(config.V162PasswordProtected),null,
                System.Security.Cryptography.DataProtectionScope.CurrentUser);
            try { return System.Text.Encoding.UTF8.GetString(clear); }
            finally { System.Security.Cryptography.CryptographicOperations.ZeroMemory(clear); }
        }
        catch { return ""; }
    }

    bool V162SaveServer(bool notify)
    {
        try
        {
            config.V162RememberPassword=v162RememberPassword.Checked;
            config.V162PasswordProtected="";
            config.V162PasswordServer="";
            if(config.V162RememberPassword && !string.IsNullOrEmpty(password.Text))
            {
                byte[] clear=System.Text.Encoding.UTF8.GetBytes(password.Text);
                try
                {
                    config.V162PasswordProtected=Convert.ToBase64String(
                        System.Security.Cryptography.ProtectedData.Protect(clear,null,
                            System.Security.Cryptography.DataProtectionScope.CurrentUser));
                    config.V162PasswordServer=V162ServerKey(host.Text,(int)port.Value,mount.Text,user.Text);
                }
                finally { System.Security.Cryptography.CryptographicOperations.ZeroMemory(clear); }
            }
            V162SaveSettingsCore();
            if(notify) MessageBox.Show(this,"Configuracion del servidor guardada.","Servidor");
            return true;
        }
        catch(Exception ex)
        {
            MessageBox.Show(this,"No se pudo guardar la configuracion: "+ex.Message,"Servidor");
            return false;
        }
    }

    Label LabelFor(string value,int size = 10)
    {
        return new Label
        {
            Text = value,
            ForeColor = Color.White,
            Font = new Font("Segoe UI",size),
            AutoSize = true,
            Margin = new Padding(5,5,5,5)
        };
    }

    FlowLayoutPanel Flow(bool wrap = true)
    {
        return new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = wrap,
            AutoScroll = true,
            BackColor = panel,
            Padding = new Padding(4)
        };
    }

    Button Btn(
        Control parent,string caption,Action action,
        Color? color = null,int width = 125)
    {
        var b = new Button
        {
            Text = caption,
            Width = width,
            Height = 36,
            BackColor = color ?? blue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(3)
        };

        b.FlatAppearance.BorderSize = 0;

        b.Click += (_,_) =>
        {
            try { action(); }
            catch(Exception e)
            {
                notice = e.Message;

                MessageBox.Show(
                    this,e.Message,"Diciembre Studio");
            }
        };

        parent.Controls.Add(b);
        return b;
    }

    ListBox NewList()
    {
        return new ListBox
        {
            Dock = DockStyle.Fill,
            BackColor = panel,
            ForeColor = Color.White,
            BorderStyle = BorderStyle.None,
            HorizontalScrollbar = true,
            IntegralHeight = false
        };
    }

    void Build()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = dark,
            Padding = new Padding(4)
        };

        root.RowStyles.Add(
            new RowStyle(SizeType.Absolute,36));
        root.RowStyles.Add(
            new RowStyle(SizeType.Absolute,146));
        root.RowStyles.Add(
            new RowStyle(SizeType.Percent,100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute,26));

        Controls.Add(root);

        var header = Flow();

        var brand = LabelFor(
            "DICIEMBRE STUDIO PRO",15);

        brand.ForeColor = gold;
        header.Controls.Add(brand);

        Btn(header,"CONECTAR",Connect,green,91);
        Btn(header,"DESCONECTAR",DisconnectRadio,red,112);

        status = LabelFor("FUERA DEL AIRE",11);
        header.Controls.Add(status);
        v164Expand = Btn(header,"AMPLIAR LISTA",V164ToggleList,blue,155);
        V164Compact(header);

        root.Controls.Add(header,0,0);

        var top = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = dark
        };

        top.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent,50));
        top.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent,50));

        top.RowStyles.Add(
            new RowStyle(SizeType.Absolute,82));
        top.RowStyles.Add(
            new RowStyle(SizeType.Percent,100));

        deckA = LabelFor("DECK A | Sin canción",11);
        deckA.Margin=new Padding(3,0,2,0);
        deckA.ForeColor = Color.LightGreen;

        deckB = LabelFor("DECK B | Siguiente",11);
        deckB.Margin=new Padding(3,0,2,0);
        deckB.ForeColor = Color.LightSkyBlue;

        var deckPanelA=new TableLayoutPanel
        {
            Dock=DockStyle.Fill,
            RowCount=4,
            ColumnCount=1,
            BackColor=Color.FromArgb(24,39,58),
            Margin=new Padding(2)
        };

        deckPanelA.RowStyles.Add(
            new RowStyle(SizeType.Percent,100));

        deckPanelA.RowStyles.Add(
            new RowStyle(SizeType.Absolute,22));
        deckPanelA.RowStyles.Add(new RowStyle(SizeType.Absolute,12));
        deckPanelA.RowStyles.Add(new RowStyle(SizeType.Absolute,16));

        deckA.Dock=DockStyle.Fill;
        deckA.AutoSize=false;
        deckA.AutoEllipsis=true;

        progressA=new ProgressBar
        {
            Dock=DockStyle.Fill,
            Maximum=1000
        };

        remainingLabel=LabelFor("Restan 00:00",8);
        remainingLabel.Margin=new Padding(3,0,0,0);
        remainingLabel.ForeColor=gold;

        
        var header15A=new TableLayoutPanel
        {
            Dock=DockStyle.Fill,
            ColumnCount=2,
            RowCount=1,
            Margin=new Padding(0)
        };

        header15A.ColumnStyles.Add(
            new ColumnStyle(
                SizeType.Percent,100));

        header15A.ColumnStyles.Add(
            new ColumnStyle(
                SizeType.Absolute,100));

        v15TimeA=V15TimeLabel(
            Color.MediumSpringGreen);

        header15A.Controls.Add(
            deckA,0,0);

        header15A.Controls.Add(
            v15TimeA,1,0);

        deckPanelA.Controls.Add(
            header15A,0,0);
    
        v164WaveA=new V164Wave(Color.MediumSpringGreen);
        deckPanelA.Controls.Add(v164WaveA,0,1);
        progressA.Margin=new Padding(3,0,3,0);
        deckPanelA.Controls.Add(progressA,0,2);
        deckPanelA.Controls.Add(remainingLabel,0,3);

        top.Controls.Add(deckPanelA,0,0);
        var deckPanelB=new TableLayoutPanel
        {
            Dock=DockStyle.Fill,
            RowCount=4,
            ColumnCount=1,
            BackColor=Color.FromArgb(24,39,58),
            Margin=new Padding(2)
        };

        deckPanelB.RowStyles.Add(
            new RowStyle(SizeType.Percent,100));

        deckPanelB.RowStyles.Add(
            new RowStyle(SizeType.Absolute,22));
        deckPanelB.RowStyles.Add(new RowStyle(SizeType.Absolute,12));
        deckPanelB.RowStyles.Add(new RowStyle(SizeType.Absolute,16));

        deckB.Dock=DockStyle.Fill;
        deckB.AutoSize=false;
        deckB.AutoEllipsis=true;

        progressB=new ProgressBar
        {
            Dock=DockStyle.Fill,
            Maximum=1000
        };

        var deckBHeader=new TableLayoutPanel
        {
            Dock=DockStyle.Fill,
            ColumnCount=2,
            RowCount=1,
            Margin=new Padding(0),
            Padding=new Padding(0)
        };

        deckBHeader.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent,100));

        deckBHeader.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute,145));

        deckBHeader.RowStyles.Add(
            new RowStyle(SizeType.Percent,100));

        var clockPanel=new TableLayoutPanel
        {
            Dock=DockStyle.Fill,
            ColumnCount=1,
            RowCount=2,
            BackColor=Color.FromArgb(8,15,23),
            Margin=new Padding(2)
        };

        clockPanel.RowStyles.Add(
            new RowStyle(SizeType.Percent,100));

        clockPanel.RowStyles.Add(
            new RowStyle(SizeType.Absolute,19));

        clockLabel=new Label
        {
            Text=DateTime.Now.ToString("HH:mm:ss"),
            Dock=DockStyle.Fill,
            AutoSize=false,

            ForeColor=gold,

            Font=new Font(
                "Consolas",19,FontStyle.Bold),

            TextAlign=
                ContentAlignment.MiddleCenter,

            Margin=new Padding(0)
        };

        var clockCaption=new Label
        {
            Text="HORA LOCAL",
            Dock=DockStyle.Fill,

            ForeColor=Color.LightGray,

            Font=new Font("Segoe UI",8),

            TextAlign=
                ContentAlignment.MiddleCenter,

            Margin=new Padding(0)
        };

        clockPanel.Controls.Add(
            clockLabel,0,0);

        clockPanel.Controls.Add(
            clockCaption,0,1);

        deckBHeader.Controls.Add(
            deckB,0,0);

        
    deckBHeader.ColumnCount=2;

    deckBHeader.ColumnStyles.Clear();

    deckBHeader.ColumnStyles.Add(
        new ColumnStyle(
            SizeType.Percent,100));

    deckBHeader.ColumnStyles.Add(
        new ColumnStyle(
            SizeType.Absolute,90));


    v15TimeB=V15TimeLabel(
        Color.LightSkyBlue);

    deckBHeader.Controls.Add(
        v15TimeB,1,0);

    clockPanel.Controls.Remove(clockLabel);
    clockLabel.Dock=DockStyle.None;
    clockLabel.Size=new Size(115,28);
    clockLabel.Margin=new Padding(5,0,0,0);
    clockLabel.Font=new Font("Consolas",16,FontStyle.Bold);
    header.Controls.Add(clockLabel);
    v171AdClock=new Label {Text="PUBLICIDAD --:--",AutoSize=false,Size=new Size(230,27),
        Margin=new Padding(3,1,3,1),BackColor=Color.FromArgb(30,45,64),ForeColor=Color.White,
        Font=new Font("Consolas",10,FontStyle.Bold),TextAlign=ContentAlignment.MiddleCenter};
    header.Controls.Add(v171AdClock);
    void FitHeader171()
    {
        int available=Math.Max(1,header.ClientSize.Width-header.Padding.Horizontal);
        int used=0,rows=1;
        foreach(Control item in header.Controls)
        {
            if(!item.Visible)continue;
            int w=item.Width+item.Margin.Horizontal;
            if(used>0&&used+w>available){rows++;used=0;}
            used+=w;
        }
        float height=Math.Max(36,rows*32+5);
        if(root.RowStyles[0].Height!=height)root.RowStyles[0].Height=height;
    }
    header.SizeChanged+=(_,_)=>FitHeader171();
    Shown+=(_,_)=>BeginInvoke(new Action(FitHeader171));
    clockPanel.Dispose();
    v15TimeA.Font=new Font("Consolas",16,FontStyle.Bold);
    v15TimeB.Font=new Font("Consolas",16,FontStyle.Bold);
    

        deckPanelB.Controls.Add(
            deckBHeader,0,0);
        v164WaveB=new V164Wave(Color.LightSkyBlue);
        deckPanelB.Controls.Add(v164WaveB,0,1);
        progressB.Margin=new Padding(3,0,3,0);
        deckPanelB.Controls.Add(progressB,0,2);
        var nextHint=LabelFor("SIGUIENTE / DECK B",8);
        nextHint.Margin=new Padding(3,0,0,0);
        nextHint.ForeColor=Color.LightSkyBlue;
        deckPanelB.Controls.Add(nextHint,0,3);

        top.Controls.Add(deckPanelB,1,0);

        var control = Flow();

        Btn(control,"PLAY",Play,green,58);
        Btn(control,"PAUSA",Pause,blue,61);
        Btn(control,"STOP",StopAll,red,56);
        Btn(control,"REINICIAR + SUBIR",Restart,blue,123);
        Btn(control,"SIGUIENTE",Skip,blue,88);
        Btn(control,"BAJAR MUSICA",LowerMusic,blue,99);
        Btn(control,"SUBIR MUSICA",RestoreMusic,green,99);

        gain = new TrackBar
        {
            Minimum = 0,
            Maximum = 100,
            Value = Math.Clamp(config.Gain,0,100),
            Width = 85,
            TickStyle = TickStyle.None
        };

        musicLevel = LabelFor("Música");

        control.Controls.Add(musicLevel);
        control.Controls.Add(gain);

        V164Compact(control);
        top.Controls.Add(control,0,1);

        var mix = Flow();

        mix.Controls.Add(LabelFor("Crossfade"));

        fade = new TrackBar
        {
            Minimum = 0,
            Maximum = 12,
            Value = Math.Clamp(config.Fade,0,12),
            Width = 85
        };

        mix.Controls.Add(fade);

        meter = new ProgressBar
        {
            Width = 100,
            Height = 20,
            Maximum = 100
        };

        mix.Controls.Add(meter);

        Btn(mix,"TANDA AHORA",RequestAds,green,111);

        var smart=new CheckBox
        {
            Text="Eliminar silencios",
            Checked=config.SmartTrim,
            ForeColor=Color.White,
            Width=160
        };

        smart.CheckedChanged+=(_,_)=>{
            config.SmartTrim=smart.Checked;
            Save();
        };

        mix.Controls.Add(smart);

        V164Compact(mix);
        top.Controls.Add(mix,1,1);

        root.Controls.Add(top,0,1);

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Size = new Size(1200,480),
            SplitterWidth=8,
            SplitterDistance = 830,
            Panel1MinSize=400,
            Panel2MinSize=200,
            BackColor = Color.FromArgb(76,101,130)
        };

        studioSplit=split;
        root.Controls.Add(split,0,2);

        // 1.6.6: separadores reales, sin columnas fijas que recorten los pads.
        var left = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1,
            BackColor = dark,
            Margin=new Padding(0),Padding=new Padding(0)
        };
        left.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));

        left.RowStyles.Add(
        new RowStyle(SizeType.Absolute,60));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute,32));
        left.RowStyles.Add(
            new RowStyle(SizeType.Percent,100));

        split.Panel1.Controls.Add(left);

        var musicButtons = Flow();

        Btn(musicButtons,"+ CANCIONES",AddMusic,green,103);
        Btn(musicButtons,"SUBIR",()=>MoveMusic(-1),blue,70);
        Btn(musicButtons,"BAJAR",()=>MoveMusic(1),blue,70);
        Btn(musicButtons,"QUITAR",RemoveMusic,red,67);
        Btn(musicButtons,"PONER SIGUIENTE",Prioritize,blue,126);
        Btn(musicButtons,
            "REPRODUCIR",PlaySelected,green,104);

        Btn(musicButtons,
            "LIMPIAR LISTA",
            ClearPlaylist,red,108);

        Btn(musicButtons,
            "FIN STREAM",
            ToggleEndStream,red,94);

        Btn(musicButtons,"GENERADOR PRO",V160Open,Color.FromArgb(166,103,20),127);

        V164Compact(musicButtons);
        EnableFileDropZone(musicButtons);
        void FitMusicToolbar()
        {
            int available=Math.Max(1,musicButtons.ClientSize.Width-8);
            int used=0,rows=1;
            foreach(Control c in musicButtons.Controls)
            {
                if(!c.Visible)continue;
                int w=c.Width+c.Margin.Horizontal;
                if(used>0&&used+w>available){rows++;used=0;}
                used+=w;
            }
            float h=Math.Max(32,rows*30+4);
            if(left.RowStyles[0].Height!=h)left.RowStyles[0].Height=h;
        }
        musicButtons.SizeChanged+=(_,_)=>FitMusicToolbar();
        Shown+=(_,_)=>BeginInvoke(new Action(FitMusicToolbar));

        left.Controls.Add(musicButtons,0,0);
        var quick=Flow(false);
        quick.FlowDirection=FlowDirection.RightToLeft;
        quick.AutoScroll=false;
        Btn(quick,"MIXER PRO",V173OpenMixer,Color.FromArgb(33,105,135),100);
        Btn(quick,"AUDIO PRO",()=>v1722OpenAudio?.Invoke(),Color.FromArgb(105,76,166),95);
        v1722HourButton=Btn(quick,"HORA OFICIAL",V1722ToggleHour,blue,120);
        v1722PadsButton=Btn(quick,"AUTO PISADORES",V1722TogglePads,green,148);
        V164Compact(quick);quick.Padding=new Padding(0);quick.Margin=new Padding(0);
        left.Controls.Add(quick,0,1);
        V1722QuickState();

        v166EffectsSplit=new SplitContainer
        {
            Dock=DockStyle.Fill,
            Margin=new Padding(0),
            Size=new Size(820,420),
            SplitterWidth=8,
            SplitterDistance=626,
            Panel1MinSize=210,
            Panel2MinSize=128,
            FixedPanel=FixedPanel.Panel2,
            BackColor=Color.FromArgb(76,101,130)
        };
        v166EffectsSplit.Panel1.BackColor=dark;
        v166EffectsSplit.Panel2.BackColor=dark;
        left.Controls.Add(v166EffectsSplit,0,2);
        musicList = NewList();

        musicList.DrawMode=
            DrawMode.OwnerDrawFixed;

        musicList.ItemHeight=
            Math.Max(22,musicList.Font.Height+4);

        musicList.HorizontalScrollbar=false;

        musicList.DrawItem+=DrawPlaylistItem;

        
    musicList.AllowDrop=true;

    musicList.MouseWheel+=(_,_)=>{
        v142LastInteraction=
            Environment.TickCount64;
    };

    musicList.MouseDown+=(_,_)=>{
        v142LastInteraction=
            Environment.TickCount64;
    };

    musicList.KeyDown+=(_,_)=>{
        v142LastInteraction=
            Environment.TickCount64;
    };

    musicList.SelectedIndexChanged+=(_,_)=>{
        if(!v166SyncingList)V142ShowMark();
    };
    

        musicList.DragEnter+=PlaylistDragOver;
        musicList.DragOver+=PlaylistDragOver;
        musicList.DragDrop+=PlaylistDrop;

        musicList.KeyDown+=(_,e)=>{
            if(e.Control&&e.KeyCode==Keys.V)
            {
                try
                {
                    if(Clipboard.ContainsFileDropList())
                    {
                        var paths=Clipboard
                            .GetFileDropList()
                            .Cast<string>()
                            .ToArray();

                        AcceptExternalFiles(paths);
                    }
                }
                catch(Exception ex)
                {
                    notice=ex.Message;
                }

                e.Handled=true;
                e.SuppressKeyPress=true;
            }
        };

        musicList.MouseDown+=(_,e)=>{
            playlistDragIndex=
                e.Button==MouseButtons.Left
                ?musicList.IndexFromPoint(e.Location)
                :-1;

            playlistDragOrigin=e.Location;
        };

        musicList.MouseUp+=(_,_)=>{
            playlistDragIndex=-1;
        };

        musicList.MouseMove+=(_,e)=>{
            if(e.Button!=MouseButtons.Left||
                playlistDragIndex<0||
                playlistDragIndex>=songs.Count)
                return;

            var dragSize=
        SystemInformation.DragSize;

        var dragRect=new Rectangle(
            playlistDragOrigin.X-
                dragSize.Width/2,
            playlistDragOrigin.Y-
                dragSize.Height/2,
            dragSize.Width,
            dragSize.Height);

        if(dragRect.Contains(e.Location))
            return;

            int index=playlistDragIndex;

            playlistDragIndex=-1;

            var data=new DataObject();

            data.SetData(
                "DiciembrePlaylistIndex",
                index.ToString());

            musicList.DoDragDrop(
                data,DragDropEffects.Move);
        };

        musicList.Resize+=(_,_)=>{
            musicList.Invalidate();
        };

        

        v166EffectsSplit.Panel1.Controls.Add(musicList);

        V168BuildPads(v166EffectsSplit.Panel2);

        // Guardar las preferencias al mover los separadores, sin tocar el audio.
        split.SplitterMoved+=(_,_)=>{
            if(!v166LayoutReady||v166ApplyingLayout||split.Panel2Collapsed)return;
            config.V166LeftRatio=split.SplitterDistance/(double)Math.Max(1,split.ClientSize.Width);
        };
        v166EffectsSplit.SplitterMoved+=(_,_)=>{
            if(!v166LayoutReady||v166ApplyingLayout)return;
            config.V166EffectsWidth=v166EffectsSplit.Panel2.ClientSize.Width;
        };
        // El contenido de los dos paneles queda recortado por sus propios bordes.
        // Las 12 celdas conservan Dock=Fill y se ajustan al ancho y a la altura.

        var tabs = new V170DarkTabs()
        {
            Dock = DockStyle.Fill
        };

        split.Panel2.Controls.Add(tabs);
        v164Tools=tabs;
        // Set initial width only after the real window size is known.
        Shown+=(_,_)=>BeginInvoke(new Action(()=>
        {
            if(IsDisposed||closing)return;
            V166RestoreLayout();
            tabs.Multiline=true;
            FitMusicToolbar();
        }));

        var wa = new TabPage("WhatsApp");
        var folders = new TabPage("Carpetas");
        var ads = new TabPage("Publicidad");
        var connection = new TabPage("Servidor");
        var history = new TabPage("Historial");
        
    var sound = new TabPage("Sonido");
    var automation142 =
        new TabPage("Automatizacion");
    

        tabs.TabPages.AddRange(
            new[]{wa,folders,ads,connection,sound,automation142,history});

        AddWeb(wa,"https://web.whatsapp.com/","WhatsApp");
        BuildFolders(folders);

        BuildAds(ads);
        BuildConnection(connection);
        BuildHistory(history);
        
    BuildSound(sound);

    
    BuildAutomation142(automation142);

    var pro15=new TabPage("Control PRO");

    tabs.TabPages.Insert(
        Math.Max(0,tabs.TabPages.Count-1),
        pro15);

    
    V15BuildControls(pro15);

    var hour152=new TabPage("Hora");

    var ads152=new TabPage("Tandas");

    var protection152=new TabPage("Proteccion");

    tabs.TabPages.Add(hour152);
    tabs.TabPages.Add(ads152);
    tabs.TabPages.Add(protection152);

    V152BuildHour(hour152);

    V152BuildAds(ads152);

    
    V152BuildEmergency(protection152);
    var automation172=new TabPage("Lista Madre");
    tabs.TabPages.Add(automation172);
    V172Build(automation172);

    Shown+=(_,_)=>{
        BeginInvoke(new Action(()=>{
            if(!closing)
                V153InstallNavigation(tabs);
        }));
    };
    

    Shown+=(_,_)=>{
        _=V152ScanEmergency();
    };
    

    V15AutomationColumns(automation142);

    Shown+=(_,_)=>{
        KeyPreview=true;

        audio.MixReady+=V15MeterTap;

        _=V15ScanDj();
    };

    KeyDown+=(_,e)=>{
        if(e.KeyCode==Keys.F11)
        {
            V15FullScreenToggle();
            e.Handled=true;
        }

        if(e.KeyCode==Keys.Escape&&
            v15FullScreen)
        {
            V15FullScreenToggle();
            e.Handled=true;
        }
    };

    FormClosing+=(_,_)=>{
        audio.MixReady-=V15MeterTap;

        V15StopPre();

        if(v15Floating!=null)
            v15Floating.Close();
    };
    

    Shown+=(_,_)=>{
        V142Style();

        _=V142ScanFolder();
    };
    

        adStatus = LabelFor("Sistema listo");
        adStatus.AutoSize=false;

        adStatus.AutoEllipsis=true;

        adStatus.Dock=DockStyle.Fill;

        
    var footer142=new TableLayoutPanel
    {
        Dock=DockStyle.Fill,
        ColumnCount=2,
        RowCount=1,
        Margin=new Padding(0),
        Padding=new Padding(0)
    };

    footer142.ColumnStyles.Add(
        new ColumnStyle(SizeType.Percent,45));

    footer142.ColumnStyles.Add(
        new ColumnStyle(SizeType.Percent,55));

    v142Stats=new Label
    {
        Text="Cargando estadisticas...",
        Dock=DockStyle.Fill,
        AutoSize=false,
        AutoEllipsis=true,
        ForeColor=Color.LightSkyBlue,
        Font=new Font("Segoe UI",9),
        TextAlign=ContentAlignment.MiddleRight
    };

    
    footer142.ColumnCount=3;

    footer142.ColumnStyles.Clear();

    footer142.ColumnStyles.Add(
        new ColumnStyle(
            SizeType.Percent,40));

    footer142.ColumnStyles.Add(
        new ColumnStyle(
            SizeType.Percent,60));

    footer142.ColumnStyles.Add(
        new ColumnStyle(
            SizeType.Absolute,125));

    v15Meter=new V15Meter
    {
        Dock=DockStyle.Fill,
        Margin=new Padding(2)
    };

    footer142.Controls.Add(
        v15Meter,2,0);

    footer142.Controls.Add(adStatus,0,0);
    
    footer142.Controls.Add(v142Stats,1,0);

    root.Controls.Add(footer142,0,3);
    

    }


    // 1.6.4: cabina compacta. Las acciones y el motor de audio son los originales.
    ToolTip v165PadTips;
    Button v164Expand;
    TabControl v164Tools;
    V164Wave v164WaveA,v164WaveB;
    int v164LastSplit=-1;
    long v164WaveTick;
    SplitContainer v166EffectsSplit;
    Panel v166Headings;
    bool v166LayoutReady,v166ApplyingLayout,v166SyncingList;
    bool v166DragDuration;

    void V166RestoreLayout()
    {
        if(studioSplit==null||v166EffectsSplit==null)return;
        v166ApplyingLayout=true;
        try
        {
            studioSplit.Panel2Collapsed=false;
            V164SetSplit(config.V166LeftRatio);
            v164LastSplit=studioSplit.SplitterDistance;
            studioSplit.Panel2Collapsed=config.V166ToolsHidden;
            v164Expand.Text=config.V166ToolsHidden?"VER HERRAMIENTAS":"AMPLIAR LISTA";
            studioSplit.PerformLayout();
            v166EffectsSplit.Parent?.PerformLayout();
            int w=v166EffectsSplit.ClientSize.Width;
            int min=v166EffectsSplit.Panel1MinSize;
            int max=w-v166EffectsSplit.Panel2MinSize-v166EffectsSplit.SplitterWidth;
            if(max>=min)
                v166EffectsSplit.SplitterDistance=Math.Clamp(w-v166EffectsSplit.SplitterWidth-config.V166EffectsWidth,min,max);
        }
        finally {v166ApplyingLayout=false;v166LayoutReady=true;}
        v166Headings?.Invalidate();
        musicList?.Invalidate();
    }

    void V166ResetLayout()
    {
        config.V166LeftRatio=0.72;
        config.V166EffectsWidth=210;
        config.V166DurationRatio=0.76;
        config.V166ToolsHidden=false;
        oldSplitDistance=-1;
        V166RestoreLayout();
        Save();
    }

    int V166DurationX(int width)
    {
        double ratio=double.IsFinite(config.V166DurationRatio)?Math.Clamp(config.V166DurationRatio,0.35,0.95):0.76;
        int max=Math.Max(90,width-62);
        return Math.Clamp((int)(width*ratio),Math.Min(160,max),max);
    }

    void V166PaintHeadings(object sender,PaintEventArgs e)
    {
        int w=Math.Min(v166Headings.ClientSize.Width,musicList.ClientSize.Width);
        int x=V166DurationX(w);
        int h=v166Headings.ClientSize.Height;
        var flags=TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis;
        TextRenderer.DrawText(e.Graphics,"HORA",v166Headings.Font,new Rectangle(9,0,70,h),Color.LightSkyBlue,flags);
        TextRenderer.DrawText(e.Graphics,"ARTISTA / CANCIÓN",v166Headings.Font,new Rectangle(88,0,Math.Max(1,x-94),h),Color.LightSkyBlue,flags);
        TextRenderer.DrawText(e.Graphics,"DUR.",v166Headings.Font,new Rectangle(x+3,0,55,h),Color.LightSkyBlue,flags|TextFormatFlags.Right);
        using var pen=new Pen(Color.FromArgb(118,151,185));
        e.Graphics.DrawLine(pen,x,3,x,Math.Max(3,h-3));
    }

    void V166SetupHeadings(Panel headings)
    {
        v166Headings=headings;
        headings.Paint+=V166PaintHeadings;
        headings.MouseDown+=(_,e)=>{
            if(e.Button!=MouseButtons.Left)return;
            int w=Math.Min(headings.ClientSize.Width,musicList.ClientSize.Width);
            if(Math.Abs(e.X-V166DurationX(w))>10)return;
            v166DragDuration=true;
            headings.Capture=true;
        };
        headings.MouseMove+=(_,e)=>{
            int w=Math.Min(headings.ClientSize.Width,musicList.ClientSize.Width);
            if(w<1)return;
            headings.Cursor=v166DragDuration||Math.Abs(e.X-V166DurationX(w))<=10?Cursors.VSplit:Cursors.Default;
            if(!v166DragDuration)return;
            config.V166DurationRatio=Math.Clamp(e.X/(double)w,0.35,0.95);
            headings.Invalidate();musicList.Invalidate();
        };
        headings.MouseUp+=(_,e)=>{
            if(!v166DragDuration)return;
            v166DragDuration=false;headings.Capture=false;Save();
        };
        headings.MouseCaptureChanged+=(_,_)=>{v166DragDuration=false;};
        musicList.SizeChanged+=(_,_)=>headings.Invalidate();
        headings.SizeChanged+=(_,_)=>headings.Invalidate();
    }

    void V164Compact(FlowLayoutPanel bar)
    {
        bar.Padding=new Padding(2);
        bar.Margin=new Padding(1);
        foreach(Control item in bar.Controls)
        {
            item.Margin=new Padding(2,1,2,1);
            if(item is Button b)
            {
                b.Height=27;
                b.Font=new Font("Segoe UI",9,FontStyle.Bold);
                b.AutoEllipsis=true;
            }
            else if(item is TrackBar slider)
            {
                slider.AutoSize=false;
                slider.Height=25;
            }
            else if(item is Label label && !ReferenceEquals(label,bar.Controls[0]))
            {
                label.Font=new Font("Segoe UI",9);
                label.Margin=new Padding(3,5,3,1);
            }
        }
    }

    void V164SetSplit(double ratio)
    {
        if(studioSplit==null||studioSplit.Panel2Collapsed)return;
        int w=studioSplit.ClientSize.Width;
        int min=studioSplit.Panel1MinSize;
        int max=w-studioSplit.Panel2MinSize-studioSplit.SplitterWidth;
        if(max<min)return;
        if(!double.IsFinite(ratio))ratio=0.72;
        studioSplit.SplitterDistance=Math.Clamp((int)(w*Math.Clamp(ratio,0.25,0.90)),min,max);
    }

    void V164ToggleList()
    {
        if(studioSplit==null)return;
        if(!studioSplit.Panel2Collapsed)
            config.V166LeftRatio=studioSplit.SplitterDistance/(double)Math.Max(1,studioSplit.ClientSize.Width);
        config.V166ToolsHidden=!studioSplit.Panel2Collapsed;
        V166RestoreLayout();
        Save();
    }

    void V164PreviewSelected()
    {
        string path=v154Tabs!=null&&v154Tabs.SelectedTab==v154AuxPage
            ?V155AuxAt(v154AuxList.SelectedIndex)?.Path
            :V155MainAt(musicList.SelectedIndex)?.Path;
        if(string.IsNullOrWhiteSpace(path)||!V154Valid(path)||V154Command(path))
        {
            MessageBox.Show(this,"Selecciona una canción para preescuchar.","Preescucha");
            return;
        }
        V155Preview(path);
    }

    void V164UpdateWaves()
    {
        if(v164WaveA==null||v164WaveB==null||closing)return;
        long now=Environment.TickCount64;
        if(now-v164WaveTick<(config.V1743Cabina?800:400))return;
        v164WaveTick=now;
        // Do not share or seek the live reader: waveform samples come from an independent file reader.
        var a=adRunning||v152Busy?null:currentSong;
        var b=v152Busy?v152Resume:nextSong??Successor();
        v164WaveA.SetTrack(V15IsCommand(a)?null:a?.Path,progressA.Value/1000f,!config.V1743Cabina);
        v164WaveB.SetTrack(V15IsCommand(b)?null:b?.Path,progressB.Value/1000f,!config.V1743Cabina);
    }

    sealed class V164Wave:Control
    {
        readonly Color tint;
        string path;
        float[] peaks;
        float progress;
        bool loading;
        bool analysisAllowed=true;
        CancellationTokenSource job;
        // Allow only one analysis at a time across the two decks.
        static readonly SemaphoreSlim gate=new(1,1);

        public V164Wave(Color color)
        {
            tint=color;
            Dock=DockStyle.Fill;
            Margin=new Padding(3,0,3,0);
            BackColor=Color.FromArgb(10,20,33);
            DoubleBuffered=true;
            SetStyle(ControlStyles.ResizeRedraw|ControlStyles.UserPaint,true);
            TabStop=false;
        }

        public async void SetTrack(string file,float position,bool analyze=true)
        {
            progress=Math.Clamp(position,0f,1f);
            bool same=string.Equals(path,file,StringComparison.OrdinalIgnoreCase);
            if(same&&analysisAllowed==analyze)
            {
                Invalidate();
                return;
            }
            analysisAllowed=analyze;
            path=file;
            var old=job;job=null;old?.Cancel();
            if(!same)peaks=null;
            loading=false;
            Invalidate();
            if(!analyze||string.IsNullOrEmpty(file)||(same&&peaks!=null))return;
            var local=new CancellationTokenSource();
            job=local;
            loading=true;
            Task<float[]> worker=null;
            try
            {
                var token=local.Token;
                worker=Task.Run(async ()=>
                {
                    await gate.WaitAsync(token);
                    try { return File.Exists(file)?ReadPeaks(file,token):Array.Empty<float>(); }
                    finally { gate.Release(); }
                },token);
                var result=await worker.WaitAsync(TimeSpan.FromSeconds(10),token);
                if(!IsDisposed&&!token.IsCancellationRequested&&ReferenceEquals(job,local))peaks=result;
            }
            catch(TimeoutException){local.Cancel();}
            catch(OperationCanceledException){}
            catch{}
            finally
            {
                if(ReferenceEquals(job,local))
                {
                    job=null;loading=false;
                    if(!IsDisposed)Invalidate();
                }
                if(worker!=null&&!worker.IsCompleted)
                    _=worker.ContinueWith(t=>{_ = t.Exception;local.Dispose();},TaskScheduler.Default);
                else {if(worker!=null&&worker.IsFaulted)_=worker.Exception;local.Dispose();}
            }
        }

        static float[] ReadPeaks(string file,CancellationToken token)
        {
            // Sample short windows of the real audio, rather than decoding the entire file.
            // No conversion, file writes, or use of the live playback reader.
            using var background=V1747IoGuard.Background();
            V1747IoGuard.Checkpoint(token,15);
            using var reader=new AudioFileReader(file);
            var duration=reader.TotalTime.TotalSeconds;
            if(duration<=0)return Array.Empty<float>();
            int channels=Math.Max(1,reader.WaveFormat.Channels);
            var buffer=new float[2048*channels];
            var result=new float[64];
            for(int i=0;i<result.Length;i++)
            {
                V1747IoGuard.Checkpoint(token,5);
                reader.CurrentTime=TimeSpan.FromSeconds(duration*i/result.Length);
                int count=reader.Read(buffer,0,buffer.Length);
                float peak=0;
                for(int j=0;j<count;j++)peak=Math.Max(peak,Math.Abs(buffer[j]));
                result[i]=Math.Clamp(peak,0f,1f);
            }
            return result;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var r=ClientRectangle;
            if(r.Width<3||r.Height<3)return;
            int played=(int)(r.Width*progress);
            using var back=new SolidBrush(Color.FromArgb(34,55,70));
            e.Graphics.FillRectangle(back,0,0,played,r.Height);
            if(peaks!=null&&peaks.Length>0)
            {
                using var bright=new Pen(tint,1);
                using var dim=new Pen(Color.FromArgb(110,tint),1);
                for(int x=0;x<r.Width;x+=2)
                {
                    int i=Math.Min(peaks.Length-1,x*peaks.Length/r.Width);
                    int h=Math.Max(1,(int)(peaks[i]*(r.Height-2)/2));
                    e.Graphics.DrawLine(x<played?bright:dim,x,r.Height/2-h,x,r.Height/2+h);
                }
            }
            else
            {
                string text=loading?"Analizando audio…":string.IsNullOrEmpty(path)?"Sin pista":!analysisAllowed?"Cabina: analisis de onda en pausa":"Onda no disponible";
                TextRenderer.DrawText(e.Graphics,text,Font,r,Color.Silver,
                    TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);
            }
            using var cursor=new Pen(Color.White,1);
            if(played>0&&played<r.Width)e.Graphics.DrawLine(cursor,played,0,played,r.Height);
        }

        protected override void Dispose(bool disposing)
        {
            if(disposing)job?.Cancel();
            base.Dispose(disposing);
        }
    }

    void ToggleWhatsAppSize()
    {
        if(studioSplit==null)return;
        if(studioSplit.Panel2Collapsed)V164ToggleList();

        int width=studioSplit.ClientSize.Width;

        int minimum=studioSplit.Panel1MinSize;

        int maximum=width-
            studioSplit.Panel2MinSize-
            studioSplit.SplitterWidth;

        if(maximum<=minimum)return;

        if(oldSplitDistance<0)
        {
            oldSplitDistance=
                studioSplit.SplitterDistance;

            studioSplit.SplitterDistance=
                Math.Clamp(
                    (int)(width*0.30),
                    minimum,maximum);
        }
        else
        {
            studioSplit.SplitterDistance=
                Math.Clamp(
                    oldSplitDistance,
                    minimum,maximum);

            oldSplitDistance=-1;
        }
    }

    void ZoomWhatsApp(WebView2 browser,int change)
    {
        config.WaZoom=change==0?80:
            Math.Clamp(
                config.WaZoom+change,50,150);

        if(browser.CoreWebView2!=null)
            browser.ZoomFactor=
                config.WaZoom/100.0;

        Save();
    }

    async void AddWeb(
        TabPage page,string url,string profile)
    {
        var browser = new WebView2
        {
            Dock = DockStyle.Fill
        };

        var bar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 86,
            AutoScroll=true,
            BackColor = panel
        };

        Btn(bar,"ABRIR EN EDGE",()=>
            Process.Start(new ProcessStartInfo(url)
            {
                UseShellExecute=true
            }),blue,145);

        Btn(bar,"RECARGAR",()=>
            browser.CoreWebView2?.Reload(),blue,100);

        Btn(bar,"AMPLIAR / VOLVER",
            ToggleWhatsAppSize,green,145);

        Btn(bar,"ZOOM -",()=>
            ZoomWhatsApp(browser,-10),blue,75);

        Btn(bar,"ZOOM +",()=>
            ZoomWhatsApp(browser,10),blue,75);

        Btn(bar,"80%",()=>
            ZoomWhatsApp(browser,0),blue,55);

        var autoVoice=new CheckBox
        {
            Text="WA automatico",
            Checked=config.AutoDuck,
            ForeColor=Color.White,
            Width=145
        };

        autoVoice.CheckedChanged+=(_,_)=>{
            config.AutoDuck=autoVoice.Checked;
            waManualOverride=false;
            Save();
        };

        bar.Controls.Add(autoVoice);

        bar.Controls.Add(LabelFor("WA Fondo AIRE %"));

        var duckValue=new NumericUpDown
        {
            Minimum=0, Maximum=60,
            Width=60,
            Value=Math.Clamp(config.WaAbsolute,0,60)
        };

        duckValue.ValueChanged+=(_,_)=>{
            config.WaAbsolute=(int)duckValue.Value;
            Save();
        };

        bar.Controls.Add(duckValue);
        bar.Controls.Add(LabelFor("WA Fondo MON %"));
        var monitorDuck=new NumericUpDown{Minimum=0,Maximum=100,Width=60,Value=Math.Clamp(config.V1746WaMonitorBackground,0,100)};
        monitorDuck.ValueChanged+=(_,_)=>{config.V1746WaMonitorBackground=(int)monitorDuck.Value;Save();};
        bar.Controls.Add(monitorDuck);
        bar.Controls.Add(LabelFor("WA Voz %"));
        var voiceValue=new NumericUpDown{Minimum=0,Maximum=100,Width=60,Value=Math.Clamp(config.V1731WaVolume,0,100)};
        voiceValue.ValueChanged+=(_,_)=>{config.V1731WaVolume=(int)voiceValue.Value;V173Apply();Save();};
        bar.Controls.Add(voiceValue);
        var voiceHint=LabelFor("Fondo MON: solo monitor de MIXER PRO. Voz: aire y retorno; salida directa de Windows aparte",8);bar.Controls.Add(voiceHint);

        var webLayout=new TableLayoutPanel
        {
            Dock=DockStyle.Fill,
            ColumnCount=1,
            RowCount=2,
            Margin=new Padding(0),
            Padding=new Padding(0)
        };

        webLayout.RowStyles.Add(
            new RowStyle(SizeType.Absolute,166));

        webLayout.RowStyles.Add(
            new RowStyle(SizeType.Percent,100));

        bar.Dock=DockStyle.Fill;
        bar.AutoScroll=true;
        bar.WrapContents=true;

        webLayout.Controls.Add(bar,0,0);
        webLayout.Controls.Add(browser,0,1);

        page.Controls.Add(webLayout);

        try
        {
            var environment =
                await CoreWebView2Environment.CreateAsync(
                    null,Path.Combine(dataDir,profile));

            if(closing) return;

            await browser.EnsureCoreWebView2Async(environment);

            browser.ZoomFactor=
                Math.Clamp(config.WaZoom,50,150)/100.0;

            if(!closing)
        {
            var core=browser.CoreWebView2;

            waCore=core;
await core.AddScriptToExecuteOnDocumentCreatedAsync("\n(()=>{\n  const players=new Set();\n  const states=new WeakMap();\n\n  function track(el){\n\n    if(!(el instanceof HTMLMediaElement))\n      return;\n\n    if(states.has(el)){\n      players.add(el);\n      return;\n    }\n\n    const state={\n      time:el.currentTime||0,\n      advance:-Infinity\n    };\n\n    states.set(el,state);\n    players.add(el);\n\n    el.addEventListener('playing',()=>{\n      players.add(el);\n      state.time=el.currentTime||0;\n      state.advance=performance.now();\n    });\n\n    const stopped=()=>{\n      state.advance=-Infinity;\n    };\n\n    el.addEventListener('pause',stopped);\n    el.addEventListener('ended',stopped);\n    el.addEventListener('error',stopped);\n    el.addEventListener('emptied',stopped);\n  }\n\n  const originalPlay=\n    HTMLMediaElement.prototype.play;\n\n  HTMLMediaElement.prototype.play=function(){\n    track(this);\n    return originalPlay.apply(this,arguments);\n  };\n\n  document.addEventListener('playing',e=>{\n    track(e.target);\n  },true);\n\n  window.__dsMediaState=function(){\n\n    const now=performance.now();\n\n    document.querySelectorAll('audio,video')\n      .forEach(track);\n\n    let active=false;\n\n    for(const el of players){\n\n      const state=states.get(el);\n\n      const time=el.currentTime||0;\n\n      if(el.paused||el.ended||\n          el.muted||el.volume<=0){\n\n        state.time=time;\n        state.advance=-Infinity;\n\n        players.delete(el);\n        continue;\n      }\n\n      if(Math.abs(time-state.time)>0.02){\n\n        state.advance=now;\n        state.time=time;\n      }\n\n      if(now-state.advance<1000)\n        active=true;\n    }\n\n    return active?1:0;\n  };\n})();\n");
core.NavigationStarting+=(_,_)=>{
                SetWhatsAppAudio(false);
            };

            core.ProcessFailed+=(_,_)=>{
                SetWhatsAppAudio(false);
            };

            browser.Source=new Uri(url);
        }
        }
        catch
        {
            if(!closing)
                notice = profile+
                    ": utiliza Abrir en Edge";
        }
    }

    sealed class FolderItem
    {
        public readonly string FullPath;
        public readonly bool IsFolder;

        public FolderItem(string path,bool folder)
        {
            FullPath=path;
            IsFolder=folder;
        }

        public override string ToString()
        {
            return 
                Path.GetFileName(FullPath);
        }
    }

    bool IsAudio(string path)
    {
        string ext=Path.GetExtension(path).ToLowerInvariant();

        return ext==".mp3"||
            ext==".wav"||
            ext==".m4a"||
            ext==".aac"||
            ext==".wma"||
            ext==".flac"||ext==".ogg"||ext==".opus";
    }

    void DrawFolderItem(
        object sender,DrawItemEventArgs e)
    {
        if(e.Index<0||
            e.Index>=folderList.Items.Count)
            return;

        e.DrawBackground();

        var item=
            folderList.Items[e.Index] as FolderItem;

        if(item==null)return;

        int x=e.Bounds.Left+5;
        int y=e.Bounds.Top+4;

        if(item.IsFolder)
        {
            using var back=new SolidBrush(
                Color.FromArgb(207,153,55));

            using var front=new SolidBrush(
                Color.FromArgb(255,204,102));

            e.Graphics.FillRectangle(
                back,x,y,9,6);

            e.Graphics.FillRectangle(
                back,x,y+4,20,13);

            e.Graphics.FillRectangle(
                front,x+1,y+7,19,11);
        }
        else
        {
            using var pen=new Pen(
                Color.LightSkyBlue,2);

            using var brush=new SolidBrush(
                Color.LightSkyBlue);

            e.Graphics.DrawLine(
                pen,x+12,y+1,x+12,y+14);

            e.Graphics.DrawLine(
                pen,x+12,y+1,x+19,y+5);

            e.Graphics.FillEllipse(
                brush,x+4,y+11,9,6);
        }

        var bounds=new Rectangle(
            x+28,e.Bounds.Top,
            Math.Max(1,e.Bounds.Width-34),
            e.Bounds.Height);

        TextRenderer.DrawText(
            e.Graphics,item.ToString(),
            e.Font??Font,bounds,e.ForeColor,
            TextFormatFlags.VerticalCenter|
            TextFormatFlags.SingleLine|
            TextFormatFlags.EndEllipsis);

        e.DrawFocusRectangle();
    }

    void BuildFolders(TabPage page)
    {
        var layout=new TableLayoutPanel
        {
            Dock=DockStyle.Fill,
            ColumnCount=1,
            RowCount=4,
            BackColor=dark
        };

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute,145));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute,30));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Percent,100));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute,70));

        page.Controls.Add(layout);

        var top=Flow();

        Btn(top,"ATRAS",FolderBack,blue,70);

        Btn(top,"IR A RAIZ",GoRoot,green,100);

        Btn(top,"CARPETA RAIZ",
            ChooseFolderRoot,green,125);

        Btn(top,"SUBIR CARPETA",
            FolderUp,blue,115);

        Btn(top,"RECARGAR",()=>{
            if(!string.IsNullOrEmpty(folderPath))
                LoadFolder(folderPath);
        },blue,90);

        layout.Controls.Add(top,0,0);

        searchBox=new TextBox
        {
            Width=205,
            PlaceholderText="Artista o cancion"
        };

        top.Controls.Add(searchBox);

        Btn(top,"BUSCAR",
            SearchMusic,green,85);

        searchBox.KeyDown+=(_,e)=>{
            if(e.KeyCode==Keys.Enter)
            {
                e.SuppressKeyPress=true;
                SearchMusic();
            }
        };

        folderLabel=LabelFor(
            "Selecciona una carpeta musical",10);

        folderLabel.AutoSize=false;
        folderLabel.AutoEllipsis=true;
        folderLabel.Dock=DockStyle.Fill;

        layout.Controls.Add(folderLabel,0,1);

        folderList=NewList();

        folderList.DrawMode=DrawMode.OwnerDrawFixed;
        folderList.ItemHeight=25;

        folderList.DrawItem+=DrawFolderItem;

        folderList.SelectionMode=
            SelectionMode.MultiExtended;

        folderList.DoubleClick+=(_,_)=>{
            OpenFolderItem();
        };

        layout.Controls.Add(folderList,0,2);

        var bottom=Flow();

        Btn(bottom,"AGREGAR SELECCION",
            AddFolderSelection,green,165);

        Btn(bottom,"AGREGAR CARPETA",
            AddAllFolderMusic,blue,165);

        layout.Controls.Add(bottom,0,3);

        folderRoot=config.MusicRoot??"";

        if(Directory.Exists(folderRoot))
            LoadFolder(folderRoot);
    }

    void ChooseFolderRoot()
    {
        using var dialog=new FolderBrowserDialog
        {
            Description="Selecciona la carpeta raiz de musica",
            ShowNewFolderButton=false,
            SelectedPath=Directory.Exists(folderRoot)
                ?folderRoot
                :Environment.GetFolderPath(
                    Environment.SpecialFolder.MyMusic)
        };

        if(dialog.ShowDialog(this)!=DialogResult.OK)
            return;

        LoadFolderCore(dialog.SelectedPath);

        if(!string.Equals(
            folderPath,dialog.SelectedPath,
            StringComparison.OrdinalIgnoreCase))
            return;

        folderRoot=folderPath;
        folderHistory.Clear();

        Save();
    }

    async void SearchMusic()
    {
        string term=searchBox.Text.Trim();

        if(term.Length==0)
        {
            if(Directory.Exists(folderPath))
                LoadFolder(folderPath);

            return;
        }

        if(!Directory.Exists(folderRoot))
        {
            notice="Selecciona primero la carpeta raiz";
            return;
        }

        searchCancel?.Cancel();
        searchCancel=new CancellationTokenSource();

        var token=searchCancel.Token;
        string rootPath=folderRoot;

        searchView=true;
        folderLabel.Text="Buscando: "+term;

        try
        {
            string[] matches=await Task.Run(()=>{
                var options=new EnumerationOptions
                {
                    RecurseSubdirectories=true,
                    IgnoreInaccessible=true,
                    AttributesToSkip=FileAttributes.ReparsePoint
                };

                var found=new List<string>();

                foreach(string file in
                    Directory.EnumerateFiles(
                        rootPath,"*",options))
                {
                    token.ThrowIfCancellationRequested();

                    if(IsAudio(file)&&
                        Path.GetFileName(file).Contains(
                            term,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        found.Add(file);

                        if(found.Count>=5000)
                            break;
                    }
                }

                return found.OrderBy(
                    x=>Path.GetFileName(x)).ToArray();

            },token);

            if(closing||token.IsCancellationRequested)return;

            folderList.BeginUpdate();

            try
            {
                folderList.Items.Clear();

                foreach(string file in matches)
                    folderList.Items.Add(
                        new FolderItem(file,false));
            }
            finally
            {
                folderList.EndUpdate();
            }

            folderLabel.Text=
                matches.Length+" resultados: "+term;

        }
        catch(OperationCanceledException){}
        catch(Exception e)
        {
            if(!closing)
                notice="Error de busqueda: "+e.Message;
        }
    }

    void LoadFolder(string path)
    {
        string previous=folderPath;

        LoadFolderCore(path);

        if(!string.IsNullOrEmpty(previous)&&
            !string.Equals(
                previous,folderPath,
                StringComparison.OrdinalIgnoreCase))
            folderHistory.Push(previous);
    }

    void GoRoot()
    {
        if(Directory.Exists(folderRoot))
            LoadFolder(folderRoot);
        else
            ChooseFolderRoot();
    }

    void FolderBack()
    {
        if(searchView)
        {
            LoadFolderCore(folderPath);
            return;
        }

        while(folderHistory.Count>0)
        {
            string path=folderHistory.Pop();

            if(Directory.Exists(path))
            {
                LoadFolderCore(path);
                return;
            }
        }

        FolderUp();
    }

    void LoadFolderCore(string path)
    {
        searchCancel?.Cancel();
        try
        {
            string[] dirs=Directory
                .EnumerateDirectories(path)
                .OrderBy(x=>x,StringComparer.CurrentCultureIgnoreCase)
                .ToArray();

            string[] files=Directory
                .EnumerateFiles(path)
                .Where(IsAudio)
                .OrderBy(x=>x,StringComparer.CurrentCultureIgnoreCase)
                .ToArray();

            folderPath=path;
            searchView=false;

            folderLabel.Text=path;

            folderList.BeginUpdate();

            try
            {
                folderList.Items.Clear();

                foreach(string dir in dirs)
                    folderList.Items.Add(
                        new FolderItem(dir,true));

                foreach(string file in files)
                    folderList.Items.Add(
                        new FolderItem(file,false));
            }
            finally
            {
                folderList.EndUpdate();
            }
        }
        catch(Exception e)
        {
            notice="No se pudo abrir carpeta: "+e.Message;
        }
    }

    void FolderUp()
    {
        if(string.IsNullOrEmpty(folderPath))
        {
            ChooseFolderRoot();
            return;
        }

        if(searchView)
        {
            LoadFolderCore(folderPath);
            return;
        }

        try
        {
            var parent=
                Directory.GetParent(folderPath);

            if(parent!=null)
                LoadFolder(parent.FullName);
            else
                ChooseFolderRoot();
        }
        catch(Exception e)
        {
            notice="Error de carpeta: "+e.Message;
        }
    }

    void OpenFolderItem()
    {
        if(folderList.SelectedItem is not FolderItem item)
            return;

        if(item.IsFolder)
            LoadFolder(item.FullPath);
        else
            AppendFolderMusic(new[]{item.FullPath});
    }

    void AddFolderSelection()
    {
        string[] paths=folderList.SelectedItems
            .Cast<FolderItem>()
            .Where(x=>!x.IsFolder)
            .Select(x=>x.FullPath)
            .ToArray();

        if(paths.Length==0)
        {
            notice="Selecciona uno o varios archivos de audio";
            return;
        }

        AppendFolderMusic(paths);
    }

    void AddAllFolderMusic()
    {
        string[] paths=folderList.Items
            .Cast<FolderItem>()
            .Where(x=>!x.IsFolder)
            .Select(x=>x.FullPath)
            .ToArray();

        AppendFolderMusic(paths);
    }

    void AppendFolderMusic(string[] paths)
    {
        int added=0;

        var known=new HashSet<string>(
            songs.Select(x=>x.Path),
            StringComparer.OrdinalIgnoreCase);

        foreach(string path in paths)
        {
            if(File.Exists(path)&&known.Add(path))
            {
                songs.Add(new Song(path));
                added++;
            }
        }

        RefreshLists();

        Save();

        notice=added+
            " canciones agregadas sin interrumpir la reproduccion";
    }

    DateTimePicker TimePicker(int minutes)
    {
        return new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "HH:mm",
            ShowUpDown = true,
            Width = 95,
            Value = DateTime.Today.AddMinutes(minutes)
        };
    }

    void BuildAds(TabPage page)
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1,
            BackColor = dark
        };

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute,90));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Percent,100));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute,175));

        page.Controls.Add(layout);

        var buttons = Flow();

        Btn(buttons,"+ CUÑAS",AddAds,green,100);
        Btn(buttons,"SUBIR",()=>MoveAds(-1),blue,70);
        Btn(buttons,"BAJAR",()=>MoveAds(1),blue,70);
        Btn(buttons,"QUITAR",RemoveAd,red,75);
        Btn(buttons,"EMITIR TANDA",RequestAds,green,135);
        Btn(buttons,"CANCELAR",CancelAds,red,100);

        layout.Controls.Add(buttons,0,0);

        adList = NewList();
        layout.Controls.Add(adList,0,1);

        var settings = Flow();

        automatic = new CheckBox
        {
            Text="Publicidad automática",
            Checked=config.AutoAds,
            ForeColor=Color.White,
            Width=205
        };

        shuffle = new CheckBox
        {
            Text="Orden aleatorio",
            Checked=config.ShuffleAds,
            ForeColor=Color.White,
            Width=160
        };

        settings.Controls.Add(automatic);
        settings.Controls.Add(shuffle);

        settings.Controls.Add(LabelFor("Desde"));

        startTime = TimePicker(config.AdStart);
        settings.Controls.Add(startTime);

        settings.Controls.Add(LabelFor("Hasta"));

        endTime = TimePicker(config.AdEnd);
        settings.Controls.Add(endTime);

        settings.Controls.Add(LabelFor("Cada"));

        interval = new NumericUpDown
        {
            Minimum=1,
            Maximum=1440,
            Value=Math.Clamp(config.Interval,1,1440),
            Width=70
        };

        settings.Controls.Add(interval);
        settings.Controls.Add(LabelFor("minutos"));

        Btn(settings,"GUARDAR",Save,green);

        layout.Controls.Add(settings,0,2);
    }

    TextBox Field(
        Control parent,string label,string value,
        bool secret=false)
    {
        parent.Controls.Add(LabelFor(label));

        var box = new TextBox
        {
            Text=value,
            Width=360,
            UseSystemPasswordChar=secret
        };

        parent.Controls.Add(box);
        return box;
    }

    string BuildAirFilters()
    {
        if(config.AudioProMode==1||config.AudioProMode==2)
            return V1721AudioFilters();
        var filters=new List<string>();

        filters.Add(
          "aformat=sample_fmts=fltp:"+
          "sample_rates=44100:"+
          "channel_layouts=stereo");

        if(config.AirEq)
        {
            filters.Add("highpass=f=35");

            filters.Add(
                "bass=g=1:f=100");

            filters.Add(
                "treble=g=1:f=3500");
        }

        if(config.AirComp)
        {
            filters.Add(
                "acompressor="+
                "threshold=0.18:"+
                "ratio=2.5:"+
                "attack=15:"+
                "release=250:"+
                "makeup=1:"+
                "detection=rms:"+
                "link=maximum");
        }

        int db=Math.Clamp(
            config.AirGain,0,12);

        filters.Add(
            "volume="+db+"dB");

        filters.Add(
            "alimiter="+
            "limit=0.84:"+
            "attack=5:"+
            "release=100:"+
            "level=0:"+
            "latency=1");

        return string.Join(",",filters);
    }

    string V1721AudioFilters()
    {
        var filters=new List<string>{"aformat=sample_fmts=fltp:sample_rates=44100:channel_layouts=stereo"};
        if(config.AudioProMode==1)
        {
            filters.Add("highpass=f=35");
            int[] bands={80,250,1000,3500,9000};
            for(int i=0;i<bands.Length;i++)
            {
                int db=config.AudioProEq!=null&&config.AudioProEq.Length>i?Math.Clamp(config.AudioProEq[i],-6,6):0;
                if(db!=0)filters.Add("equalizer=f="+bands[i]+":t=q:w=1:g="+db);
            }
            if(config.AudioProLeveler)
                filters.Add("dynaudnorm=f=150:g=5:p=0.85:m=2:r=0.14:t=0.02:n=1");
            if(config.AudioProCompressor)
            {
                int drive=Math.Clamp(config.AudioProDrive,1,3);
                string[] threshold={"0.25","0.18","0.13"};
                string[] ratio={"1.8","2.5","3.5"};
                filters.Add("acompressor=threshold="+threshold[drive-1]+":ratio="+ratio[drive-1]+":attack=15:release=250:makeup=1:detection=rms:link=maximum");
            }
            filters.Add("volume="+Math.Clamp(config.AudioProOutput,-6,6)+"dB");
        }
        filters.Add("alimiter=limit=0.79:attack=5:release=120:level=0:latency=1");
        return string.Join(",",filters);
    }

    void BuildSound(TabPage page)
    {
        var tabs=new V170DarkTabs{Dock=DockStyle.Fill};
        var pro=new TabPage("AUDIO PRO");
        var legacy=new TabPage("Sonido anterior");
        tabs.TabPages.Add(pro);tabs.TabPages.Add(legacy);
        page.Controls.Add(tabs);
        V1721BuildProcessor(pro);
        BuildSoundLegacy(legacy);
    }

    void V1721BuildProcessor(TabPage page)
    {
        var p=Flow();p.FlowDirection=FlowDirection.TopDown;p.WrapContents=false;p.AutoScroll=true;
        page.Controls.Add(p);
        var title=LabelFor("DICIEMBRE AUDIO PRO",16);title.ForeColor=gold;p.Controls.Add(title);
        var state=LabelFor("",10);state.MaximumSize=new Size(430,0);p.Controls.Add(state);
        var mode=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=320};
        mode.Items.AddRange(new object[]{"Procesador anterior (respaldo)","AUDIO PRO activado","Sin efectos (limitador de seguridad)"});
        mode.SelectedIndex=Math.Clamp(config.AudioProMode,0,2);p.Controls.Add(mode);
        var presets=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=320};
        presets.Items.AddRange(new object[]{"Personalizado","Natural","Tropical","Parrandero","Vallenato","FM suave","FM potente"});
        presets.SelectedIndex=0;p.Controls.Add(LabelFor("Perfil de sonido"));p.Controls.Add(presets);
        var eq=new NumericUpDown[5];string[] names={"80 Hz - graves","250 Hz - cuerpo","1 kHz - medios","3.5 kHz - presencia","9 kHz - brillo"};
        var eqTable=new TableLayoutPanel{Width=350,Height=160,ColumnCount=2,RowCount=5,Margin=new Padding(3)};
        eqTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,70));eqTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,30));
        for(int i=0;i<5;i++)
        {
            eqTable.RowStyles.Add(new RowStyle(SizeType.Percent,20));
            eq[i]=new NumericUpDown{Minimum=-6,Maximum=6,Width=75,Value=config.AudioProEq!=null&&config.AudioProEq.Length>i?Math.Clamp(config.AudioProEq[i],-6,6):0};
            eqTable.Controls.Add(LabelFor(names[i]+" (dB)",9),0,i);eqTable.Controls.Add(eq[i],1,i);
        }
        p.Controls.Add(eqTable);
        var leveler=new CheckBox{Text="Nivelador automatico de volumen (AGC)",Checked=config.AudioProLeveler,ForeColor=Color.White,Width=350};p.Controls.Add(leveler);
        var comp=new CheckBox{Text="Compresor estereo",Checked=config.AudioProCompressor,ForeColor=Color.White,Width=350};p.Controls.Add(comp);
        var drive=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=220};drive.Items.AddRange(new object[]{"Suave","Medio","Fuerte"});drive.SelectedIndex=Math.Clamp(config.AudioProDrive,1,3)-1;
        p.Controls.Add(LabelFor("Intensidad de compresion"));p.Controls.Add(drive);
        var output=new NumericUpDown{Minimum=-6,Maximum=6,Width=90,Value=Math.Clamp(config.AudioProOutput,-6,6)};
        p.Controls.Add(LabelFor("Ganancia de salida (dB)"));p.Controls.Add(output);
        var limit=LabelFor("Limitador de seguridad: -2 dBFS aprox. (picos de muestra)");limit.MaximumSize=new Size(410,0);limit.ForeColor=Color.LightGreen;p.Controls.Add(limit);
        var hint=LabelFor("Guarda y reconecta el streaming en una pausa. No cambia la escucha local. El AGC puede sumar latencia; desactivalo si necesitas menor retardo. Evita saturar la entrada.",10);hint.MaximumSize=new Size(400,0);p.Controls.Add(hint);
        bool updating=false;
        void Changed(bool manual)
        {
            if(updating)return;
            updating=true;
            if(manual)presets.SelectedIndex=0;
            config.AudioProMode=mode.SelectedIndex;
            config.AudioProEq=eq.Select(x=>(int)x.Value).ToArray();
            config.AudioProLeveler=leveler.Checked;config.AudioProCompressor=comp.Checked;
            config.AudioProDrive=drive.SelectedIndex+1;config.AudioProOutput=(int)output.Value;
            state.Text=radio.Active?"Guardado: se aplica al reconectar":"Guardado: se aplica al conectar";
            state.ForeColor=Color.LightGreen;
            notice=state.Text;Save();updating=false;
        }
        mode.SelectedIndexChanged+=(_,_)=>Changed(false);
        foreach(var n in eq)n.ValueChanged+=(_,_)=>Changed(true);
        leveler.CheckedChanged+=(_,_)=>Changed(true);comp.CheckedChanged+=(_,_)=>Changed(true);
        drive.SelectedIndexChanged+=(_,_)=>Changed(true);output.ValueChanged+=(_,_)=>Changed(true);
        presets.SelectedIndexChanged+=(_,_)=>{
            if(updating||presets.SelectedIndex<=0)return;
            int idx=presets.SelectedIndex-1;
            int[][] settings={new[]{0,0,0,0,0},new[]{2,0,0,1,1},new[]{1,-1,0,2,0},new[]{0,0,1,2,0},new[]{1,0,0,1,1},new[]{2,-1,0,2,1}};
            updating=true;mode.SelectedIndex=1;
            for(int i=0;i<5;i++)eq[i].Value=settings[idx][i];
            leveler.Checked=idx!=0;comp.Checked=idx!=0;
            drive.SelectedIndex=idx==5?2:idx==4||idx==0?0:1;
            output.Value=idx==5?3:idx==0?0:2;
            updating=false;Changed(false);
        };
        state.Text=mode.SelectedIndex==0?"Procesador anterior conservado. Elige un perfil para activar AUDIO PRO.":"Perfil guardado. Se aplica al conectar.";
        Btn(p,"GUARDAR AUDIO PRO",()=>Changed(false),green,280);
        Btn(p,"RESTAURAR PROCESADOR ANTERIOR",()=>{mode.SelectedIndex=0;Changed(false);},blue,280);
    }

    void BuildSoundLegacy(TabPage page)
    {
        var p=Flow();

        p.FlowDirection=
            FlowDirection.TopDown;

        p.WrapContents=false;
        p.AutoScroll=true;

        page.Controls.Add(p);

        var title=LabelFor(
            "PROCESADOR ANTERIOR (MODO RESPALDO)",14);

        title.ForeColor=gold;

        p.Controls.Add(title);

        var level=LabelFor(
            "Ganancia: +"+
            config.AirGain+" dB",13);

        level.ForeColor=Color.LightGreen;

        p.Controls.Add(level);

        var slider=new TrackBar
        {
            Minimum=0,
            Maximum=12,
            TickFrequency=1,
            Width=320,

            Value=Math.Clamp(
                config.AirGain,0,12)
        };

        p.Controls.Add(slider);

        var comp=new CheckBox
        {
            Text="Compresor radial",
            Checked=config.AirComp,
            ForeColor=Color.White,
            Width=280
        };

        p.Controls.Add(comp);

        var eq=new CheckBox
        {
            Text="Realce de graves y agudos",
            Checked=config.AirEq,
            ForeColor=Color.White,
            Width=280
        };

        p.Controls.Add(eq);

        var limiter=LabelFor(
            "Limitador de picos: ACTIVO");

        limiter.ForeColor=Color.LightGreen;

        p.Controls.Add(limiter);

        p.Controls.Add(LabelFor(
            "Presets de sonido"));

        Btn(p,"SUAVE +3 dB",()=>{
            slider.Value=3;
            comp.Checked=true;
            eq.Checked=false;
        },blue,260);

        Btn(p,"RADIAL +6 dB",()=>{
            slider.Value=6;
            comp.Checked=true;
            eq.Checked=true;
        },green,260);

        Btn(p,"POTENTE +9 dB",()=>{
            slider.Value=9;
            comp.Checked=true;
            eq.Checked=true;
        },red,260);

        Btn(p,"NATURAL 0 dB",()=>{
            slider.Value=0;
            comp.Checked=false;
            eq.Checked=false;
        },blue,260);

        void Changed()
        {
            config.AirGain=slider.Value;
            config.AirComp=comp.Checked;
            config.AirEq=eq.Checked;

            level.Text="Ganancia: +"+
                config.AirGain+" dB";

            notice=radio.Active
                ?"Sonido guardado: aplica al reconectar"
                :"Configuracion de sonido guardada";

            Save();
        }

        slider.ValueChanged+=(_,_)=>Changed();

        comp.CheckedChanged+=(_,_)=>Changed();

        eq.CheckedChanged+=(_,_)=>Changed();

        var info=LabelFor(
            "Selecciona Procesador anterior en AUDIO PRO.\n"+
            "Los cambios se aplican al conectar.\n"+
            "No modifican la escucha local.\n"+
            "Evita saturar la entrada de audio.\n"+
            "AAC estereo - 64 kbps.",10);

        info.MaximumSize=new Size(340,0);

        p.Controls.Add(info);

        Btn(p,"GUARDAR SONIDO",
            Changed,green,260);
    }

    void BuildHistory(TabPage page)
    {
        historyList=NewList();

        var bar=new FlowLayoutPanel
        {
            Dock=DockStyle.Top,
            Height=45,
            BackColor=panel
        };

        Btn(bar,"ABRIR HISTORIAL",()=>{
            if(!File.Exists(HistoryFile))
                File.WriteAllText(HistoryFile,"");

            Process.Start(new ProcessStartInfo(
                HistoryFile){UseShellExecute=true});

        },blue,145);

        page.Controls.Add(historyList);
        page.Controls.Add(bar);

        bar.BringToFront();

        try
        {
            if(File.Exists(HistoryFile))
                foreach(string line in File.ReadLines(
                    HistoryFile).TakeLast(500).Reverse())
                    historyList.Items.Add(line);
        }
        catch{}
    }

    void RecordSong(Song song)
    {
        if(song==null)return;
        V172Record(song);
        if(song.V1722Request){song.V1722Request=false;Save();}

        string line=DateTime.Now.ToString(
            "yyyy-MM-dd HH:mm:ss")+
            " | "+(radio.Active?"STREAM":"LOCAL")+
            " | "+song.ToString();

        try
        {
            File.AppendAllText(
                HistoryFile,line+Environment.NewLine);

            historyList?.Items.Insert(0,line);

            if(historyList!=null&&
                historyList.Items.Count>500)
                historyList.Items.RemoveAt(500);
        }
        catch{}
    }

    sealed class AudioChoice
    {
        public string Key,Name,Id;

        public bool Loopback,Internal;

        public override string ToString()=>Name;
    }

    void RefreshSources()
    {
        if(radio.Active||reconnectWanted)return;

        StopProbe();

        string selected=config.SourceKey;

        sourceCombo.Items.Clear();

        sourceCombo.Items.Add(new AudioChoice
        {
            Key="default",
            Name="Audio general de Windows",
            Id=audio.Device.ID,
            Loopback=true
        });

        sourceCombo.Items.Add(new AudioChoice
        {
            Key="mixer173",Name="MIXER PRO (interno + WhatsApp)",Internal=true
        });
        sourceCombo.Items.Add(new AudioChoice
        {
            Key="internal",
            Name="Mezcla interna (sin WhatsApp)",
            Internal=true
        });

        try
        {
            using var en=new MMDeviceEnumerator();

            foreach(var flow in new[]{
                DataFlow.Render,DataFlow.Capture})
            {
                var devices=en.EnumerateAudioEndPoints(
                    flow,DeviceState.Active);

                foreach(var dev in devices)
                {
                    using(dev)
                    {
                        bool render=
                            flow==DataFlow.Render;

                        sourceCombo.Items.Add(
                            new AudioChoice
                            {
                                Key=(render?"R:":"C:")+
                                    dev.ID,

                                Name=(render?
                                    "Salida: ":"Entrada: ")+
                                    dev.FriendlyName,

                                Id=dev.ID,
                                Loopback=render
                            });
                    }
                }
            }
        }
        catch(Exception e)
        {
            notice="Dispositivos: "+e.Message;
        }

        for(int i=0;i<sourceCombo.Items.Count;i++)
        {
            if(((AudioChoice)sourceCombo.Items[i])
                .Key==selected)
            {
                sourceCombo.SelectedIndex=i;
                return;
            }
        }

        sourceCombo.SelectedIndex=-1;

        notice="Selecciona una fuente de audio";
    }

    void StopProbe()
    {
        probeOn=false;

        if(probeCapture!=null)
        {
            try{probeCapture.Dispose();}catch{}
            probeCapture=null;
        }

        probeDevice?.Dispose();
        probeDevice=null;

        probePeak=0;

        if(probeButton!=null)
            probeButton.Text="PROBAR SENAL";
    }

    void ToggleProbe()
    {
        if(probeOn)
        {
            StopProbe();
            return;
        }

        if(radio.Active||reconnectWanted)
            return;

        if(sourceCombo.SelectedItem
            is not AudioChoice choice)
        {
            notice="Selecciona una fuente";
            return;
        }

        try
        {
            if(!choice.Internal)
            {
                using var en=
                    new MMDeviceEnumerator();

                probeDevice=
                    en.GetDevice(choice.Id);

                probeCapture=choice.Loopback
                    ?new WasapiLoopbackCapture(
                        probeDevice)
                    :new WasapiCapture(probeDevice);

                var format=probeCapture.WaveFormat;

                probeCapture.DataAvailable+=(_,e)=>{
                    probePeak=RadioStream.Measure(
                        e.Buffer,e.BytesRecorded,format);

                    Interlocked.Exchange(
                        ref probeAt,
                        Environment.TickCount64);
                };

                probeCapture.StartRecording();
            }

            probeOn=true;

            probeButton.Text="TERMINAR PRUEBA";

            notice="Prueba local: no estas transmitiendo";
        }
        catch(Exception e)
        {
            StopProbe();
            notice="Entrada: "+e.Message;
        }
    }

    void UpdateSourceMeter()
    {
        if(inputMeter==null)return;

        float peak=0;

        if(radio.Active)
            peak=radio.Signal;

        else if(probeOn)
        {
            if(sourceCombo.SelectedItem
                is AudioChoice c&&c.Internal)
                peak=audio.Peak;

            else if(Environment.TickCount64-
                Interlocked.Read(ref probeAt)<700)
                peak=probePeak;
        }

        inputMeter.Value=Math.Clamp(
            (int)(peak*100),0,100);

        sourceCombo.Enabled=
            !radio.Active&&!reconnectWanted;

        probeButton.Enabled=
            !radio.Active&&!reconnectWanted;
        V1748LockControls();
    }

    void BuildConnection(TabPage page)
    {
        var p = Flow();

        p.FlowDirection=FlowDirection.TopDown;
        p.WrapContents=false;

        page.Controls.Add(p);

        p.Controls.Add(LabelFor("FUENTE DE TRANSMISION"));

        sourceCombo=new ComboBox
        {
            Width=360,
            DropDownStyle=ComboBoxStyle.DropDownList
        };

        p.Controls.Add(sourceCombo);

        inputMeter=new ProgressBar
        {
            Width=360,
            Height=22,
            Maximum=100
        };

        p.Controls.Add(inputMeter);

        probeButton=Btn(
            p,"PROBAR SENAL",ToggleProbe,green,180);

        Btn(p,"ACTUALIZAR DISPOSITIVOS",
            RefreshSources,blue,230);

        RefreshSources();

        sourceCombo.SelectedIndexChanged+=(_,_)=>{
            StopProbe();
            V15StopPre();
            if(v162PreSafe!=null) v162PreSafe.Checked=false;

            if(sourceCombo.SelectedItem
                is AudioChoice selected)
                config.SourceKey=selected.Key;
            V173SourceChanged();
        };

        host = Field(p,"Servidor / IP",config.Host);

        p.Controls.Add(LabelFor("Puerto"));

        port = new NumericUpDown
        {
            Minimum=1,
            Maximum=65535,
            Value=Math.Clamp(config.Port,1,65535),
            Width=120
        };

        p.Controls.Add(port);

        mount = Field(p,"Mount point",config.Mount);
        user = Field(p,"Usuario",config.User);
        password = Field(p,"Contraseña",V162LoadPassword(),true);
        v162RememberPassword=new CheckBox
        {
            Text="Recordar contraseña (cifrada en Windows)",
            Checked=config.V162RememberPassword, ForeColor=Color.White, Width=350
        };
        p.Controls.Add(v162RememberPassword);
        v162RememberPassword.CheckedChanged+=(_,_)=>{
            if(!v162RememberPassword.Checked) V162SaveServer(false);
        };
        var showPassword=new CheckBox
        {
            Text="Mostrar contraseña",ForeColor=Color.White,Width=250
        };
        showPassword.CheckedChanged+=(_,_)=>password.UseSystemPasswordChar=!showPassword.Checked;
        p.Controls.Add(showPassword);

        Btn(p,"MULTI STREAM PRO",V1749Open,green,240);
        V1748Build(p);

        p.Controls.Add(LabelFor(
            "Audio general incluye WhatsApp y sonidos del sistema"));

        var reconnect=new CheckBox
        {
            Text="Reconexion automatica",
            Checked=config.AutoReconnect,
            ForeColor=Color.White,
            Width=220
        };

        reconnect.CheckedChanged+=(_,_)=>{
            config.AutoReconnect=reconnect.Checked;

            if(reconnect.Checked&&radio.Active)
                reconnectWanted=true;

            Save();
        };

        p.Controls.Add(reconnect);
        var playOnConnect=new CheckBox{Text="Inicio musical al conectar",Checked=config.V1746PlayOnConnect,ForeColor=Color.White,Width=220};
        playOnConnect.CheckedChanged+=(_,_)=>{config.V1746PlayOnConnect=playOnConnect.Checked;if(!playOnConnect.Checked)v1746AutoStart=false;Save();};
        p.Controls.Add(playOnConnect);

        Btn(p,"CONECTAR",Connect,green,180);
        Btn(p,"DESCONECTAR",DisconnectRadio,red,180);
        Btn(p,"GUARDAR CONFIGURACION",()=>V162SaveServer(true),blue,230);
        page.Padding=new Padding(0);
        p.Padding=new Padding(8);
        bool fitting=false;
        void FitServer()
        {
            if(fitting||p.IsDisposed)return;
            fitting=true;
            p.SuspendLayout();
            try
            {
                int available=Math.Max(80,p.ClientSize.Width-p.Padding.Horizontal-SystemInformation.VerticalScrollBarWidth-12);
                foreach(Control c in p.Controls)
                {
                    if(c is TextBox||c is ComboBox||c is ProgressBar)c.Width=available;
                    else if(c is NumericUpDown)c.Width=Math.Min(120,available);
                    else if(c is CheckBox){c.AutoSize=false;c.Width=available;}
                    else if(c is Button)c.Width=Math.Min(260,available);
                    else if(c is Label)c.MaximumSize=new Size(available,0);
                }
            }
            finally {p.ResumeLayout(true);fitting=false;}
        }
        p.SizeChanged+=(_,_)=>FitServer();
        FitServer();
    }

    string[] Pick(bool multiple)
    {
        using var dialog = new OpenFileDialog
        {
            Multiselect=multiple,
            Filter="Audio|*.mp3;*.wav;*.m4a;*.aac;*.wma;*.flac;*.ogg;*.opus|Todos|*.*"
        };

        return dialog.ShowDialog(this)==DialogResult.OK
            ? dialog.FileNames : Array.Empty<string>();
    }

    void ClearPlaylist()
    {
        if(songs.Count==0)
        {
            notice="La lista ya esta vacia";
            return;
        }

        var answer=MessageBox.Show(
            this,
            "Quitar todas las canciones de la lista?\n"+
            "La musica que ya suena continuara.\n"+
            "Los archivos del disco no se borraran.",
            "Limpiar programacion musical",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if(answer!=DialogResult.Yes)
            return;

        lock(audio.Sync)
        {
            endAfterPlaylist=false;
            v1747Requested=null;v1746AutoStart=false;
            V1746DiscardPreparation();

            songs.Clear();
        }

        RefreshLists();

        Save();

        notice="Lista limpia. Agrega nuevas canciones";
    }

    
    
    void AdvanceMusic()
    {
        if(v152Busy)return;

        if(V152TryBoundary())return;
    
        if(!EndCommandPending())
        {
            var command=Successor();

            if(V15IsCommand(command))
            {
                V15ExecuteCommand(command);
                return;
            }
        }
    
        bool finishStream=EndCommandPending();

        Song song=finishStream
            ?null
            :Successor();

        if(song!=null)
        {
            V1747RequestPlay(song);
            return;
        }

        v1747Requested=null;V1746DiscardPreparation();
        lock(audio.Sync)
        {
            audio.Remove(current);
            audio.Remove(next);

            current=null;
            next=null;

            currentSong=null;
            nextSong=null;

            paused=false;
        }

        RefreshLists();

        if(finishStream)
        {
            V172Disarm();Save();
            endAfterPlaylist=false;

            DisconnectRadio();

            notice="FIN STREAM ejecutado";
        }
        else
        {
            notice=songs.Count==0?"Lista vacia: agrega musica":"No hay pistas disponibles; verifica archivos y pulsa PLAY";
        }
    }

    
    void ImportDroppedMusic(
        string[] droppedPaths)
    {
        if(droppedPaths==null||
            droppedPaths.Length==0)
            return;

        var available=droppedPaths.Where(File.Exists).Select(path=>new Song(path)).ToList();
        lock(audio.Sync)
        {
            songs.AddRange(available);
        }
    }

void AddMusic()
    {
        foreach(string path in Pick(true))
            songs.Add(new Song(path));

        RefreshLists();
        Save();
    }

    void AddAds()
    {
        foreach(string path in Pick(true))
            if(!commercials.Contains(path))
                commercials.Add(path);

        RefreshLists();
        Save();
    }

    bool Protected(Song s)
        => s==currentSong || s==nextSong;

    void MoveMusic(int direction)
    {
        int i=musicList.SelectedIndex;
        int n=i+direction;

        if(i<0||n<0||n>=songs.Count) return;

        lock(audio.Sync)
        {
            if(Protected(songs[i])||Protected(songs[n]))
            {
                notice="Canción en uso: posición protegida";
                return;
            }

            (songs[i],songs[n])=(songs[n],songs[i]);
        }

        RefreshLists();
        musicList.SelectedIndex=n;
        Save();
    }

    void RemoveMusic()
    {
        int i=musicList.SelectedIndex;

        if(i<0) return;

        if(Protected(songs[i]))
        {
            notice="No se puede quitar una canción en uso";
            return;
        }

        songs.RemoveAt(i);
        RefreshLists();
        Save();
    }

    void Prioritize()
    {
        int i=musicList.SelectedIndex;

        if(i<0||Protected(songs[i])) return;

        Song s=songs[i];

        songs.RemoveAt(i);

        Song anchor=nextSong??currentSong;

        int target=anchor==null
            ? 0 : songs.IndexOf(anchor)+1;

        songs.Insert(target,s);

        RefreshLists();
        musicList.SelectedIndex=target;
        Save();
    }

    void MoveAds(int direction)
    {
        int i=adList.SelectedIndex;
        int n=i+direction;

        if(i<0||n<0||n>=commercials.Count) return;

        (commercials[i],commercials[n])=
            (commercials[n],commercials[i]);

        RefreshLists();
        adList.SelectedIndex=n;
        Save();
    }

    void RemoveAd()
    {
        int i=adList.SelectedIndex;

        if(i<0) return;

        commercials.RemoveAt(i);

        if(commercials.Count==0) pending=false;

        RefreshLists();
        Save();
    }

    static double ReadPlaylistDuration(string path)
    {
        using var background=V1747IoGuard.Background();
        V1747IoGuard.Checkpoint(delay:15);
        if(!File.Exists(path))
            return -1;

        string ext=
            Path.GetExtension(path)
            .ToLowerInvariant();

        if(ext!=".ogg"&&ext!=".opus")
        {
            try
            {
                using var reader=
                    new AudioFileReader(path);

                double value=
                    reader.TotalTime.TotalSeconds;

                if(double.IsFinite(value)&&value>0)
                    return value;
            }
            catch{}
        }

        try
        {
            string ffmpeg=AudioFiles.Ffmpeg();

            string directory=
                Path.GetDirectoryName(ffmpeg);

            string probe="ffprobe.exe";

            if(!string.IsNullOrEmpty(directory))
            {
                string candidate=Path.Combine(
                    directory,"ffprobe.exe");

                if(File.Exists(candidate))
                    probe=candidate;
            }

            var info=new ProcessStartInfo
            {
                FileName=probe,
                UseShellExecute=false,
                CreateNoWindow=true,
                RedirectStandardOutput=true,
                RedirectStandardError=true
            };

            string[] args={
                "-v","error",
                "-show_entries","format=duration",
                "-of",
                "default=noprint_wrappers=1:nokey=1",
                "-i",path
            };

            foreach(string arg in args)
                info.ArgumentList.Add(arg);

            using var proc=Process.Start(info);

            if(proc==null)return -1;

            var output=proc.StandardOutput
                .ReadToEndAsync();

            var errors=proc.StandardError
                .ReadToEndAsync();

            if(!proc.WaitForExit(8000))
            {
                try{proc.Kill(true);}catch{}
                return -1;
            }

            if(proc.ExitCode!=0)
                return -1;

            string result=
                output.GetAwaiter()
                .GetResult().Trim();

            if(double.TryParse(
                result,
                System.Globalization
                    .NumberStyles.Float,
                System.Globalization
                    .CultureInfo.InvariantCulture,
                out double seconds)
                &&double.IsFinite(seconds)
                &&seconds>0)
            {
                return seconds;
            }
        }
        catch{}

        return -1;
    }

    async void QueuePlaylistDurations()
    {
        if(closing||musicList==null)
            return;

        durationJobs.Clear();

        var known=new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        foreach(var song in songs)
        {
            if(!playlistDurations.ContainsKey(
                song.Path)&&known.Add(song.Path))
            {
                durationJobs.Enqueue(song.Path);
            }
        }

        if(durationBusy)return;

        durationBusy=true;

        try
        {
            while(!closing&&durationJobs.Count>0)
            {
                string path=durationJobs.Dequeue();

                if(playlistDurations.ContainsKey(path))
                    continue;

                double duration=await Task.Run(
                    ()=>ReadPlaylistDuration(path));

                if(closing)return;

                playlistDurations[path]=duration;

        InvalidatePlaylistPath(path);
            }
        }
        catch{}
        finally
        {
            durationBusy=false;
        }
    }

    
    string PlaylistTimeOriginal15(
        string path)
    
    {
        if(!playlistDurations.TryGetValue(
            path,out double duration))
            return "--:--";

        if(duration<=0)
            return "--:--";

        long seconds=(long)Math.Round(duration);

        return (seconds/60).ToString("00")+
            ":"+(seconds%60).ToString("00");
    }

    void AcceptExternalFiles(string[] paths)
    {
        if(paths==null||paths.Length==0)
            return;

        var formats=new HashSet<string>(
            StringComparer.OrdinalIgnoreCase)
        {
            ".mp3",".wav",".flac",
            ".m4a",".aac",".ogg",
            ".opus",".wma",".aiff",
            ".aif"
        };

        var files=paths.Where(
            path=>File.Exists(path)&&
            formats.Contains(
                Path.GetExtension(path)))
            .ToArray();

        if(files.Length==0)
        {
            notice="No hay archivos musicales compatibles";
            return;
        }

        try
        {
            ImportDroppedMusic(files);

            RefreshLists();

            Save();

            notice=files.Length+
                " canciones agregadas desde Windows";
        }
        catch(Exception ex)
        {
            MessageBox.Show(
                this,ex.Message,
                "Agregar canciones");
        }
    }

    void EnableFileDropZone(Control control)
    {
        control.AllowDrop=true;

        control.DragEnter+=ExternalDragOver;
        control.DragOver+=ExternalDragOver;

        control.DragDrop+=(_,e)=>{
            if(e.Data==null)return;

            if(e.Data.GetData(
                DataFormats.FileDrop)
                is string[] paths)
            {
                e.Effect=
                    DragDropEffects.Copy;

                AcceptExternalFiles(paths);
            }
        };

        foreach(Control child in control.Controls)
        {
            EnableFileDropZone(child);
        }
    }

    void ExternalDragOver(
        object sender,DragEventArgs e)
    {
        e.Effect=DragDropEffects.None;

        if(e.Data!=null&&
            e.Data.GetDataPresent(
                DataFormats.FileDrop)&&
            (e.AllowedEffect&
                DragDropEffects.Copy)!=0)
        {
            e.Effect=DragDropEffects.Copy;
        }
    }

    void PlaylistDragOver(
        object sender,DragEventArgs e)
    {
        e.Effect=DragDropEffects.None;

        if(e.Data==null)return;

        if(e.Data.GetDataPresent(
            DataFormats.FileDrop))
        {
            e.Effect=DragDropEffects.Copy;
        }
        else if(e.Data.GetDataPresent(
            "DiciembrePlaylistIndex"))
        {
            e.Effect=DragDropEffects.Move;
        }
    }

    
    void PlaylistDrop(
        object sender,DragEventArgs e)
    {
        if(e.Data==null)return;

        if(e.Data.GetDataPresent(
            DataFormats.FileDrop))
        {
            if(e.Data.GetData(
                DataFormats.FileDrop)
                is string[] paths)
            {
                e.Effect=
                    DragDropEffects.Copy;

                AcceptExternalFiles(paths);
            }

            return;
        }

string source=e.Data.GetData(
            "DiciembrePlaylistIndex") as string;

        if(!int.TryParse(
            source,out int from)||
            from<0||from>=songs.Count)
            return;

        Point pt=musicList.PointToClient(
            new Point(e.X,e.Y));

        int target=musicList.IndexFromPoint(pt);

        if(target<0)
        {
            target=songs.Count;
        }
        else
        {
            var rect=
                musicList.GetItemRectangle(target);

            if(pt.Y>rect.Top+rect.Height/2)
                target++;
        }

        if(target>from)target--;

        target=Math.Clamp(
            target,0,songs.Count-1);

        if(from==target)return;

        lock(audio.Sync)
        {
            var song=songs[from];

            songs.RemoveAt(from);

            songs.Insert(target,song);
        }

        RefreshLists();

        musicList.SelectedIndex=target;

        Save();

        RefreshPlaylistHours();

        notice="Programacion reorganizada";
    }

    double TrackSeconds(
        object track,string name)
    {
        if(track==null)return -1;

        try
        {
            var type=track.GetType();

            var flags=
                System.Reflection.BindingFlags.Instance|
                System.Reflection.BindingFlags.Public|
                System.Reflection.BindingFlags.NonPublic;

            object value=
                type.GetProperty(name,flags)
                    ?.GetValue(track)
                ??type.GetField(name,flags)
                    ?.GetValue(track);

            if(value==null)
            {
                object reader=
                    type.GetProperty("Reader",flags)
                        ?.GetValue(track)
                    ??type.GetField("Reader",flags)
                        ?.GetValue(track);

                if(reader is WaveStream stream)
                {
                    return name=="Duration"
                        ?stream.TotalTime.TotalSeconds
                        :stream.CurrentTime.TotalSeconds;
                }

                return -1;
            }

            if(value is TimeSpan span)
                return span.TotalSeconds;

            return Convert.ToDouble(
                value,
                System.Globalization
                    .CultureInfo.InvariantCulture);
        }
        catch
        {
            return -1;
        }
    }

    double CachedDuration(string path)
    {
        if(playlistDurations.TryGetValue(
            path,out double seconds)&&
            double.IsFinite(seconds)&&
            seconds>0)
        {
            return seconds;
        }

        return -1;
    }

    void RefreshPlaylistHours()
    {
        if(musicList==null||
            musicList.IsDisposed)
            return;

        var times=
            new DateTime?[songs.Count];

        DateTime now=DateTime.Now;

        DateTime? cursor=now;

        int first=0;

        if(current!=null&&
            currentSong!=null&&!adRunning)
        {
            int index=songs.IndexOf(currentSong);

            double position=
                TrackSeconds(current,"Position");

            double duration=
                TrackSeconds(current,"Duration");

            if(duration<=0)
                duration=CachedDuration(
                    currentSong.Path);

            if(position>=0&&
                double.IsFinite(position)&&
                position<86400)
            {
                if(index>=0)
                {
                    times[index]=
                        now.AddSeconds(-position);

                    first=index+1;
                }

                if(duration>0&&
                    duration<86400)
                {
                    double remaining=
                        Math.Max(
                            0,duration-position);

                    double overlap=
                        Math.Min(
                            config.Fade,remaining);

                    cursor=now.AddSeconds(
                        remaining-overlap);
                }
                else
                {
                    cursor=null;
                }
            }
            else
            {
                first=Math.Max(0,index+1);
                cursor=null;
            }
        }

        for(int i=first;i<songs.Count;i++)
        {
            
    times[i]=cursor;

    if(V15IsCommand(songs[i]))
        continue;
    

            if(cursor==null)continue;

            double duration=
                CachedDuration(songs[i].Path);

            if(duration<=0||duration>=86400)
            {
                cursor=null;
                continue;
            }

            double overlap=
                Math.Min(
                    config.Fade,duration);

            cursor=cursor.Value.AddSeconds(
                Math.Max(0,duration-overlap));
        }

        UpdatePlaylistVisuals(times);
    }

    long PlaylistMinute(DateTime? value)
    {
        return value.HasValue
            ?value.Value.Ticks/
              TimeSpan.TicksPerMinute
            :-1;
    }

    void UpdatePlaylistVisuals(
        DateTime?[] times)
    {
        var oldTimes=playlistHours;

        Song oldCurrent=
            playlistPaintCurrent;

        Song oldNext=
            playlistPaintNext;

        playlistPaintCurrent=
            current!=null&&!adRunning
            ?currentSong:null;

        playlistPaintNext=
            songs.Count>0
            ?(nextSong??Successor())
            :null;

        playlistHours=times;

        if(musicList==null||
            musicList.IsDisposed||
            !musicList.IsHandleCreated||
            musicList.Items.Count==0)
            return;

        int first=Math.Max(
            0,musicList.TopIndex);

        int visible=
            musicList.ClientSize.Height/
            Math.Max(1,musicList.ItemHeight)+2;

        int end=Math.Min(
            Math.Min(
                musicList.Items.Count,
                songs.Count),
            first+visible);

        for(int i=first;i<end;i++)
        {
            var song=songs[i];

            long before=
                i<oldTimes.Length
                ?PlaylistMinute(oldTimes[i])
                :-1;

            long after=
                i<times.Length
                ?PlaylistMinute(times[i])
                :-1;

            bool oldA=
                object.ReferenceEquals(
                    song,oldCurrent);

            bool newA=
                object.ReferenceEquals(
                    song,playlistPaintCurrent);

            bool oldB=
                object.ReferenceEquals(
                    song,oldNext);

            bool newB=
                object.ReferenceEquals(
                    song,playlistPaintNext);

            if(before!=after||
                oldA!=newA||
                oldB!=newB)
            {
                musicList.Invalidate(
                    musicList.GetItemRectangle(i));
            }
        }
    }

    void InvalidatePlaylistPath(string path)
    {
        if(musicList==null||
            musicList.IsDisposed||
            !musicList.IsHandleCreated||
            musicList.Items.Count==0)
            return;

        int first=Math.Max(
            0,musicList.TopIndex);

        int visible=
            musicList.ClientSize.Height/
            Math.Max(1,musicList.ItemHeight)+2;

        int end=Math.Min(
            Math.Min(
                musicList.Items.Count,
                songs.Count),
            first+visible);

        for(int i=first;i<end;i++)
        {
            if(string.Equals(
                songs[i].Path,path,
                StringComparison.OrdinalIgnoreCase))
            {
                musicList.Invalidate(
                    musicList.GetItemRectangle(i));
            }
        }
    }

    
    string PlaylistTime(string path)
    {
        if(V15CommandPath(path))
            return "--";

        return PlaylistTimeOriginal15(
            path);
    }

    string PlaylistHour(int index)
    
    {
        if(index<0||
            index>=playlistHours.Length)
            return "--:--";

        return playlistHours[index]
            ?.ToString("HH:mm")??"--:--";
    }

    bool EndCommandPending()
    {
        return endAfterPlaylist&&
            songs.Count>0&&
            currentSong!=null&&
            Successor()==null;
    }

    void ToggleEndStream()
    {
        if(endAfterPlaylist)
        {
            endAfterPlaylist=false;

            notice="Cierre automatico cancelado";
        }
        else
        {
            if(songs.Count==0)
            {
                notice="Agrega canciones primero";
                return;
            }

            var result=MessageBox.Show(
                this,
                "Desconectar streaming cuando termine "+
                "la ultima cancion de la lista?\n"+
                "La reconexion automatica tambien "+
                "se desactivara.",
                "Programar fin de transmision",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if(result!=DialogResult.Yes)
                return;

            endAfterPlaylist=true;

            notice="FIN STREAM programado";
        }

        musicList.Invalidate();
    }

    void DrawPlaylistItem(
        object sender,DrawItemEventArgs e)
    {
        if(e.Index<0||
            e.Index>=songs.Count)
        {
            e.DrawBackground();
            return;
        }

        var song=songs[e.Index];

        bool onAir=
        object.ReferenceEquals(
            song,playlistPaintCurrent);

        bool upcoming=
        !onAir&&object.ReferenceEquals(
            song,playlistPaintNext);

        bool selected=
            (e.State&DrawItemState.Selected)!=0;

        Color background=
            e.Index%2==0
            ?Color.FromArgb(29,40,52)
            :Color.FromArgb(23,32,43);

        Color foreground=Color.White;

        Color iconColor=Color.LightSkyBlue;

        if(onAir)
        {
            background=Color.FromArgb(21,83,59);
            foreground=Color.FromArgb(125,255,184);
            iconColor=foreground;
        }
        else if(upcoming)
        {
            background=Color.FromArgb(34,64,94);
            foreground=Color.LightSkyBlue;
        }
        else if(selected)
        {
            background=Color.FromArgb(39,78,117);
        }
        else if(song.V1722Request)
        {
            background=Color.FromArgb(66,54,98);
            foreground=Color.FromArgb(255,222,135);
        }

        using(var brush=new SolidBrush(background))
        {
            e.Graphics.FillRectangle(
                brush,e.Bounds);
        }

        int x=e.Bounds.Left+9;

        int y=e.Bounds.Top+
            (e.Bounds.Height-18)/2;

        using(var pen=new Pen(iconColor,2))
        using(var brush=new SolidBrush(iconColor))
        {
            e.Graphics.DrawLine(
                pen,x+11,y+1,x+11,y+14);

            e.Graphics.DrawLine(
                pen,x+11,y+1,x+18,y+5);

            e.Graphics.FillEllipse(
                brush,x+3,y+11,9,6);
        }

        string mark=onAir?"[A] ":
            upcoming?"[B] ":"";

        int durationX=V166DurationX(e.Bounds.Width);
        int titleLeft=e.Bounds.Left+88;
        var titleBounds=new Rectangle(titleLeft,e.Bounds.Top,
            Math.Max(1,durationX-94),e.Bounds.Height);
        var durationBounds=new Rectangle(e.Bounds.Left+durationX+3,e.Bounds.Top,
            Math.Max(1,Math.Min(55,e.Bounds.Width-durationX-3)),e.Bounds.Height);

        var flags=
            TextFormatFlags.VerticalCenter|
            TextFormatFlags.SingleLine|
            TextFormatFlags.NoPrefix;

        var hourBounds=new Rectangle(
            e.Bounds.Left+30,
            e.Bounds.Top,
            52,
            e.Bounds.Height);

        TextRenderer.DrawText(
            e.Graphics,
            PlaylistHour(e.Index),
            e.Font??Font,
            hourBounds,
            Color.FromArgb(255,210,120),
            flags|
            TextFormatFlags.HorizontalCenter);

        TextRenderer.DrawText(
            e.Graphics,
            mark+
        (endAfterPlaylist&&
        e.Index==songs.Count-1
        ?"[FIN] ":"")+
        (song.V1722Request?"[PEDIDO] ":"")+V15SongTitle(song),
            e.Font??Font,
            titleBounds,
            foreground,
            flags|
            TextFormatFlags.EndEllipsis);

        TextRenderer.DrawText(
            e.Graphics,
            PlaylistTime(song.Path),
            e.Font??Font,
            durationBounds,
            foreground,
            flags|
            TextFormatFlags.Right);

        if(onAir||upcoming)
        {
            using var marker=new SolidBrush(
                onAir?Color.MediumSpringGreen:
                Color.DeepSkyBlue);

            e.Graphics.FillRectangle(
                marker,
                e.Bounds.Left,
                e.Bounds.Top,
                4,e.Bounds.Height);
        }

        if(selected)
        {
            using var border=new Pen(
                Color.FromArgb(130,190,245));

            var rect=e.Bounds;

            rect.Width=Math.Max(1,rect.Width-1);
            rect.Height=Math.Max(1,rect.Height-1);

            e.Graphics.DrawRectangle(
                border,rect);
        }

        e.DrawFocusRectangle();
    }

    void RefreshLists()
    {
        if(musicList==null||musicList.IsDisposed)return;
        bool changed=musicList.Items.Count!=songs.Count;
        if(!changed)
            for(int i=0;i<songs.Count;i++)
                if(!ReferenceEquals(musicList.Items[i],songs[i])){changed=true;break;}

        if(changed)
        {
            int selected=musicList.SelectedIndex;
            int top=musicList.Items.Count>0?musicList.TopIndex:0;
            Song selectedSong=musicList.SelectedItem as Song;
            Song topSong=top>=0&&top<musicList.Items.Count?musicList.Items[top] as Song:null;
            v166SyncingList=true;
            musicList.BeginUpdate();
            try
            {
                int shared=Math.Min(musicList.Items.Count,songs.Count);
                for(int i=0;i<shared;i++)
                    if(!ReferenceEquals(musicList.Items[i],songs[i]))musicList.Items[i]=songs[i];
                while(musicList.Items.Count>songs.Count)
                    musicList.Items.RemoveAt(musicList.Items.Count-1);
                for(int i=shared;i<songs.Count;i++)musicList.Items.Add(songs[i]);
                int index=selectedSong==null?-1:songs.IndexOf(selectedSong);
                if(index<0&&selected>=0&&songs.Count>0)index=Math.Min(selected,songs.Count-1);
                if(musicList.SelectedIndex!=index)musicList.SelectedIndex=index;
                if(songs.Count>0)
                {
                    int newTop=topSong==null?-1:songs.IndexOf(topSong);
                    if(newTop<0)newTop=Math.Clamp(top,0,songs.Count-1);
                    if(musicList.TopIndex!=newTop)musicList.TopIndex=newTop;
                }
            }
            finally {musicList.EndUpdate();v166SyncingList=false;}
            V142ShowMark();
            musicList.Invalidate();
            v166Headings?.Invalidate();
        }
        // No reconstruir la lista de publicidad si tampoco ha cambiado.
        var ads=commercials.Select(Path.GetFileNameWithoutExtension).ToArray();
        if(adList!=null&&!adList.Items.Cast<object>().Select(x=>x?.ToString()).SequenceEqual(ads))
        {
            int index=adList.SelectedIndex;
            adList.BeginUpdate();
            try
            {
                adList.Items.Clear();adList.Items.AddRange(ads);
                if(index>=0&&index<adList.Items.Count)adList.SelectedIndex=index;
            }
            finally {adList.EndUpdate();}
        }
        QueuePlaylistDurations();
        RefreshPlaylistHours();
    }

    Song Successor()=>V1746Successor();

    void StartSong(Song song,Track prepared=null)
    {
        v1747Requested=null;v1746AutoStart=false;
        if(v152Busy)
        {
            prepared?.Dispose();
            notice="Evento al aire: espera su final";
            return;
        }
        if(adRunning||song==null){prepared?.Dispose();return;}
        if(V15IsCommand(song))
        {
            prepared?.Dispose();
            V1746DiscardPreparation();
            V15ExecuteCommand(song);
            return;
        }
        prepared??=V1746TakeReady(song);
        V1746DiscardPreparation();
        Song command=null;
        bool queued=songs.Contains(song);
        var candidates=queued?V1746Policy.Order(songs,songs.IndexOf(song),!endAfterPlaylist).ToArray():new[]{song};
        lock(audio.Sync)
        {
            audio.Remove(current);audio.Remove(next);
            current=null;next=null;nextSong=null;paused=false;
            foreach(var candidate in candidates)
            {
                currentSong=candidate;
                if(!V1746Eligible(candidate))continue;
                if(V15IsCommand(candidate)){command=candidate;break;}
                Track opened=null;
                try
                {
                    if(ReferenceEquals(candidate,song)&&prepared!=null)
                    {opened=prepared;prepared=null;}
                    else opened=V1746Open(candidate.Path,StartAt(candidate.Path));
                    opened.V173Music=true;
                    V1746SetMusicGains(opened);
                    current=audio.V1746Attach(opened);
                    notice="Reproduciendo "+currentSong;
                    break;
                }
                catch(Exception ex)
                {
                    opened?.Dispose();
                    V1746Failure(candidate,ex.GetBaseException().Message);
                }
            }
            if(current==null)currentSong=null;
            else RecordSong(currentSong);
        }
        prepared?.Dispose();
        if(command!=null){V15ExecuteCommand(command);return;}
        if(current==null)notice="No hay pistas disponibles; verifica archivos y pulsa PLAY";
        RefreshLists();
    }

    async void AnalyzeSong(Song song)
    {
        if(!config.SmartTrim||song==null||V15IsCommand(song))return;

        string path=song.Path;

        if(trimCache.ContainsKey(path)||
            !analyzing.Add(path))return;

        await analyzerGate.WaitAsync();

        try
        {
            var points=await Task.Run(
                ()=>SilenceAnalysis.Scan(path));

            if(!closing)
                trimCache[path]=points;
        }
        catch
        {
            trimCache[path]=new TrimPoints();
        }
        finally
        {
            analyzing.Remove(path);
            analyzerGate.Release();
        }
    }

    double StartAt(string path)
    {
        if(config.SmartTrim&&
            trimCache.TryGetValue(path,out var points))
            return Math.Max(0,points.Start);

        return 0;
    }

    double EndAt(Track track,Song song)
    {
        if(track==null)return 0;

        if(config.SmartTrim&&song!=null&&
            trimCache.TryGetValue(
                song.Path,out var points)&&
            points.End>10)
            return Math.Min(track.Duration,points.End);

        return track.Duration;
    }

    float MusicGain(){var value=MusicGainOriginal142();return v142SepTrack!=null&&config.V142Duck?Math.Min(value,0.35f):value;}
float MusicGainOriginal142()
    {
        float normal=gain.Value/100f;

        bool automaticDuck=
            config.AutoDuck&&
            WhatsAppAudio()&&
            !waManualOverride;

        if(duck||automaticDuck||v173MicOpen)
            return Math.Min(
                normal,
                config.WaAbsolute/100f);

        return normal;
    }

    bool WhatsAppAudio()
    {
        return waPlaying||DateTime.UtcNow<waHold||
            (audio.V173Wa!=null&&Environment.TickCount64<Interlocked.Read(ref audio.V1731WaUntil));
    }

    void SetWhatsAppAudio(bool active)
    {
        if(active==waPlaying)return;

        waPlaying=active;

        if(active)
        {
            V142StopSeparator();
            waManualOverride=false;
            waHold=DateTime.UtcNow;
        }
        else
        {
            waHold=DateTime.UtcNow
                .AddMilliseconds(600);
        }
    }

    async void PollWhatsApp()
    {
        if(closing||waPollBusy||
            DateTime.UtcNow<waPollAt)
            return;

        if(waCore==null)return;

        waPollAt=DateTime.UtcNow
            .AddMilliseconds(200);

        waPollBusy=true;

        var core=waCore;

        try
        {
            bool active=false;

            if(!core.IsMuted)
            {
                string result=await core
                    .ExecuteScriptAsync(
                      "typeof window.__dsMediaState === 'function' ? window.__dsMediaState() : 0"
                    )
                    .WaitAsync(
                        TimeSpan.FromSeconds(2));

                active=result=="1";
            }

            if(!closing)
                SetWhatsAppAudio(active);
        }
        catch
        {
            if(!closing)
                SetWhatsAppAudio(false);
        }
        finally
        {
            waPollBusy=false;
        }
    }

    void LowerMusic()
    {
        duck=true;
        notice="Volumen de fondo manual";
    }

    void RestoreMusic()
    {
        duck=false;

        waManualOverride=WhatsAppAudio();

        notice="Volumen normal restaurado";
    }

    void Play()
    {
        if(adRunning) return;

        if(current==null)
        {
            if(musicList.SelectedIndex<0 && songs.Count>0)
                musicList.SelectedIndex=0;
            PlaySelected();
            return;
        }

        lock(audio.Sync)
        {
            paused=false;
            current.V1746ResetStarvation();current.Paused=false;
            if(next!=null){next.V1746ResetStarvation();next.Paused=false;}
        }
    }

    void PlaySelected()
    {
        if(adRunning||songs.Count==0) return;

        int i=musicList.SelectedIndex;
        if(i<0 || i>=songs.Count) return;
        V1746RetrySong(songs[i]);
        V1747RequestPlay(songs[i]);
    }

    void Pause()
    {
        if(v1747Requested!=null||v1746AutoStart)V1746DiscardPreparation();
        v1747Requested=null;v1746AutoStart=false;
        lock(audio.Sync)
        {
            paused=true;

            if(current!=null){current.Paused=true;current.V1746ResetStarvation();}
            if(next!=null){next.Paused=true;next.V1746ResetStarvation();}
        }
    }

    void Restart()
    {
        if(!adRunning&&currentSong!=null)
        {
            RestoreMusic();
            V1746RetrySong(currentSong);
            V1747RequestPlay(currentSong);
        }
    }

    void Skip()
    {
        if(adRunning) return;

        if(pending&&!WhatsAppAudio())
        {
            BeginAds(true);
            return;
        }

        AdvanceMusic();
    }

    
        void StopAll()
        {
            v1747Requested=null;v1746AutoStart=false;V1746DiscardPreparation();
            if(!closing){V172Disarm();Save();}
            v152Pending.Clear();

            if(v152Busy)
                V152Finish(false);
        
        lock(audio.Sync)
        {
            audio.Remove(current);
            audio.Remove(next);
            audio.Remove(ad);

            current=null;
            next=null;
            ad=null;
            currentSong=null;
            nextSong=null;

            adRunning=false;
            pending=false;
            paused=false;

            adBlock.Clear();

            foreach(var tracks in v168PadTracks.Values)
                for(int i=0;i<tracks.Length;i++)
                {
                    if(tracks[i]!=null) audio.Remove(tracks[i]);
                    tracks[i]=null;
                }
            V168RefreshPads();
        }

        RefreshLists();
    }

    void BeginMix()
    {
        if(v1747Requested!=null||V172SwitchDue()||next!=null||(pending&&!WhatsAppAudio())||
            
    
    songs.Count==0||
    fade.Value==0||
    V152BoundaryPending()||
    EndCommandPending()||
    V15IsCommand(Successor())
    ) return;

        var candidate=Successor();

        if(candidate==currentSong||candidate==null) return;

        if(!V1746Prepare(candidate))return;
        var prepared=V1746TakeReady(candidate);
        if(prepared==null)return;
        try
        {
            prepared.V173Music=true;
            V1746SetMusicGains(prepared,0);
            next=audio.V1746Attach(prepared);
            mixBegin=next.Position;
            mixSeconds=Math.Max(0.10,
                Math.Min(fade.Value,
                EndAt(current,currentSong)-current.Position));
            nextSong=candidate;

            RefreshLists();
        }
        catch(Exception ex)
        {
            V1746Failure(candidate,ex.GetBaseException().Message);
            if(next!=null)audio.Remove(next);else prepared.Dispose();
            next=null;nextSong=null;
        }
    }

    void Promote()
    {
        if(next==null) return;

        audio.Remove(current);

        current=next;
        currentSong=nextSong;
        RecordSong(currentSong);
        V1746SetMusicGains(current);

        next=null;
        nextSong=null;

        RefreshLists();
    }

    void RequestAds()
    {
        if(commercials.Count==0)
        {
            notice="Agrega cuñas primero";
            return;
        }

        if(adRunning) return;

        if(current!=null)
        {
            pending=true;
            notice="Tanda en espera: finalizará la canción";
        }
        else if(WhatsAppAudio())
        {
            pending=true;
            notice="Tanda en espera: audio de WhatsApp";
        }
        else BeginAds(false);
    }

    void BeginAds(bool resume)
    {
        if(adRunning||commercials.Count==0) return;

        v1747Requested=null;v1746AutoStart=false;V1746DiscardPreparation();
        pending=false;

        resumeAfterAds=resume;

        audio.Remove(current);
        audio.Remove(next);

        current=null;
        next=null;
        nextSong=null;

        adRunning=true;

        var block=commercials.ToList();
        v171LegacyTotal=block.Count;v171LegacyStarted=0;v171LegacyCompleted=0;

        if(shuffle.Checked)
            block=block.OrderBy(_=>Random.Shared.Next()).ToList();

        adBlock.Clear();

        foreach(string path in block)
            adBlock.Enqueue(path);

        NextAd();
    }

    void NextAd()
    {
        audio.Remove(ad);
        ad=null;

        while(adBlock.Count>0)
        {
            string path=adBlock.Dequeue();

            try
            {
                ad=audio.Add(path);
                ad.Gain=0.9f;
                v171LegacyStarted++;

                notice="Publicidad: "+
                    Path.GetFileNameWithoutExtension(path);

                return;
            }
            catch
            {
                notice="Cuña no disponible";
            }
        }

        EndAds();
    }

    void EndAds()
    {
        audio.Remove(ad);

        ad=null;

        adRunning=false;

        if(resumeAfterAds)
            AdvanceMusic();
        else
        {
            currentSong=null;
            RefreshLists();
        }

        if(v171LegacyTotal>0&&v171LegacyCompleted==v171LegacyTotal)notice="Tanda finalizada";
        else V171AdFailure("Tanda incompleta ("+v171LegacyCompleted+"/"+v171LegacyTotal+")");
    }

    void CancelAds()
    {
        pending=false;

        if(adRunning)
        {
            adBlock.Clear();
            EndAds();
        }
        else notice="Tanda pendiente cancelada";
    }

    int Minutes(DateTime time)
        => time.Hour*60+time.Minute;

    bool Due(int minute)
    {
        int start=Minutes(startTime.Value);
        int end=Minutes(endTime.Value);

        int elapsed=(minute-start+1440)%1440;
        int span=(end-start+1440)%1440;

        return elapsed<=span &&
            elapsed%(int)interval.Value==0;
    }

    
    void Schedule()
    {
        if(v152Busy||config.V152UseAds||!automatic.Checked||commercials.Count==0)
            return;
        if((current==null&&!adRunning)||paused)return;
        DateTime now=DateTime.Now;
        long key=DateTimeOffset.Now.ToUnixTimeSeconds()/60;
        if(lastMinute==key)return;
        lastMinute=key;
        if(!adRunning&&!pending&&Due(Minutes(now)))RequestAds();
    }

    DateTime? v171NextTandaCache;
    string v171NextTandaKey="";
    DateTime? V171NextTanda()
    {
        DateTime now=config.V152UseAds?V152Now():DateTime.Now;
        string key=now.ToString("yyyyMMddHHmm")+"|"+config.V152Zone+"|"+config.V152UseAds+"|"+automatic.Checked+"|"+startTime.Value.TimeOfDay+"|"+endTime.Value.TimeOfDay+"|"+interval.Value+"|"+commercials.Count;
        if(config.V152UseAds&&config.V152Ads!=null)
            key+="|"+string.Join(";",config.V152Ads.Where(g=>g!=null).Select(g=>$"{g.Id},{g.Enabled},{g.Start},{g.End},{g.Every},{g.Days},{g.Files?.Count??0}"));
        if(key==v171NextTandaKey)return v171NextTandaCache;
        v171NextTandaKey=key;
        DateTime? best=null;
        if(config.V152UseAds)
        {
            foreach(var g in config.V152Ads??new List<V152Ad>())
            {
                if(g==null||!g.Enabled||g.Files==null||g.Files.Count==0)continue;
                int from=Math.Clamp(g.Start,0,1439), until=Math.Clamp(g.End,0,1439);
                int span=(until-from+1440)%1440;
                for(int d=-1;d<=7;d++)
                {
                    DateTime day=now.Date.AddDays(d);
                    if((g.Days&(1<<(int)day.DayOfWeek))==0)continue;
                    DateTime start=day.AddMinutes(from);
                    int elapsed=Math.Max(0,(int)Math.Floor((now-start).TotalMinutes)+1);
                    int slot=g.Every<=0?0:((elapsed+g.Every-1)/g.Every)*g.Every;
                    if(slot>span)continue;
                    DateTime due=start.AddMinutes(slot);
                    if(due>now&&(!best.HasValue||due<best.Value))best=due;
                }
            }
        }
        else if(automatic.Checked&&commercials.Count>0)
        {
            DateTime minute=now.Date.AddMinutes(Minutes(now));
            for(int i=1;i<=1440;i++)if(Due(Minutes(minute.AddMinutes(i)))){best=minute.AddMinutes(i);break;}
        }
        v171NextTandaCache=best;return best;
    }

    void V171UpdateAdClock()
    {
        if(v171AdClock==null||automatic==null||startTime==null||interval==null)return;
        long tick=Environment.TickCount64;
        if(tick-v171AdClockTick<250)return;
        v171AdClockTick=tick;
        string text; Color color=Color.FromArgb(30,45,64);
        if(adRunning||(v152Busy&&!v171EventHour))
        {
            var clip=adRunning?ad:v152Track;
            double seconds=0;
            try{if(clip!=null)seconds=Math.Max(0,clip.Duration-clip.Position);}catch{}
            text="PUBLICIDAD AL AIRE "+Clock(seconds);
            color=Color.FromArgb(155,25,40);
            v171AdClock.AccessibleDescription="Tiempo restante de la cuña actual";
        }
        else if(pending||v152Pending.Any(j=>!j.Hour))
        {
            text="PUBLICIDAD PENDIENTE";
            color=tick/500%2==0?Color.FromArgb(178,32,47):Color.FromArgb(100,22,32);
        }
        else if(tick<v171AdFailureUntil)
        {
            text="ERROR PUBLICIDAD";color=Color.FromArgb(150,31,45);
            v171AdClock.AccessibleDescription=v171AdFailure;
        }
        else
        {
            var nextTime=V171NextTanda();
            DateTime now=config.V152UseAds?V152Now():DateTime.Now;
            double left=nextTime.HasValue?Math.Max(0,(nextTime.Value-now).TotalSeconds):0;
            int sec=(int)Math.Ceiling(left);
            string countdown=sec>=3600?$"{sec/3600:00}:{sec/60%60:00}:{sec%60:00}":Clock(sec);
            text=nextTime.HasValue?"PUBLICIDAD "+countdown:"PUBLICIDAD --:--";
            if(nextTime.HasValue&&sec<=Math.Clamp(config.V171AdWarningSeconds,5,120))color=tick/500%2==0?Color.FromArgb(185,35,48):Color.FromArgb(102,25,36);
            else if(nextTime.HasValue&&sec<=60)color=Color.FromArgb(133,82,20);
            v171AdClock.AccessibleDescription="Tiempo hasta la próxima tanda programada";
        }
        if(v171AdClock.Text!=text)v171AdClock.Text=text;
        if(v171AdClock.BackColor!=color)v171AdClock.BackColor=color;
    }

    string NextAdTime()
    {
        if(config.V152UseAds)
        {
            var target=V171NextTanda();
            return target.HasValue?"Proxima "+target.Value.ToString("HH:mm"):"Sin tanda programada";
        }
        if(!automatic.Checked)return "Automatico OFF";

        DateTime now=DateTime.Now;

        string key=now.ToString("yyyyMMddHHmm")+
            "|"+Minutes(startTime.Value)+
            "|"+Minutes(endTime.Value)+
            "|"+interval.Value;

        if(key==adClockKey)return adClockText;

        adClockKey=key;
        adClockText="Sin horario";

        for(int i=1;i<=1440;i++)
        {
            var time=now.AddMinutes(i);

            if(Due(Minutes(time)))
            {
                adClockText="Proxima "+time.ToString("HH:mm");
                break;
            }
        }

        return adClockText;
    }

    static T[] V168Resize<T>(T[] values)
    {
        var result=new T[V168PadCount];
        if(values!=null) Array.Copy(values,result,Math.Min(values.Length,result.Length));
        return result;
    }

    void V168InitBanks()
    {
        config.V168Banks??=new();
        config.V168Banks.RemoveAll(x=>x==null);
        if(config.V168Banks.Count==0)
            config.V168Banks.Add(new V168PadBank {Files=V168Resize(config.Pads)});
        foreach(var bank in config.V168Banks)
        {
            bank.Files=V168Resize(bank.Files);
            bank.Names=V168Resize(bank.Names);
            bank.Colors=V168Resize(bank.Colors);
            if(string.IsNullOrWhiteSpace(bank.Name)) bank.Name="Efectos";
        }
        config.V168BankIndex=Math.Clamp(config.V168BankIndex,0,config.V168Banks.Count-1);
    }

    Track[] V168Tracks(V168PadBank bank)
    {
        if(!v168PadTracks.TryGetValue(bank,out var tracks))
            v168PadTracks[bank]=tracks=new Track[V168PadCount];
        return tracks;
    }

    string V168PadName(V168PadBank bank,int n)
    {
        if(!string.IsNullOrWhiteSpace(bank.Names[n])) return bank.Names[n];
        return string.IsNullOrEmpty(bank.Files[n])?"PAD "+(n+1):Path.GetFileNameWithoutExtension(bank.Files[n]);
    }

    void V168BuildPads(Control host)
    {
        var layout=new TableLayoutPanel {Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,Margin=new Padding(0),Padding=new Padding(2),BackColor=Color.FromArgb(19,32,48)};
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute,28));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute,18));
        var bankBar=new TableLayoutPanel {Dock=DockStyle.Fill,ColumnCount=3,RowCount=1,Margin=new Padding(0)};
        bankBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        bankBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,28));
        bankBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,28));
        v168BankPicker=new ComboBox {Dock=DockStyle.Fill,DropDownStyle=ComboBoxStyle.DropDownList,Font=new Font("Segoe UI",8),BackColor=Color.FromArgb(34,53,75),ForeColor=Color.White,Margin=new Padding(1)};
        bankBar.Controls.Add(v168BankPicker,0,0);
        var plus=Btn(bankBar,"+",V168AddBank,green,26);
        plus.Dock=DockStyle.Fill;plus.Margin=new Padding(1);bankBar.SetCellPosition(plus,new TableLayoutPanelCellPosition(1,0));
        layout.Controls.Add(bankBar,0,0);
        var rename=Btn(bankBar,"✎",V168RenameBank,blue,26);
        rename.Dock=DockStyle.Fill;rename.Margin=new Padding(1);rename.Font=new Font("Segoe UI Symbol",9);bankBar.SetCellPosition(rename,new TableLayoutPanelCellPosition(2,0));
        v165PadTips=new ToolTip {ShowAlways=true,AutoPopDelay=10000};
        v165PadTips.SetToolTip(plus,"Crear banco de 20 efectos");
        v165PadTips.SetToolTip(rename,"Renombrar banco de efectos");
        FormClosed+=(_,_)=>v165PadTips.Dispose();
        var scroll=new Panel {Dock=DockStyle.Fill,AutoScroll=true,Margin=new Padding(0)};
        var grid=new TableLayoutPanel {Dock=DockStyle.Top,ColumnCount=2,RowCount=10,GrowStyle=TableLayoutPanelGrowStyle.FixedSize,Margin=new Padding(0),Padding=new Padding(0)};
        for(int i=0;i<2;i++)grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
        for(int i=0;i<10;i++)grid.RowStyles.Add(new RowStyle(SizeType.Percent,10));
        for(int i=0;i<V168PadCount;i++)
        {
            int n=i;
            var b=Btn(grid,"PAD "+(i+1),()=>LaunchPad(n),blue);
            b.Dock=DockStyle.Fill;b.Margin=new Padding(2);b.Padding=new Padding(1);b.Font=new Font("Segoe UI",8,FontStyle.Bold);b.AutoEllipsis=true;b.TextAlign=ContentAlignment.MiddleCenter;
            grid.SetCellPosition(b,new TableLayoutPanelCellPosition(i%2,i/2));
            padButtons[i]=b;
            var menu=new ContextMenuStrip();
            menu.Items.Add("Cargar o cambiar audio",null,(_,_)=>AssignPad(n));
            menu.Items.Add("Preescuchar efecto",null,(_,_)=>{var path=V168Bank.Files[n];if(!string.IsNullOrWhiteSpace(path))V155Preview(path);});
            menu.Items.Add("Detener preescucha",null,(_,_)=>V15StopPre());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Editar nombre",null,(_,_)=>{
                var bank=V168Bank;var name=V168AskName("Nombre del efecto",V168PadName(bank,n),true);
                if(name!=null){bank.Names[n]=name;UpdatePad(n);Save();}
            });
            menu.Items.Add("Cambiar color",null,(_,_)=>{
                using var dialog=new ColorDialog {Color=b.BackColor,FullOpen=true};
                if(dialog.ShowDialog(this)==DialogResult.OK){V168Bank.Colors[n]=dialog.Color.ToArgb();UpdatePad(n);Save();}
            });
            menu.Items.Add("Restablecer color",null,(_,_)=>{V168Bank.Colors[n]=0;UpdatePad(n);Save();});
            menu.Items.Add("Quitar efecto",null,(_,_)=>{
                if(MessageBox.Show(this,"Quitar este efecto del banco? No se borra el archivo.","Efectos",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
                var bank=V168Bank;
                lock(audio.Sync){var tracks=V168Tracks(bank);if(tracks[n]!=null){audio.Remove(tracks[n]);tracks[n]=null;}}
                bank.Files[n]=null;bank.Names[n]=null;UpdatePad(n);Save();
            });
            b.ContextMenuStrip=menu;
            FormClosed+=(_,_)=>menu.Dispose();
        }
        scroll.Controls.Add(grid);
        void Fit(){int height=Math.Clamp(scroll.ClientSize.Height,280,380);if(grid.Height!=height)grid.Height=height;}
        scroll.SizeChanged+=(_,_)=>Fit();Fit();
        layout.Controls.Add(scroll,0,1);
        var hint=LabelFor("Clic derecho: opciones",7);hint.AutoSize=false;hint.Dock=DockStyle.Fill;hint.TextAlign=ContentAlignment.MiddleCenter;hint.AutoEllipsis=true;layout.Controls.Add(hint,0,2);
        host.Controls.Add(layout);
        V168ReloadBankPicker();
        v168BankPicker.SelectedIndexChanged+=(_,_)=>{
            if(v168LoadingBanks||v168BankPicker.SelectedIndex<0)return;
            config.V168BankIndex=v168BankPicker.SelectedIndex;V168RefreshPads();Save();
        };
        V168RefreshPads();
    }

    bool v168LoadingBanks;
    void V168ReloadBankPicker()
    {
        v168LoadingBanks=true;
        try{v168BankPicker.Items.Clear();foreach(var bank in config.V168Banks)v168BankPicker.Items.Add(bank.Name);v168BankPicker.SelectedIndex=config.V168BankIndex;}
        finally{v168LoadingBanks=false;}
    }
    void V168AddBank()
    {
        string name=V168AskName("Nuevo banco de efectos","Efectos "+(config.V168Banks.Count+1));if(name==null)return;
        config.V168Banks.Add(new V168PadBank {Name=name});config.V168BankIndex=config.V168Banks.Count-1;V168ReloadBankPicker();V168RefreshPads();Save();
    }
    void V168RenameBank()
    {
        var bank=V168Bank;string name=V168AskName("Nombre del banco",bank.Name);if(name==null)return;
        bank.Name=name;V168ReloadBankPicker();Save();
    }
    void V168RefreshPads(){for(int i=0;i<V168PadCount;i++)if(padButtons[i]!=null)UpdatePad(i);}

    void AssignPad(int n)
    {
        var bank=V168Bank;var files=Pick(false);if(files.Length==0)return;
        lock(audio.Sync){var tracks=V168Tracks(bank);if(tracks[n]!=null){audio.Remove(tracks[n]);tracks[n]=null;}}
        bank.Files[n]=files[0];UpdatePad(n);Save();
    }
    void UpdatePad(int n)
    {
        var bank=V168Bank;var b=padButtons[n];if(b==null)return;
        var tracks=V168Tracks(bank);
        var name=V168PadName(bank,n);
        var colors=new[]{blue,green,red,Color.FromArgb(99,67,136)};
        var color=bank.Colors[n]==0?colors[n%4]:Color.FromArgb(bank.Colors[n]);
        b.Text=(tracks[n]!=null?"STOP | ":"")+name;
        b.BackColor=tracks[n]!=null?Color.FromArgb(164,75,35):color;
        b.ForeColor=b.BackColor.GetBrightness()>.65f?Color.Black:Color.White;
        v165PadTips?.SetToolTip(b,name+"\n"+(bank.Files[n]??"")+"\nClic derecho: opciones");
    }
    void LaunchPad(int n){V168LaunchPad(V168Bank,n);}
    void V168LaunchPad(V168PadBank bank,int n)
    {
        if(string.IsNullOrEmpty(bank.Files[n])){if(ReferenceEquals(bank,V168Bank))AssignPad(n);return;}
        var tracks=V168Tracks(bank);
        if(tracks[n]==null&&!File.Exists(bank.Files[n])){MessageBox.Show(this,"No se encuentra el archivo del efecto.","Efectos");return;}
        lock(audio.Sync)
        {
            if(tracks[n]!=null){audio.Remove(tracks[n]);tracks[n]=null;}
            else
            {
                tracks[n]=audio.Add(bank.Files[n]);tracks[n].Gain=0.65f;
            }
            if(ReferenceEquals(bank,V168Bank))UpdatePad(n);
        }
    }

    void DisconnectRadio()
    {
        if(v1746AutoStart){v1746AutoStart=false;V1746DiscardPreparation();}
        v152Pending.Clear();

        if(v152Busy)
            V152Finish(false);
    
        reconnectWanted=false;
        retryCount=0;
        radio.Stop();

        streamDevice?.Dispose();
        streamDevice=null;
    }

    
    void StartRadio()
    {
        V15StopPre();
    
        StopProbe();

        radio.Stop();

        streamDevice?.Dispose();
        streamDevice=null;

        if(sourceCombo.SelectedItem
            is not AudioChoice selected)
            throw new Exception(
                "Selecciona una fuente de transmision");

        try
        {
            if(V173Mode())V173PrepareWa();
            if(!selected.Internal)
            {
                using var en=
                    new MMDeviceEnumerator();

                streamDevice=
                    en.GetDevice(selected.Id);
            }

            radio.Start(
                streamDevice,host.Text,
                (int)port.Value,mount.Text,
                user.Text,password.Text,
                selected.Loopback,
                selected.Internal?audio:null,
        BuildAirFilters(),V1748ReadEncoder());

            reconnectAt=
                DateTime.UtcNow.AddSeconds(15);

            stableSince=DateTime.UtcNow;
        }
        catch
        {
            streamDevice?.Dispose();
            streamDevice=null;
            throw;
        }
    }

    void Connect()
    {
        if(radio.Active)return;

        if(!V162SaveServer(false))return;

        retryCount=0;
        reconnectWanted=false;

        try
        {
            StartRadio();
            reconnectWanted=true;
        }
        catch(Exception e)
        {
            notice="No se pudo iniciar la transmision";

            MessageBox.Show(
                this,e.Message,
                "Revisa FFmpeg y servidor");
            return;
        }
        V1746ArmOnConnect();
    }

    void CheckReconnect()
    {
        if(!reconnectWanted||
            !config.AutoReconnect)return;

        DateTime now=DateTime.UtcNow;

        if(radio.Active)
        {
            if(now-stableSince>
                TimeSpan.FromSeconds(60))
                retryCount=0;

            reconnectAt=now.AddSeconds(15);
            return;
        }

        if(now<reconnectAt)return;

        if(retryCount>=5)
        {
            reconnectWanted=false;
            notice="Sin conexion: revisa el servidor";
            return;
        }

        retryCount++;

        try
        {
            StartRadio();

            notice="Reconectando "+retryCount+"/5";
        }
        catch
        {
            reconnectAt=now.AddSeconds(20);

            notice="Reintento "+retryCount+"/5 fallido";
        }
    }

    string Clock(double seconds)
        => TimeSpan.FromSeconds(
            Math.Max(0,seconds)).ToString(@"mm\:ss");

    void UpdateDeckMeters()
    {
        Track a=v152Busy?v152Track:adRunning?ad:current;

        double total=(adRunning||v152Busy)
            ?a?.Duration??0
            :EndAt(current,currentSong);

        double position=a?.Position??0;

        progressA.Value=total>0
            ?Math.Clamp((int)(position/total*1000),0,1000)
            :0;

        remainingLabel.Text=
            "Restan "+Clock(
                Math.Max(0,total-position));

        progressB.Value=next!=null&&next.Duration>0
            ?Math.Clamp(
                (int)(next.Position/next.Duration*1000),
                0,1000)
            :0;

        clockLabel.Text=DateTime.Now.ToString("HH:mm:ss");
        V164UpdateWaves();
        V171UpdateAdClock();
    }

    

    static bool V142AudioFile(string path)
    {
        string ext=Path.GetExtension(path)
            .ToLowerInvariant();

        return ext==".mp3"||ext==".wav"||
            ext==".m4a"||ext==".aac"||
            ext==".flac"||ext==".ogg"||
            ext==".opus"||ext==".wma"||
            ext==".aiff"||ext==".aif";
    }

    void BuildAutomation142(TabPage page)
    {
        config.V142Marks??=new();

        var p=Flow();

        p.FlowDirection=
            FlowDirection.TopDown;

        p.WrapContents=false;
        p.AutoScroll=true;

        page.Controls.Add(p);

        var heading=LabelFor(
            "AUTOMATIZACION RADIAL",14);

        heading.ForeColor=gold;
        p.Controls.Add(heading);

        var enabled=new CheckBox
        {
            Text="Separadores automaticos",
            Checked=config.V142Separators,
            ForeColor=Color.White,
            Width=320
        };

        p.Controls.Add(enabled);

        v142FolderLabel=LabelFor(
            string.IsNullOrEmpty(
                config.V142Folder)
            ?"Sin carpeta de separadores"
            :config.V142Folder);

        v142FolderLabel.MaximumSize=
            new Size(320,0);

        p.Controls.Add(v142FolderLabel);

        Btn(p,"CARPETA SEPARADORES",()=>{
            using var dlg=
                new FolderBrowserDialog();

            if(Directory.Exists(
                config.V142Folder))
            {
                dlg.SelectedPath=
                    config.V142Folder;
            }

            if(dlg.ShowDialog()!=DialogResult.OK)
                return;

            config.V142Folder=dlg.SelectedPath;

            Save();

            _=V142ScanFolder();

        },blue,285);

        p.Controls.Add(LabelFor(
            "Separador cada N canciones"));

        var every=new NumericUpDown
        {
            Minimum=1,
            Maximum=100,
            Value=Math.Clamp(
                config.V142Every,1,100),
            Width=110
        };

        p.Controls.Add(every);

        p.Controls.Add(LabelFor(
            "PISADORES EXCLUSIVOS POR CARPETA MUSICAL",13));

        var padRulesList=new ListBox
        {
            Width=330,
            Height=92,
            BackColor=Color.FromArgb(35,35,35),
            ForeColor=Color.White
        };
        config.V1750PadFolderRules??=new();
        void RefreshPadRules()
        {
            padRulesList.Items.Clear();
            foreach(var rule in config.V1750PadFolderRules)
                padRulesList.Items.Add(
                    Path.GetFileName(
                        Path.TrimEndingDirectorySeparator(rule.MusicFolder))+
                    "  →  "+
                    Path.GetFileName(
                        Path.TrimEndingDirectorySeparator(rule.PadsFolder)));
        }
        RefreshPadRules();
        p.Controls.Add(padRulesList);

        Btn(p,"ASIGNAR PISADORES A CARPETA",()=>{
            using var musicDlg=new FolderBrowserDialog
            {
                Description="Selecciona la carpeta musical que tendrá pisadores propios"
            };
            if(musicDlg.ShowDialog()!=DialogResult.OK)return;

            using var padsDlg=new FolderBrowserDialog
            {
                Description="Selecciona la carpeta de pisadores exclusivos"
            };
            if(padsDlg.ShowDialog()!=DialogResult.OK)return;

            string musicPath=Path.GetFullPath(musicDlg.SelectedPath);
            string padsPath=Path.GetFullPath(padsDlg.SelectedPath);
            config.V1750PadFolderRules??=new();
            config.V1750PadFolderRules.RemoveAll(x=>
                string.Equals(
                    Path.TrimEndingDirectorySeparator(x.MusicFolder),
                    Path.TrimEndingDirectorySeparator(musicPath),
                    StringComparison.OrdinalIgnoreCase));
            config.V1750PadFolderRules.Add(new V1750PadFolderRule
            {
                MusicFolder=musicPath,
                PadsFolder=padsPath
            });
            RefreshPadRules();
            Save();
            v142AutoStatus.Text="Carpeta musical vinculada a sus pisadores exclusivos";
        },green,330);

        Btn(p,"QUITAR ASIGNACION SELECCIONADA",()=>{
            int selected=padRulesList.SelectedIndex;
            if(selected<0||selected>=config.V1750PadFolderRules.Count)return;
            config.V1750PadFolderRules.RemoveAt(selected);
            RefreshPadRules();
            Save();
            v142AutoStatus.Text="Asignacion eliminada; se usaran pisadores generales";
        },blue,330);

        p.Controls.Add(LabelFor(
            "CANTIDAD OBJETIVO DE PISADORES POR CANCION"));

        var padsPerSong=new NumericUpDown
        {
            Minimum=1,
            Maximum=3,
            Value=Math.Clamp(config.V1750PadsPerSong,1,3),
            Width=110
        };
        p.Controls.Add(padsPerSong);

        var shuffle=new CheckBox
        {
            Text="Seleccion aleatoria",
            Checked=config.V142Shuffle,
            ForeColor=Color.White,
            Width=320
        };

        p.Controls.Add(shuffle);

        var ducking=new CheckBox
        {
            Text="Bajar musica al 35% durante separador",
            Checked=config.V142Duck,
            Enabled=true,
            ForeColor=Color.White,
            Width=330
        };

        p.Controls.Add(ducking);

        var intro=new CheckBox
        {
            Text="Auto Intro: usar marcas de introduccion",
            Checked=config.V142AutoIntro,
            ForeColor=Color.White,
            Width=330
        };

        p.Controls.Add(intro);

        v142AutoStatus=LabelFor(
            "Separadores preparados");

        v142AutoStatus.ForeColor=
            Color.LightGreen;

        v142AutoStatus.MaximumSize=
            new Size(330,0);

        p.Controls.Add(v142AutoStatus);

        Btn(p,"EMITIR SEPARADOR AHORA",()=>{
            V142PlaySeparator(false);
        },green,285);

        Btn(p,"RECARGAR SEPARADORES",()=>{
            _=V142ScanFolder();
        },blue,285);

        p.Controls.Add(LabelFor(
            "MARCA DE INTRODUCCION",13));

        v142MarkLabel=LabelFor(
            "Selecciona una cancion de la lista");

        v142MarkLabel.MaximumSize=
            new Size(330,0);

        p.Controls.Add(v142MarkLabel);

        p.Controls.Add(LabelFor(
            "Segundos instrumentales antes de la voz"));

        v142IntroNumber=new NumericUpDown
        {
            Minimum=0,
            Maximum=90,
            Value=0,
            Width=110
        };

        p.Controls.Add(v142IntroNumber);

        Btn(p,"GUARDAR MARCA INTRO",()=>{
            int i=musicList.SelectedIndex;

            if(i<0||i>=songs.Count)
                return;

            config.V142Marks[songs[i].Path]=
                (int)v142IntroNumber.Value;

            Save();

            v142AutoStatus.Text=
                "Introduccion guardada";

        },green,285);

        p.Controls.Add(LabelFor(
            "PROGRAMACION MUSICAL",13));

        Btn(p,"GUARDAR LISTA M3U8",
            V142SavePlaylist,blue,285);

        Btn(p,"CARGAR LISTA M3U8",
            V142LoadPlaylist,green,285);

        var follow=new CheckBox
        {
            Text="Seguir cancion actual",
            Checked=config.V142Follow,
            ForeColor=Color.White,
            Width=320
        };

        p.Controls.Add(follow);

        void Changed()
        {
            if(!v1722UpdatingPads)config.V142Separators=
                enabled.Checked;

            config.V142Every=(int)every.Value;
            config.V1750PadsPerSong=(int)padsPerSong.Value;

            config.V142Shuffle=shuffle.Checked;

            config.V142Duck=ducking.Checked;

            config.V142AutoIntro=intro.Checked;

            config.V142Follow=follow.Checked;

            if(!enabled.Checked)
            {
                v142Count=0;
                if(v1722SepAutomatic)V142StopSeparator();
            }
            V1722QuickState();
            Save();
        }

        v1722PadsSetting=enabled;
        enabled.CheckedChanged+=(_,_)=>{if(!v1722UpdatingPads)Changed();};
        every.ValueChanged+=(_,_)=>Changed();
        shuffle.CheckedChanged+=(_,_)=>Changed();
        ducking.CheckedChanged+=(_,_)=>Changed();
        intro.CheckedChanged+=(_,_)=>Changed();
        follow.CheckedChanged+=(_,_)=>Changed();

        V142ShowMark();
    }

    void V142ShowMark()
    {
        if(v142MarkLabel==null||
            v142IntroNumber==null||
            musicList==null)
            return;

        int i=musicList.SelectedIndex;

        if(i<0||i>=songs.Count)
        {
            v142MarkLabel.Text=
                "Selecciona una cancion";

            return;
        }

        var song=songs[i];

        v142MarkLabel.Text=song.ToString();

        config.V142Marks??=new();

        int seconds=0;

        config.V142Marks.TryGetValue(
            song.Path,out seconds);

        v142IntroNumber.Value=
            Math.Clamp(seconds,0,90);
    }

    async Task V142ScanFolder()
    {
        int version=Interlocked.Increment(
            ref v142ScanVersion);

        string folder=config.V142Folder;

        v142Files=new();

        if(v142FolderLabel!=null)
            v142FolderLabel.Text=folder;

        if(!Directory.Exists(folder))
        {
            if(v142AutoStatus!=null)
                v142AutoStatus.Text=
                    "Selecciona una carpeta";

            return;
        }

        if(v142AutoStatus!=null)
            v142AutoStatus.Text=
                "Leyendo separadores...";

        try
        {
            var found=await Task.Run(()=>{
                var result=
                    new List<(string Path,double Seconds)>();

                foreach(string path in
                    Directory.EnumerateFiles(folder)
                    .Where(V142AudioFile)
                    .Take(250))
                {
                    if(version!=Volatile.Read(
                        ref v142ScanVersion))
                        break;

                    double duration=
                        ReadPlaylistDuration(path);

                    result.Add((path,duration));
                }

                return result;
            });

            if(closing||
                version!=v142ScanVersion)
                return;

            v142Files=found;

            v142Sequence=0;

            v142AutoStatus.Text=
                found.Count+
                " separadores disponibles";
        }
        catch(Exception ex)
        {
            if(!closing&&
                version==v142ScanVersion)
            {
                v142AutoStatus.Text=
                    "Error: "+ex.Message;
            }
        }
    }

    static bool V142Arguments(
        System.Reflection.ParameterInfo[] parameters,
        object first,
        out object[] args)
    {
        args=new object[parameters.Length];

        if(parameters.Length==0||
            !parameters[0].ParameterType
                .IsInstanceOfType(first))
            return false;

        args[0]=first;

        for(int i=1;i<parameters.Length;i++)
        {
            var item=parameters[i];

            if(item.ParameterType==typeof(float))
                args[i]=1f;
            else if(item.ParameterType==typeof(double))
                args[i]=1d;
            else if(item.HasDefaultValue)
                args[i]=item.DefaultValue;
            else
                return false;
        }

        return true;
    }

    Track V142CreateSeparator(string path)
    {
        var flags=
            System.Reflection.BindingFlags.Instance|
            System.Reflection.BindingFlags.Public|
            System.Reflection.BindingFlags.NonPublic;

        var methods=audio.GetType()
            .GetMethods(flags)
            .Where(m=>
                m.Name=="Add"||
                m.Name=="AddTrack"||
                m.Name=="Play")
            .ToArray();

        foreach(var method in methods)
        {
            if(!typeof(Track).IsAssignableFrom(
                method.ReturnType))
                continue;

            if(!V142Arguments(
                method.GetParameters(),
                path,out var args))
                continue;

            var track=method.Invoke(
                audio,args) as Track;

            if(track!=null)
                return track;
        }

        foreach(var method in methods)
        {
            var parameters=
                method.GetParameters();

            if(parameters.Length==0||
                parameters[0].ParameterType!=
                    typeof(Track))
                continue;

            foreach(var ctor in
                typeof(Track).GetConstructors(flags))
            {
                if(!V142Arguments(
                    ctor.GetParameters(),
                    path,out var constructorArgs))
                    continue;

                var track=(Track)ctor.Invoke(
                    constructorArgs);

                if(!V142Arguments(
                    parameters,track,
                    out var addArgs))
                {
                    if((object)track is IDisposable d)
                        d.Dispose();

                    continue;
                }

                track.Gain=1f;
                track.ActualGain=1f;

                method.Invoke(audio,addArgs);

                return track;
            }
        }

        throw new InvalidOperationException(
            "Motor de pisadores no reconocido");
    }

    
    bool V142PlaySeparator(bool useIntro,bool automatic=false)
    {
        if(v152Busy||WhatsAppAudio()||v173MicOpen)return false;
    
        if(current==null||paused||
            adRunning||v142SepTrack!=null)
            return false;

        if(v142Files.Count==0)
        {
            v142AutoStatus.Text=
                "No hay pisadores generales disponibles";

            return false;
        }

        double available=double.MaxValue;

        if(useIntro)
        {
            if(currentSong==null||
                config.V142Marks==null||
                !config.V142Marks.TryGetValue(
                    currentSong.Path,
                    out int mark)||
                mark<=0)
            {
                v142AutoStatus.Text=
                    "Auto Intro: esperando marca";

                return false;
            }

            double position=
                TrackSeconds(current,"Position");

            if(position<0||
                !double.IsFinite(position))
                return false;

            available=mark-position-0.5;
        }

        // 1.7.5.0 Fase 1: una carpeta musical asignada usa
        // exclusivamente su carpeta de pisadores; si no hay regla,
        // se conserva la carpeta general V142Folder.
        List<(string Path,double Seconds)> sourceFiles=v142Files;
        if(currentSong!=null)
        {
            string songPath="";
            try{songPath=Path.GetFullPath(currentSong.Path);}catch{}
            var matchingRule=(config.V1750PadFolderRules??new())
                .Where(rule=>
                !string.IsNullOrWhiteSpace(rule.MusicFolder)&&
                !string.IsNullOrWhiteSpace(rule.PadsFolder)&&
                Directory.Exists(rule.MusicFolder)&&
                Directory.Exists(rule.PadsFolder))
                .Select(rule=>new
                {
                    Rule=rule,
                    Root=Path.TrimEndingDirectorySeparator(
                        Path.GetFullPath(rule.MusicFolder))
                })
                .Where(x=>
                    songPath.Equals(x.Root,StringComparison.OrdinalIgnoreCase)||
                    songPath.StartsWith(
                        x.Root+Path.DirectorySeparatorChar,
                        StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x=>x.Root.Length)
                .FirstOrDefault();

            if(matchingRule!=null)
            {
                try
                {
                    sourceFiles=Directory.EnumerateFiles(
                        matchingRule.Rule.PadsFolder)
                        .Where(V142AudioFile)
                        .Take(250)
                        .Select(path=>(Path:path,Seconds:ReadPlaylistDuration(path)))
                        .ToList();
                }
                catch
                {
                    sourceFiles=new();
                }
            }
        }

        var candidates=sourceFiles
            .Where(f=>
                !useIntro||
                (f.Seconds>0&&
                 f.Seconds<=available))
            .ToList();

        if(candidates.Count==0)
        {
            v142AutoStatus.Text=
                "Separador no cabe en el intro";

            return false;
        }

        if(candidates.Count>1&&
            config.V142Shuffle)
        {
            candidates.RemoveAll(f=>
                string.Equals(
                    f.Path,v142LastSeparator,
                    StringComparison.OrdinalIgnoreCase));
        }

        int index=config.V142Shuffle
            ?Random.Shared.Next(candidates.Count)
            :v142Sequence%candidates.Count;

        var selected=candidates[index];

        try
        {
            
    lock(audio.Sync)
    {
        v142SepTrack=
            V142CreateSeparator(
                selected.Path);

        v142SepTrack.Gain=
            Math.Clamp(
                config.V15SeparatorVolume,
                0,100)/100f;

        v142SepTrack.ActualGain=
            v142SepTrack.Gain;
    }
    

            v1722SepAutomatic=automatic;
            v142LastSeparator=selected.Path;

            v142Sequence=
                (v142Sequence+1)%100000;

            v142AutoStatus.Text=
                "AL AIRE: "+
                Path.GetFileNameWithoutExtension(
                    selected.Path);

            return true;
        }
        catch(Exception ex)
        {
            v142AutoStatus.Text=
                ex.GetBaseException().Message;

            return false;
        }
    }

    void V142StopSeparator()
    {
        var track=v142SepTrack;

        v142SepTrack=null;v1722SepAutomatic=false;

        if(track==null)return;

        try{audio.Remove(track);}catch{}

        if(v142AutoStatus!=null)
            v142AutoStatus.Text=
                "Separador finalizado";
    }

    void V142AutomationTick()
    {
        if(v142SepTrack!=null&&
            (v142SepTrack.Ended||(!config.V142Separators&&v1722SepAutomatic)||WhatsAppAudio()||v173MicOpen||v152Busy||
             current==null||
             paused||adRunning))
        {
            V142StopSeparator();
        }

        if(adRunning||paused||v152Busy||WhatsAppAudio()||v173MicOpen)
        {
            v142LastTrack=current;
            return;
        }

        if(current==null)
        {
            v142LastTrack=null;
            v142Count=0;
            return;
        }

        if(object.ReferenceEquals(
            current,v142LastTrack))
            return;

        bool first=v142LastTrack==null;

        v142LastTrack=current;

        V142FollowSong();

        if(!config.V142Separators)
        {
            v142Count=0;
            return;
        }

        if(first)return;

        int every=Math.Clamp(
            config.V142Every,1,100);

        v142Count=Math.Min(
            every,v142Count+1);

        if(v142Count>=every)
        {
            if(V142PlaySeparator(
                config.V142AutoIntro,true))
                v142Count=0;
        }
        else
        {
            v142AutoStatus.Text=
                "Proximo separador en "+
                (every-v142Count)+
                " canciones";
        }
    }

    void V142FollowSong()
    {
        if(!config.V142Follow||
            musicList==null||
            currentSong==null||
            playlistDragIndex>=0||
            Environment.TickCount64-
                v142LastInteraction<15000)
            return;

        int index=songs.IndexOf(currentSong);

        if(index<0||
            index>=musicList.Items.Count)
            return;

        int top=musicList.TopIndex;

        int visible=Math.Max(1,
            musicList.ClientSize.Height/
            Math.Max(1,musicList.ItemHeight));

        if(index<top||index>=top+visible)
            musicList.TopIndex=index;
    }

    void V142SavePlaylist()
    {
        using var dlg=new SaveFileDialog
        {
            Filter="Lista musical (*.m3u8)|*.m3u8",
            FileName="Diciembre Stereo.m3u8",
            DefaultExt="m3u8"
        };

        if(dlg.ShowDialog()!=DialogResult.OK)
            return;

        try
        {
            var lines=new List<string>
            {
                "#EXTM3U"
            };

            lines.AddRange(
                songs.Select(song=>song.Path));

            File.WriteAllLines(
                dlg.FileName,lines,
                new System.Text.UTF8Encoding(false));

            notice="Lista musical guardada";
        }
        catch(Exception ex)
        {
            MessageBox.Show(this,ex.Message);
        }
    }

    void V142LoadPlaylist()
    {
        using var dlg=new OpenFileDialog
        {
            Filter="Listas musicales (*.m3u8;*.m3u)|*.m3u8;*.m3u"
        };

        if(dlg.ShowDialog()!=DialogResult.OK)
            return;

        try
        {
            string directory=
                Path.GetDirectoryName(
                    dlg.FileName);

            var paths=new List<string>();

            foreach(string line in
                File.ReadAllLines(dlg.FileName))
            {
                string path=line.Trim();

                if(path.Length==0||
                    path.StartsWith("#"))
                    continue;

                
    if(V15CommandPath(path))
    {
        paths.Add(path);
        continue;
    }

    if(!Path.IsPathRooted(path))
    
                    path=Path.Combine(
                        directory,path);

                if(File.Exists(path)&&
                    V142AudioFile(path))
                    paths.Add(path);
            }

            if(paths.Count==0)
            {
                notice="Lista sin archivos disponibles";
                return;
            }

            var answer=MessageBox.Show(
                this,
                "Reemplazar la programacion actual?\n"+
                "La cancion que suena continuara.\n"+
                "Se cancelara FIN STREAM.",
                "Cargar lista musical",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if(answer!=DialogResult.Yes)
                return;

            lock(audio.Sync)
            {
                endAfterPlaylist=false;

                songs.Clear();

                foreach(string path in paths)
                    songs.Add(new Song(path));
            }

            RefreshLists();

            Save();

            notice=paths.Count+
                " canciones cargadas";
        }
        catch(Exception ex)
        {
            MessageBox.Show(this,ex.Message);
        }
    }

    void V142UpdateStats()
    {
        if(v142Stats==null)return;

        long now=Environment.TickCount64;

        if(now-v142LastStats<(config.V1743Cabina?10000:5000))
            return;

        v142LastStats=now;

        double cpu=0;
        long ram=0;

        using(var proc=Process.GetCurrentProcess())
        {
            double seconds=
                proc.TotalProcessorTime.TotalSeconds;

            if(v142CpuAt>0&&now>v142CpuAt)
            {
                cpu=100*
                    (seconds-v142CpuSeconds)/
                    ((now-v142CpuAt)/1000.0)/
                    Math.Max(
                        1,Environment.ProcessorCount);
            }

            v142CpuSeconds=seconds;
            v142CpuAt=now;

            ram=proc.WorkingSet64/1048576;
        }

        double total=0;

        int unknown=0;

        foreach(var song in songs)
        {
            double duration=
                CachedDuration(song.Path);

            if(duration>0)
                total+=duration;
            else
                unknown++;
        }

        var span=TimeSpan.FromSeconds(
            Math.Min(total,315360000));

        string length=
            ((long)span.TotalHours).ToString("00")+
            ":"+span.Minutes.ToString("00")+
            ":"+span.Seconds.ToString("00");

        if(unknown>0)length+="+";

        string ending="--:--";

        if(songs.Count>0&&
            playlistHours.Length==songs.Count&&
            playlistHours[songs.Count-1].HasValue)
        {
            double duration=CachedDuration(
                songs[songs.Count-1].Path);

            if(duration>0)
            {
                ending=playlistHours[songs.Count-1]
                    .Value.AddSeconds(duration)
                    .ToString("HH:mm");
            }
        }

        string text=
            songs.Count+" pistas | "+
            length+" | Fin "+ending+
            " | CPU "+Math.Clamp(cpu,0,100)
                .ToString("0.0")+"%"+
            " | RAM "+ram+" MB";

        if(v142Stats.Text!=text)
            v142Stats.Text=text;
    }

    void V142Style()
    {
        var icons=new Dictionary<string,string>
        {
            {"PLAY","▶ PLAY"},
            {"PAUSA","Ⅱ PAUSA"},
            {"STOP","■ STOP"},
            {"SIGUIENTE","» SIGUIENTE"},
            {"LIMPIAR LISTA","× LIMPIAR LISTA"},
            {"FIN STREAM","■ FIN STREAM"},
            {"+ CANCIONES","+ CANCIONES"}
        };

        void StyleControls(Control parent)
        {
            foreach(Control control in
                parent.Controls)
            {
                if(control is Button button&&
                    icons.TryGetValue(
                        button.Text,out string text))
                {
                    button.FlatStyle=FlatStyle.Flat;

                    button.FlatAppearance.BorderSize=0;

                    if(TextRenderer.MeasureText(
                        text,button.Font).Width+10
                        <=button.ClientSize.Width)
                        button.Text=text;
                }

                if(control.HasChildren)
                    StyleControls(control);
            }
        }

        StyleControls(this);

        if(clockLabel!=null)
        {
            clockLabel.ForeColor=
                Color.FromArgb(255,200,100);

            if(clockLabel.Height>=30)
            {
                clockLabel.Font=new Font(
                    "Consolas",20,
                    FontStyle.Bold);
            }
        }
    }

    

    FlowLayoutPanel V152Panel(TabPage page)
    {
        var panel=Flow();

        panel.FlowDirection=
            FlowDirection.TopDown;

        panel.WrapContents=false;

        panel.AutoScroll=true;

        page.Controls.Add(panel);

        return panel;
    }

    NumericUpDown V152Number(
        Control parent,int min,int max,int value)
    {
        var n=new NumericUpDown
        {
            Minimum=min,
            Maximum=max,

            Value=Math.Clamp(
                value,min,max),

            Width=110,

            ForeColor=Color.Black,

            BackColor=Color.White
        };

        parent.Controls.Add(n);

        return n;
    }

    CheckBox V152Check(
        Control parent,string text,bool value)
    {
        var check=new CheckBox
        {
            Text=text,

            Checked=value,

            ForeColor=Color.White,

            Width=330,

            Height=27
        };

        parent.Controls.Add(check);

        return check;
    }

    string V152ChooseFolder(string previous)
    {
        using var dlg=
            new FolderBrowserDialog();

        if(Directory.Exists(previous))
            dlg.SelectedPath=previous;

        return dlg.ShowDialog()==DialogResult.OK
            ?dlg.SelectedPath
            :previous;
    }

    DateTime V152Now()
    {
        if(config.V152Zone=="Colombia")
            return DateTime.UtcNow.AddHours(-5);

        if(config.V152Zone=="Costa Rica")
            return DateTime.UtcNow.AddHours(-6);

        return DateTime.Now;
    }

    // HORA AUTOMATICA

    void V152BuildHour(TabPage page)
    {
        var p=V152Panel(page);

        var title=LabelFor(
            "HORA OFICIAL DICIEMBRE",14);

        title.ForeColor=gold;

        p.Controls.Add(title);

        v152ClockLabel=LabelFor(
            V152Now().ToString("HH:mm:ss"),22);

        v152ClockLabel.ForeColor=gold;

        p.Controls.Add(v152ClockLabel);

        var enabled=V152Check(
            p,"Hora automatica",
            config.V152Hour);

        var zone=new ComboBox
        {
            Width=260,

            DropDownStyle=
                ComboBoxStyle.DropDownList
        };

        zone.Items.AddRange(
            new object[]{
                "Colombia",
                "Costa Rica",
                "Computador"
            });

        zone.SelectedItem=config.V152Zone;

        if(zone.SelectedIndex<0)
            zone.SelectedIndex=0;

        p.Controls.Add(zone);

        p.Controls.Add(LabelFor(
            "Anunciar cada cuantos minutos"));

        var every=V152Number(
            p,1,60,config.V152HourEvery);

        v152HourFolderLabel=LabelFor(
            config.V152HourFolder);

        v152HourFolderLabel.MaximumSize=
            new Size(330,0);

        p.Controls.Add(v152HourFolderLabel);

        Btn(p,"CARPETA DE HORAS",()=>{
            config.V152HourFolder=
                V152ChooseFolder(
                    config.V152HourFolder);

            v152HourFolderLabel.Text=
                config.V152HourFolder;

            Save();

        },blue,285);

        p.Controls.Add(LabelFor(
            "Volumen anuncio de hora"));

        var volume=V152Number(
            p,0,100,config.V152HourVolume);

        var identification=V152Check(
            p,"Incluir identificacion final",
            config.V152Identification);

        void Changed()
        {
            config.V152Hour=enabled.Checked;

            config.V152HourEvery=
                (int)every.Value;

            config.V152HourVolume=
                (int)volume.Value;

            config.V152Zone=
                zone.SelectedItem.ToString();

            config.V152Identification=
                identification.Checked;

            if(!enabled.Checked)
                v152Pending.RemoveAll(
                    j=>j.Hour);

            Save();
        }

        enabled.CheckedChanged+=(_,_)=>Changed();

        every.ValueChanged+=(_,_)=>Changed();

        volume.ValueChanged+=(_,_)=>Changed();

        zone.SelectedIndexChanged+=(_,_)=>Changed();

        identification.CheckedChanged+=
            (_,_)=>Changed();

        Btn(p,"EMITIR HORA AL FINAL",()=>{
            V152QueueHour();
        },green,285);

        Btn(p,"+ COMANDO HORA EN LISTA",()=>{
            V15InsertCommand(
                V152HourCommand);
        },blue,285);

        Btn(p,"COMPROBAR ARCHIVOS",()=>{
            var files=V152HourFiles();

            MessageBox.Show(
                this,
                files.Count>0
                ?string.Join(
                    Environment.NewLine,files)
                :v172HourError,
                "Archivos de hora");
        },blue,285);

        Btn(p,"CANCELAR EVENTO",()=>{
            v152Pending.Clear();

            if(v152Busy)
                V152Finish(true);
        },red,285);

        p.Controls.Add(LabelFor(
            "Siempre espera el final de la musica"));

        v152Status=LabelFor(
            "Sin eventos pendientes");

        v152Status.ForeColor=
            Color.MediumSpringGreen;

        v152Status.MaximumSize=
            new Size(330,0);

        p.Controls.Add(v152Status);
    }

    string V152FindAudio(
        string folder,string name)
    {
        foreach(string ext in
            new[]{".wav",".mp3",".flac",".m4a",".ogg",".opus",".aac",".wma"})
        {
            string path=Path.Combine(
                folder,name+ext);

            if(File.Exists(path))
                return path;
        }

        return null;
    }

    string v172HourError="";
    List<string> V152HourFiles()
    {
        var result=new List<string>();
        string root=config.V152HourFolder;
        DateTime now=V152Now();
        v172HourError="";
        if(!Directory.Exists(root)){v172HourError="Carpeta de horas no disponible: "+root;return result;}
        string full=V152FindAudio(Path.Combine(root,"Completas"),now.ToString("HHmm"));
        if(full!=null){result.Add(full);return result;}
        string hh=now.ToString("HH"),mm=now.ToString("mm");
        string hour=V152FindAudio(Path.Combine(root,"Horas"),hh);
        string minute=V152FindAudio(Path.Combine(root,"Minutos"),mm);
        if(hour==null||minute==null)
        {
            // RadioBOSS: HRSxx_O for full hours; HRSxx + MINxx otherwise.
            string exact=mm=="00"?V152FindAudio(root,"HRS"+hh+"_O"):null;
            hour=exact??V152FindAudio(root,"HRS"+hh);
            minute=exact!=null?null:V152FindAudio(root,"MIN"+mm);
            if(hour==null||(exact==null&&minute==null))
            {
                var missing=new List<string>();
                if(hour==null)missing.Add("HRS"+hh+(mm=="00"?"_O o HRS"+hh:""));
                if(exact==null&&minute==null)missing.Add("MIN"+mm);
                v172HourError="Faltan para "+hh+":"+mm+": "+string.Join(", ",missing)+" (o formato Horas/Minutos).";
                return result;
            }
        }
        string entry=V152FindAudio(root,"Entrada");if(entry!=null)result.Add(entry);
        result.Add(hour);if(minute!=null)result.Add(minute);
        if(config.V152Identification)
        {
            string id=V152FindAudio(root,"Identificacion");if(id!=null)result.Add(id);
        }
        return result;
    }

    void V152QueueHour()
    {
        V152Enqueue(new V152Job
        {
            Id="HORA",

            Name="Hora oficial",

            Hour=true,

            Volume=config.V152HourVolume
        });
    }

    // MULTIPLES TANDAS

    string V152Time(int minute)
    {
        minute=Math.Clamp(minute,0,1439);

        return (minute/60).ToString("00")+
            ":"+(minute%60).ToString("00");
    }

    bool V152ParseTime(
        string text,out int value)
    {
        value=0;

        var parts=text.Trim().Split(':');

        if(parts.Length!=2||
            !int.TryParse(parts[0],out int h)||
            !int.TryParse(parts[1],out int m)||
            h<0||h>23||m<0||m>59)
            return false;

        value=h*60+m;

        return true;
    }

    void V152BuildAds(TabPage page)
    {
        config.V152Ads??=new();

        var p=V152Panel(page);

        var title=LabelFor(
            "GESTOR DE TANDAS",14);

        title.ForeColor=gold;

        p.Controls.Add(title);

        p.Controls.Add(LabelFor("Aviso rojo antes de publicidad (segundos)"));
        var warning171=V152Number(p,5,120,config.V171AdWarningSeconds);
        warning171.ValueChanged+=(_,_)=>{config.V171AdWarningSeconds=(int)warning171.Value;Save();};
        var active=V152Check(
            p,"Usar programador de multiples tandas",
            config.V152UseAds);

        active.CheckedChanged+=(_,_)=>{
            config.V152UseAds=active.Checked;

            if(!active.Checked)
                v152Pending.RemoveAll(
                    j=>!j.Hour);

            Save();
        };

        var groups=new ListBox
        {
            Width=310,

            Height=105,

            BackColor=Color.FromArgb(
                24,36,48),

            ForeColor=Color.White
        };

        p.Controls.Add(groups);

        var name=new TextBox
        {
            Width=285,

            ForeColor=Color.Black,

            BackColor=Color.White
        };

        p.Controls.Add(LabelFor("Nombre de tanda"));

        p.Controls.Add(name);

        var enabled=V152Check(
            p,"Tanda habilitada",true);

        p.Controls.Add(LabelFor(
            "Desde / hasta (HH:mm)"));

        var times=new FlowLayoutPanel
        {
            Width=300,

            Height=32,

            WrapContents=false
        };

        var start=new TextBox
        {
            Width=100,

            Text="07:00"
        };

        var end=new TextBox
        {
            Width=100,

            Text="23:00"
        };

        times.Controls.Add(start);

        times.Controls.Add(end);

        p.Controls.Add(times);

        p.Controls.Add(LabelFor(
            "Cada N minutos (0 = una vez)"));

        var every=V152Number(
            p,0,1440,60);

        var shuffle=V152Check(
            p,"Orden aleatorio",false);

        p.Controls.Add(LabelFor("Volumen"));

        var volume=V152Number(
            p,0,100,100);

        var days=new CheckedListBox
        {
            Width=220,

            Height=120,

            CheckOnClick=true,

            BackColor=Color.FromArgb(
                24,36,48),

            ForeColor=Color.White
        };

        days.Items.AddRange(
            new object[]{
                "Domingo","Lunes",
                "Martes","Miercoles",
                "Jueves","Viernes","Sabado"
            });

        p.Controls.Add(days);

        var spots=new ListBox
        {
            Width=310,

            Height=130,

            BackColor=Color.FromArgb(
                24,36,48),

            ForeColor=Color.White,

            AllowDrop=true
        };

        p.Controls.Add(LabelFor(
            "Cunas de la tanda seleccionada"));

        p.Controls.Add(spots);

        V152Ad Selected()
        {
            int i=groups.SelectedIndex;

            return i>=0&&
                i<config.V152Ads.Count
                ?config.V152Ads[i]:null;
        }

        void RefreshSpots()
        {
            spots.Items.Clear();

            var g=Selected();

            if(g==null)return;

            g.Files??=new();

            foreach(string file in g.Files)
                spots.Items.Add(
                    Path.GetFileName(file));
        }

        void LoadEditor()
        {
            var g=Selected();

            if(g==null)
            {
                spots.Items.Clear();

                name.Text="";

                return;
            }

            name.Text=g.Name;

            enabled.Checked=g.Enabled;

            start.Text=V152Time(g.Start);

            end.Text=V152Time(g.End);

            every.Value=Math.Clamp(
                g.Every,0,1440);

            volume.Value=Math.Clamp(
                g.Volume,0,100);

            shuffle.Checked=g.Shuffle;

            for(int i=0;i<7;i++)
                days.SetItemChecked(
                    i,(g.Days&(1<<i))!=0);

            RefreshSpots();
        }

        void RefreshGroups(int selected)
        {
            groups.Items.Clear();

            foreach(var g in config.V152Ads)
                groups.Items.Add(g.Name);

            if(groups.Items.Count>0)
                groups.SelectedIndex=Math.Clamp(
                    selected,0,
                    groups.Items.Count-1);

            LoadEditor();
        }

        bool SaveGroup()
        {
            var g=Selected();

            if(g==null)return false;

            if(!V152ParseTime(
                start.Text,out int from)||
                !V152ParseTime(
                end.Text,out int until))
            {
                MessageBox.Show(
                    this,"Utiliza formato HH:mm");

                return false;
            }

            g.Name=string.IsNullOrWhiteSpace(
                name.Text)
                ?"Tanda publicitaria"
                :name.Text.Trim();

            g.Enabled=enabled.Checked;

            g.Start=from;

            g.End=until;

            g.Every=(int)every.Value;

            g.Volume=(int)volume.Value;

            g.Shuffle=shuffle.Checked;

            g.Days=0;

            for(int i=0;i<7;i++)
            {
                if(days.GetItemChecked(i))
                    g.Days|=1<<i;
            }

            int selected=groups.SelectedIndex;

            RefreshGroups(selected);

            Save();

            return true;
        }

        groups.SelectedIndexChanged+=
            (_,_)=>LoadEditor();

        Btn(p,"+ NUEVA TANDA",()=>{
            config.V152Ads.Add(
                new V152Ad
                {
                    Name="Tanda "+
                        (config.V152Ads.Count+1)
                });

            RefreshGroups(
                config.V152Ads.Count-1);

            Save();

        },green,285);

        Btn(p,"GUARDAR TANDA",()=>{
            SaveGroup();
        },green,285);

        Btn(p,"DUPLICAR TANDA",()=>{
            if(!SaveGroup())return;

            var g=Selected();

            config.V152Ads.Add(
                new V152Ad
                {
                    Name=g.Name+" copia",

                    Enabled=false,

                    Start=g.Start,

                    End=g.End,

                    Every=g.Every,

                    Days=g.Days,

                    Volume=g.Volume,

                    Shuffle=g.Shuffle,

                    Files=new List<string>(
                        g.Files)
                });

            RefreshGroups(
                config.V152Ads.Count-1);

            Save();

        },blue,285);

        Btn(p,"ELIMINAR TANDA",()=>{
            var g=Selected();

            if(g==null)return;

            if(MessageBox.Show(
                this,
                "Eliminar la lista de publicidad?",
                "Eliminar tanda",
                MessageBoxButtons.YesNo)
                !=DialogResult.Yes)
                return;

            v152Pending.RemoveAll(
                j=>j.Id==g.Id);

            config.V152Ads.Remove(g);

            RefreshGroups(0);

            Save();

        },red,285);

        void AddFiles(string[] files)
        {
            var g=Selected();

            if(g==null)return;

            g.Files.AddRange(
                files.Where(f=>
                    File.Exists(f)&&
                    V142AudioFile(f)));

            RefreshSpots();

            Save();
        }

        Btn(p,"+ AGREGAR CUNAS",()=>{
            using var dlg=
                new OpenFileDialog
                {
                    Multiselect=true,

                    Filter=
                        "Audio|*.mp3;*.wav;*.m4a;"+
                        "*.flac;*.ogg;*.opus;*.aac"
                };

            if(dlg.ShowDialog()==DialogResult.OK)
                AddFiles(dlg.FileNames);

        },blue,285);

        spots.DragEnter+=(_,e)=>{
            e.Effect=e.Data!=null&&
                e.Data.GetDataPresent(
                    DataFormats.FileDrop)
                ?DragDropEffects.Copy
                :DragDropEffects.None;
        };

        spots.DragDrop+=(_,e)=>{
            if(e.Data?.GetData(
                DataFormats.FileDrop)
                is string[] files)
                AddFiles(files);
        };

        void MoveSpot(int direction)
        {
            var g=Selected();

            int i=spots.SelectedIndex;

            if(g==null||i<0||
                i+direction<0||
                i+direction>=g.Files.Count)
                return;

            string file=g.Files[i];

            g.Files.RemoveAt(i);

            g.Files.Insert(
                i+direction,file);

            RefreshSpots();

            spots.SelectedIndex=
                i+direction;

            Save();
        }

        Btn(p,"SUBIR CUNA",()=>{
            MoveSpot(-1);
        },blue,285);

        Btn(p,"BAJAR CUNA",()=>{
            MoveSpot(1);
        },blue,285);

        Btn(p,"QUITAR CUNA",()=>{
            var g=Selected();

            int i=spots.SelectedIndex;

            if(g==null||i<0)return;

            g.Files.RemoveAt(i);

            RefreshSpots();

            Save();

        },red,285);

        Btn(p,"EMITIR TANDA AL FINAL",()=>{
            if(!SaveGroup())return;

            V152QueueAd(Selected());

        },green,285);

        RefreshGroups(0);
    }

    void V152QueueAd(V152Ad group)
    {
        if(group==null)return;
        if(group.Files==null||group.Files.Count==0)
        {
            V171AdFailure("Tanda sin cuñas: "+group.Name);
            V152SetStatus(notice);return;
        }

        var files=group.Files.ToList();

        if(group.Shuffle)
        {
            for(int i=files.Count-1;i>0;i--)
            {
                int j=Random.Shared.Next(i+1);

                (files[i],files[j])=
                    (files[j],files[i]);
            }
        }

        V152Enqueue(new V152Job
        {
            Id=group.Id,

            Name=group.Name,

            Files=files,

            Volume=group.Volume
        });
    }

    // COLA DE EVENTOS

    void V152SetStatus(string text)
    {
        if(v152Status!=null&&
            v152Status.Text!=text)
            v152Status.Text=text;
    }

    void V152Enqueue(V152Job job)
    {
        if(job==null||
            v152Pending.Count>=30||
            v152Pending.Any(
                j=>j.Id==job.Id))
            return;

        v152Pending.Add(job);

        V152SetStatus(
            "Pendiente: "+job.Name+
            " | Eventos: "+v152Pending.Count);
    }

    bool V152NewSlot(
        string id,DateTime now)
    {
        string slot=
            now.ToString("yyyyMMddHHmm");

        if(v152Slots.TryGetValue(
            id,out string old)&&old==slot)
            return false;

        v152Slots[id]=slot;

        return true;
    }

    void V152ScheduleEvents()
    {
        DateTime now=V152Now();

        if(v152ClockLabel!=null)
        {
            string clock=
                now.ToString("HH:mm:ss");

            if(v152ClockLabel.Text!=clock)
                v152ClockLabel.Text=clock;
        }

        if(current==null&&
            !adRunning&&!v152Busy)
            return;

        int minute=now.Hour*60+now.Minute;

        if(config.V152Hour&&
            minute%Math.Clamp(
                config.V152HourEvery,1,60)==0&&
            V152NewSlot("HORA",now))
        {
            V152QueueHour();
        }

        if(!config.V152UseAds||
            config.V152Ads==null)
            return;

        foreach(var group in config.V152Ads)
        {
            if(group==null||!group.Enabled)continue;

            int from=Math.Clamp(
                group.Start,0,1439);

            int until=Math.Clamp(
                group.End,0,1439);

            int elapsed=(minute-from+1440)%1440;

            int window=(until-from+1440)%1440;

            if(elapsed>window)
                continue;

            DateTime day=
                minute<from
                ?now.AddDays(-1)
                :now;

            if((group.Days&
                (1<<(int)day.DayOfWeek))==0)
                continue;

            bool due=group.Every<=0
                ?elapsed==0
                :elapsed%group.Every==0;

            if(due&&
                V152NewSlot(group.Id,now))
                V152QueueAd(group);
        }
    }

    bool V152BoundaryPending()
    {
        return v152Busy||
            v152Pending.Count>0;
    }

    bool V152OtherAudio()
    {
        if(adRunning||
            (v142SepTrack!=null&&!v142SepTrack.Ended)||
            WhatsAppAudio())
            return true;

        lock(audio.Sync)
        {
            return V15TrackSnapshot()
                .Any(t=>
                    !object.ReferenceEquals(
                        t,current)&&
                    !object.ReferenceEquals(
                        t,next)&&
                    !object.ReferenceEquals(
                        t,v152Track)&&
                    !t.Ended);
        }
    }

    bool V171MusicFinished()
    {
        if(current==null)return false;
        double end=EndAt(current,currentSong);
        return current.Ended||(end<current.Duration-0.25&&end-current.Position<=0);
    }

    bool V152TryBoundary()
    {
        if(v152Busy||
            v152Pending.Count==0||
            current==null||
            !V171MusicFinished()||
            next!=null||
            paused||
            EndCommandPending()||
            V152OtherAudio())
            return false;

        Song resume=Successor();

        if(V15IsCommand(resume))
            return false;

        while(v152Pending.Count>0)
        {
            int index=v152Pending.FindIndex(
                j=>j.Hour);

            if(index<0)index=0;

            var job=v152Pending[index];

            v152Pending.RemoveAt(index);

            if(V152Begin(job,resume))
                return true;
        }

        return false;
    }

    void V152ExecuteHour(Song command)
    {
        if(v152Busy||
            adRunning||
            paused||
            next!=null||
            V152OtherAudio())
            return;

        if(current!=null&&!V171MusicFinished())
        {
            notice=
                "La hora espera el final de la cancion";

            return;
        }

        int index=songs.IndexOf(command);

        Song resume=null;
        if(index>=0&&songs.Count>1)
            resume=songs[(index+1)%songs.Count];

        if(ReferenceEquals(command,v1722QuickHour))
        {
            songs.Remove(command);v1722QuickHour=null;RefreshLists();Save();
        }
        v152Pending.RemoveAll(j=>j.Hour);
        V152NewSlot("HORA",V152Now());

        var job=new V152Job
        {
            Id="HORA",

            Name="Hora oficial",

            Hour=true,

            Volume=config.V152HourVolume
        };

        if(!V152Begin(job,resume))
        {
            if(resume!=null && !ReferenceEquals(resume,command))
                V1747RequestPlay(resume);
            else StopAll();
        }
    }

    bool V152Begin(
        V152Job job,Song resume)
    {
        var files=job.Hour
            ?V152HourFiles()
            :job.Files.Where(File.Exists)
                .ToList();

        if(files.Count==0)
        {
            string reason=job.Hour?"Hora omitida: "+v172HourError:"Evento omitido: faltan archivos de "+job.Name;
            V152SetStatus(reason);notice=reason;
            if(!job.Hour)V171AdFailure(reason);
            return false;
        }

        v1747Requested=null;v1746AutoStart=false;V1746DiscardPreparation();
        v152Resume=resume;
        v171EventHour=job.Hour;
        v171EventTotal=job.Hour?files.Count:job.Files.Count;
        v171EventStarted=0;v171EventCompleted=0;

        v152EventVolume=Math.Clamp(
            job.Volume,0,100);

        v152Clips.Clear();

        foreach(string file in files)
            v152Clips.Enqueue(file);

        lock(audio.Sync)
        {
            if(current!=null)
                audio.Remove(current);

            if(next!=null)
                audio.Remove(next);

            current=null;

            next=null;

            currentSong=null;

            nextSong=null;
        }

        v152Busy=true;

        V152LockButtons(true);

        V152SetStatus(
            "AL AIRE: "+job.Name);

        V152PlayNextClip();

        return true;
    }

    void V152LockButtons(bool locked)
    {
        if(locked)
        {
            v152DisabledButtons.Clear();

            foreach(var button in
                V15Buttons(this))
            {
                string text=button.Text;

                if(text=="TANDA AHORA"||
                    text=="EMITIR TANDA"||
                    text=="EMITIR SEPARADOR AHORA")
                {
                    v152DisabledButtons[button]=
                        button.Enabled;

                    button.Enabled=false;
                }
            }
        }
        else
        {
            foreach(var pair in
                v152DisabledButtons)
            {
                if(!pair.Key.IsDisposed)
                    pair.Key.Enabled=pair.Value;
            }

            v152DisabledButtons.Clear();
        }
    }

    void V152PlayNextClip()
    {
        while(v152Clips.Count>0)
        {
            string file=v152Clips.Dequeue();

            try
            {
                lock(audio.Sync)
                {
                    v152Track=audio.Add(file,0);

                    v152Track.Gain=
                        v152EventVolume/100f;

                    v152Track.ActualGain=
                        v152Track.Gain;
                }

                v171EventStarted++;
                V152SetStatus(
                    "EVENTO: "+
                    Path.GetFileName(file));

                return;
            }
            catch(Exception ex)
            {
                V152SetStatus(
                    "Audio omitido: "+
                    ex.GetBaseException().Message);
            }
        }

        V152Finish(true,true);
    }

    void V152Finish(bool resumeMusic,bool completed=false)
    {
        Song resume=v152Resume;

        v152Resume=null;

        v152Clips.Clear();

        lock(audio.Sync)
        {
            if(v152Track!=null)
            {
                try
                {
                    audio.Remove(v152Track);
                }
                catch{}

                v152Track=null;
            }
        }

        v152Busy=false;

        V152LockButtons(false);

        bool ok=completed&&v171EventTotal>0&&v171EventCompleted==v171EventTotal;
        string message=ok?"Evento finalizado":"Evento incompleto ("+v171EventCompleted+"/"+v171EventTotal+")";
        V152SetStatus(message);notice=message;
        if(!v171EventHour&&!ok)V171AdFailure(message);

        if(resumeMusic&&
            resume!=null&&
            songs.Contains(resume)&&
            !closing)
        {
            V1747RequestPlay(resume);
        }
    }

    // DETECTOR DE SILENCIO

    void V152BuildEmergency(TabPage page)
    {
        var p=V152Panel(page);

        var title=LabelFor(
            "PROTECCION CONTRA SILENCIOS",14);

        title.ForeColor=gold;

        p.Controls.Add(title);

        var active=V152Check(
            p,"Activar recuperacion musical",
            config.V152Emergency);

        p.Controls.Add(LabelFor(
            "Segundos de silencio permitidos"));

        var delay=V152Number(
            p,5,120,
            config.V152SilenceSeconds);

        var folder=LabelFor(
            config.V152EmergencyFolder);

        folder.MaximumSize=
            new Size(330,0);

        p.Controls.Add(folder);

        Btn(p,"CARPETA DE EMERGENCIA",()=>{
            config.V152EmergencyFolder=
                V152ChooseFolder(
                    config.V152EmergencyFolder);

            folder.Text=
                config.V152EmergencyFolder;

            Save();

            _=V152ScanEmergency();

        },blue,285);

        active.CheckedChanged+=(_,_)=>{
            config.V152Emergency=
                active.Checked;

            v152SilentSince=0;

            Save();
        };

        delay.ValueChanged+=(_,_)=>{
            config.V152SilenceSeconds=
                (int)delay.Value;

            v152SilentSince=0;

            Save();
        };

        v152EmergencyStatus=LabelFor(
            "Proteccion en espera");

        v152EmergencyStatus.MaximumSize=
            new Size(330,0);

        v152EmergencyStatus.ForeColor=
            Color.LightGreen;

        p.Controls.Add(v152EmergencyStatus);

        p.Controls.Add(LabelFor(
            "No se activa durante STOP o FIN STREAM"));

        p.Controls.Add(LabelFor(
            "No modifica la ganancia del audio"));
    }

    async Task V152ScanEmergency()
    {
        int version=Interlocked.Increment(
            ref v152EmergencyVersion);

        string folder=
            config.V152EmergencyFolder;

        v152EmergencyFiles=new();

        if(!Directory.Exists(folder))
            return;

        try
        {
            var files=await Task.Run(()=>{
                return Directory
                    .EnumerateFiles(folder)
                    .Where(V142AudioFile)
                    .Take(500)
                    .ToList();
            });

            if(closing||
                version!=v152EmergencyVersion)
                return;

            v152EmergencyFiles=files;

            v152EmergencyStatus.Text=
                files.Count+
                " canciones de emergencia";
        }
        catch(Exception ex)
        {
            if(!closing)
                v152EmergencyStatus.Text=
                    ex.Message;
        }
    }

    void V152EmergencyTick()
    {
        if(!config.V152Emergency||
            !radio.Active||
            current==null||
            current.Ended||
            paused||
            adRunning||
            v152Busy||
            endAfterPlaylist||
            songs.Count==0||
            V15IsCommand(Successor())||
            WhatsAppAudio())
        {
            v152SilentSince=0;

            return;
        }

        float input=radio.Signal;

        float local=audio.Peak;

        const float limit=0.0032f;

        long now=Environment.TickCount64;

        if(input>=limit)
        {
            v152SilentSince=0;

            if(v152EmergencyStatus.Text!=
                "Senal de entrada normal")
            {
                v152EmergencyStatus.Text=
                    "Senal de entrada normal";
            }

            return;
        }

        if(v152SilentSince==0)
            v152SilentSince=now;

        int seconds=(int)(
            (now-v152SilentSince)/1000);

        if(seconds<Math.Clamp(
            config.V152SilenceSeconds,5,120))
        {
            v152EmergencyStatus.Text=
                "Silencio: "+seconds+" s";

            return;
        }

        if(local>=limit)
        {
            v152EmergencyStatus.Text=
                "Hay musica local: revisar B1 o entrada";

            return;
        }

        if(V152OtherAudio())
            return;

        if(v152LastRecovery!=0&&
            now-v152LastRecovery<60000)
            return;

        var files=v152EmergencyFiles
            .Where(f=>
                File.Exists(f)&&
                (currentSong==null||
                 f!=currentSong.Path))
            .ToList();

        if(files.Count==0)
        {
            v152EmergencyStatus.Text=
                "Sin musica de emergencia disponible";

            return;
        }

        string path=files[
            Random.Shared.Next(files.Count)];

        var song=new Song(path);

        int index=songs.IndexOf(currentSong);

        lock(audio.Sync)
        {
            songs.Insert(
                Math.Clamp(
                    index+1,0,songs.Count),
                song);
        }

        v152SilentSince=0;

        v152LastRecovery=now;

        RefreshLists();

        Save();

        StartSong(song);

        v152EmergencyStatus.Text=
            "Recuperacion musical ejecutada";
    }

    // TEMPORIZADOR LIGERO

    void V152Tick()
    {
        long now=Environment.TickCount64;

        if(now-v152LastCheck>=1000)
        {
            v152LastCheck=now;

            V152ScheduleEvents();

            V152EmergencyTick();
        }

        if(v152Busy)
        {
            if(adRunning)
            {
                V152Finish(false);

                return;
            }

            if(v152Track==null||
                v152Track.Ended)
            {
                lock(audio.Sync)
                {
                    if(v152Track!=null)
                    {
                        if(v152Track.Ended)v171EventCompleted++;
                        audio.Remove(v152Track);

                        v152Track=null;
                    }
                }

                V152PlayNextClip();
            }

            return;
        }

        V152TryBoundary();
    }

    void TickStudio()
    {
        if(!closing)
        {
            if(!paused&&!adRunning&&!v152Busy)
                lock(audio.Sync)V1746RejectBrokenDecks();
            try
            {
                V152Tick();
            }
            catch(Exception ex)
            {
                V152SetStatus(
                    ex.GetBaseException().Message);

                if(v152Busy)
                    V152Finish(true);
            }
            // Automation errors must never interrupt an active ad or hour announcement.
            try { V172Tick(); }
            catch(Exception ex){ v172Message="Automatizacion: "+ex.GetBaseException().Message; if(v172Status!=null)v172Status.Text=v172Message; }
        }

        TickStudio152Base();
    }

    

    

    // DICIEMBRE STUDIO PRO 1.5.4
    // LISTA AUXILIAR INDEPENDIENTE

    sealed class V154Entry
    {
        public string Path="";
        public double? Seconds;

        public override string ToString()
        {
            if(Path=="DICIEMBRE_CMD_STOP")
                return "[COMANDO] STOP";

            if(Path=="DICIEMBRE_CMD_FIN_STREAM")
                return "[COMANDO] FIN STREAM";

            string name=System.IO.Path
                .GetFileNameWithoutExtension(Path);

            string time=Seconds.HasValue
                &&Seconds.Value>=0
                ?TimeSpan.FromSeconds(
                    Seconds.Value).ToString(@"mm\:ss")
                :"--:--";

            return time+"   "+name;
        }
    }

    List<V154Entry> v154Draft=new();

    TabControl v154Tabs;
    TabPage v154AuxPage;
    ListBox v154AuxList;
    Label v154Stats;
    bool v154Reading;
    bool v154Installed;

    Point v154DragStart;
    int v154DragIndex=-1;

    string v154DraftName="Nueva programacion";
    string v154SaveError="";

    string V154AutoFile()
    {
        return System.IO.Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder
                .LocalApplicationData),
            "DiciembreStudio",
            v168ActiveAux==null||v168ActiveAux.Id=="legacy"?"auxiliar.m3u8":"auxiliar-"+v168ActiveAux.Id+".m3u8");
    }

    bool V154Command(string path)
    {
        return path=="DICIEMBRE_CMD_STOP"
            ||path=="DICIEMBRE_CMD_FIN_STREAM";
    }

    bool V154Valid(string path)
    {
        if(V154Command(path))
            return true;

        if(string.IsNullOrWhiteSpace(path)
            ||!File.Exists(path))
            return false;

        string ext=System.IO.Path
            .GetExtension(path)
            .ToLowerInvariant();

        return new[]{
            ".mp3",".wav",".ogg",".opus",
            ".flac",".m4a",".aac",".wma",
            ".aiff"
        }.Contains(ext);
    }

    Button V154Button(
        Control parent,
        string caption,
        Action action,
        int width=95,
        bool danger=false)
    {
        var b=new Button
        {
            Text=caption,
            Width=width,
            Height=30,
            Margin=new Padding(2),
            FlatStyle=FlatStyle.Flat,
            Font=new Font("Segoe UI",8,
                FontStyle.Bold),
            ForeColor=Color.White,
            BackColor=danger
                ?Color.FromArgb(130,45,55)
                :Color.FromArgb(36,88,130)
        };

        b.FlatAppearance.BorderSize=0;

        b.Click+=(_,_)=>action();

        parent.Controls.Add(b);

        return b;
    }

    void V154InstallLists()
    {
        if(v154Installed||musicList.Parent==null)
            return;

        v154Installed=true;

        Control host=musicList.Parent;

        int oldIndex=host.Controls
            .GetChildIndex(musicList);

        DockStyle oldDock=musicList.Dock;

        AnchorStyles oldAnchor=musicList.Anchor;

        Rectangle oldBounds=musicList.Bounds;

        Padding oldMargin=musicList.Margin;

        var table=host as TableLayoutPanel;

        int row=-1,col=-1,rs=1,cs=1;

        if(table!=null)
        {
            var position=table
                .GetPositionFromControl(musicList);

            row=position.Row;
            col=position.Column;

            rs=table.GetRowSpan(musicList);
            cs=table.GetColumnSpan(musicList);
        }

        host.SuspendLayout();

        try
        {
            v154Tabs=new V170DarkTabs()
            {
                Dock=oldDock,
                Anchor=oldAnchor,
                Bounds=oldBounds,
                Margin=oldMargin,
                Font=new Font("Segoe UI",9,
                    FontStyle.Bold)
            };

            var main=new TabPage("PRINCIPAL")
            {
                BackColor=Color.FromArgb(17,29,43),
                Padding=new Padding(0)
            };

            v154AuxPage=new TabPage("AUXILIAR")
            {
                BackColor=Color.FromArgb(17,29,43),
                Padding=new Padding(3)
            };

            host.Controls.Remove(musicList);

            v154Tabs.TabPages.Add(main);

            v154Tabs.TabPages.Add(v154AuxPage);

            var listLayout=new TableLayoutPanel
            {
                Dock=DockStyle.Fill,ColumnCount=1,RowCount=2,
                Margin=new Padding(0),Padding=new Padding(0)
            };
            listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute,21));
            listLayout.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            var headings=new Panel
            {
                Dock=DockStyle.Fill,Margin=new Padding(0),
                BackColor=Color.FromArgb(38,59,82),
                Font=new Font("Segoe UI",8,FontStyle.Bold)
            };
            V166SetupHeadings(headings);
            listLayout.Controls.Add(headings,0,0);
            listLayout.Controls.Add(musicList,0,1);
            main.Controls.Add(listLayout);
            musicList.Dock=DockStyle.Fill;
            musicList.Margin=new Padding(0);

            if(table!=null&&row>=0&&col>=0)
            {
                table.Controls.Add(
                    v154Tabs,col,row);

                table.SetRowSpan(v154Tabs,rs);
                table.SetColumnSpan(v154Tabs,cs);
            }
            else
            {
                host.Controls.Add(v154Tabs);

                host.Controls.SetChildIndex(
                    v154Tabs,
                    Math.Min(oldIndex,
                        host.Controls.Count-1));
            }

            
    V154BuildAuxiliary();
    V1541CompactAuxiliary();
    

            v154Tabs.SelectedIndex=0;
        }
        finally
        {
            host.ResumeLayout(true);
        }

        V154PlaceQuickButtons();

        // RECUPERAR BORRADOR INDEPENDIENTE

        try
        {
            string file=V154AutoFile();

            if(File.Exists(file))
            {
                int missing;

                foreach(string path in
                    V154ReadM3U(file,out missing))
                {
                    v154Draft.Add(new V154Entry
                    {
                        Path=path
                    });
                }

                v154DraftName=
                    "Programacion recuperada";
            }
        }
        catch(Exception ex)
        {
            v154SaveError=ex.Message;
        }

        V154Redraw();

        V154ScanDurations();

        RefreshLists();
    }

    readonly Dictionary<TabPage,V168AuxInfo> v168AuxPages=new();
    readonly Dictionary<TabPage,List<V154Entry>> v168AuxDrafts=new();
    V168AuxInfo v168ActiveAux;
    TabPage v168Plus;
    bool v168Switching;

    string V168AskName(string title,string current,bool allowEmpty=false)
    {
        using var dialog=new Form {Text=title,StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,ClientSize=new Size(350,108),BackColor=dark,ForeColor=Color.White};
        var input=new TextBox {Left=12,Top=12,Width=326,Text=current??"",MaxLength=48};
        var ok=new Button {Text="Guardar",Left=155,Top=52,Width=85,DialogResult=DialogResult.OK};
        var cancel=new Button {Text="Cancelar",Left=250,Top=52,Width=88,DialogResult=DialogResult.Cancel};
        dialog.Controls.AddRange(new Control[]{input,ok,cancel});dialog.AcceptButton=ok;dialog.CancelButton=cancel;
        input.SelectAll();dialog.ActiveControl=input;
        if(dialog.ShowDialog(this)!=DialogResult.OK)return null;
        string name=input.Text.Trim();return name.Length>0||allowEmpty?name:null;
    }

    void V168InstallAuxiliary()
    {
        if(v154Tabs==null||v154AuxPage==null)return;
        config.V168Auxiliaries??=new();
        config.V168Auxiliaries.RemoveAll(x=>x==null);
        var legacy=config.V168Auxiliaries.FirstOrDefault(x=>x.Id=="legacy");
        if(legacy==null){legacy=new V168AuxInfo{Id="legacy",Name="Auxiliar 1"};config.V168Auxiliaries.Insert(0,legacy);}
        if(string.IsNullOrWhiteSpace(legacy.Name))legacy.Name="Auxiliar 1";
        v168ActiveAux=legacy;v154AuxPage.Text=legacy.Name;
        v168AuxPages[v154AuxPage]=legacy;v168AuxDrafts[v154AuxPage]=v154Draft;
        var ids=new HashSet<string>{"legacy"};
        foreach(var info in config.V168Auxiliaries)
        {
            if(ReferenceEquals(info,legacy)||!Guid.TryParseExact(info.Id,"N",out _)||!ids.Add(info.Id))continue;
            V168AddAuxPage(info);
        }
        v168Plus=new TabPage("+");v154Tabs.TabPages.Add(v168Plus);
        v154Tabs.Selecting+=(_,e)=>{
            if(e.TabPage!=v168Plus)return;e.Cancel=true;BeginInvoke(new Action(()=>V168NewAux()));
        };
        v154Tabs.SelectedIndexChanged+=(_,_)=>{if(!v168Switching&&v154Tabs.SelectedTab is TabPage tab&&v168AuxPages.ContainsKey(tab))V168SwitchAux(tab);};
        v154Tabs.MouseUp+=(_,e)=>{
            if(e.Button!=MouseButtons.Right)return;
            var tab=Enumerable.Range(0,v154Tabs.TabCount).Where(i=>v154Tabs.GetTabRect(i).Contains(e.Location)).Select(i=>v154Tabs.TabPages[i]).FirstOrDefault();
            if(tab==null||!v168AuxPages.TryGetValue(tab,out var info))return;
            var menu=new ContextMenuStrip();
            menu.Items.Add("Renombrar lista",null,(_,_)=>{string name=V168AskName("Nombre de lista auxiliar",info.Name);if(name!=null){info.Name=name;tab.Text=name;if(ReferenceEquals(tab,v154AuxPage)){v154DraftName=name;V154UpdateStats();}v154Tabs.Invalidate();Save();}});
            menu.Items.Add("Cambiar color",null,(_,_)=>{using var dialog=new ColorDialog{Color=V168TabColor(tab),FullOpen=true};if(dialog.ShowDialog(this)==DialogResult.OK){info.ColorArgb=dialog.Color.ToArgb();v154Tabs.Invalidate();Save();}});
            menu.Items.Add("Restablecer color",null,(_,_)=>{info.ColorArgb=0;v154Tabs.Invalidate();Save();});
            menu.Closed+=(_,_)=>menu.Dispose();menu.Show(v154Tabs,e.Location);
        };
        V168StyleTabs(v154Tabs,true);
    }
    TabPage V168AddAuxPage(V168AuxInfo info)
    {
        if(string.IsNullOrWhiteSpace(info.Name))info.Name="Auxiliar";
        var page=new TabPage(info.Name){BackColor=Color.FromArgb(17,29,43),Padding=new Padding(0)};
        v168AuxPages[page]=info;
        var entries=new List<V154Entry>();
        try
        {
            string file=Path.Combine(dataDir,"auxiliar-"+info.Id+".m3u8");
            if(File.Exists(file))foreach(string line in File.ReadLines(file))
            {
                string path=line.Trim().Trim('"');
                if(path.Length==0||path.StartsWith("#"))continue;
                if(V154Command(path)||Path.IsPathRooted(path))entries.Add(new V154Entry{Path=path});
            }
        }
        catch(Exception ex){notice=ex.Message;}
        v168AuxDrafts[page]=entries;
        if(v168Plus!=null)v154Tabs.TabPages.Insert(v154Tabs.TabPages.IndexOf(v168Plus),page);else v154Tabs.TabPages.Add(page);
        return page;
    }
    void V168NewAux()
    {
        string name=V168AskName("Nueva lista auxiliar","Auxiliar "+(v168AuxPages.Count+1));if(name==null)return;
        var info=new V168AuxInfo{Name=name};config.V168Auxiliaries.Add(info);
        var page=V168AddAuxPage(info);v154Tabs.SelectedTab=page;V168SwitchAux(page);Save();
    }
    void V168SwitchAux(TabPage page)
    {
        if(!v168AuxPages.TryGetValue(page,out var info)||ReferenceEquals(v154AuxPage,page))return;
        v168Switching=true;
        try
        {
            var old=v154AuxPage;
            old.SuspendLayout();page.SuspendLayout();
            try
            {
                foreach(var control in old.Controls.Cast<Control>().ToArray()){old.Controls.Remove(control);page.Controls.Add(control);}
                v154AuxPage=page;v168ActiveAux=info;v154Draft=v168AuxDrafts[page];v154DraftName=info.Name;
                v154AuxList.SelectedIndex=-1;if(v154AuxList.Items.Count>0)v154AuxList.TopIndex=0;
                V154Redraw();V154ScanDurations();
            }
            finally{old.ResumeLayout(true);page.ResumeLayout(true);}
        }
        finally{v168Switching=false;}
    }
    TabPage V168ChooseAux(Form owner)
    {
        if(v168AuxPages.Count<=1)return v154AuxPage;
        using var dialog=new Form{Text="Destino de programacion",StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,ClientSize=new Size(340,118),BackColor=dark,ForeColor=Color.White};
        var label=new Label{Text="Selecciona la lista auxiliar de destino",AutoSize=true,Left=10,Top=8};
        var picker=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Left=10,Top=30,Width=320};
        var pages=v154Tabs.TabPages.Cast<TabPage>().Where(v168AuxPages.ContainsKey).ToArray();
        foreach(var page in pages)picker.Items.Add(v168AuxPages[page].Name);
        picker.SelectedIndex=Math.Max(0,Array.IndexOf(pages,v154AuxPage));
        var ok=new Button{Text="Continuar",Left=145,Top=76,Width=90,DialogResult=DialogResult.OK};
        var cancel=new Button{Text="Cancelar",Left=240,Top=76,Width=90,DialogResult=DialogResult.Cancel};
        dialog.Controls.AddRange(new Control[]{label,picker,ok,cancel});dialog.AcceptButton=ok;dialog.CancelButton=cancel;
        return dialog.ShowDialog(owner)==DialogResult.OK?pages[picker.SelectedIndex]:null;
    }
    Color V168TabColor(TabPage page)
    {
        if(v168AuxPages.TryGetValue(page,out var info))return info.ColorArgb!=0?Color.FromArgb(info.ColorArgb):Color.FromArgb(35,90,146);
        string name=page.Text.Trim().ToLowerInvariant();
        if(name=="principal"||name=="whatsapp"||name=="+")return Color.FromArgb(23,111,80);
        if(name.StartsWith("carpetas 2"))return Color.FromArgb(95,67,145);
        if(name.StartsWith("carpetas"))return Color.FromArgb(34,88,145);
        if(name.Contains("publicidad")||name.Contains("tandas"))return Color.FromArgb(151,92,26);
        if(name.Contains("servidor"))return Color.FromArgb(145,51,68);
        return Color.FromArgb(45,68,96);
    }
    string V168TabIcon(TabPage page)
    {
        if(v168AuxPages.ContainsKey(page))return "♫ ";
        string name=page.Text.ToLowerInvariant();
        if(name=="+")return "";
        if(name=="principal")return "▶ ";
        if(name=="whatsapp")return "☎ ";
        if(name.StartsWith("carpetas"))return "▣ ";
        if(name.Contains("publicidad")||name.Contains("tandas"))return "♪ ";
        if(name.Contains("servidor"))return "⇄ ";
        if(name.Contains("hora"))return "◷ ";
        if(name.Contains("historial"))return "≡ ";
        return "⚙ ";
    }
    static readonly Color V170Surface=Color.FromArgb(19,32,48);
    static readonly Color V170Input=Color.FromArgb(35,53,74);
    static readonly Color V170Text=Color.FromArgb(235,243,251);

    [System.Runtime.InteropServices.DllImport("uxtheme.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]
    static extern int SetWindowTheme(IntPtr hwnd,string app,string id);

    static void V170NativeTheme(Control control)
    {
        void Apply()
        {
            if(!control.IsHandleCreated||control.IsDisposed)return;
            try { SetWindowTheme(control.Handle,"DarkMode_Explorer",null); } catch {}
        }
        control.HandleCreated+=(_,_)=>Apply();
        Apply();
    }

    static void V170DarkPage(Control control)
    {
        // The WhatsApp site keeps its own theme and session.
        if(control is WebView2)return;
        if(control is TabPage page)
        {
            page.UseVisualStyleBackColor=false;
            page.BackColor=V170Surface;
            page.ForeColor=V170Text;
        }
        else if(control is TextBoxBase text)
        {
            text.BackColor=V170Input;text.ForeColor=V170Text;
            text.BorderStyle=BorderStyle.FixedSingle;
        }
        else if(control is ComboBox combo)
        {
            combo.BackColor=V170Input;combo.ForeColor=V170Text;combo.FlatStyle=FlatStyle.Flat;
        }
        else if(control is NumericUpDown number)
        {
            number.BackColor=V170Input;number.ForeColor=V170Text;number.BorderStyle=BorderStyle.FixedSingle;
        }
        else if(control is TableLayoutPanel||control is FlowLayoutPanel||control is Panel||control is GroupBox)
        {
            if(control.BackColor.GetBrightness()>.60f)control.BackColor=V170Surface;
            if(control.ForeColor.GetBrightness()<.45f)control.ForeColor=V170Text;
        }
        else if(control is Label||control is CheckBox||control is RadioButton)
        {
            if(control.ForeColor.GetBrightness()<.45f)control.ForeColor=V170Text;
            if(control.BackColor.GetBrightness()>.65f)control.BackColor=V170Surface;
        }
        else if(control is ListBox list)
        {
            if(list.BackColor.GetBrightness()>.60f)list.BackColor=V170Input;
            list.ForeColor=V170Text;
            list.BorderStyle=BorderStyle.None;
        }
        if(control is ListBox||control is TextBoxBase||control is ScrollableControl)
            V170NativeTheme(control);
        foreach(Control child in control.Controls)V170DarkPage(child);
    }

    void V168StyleTabs(TabControl tabs,bool auxiliary)
    {
        if(tabs==null)return;
        tabs.DrawMode=TabDrawMode.OwnerDrawFixed;
        tabs.SizeMode=TabSizeMode.Normal;
        tabs.Multiline=true;
        tabs.Padding=new Point(15,5);
        tabs.ShowToolTips=true;
        tabs.BackColor=V170Surface;tabs.ForeColor=V170Text;
        void Prepare(TabPage page)
        {
            page.ToolTipText=page.Text;
            page.TextChanged+=(_,_)=>{page.ToolTipText=page.Text;tabs.Invalidate();};
            V170DarkPage(page);
        }
        foreach(TabPage page in tabs.TabPages)Prepare(page);
        tabs.ControlAdded+=(_,e)=>{if(e.Control is TabPage page)Prepare(page);};
        tabs.DrawItem+=(_,e)=>{
            if(e.Index<0||e.Index>=tabs.TabCount)return;
            var page=tabs.TabPages[e.Index];var bounds=e.Bounds;
            var color=V168TabColor(page);bool active=tabs.SelectedIndex==e.Index;
            using(var bg=new SolidBrush(V170Surface))e.Graphics.FillRectangle(bg,bounds);
            bounds.Inflate(-1,-1);
            if(bounds.Width<1||bounds.Height<1)return;
            using(var brush=new SolidBrush(color))e.Graphics.FillRectangle(brush,bounds);
            if(active){using var pen=new Pen(Color.LightSkyBlue,2);e.Graphics.DrawLine(pen,bounds.Left,bounds.Bottom-2,bounds.Right,bounds.Bottom-2);}
            var fore=color.GetBrightness()>.65f?Color.Black:Color.White;
            TextRenderer.DrawText(e.Graphics,V168TabIcon(page)+page.Text,tabs.Font,bounds,fore,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
        };
        tabs.SelectedIndexChanged+=(_,_)=>tabs.Invalidate();
        tabs.SizeChanged+=(_,_)=>tabs.Invalidate();
    }

    void V154BuildAuxiliary()
    {
        var layout=new TableLayoutPanel
        {
            Dock=DockStyle.Fill,
            ColumnCount=1,
            RowCount=5,
            Margin=new Padding(0)
        };

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute,25));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute,36));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute,36));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Percent,100));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute,50));

        var banner=new Label
        {
            Text="PREPARACION - NO SALE AL AIRE",
            Dock=DockStyle.Fill,
            ForeColor=Color.LightSkyBlue,
            Font=new Font("Segoe UI",9,
                FontStyle.Bold),
            TextAlign=ContentAlignment.MiddleLeft
        };

        layout.Controls.Add(banner,0,0);

        var top=new FlowLayoutPanel
        {
            Dock=DockStyle.Fill,
            WrapContents=false,
            AutoScroll=true,
            Margin=new Padding(0)
        };

        V154Button(top,"ABRIR",
            V154OpenAux,70);

        V154Button(top,"GUARDAR",
            V154SaveAux,80);

        V154Button(top,"AGREGAR",
            V154PickMusic,80);

        V154Button(top,"CARPETAS",
            V154FromFolders,85);

        V154Button(top,"VACIAR",
            V154ClearAux,70,true);

        layout.Controls.Add(top,0,1);

        var edit=new FlowLayoutPanel
        {
            Dock=DockStyle.Fill,
            WrapContents=false,
            AutoScroll=true,
            Margin=new Padding(0)
        };

        V154Button(edit,"SUBIR",
            ()=>V154Move(-1),65);

        V154Button(edit,"BAJAR",
            ()=>V154Move(1),65);

        V154Button(edit,"QUITAR",
            V154Remove,70,true);

        V154Button(edit,"PREESCUCHA",
            V154Preview,100);

        V154Button(edit,"STOP",
            ()=>V154AddCommand(
                "DICIEMBRE_CMD_STOP"),60);

        V154Button(edit,"FIN STREAM",
            ()=>V154AddCommand(
                "DICIEMBRE_CMD_FIN_STREAM"),95);

        layout.Controls.Add(edit,0,2);

        v154AuxList=new ListBox
        {
            Dock=DockStyle.Fill,
            BackColor=Color.FromArgb(20,34,50),
            ForeColor=Color.White,
            BorderStyle=BorderStyle.FixedSingle,
            Font=new Font("Segoe UI",10),
            IntegralHeight=false,
            HorizontalScrollbar=true,
            AllowDrop=true
        };

        layout.Controls.Add(v154AuxList,0,3);

        var footer=new TableLayoutPanel
        {
            Dock=DockStyle.Fill,
            ColumnCount=2,
            RowCount=1,
            Margin=new Padding(0)
        };

        footer.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent,100));

        footer.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute,165));

        v154Stats=new Label
        {
            Dock=DockStyle.Fill,
            ForeColor=Color.LightSkyBlue,
            TextAlign=ContentAlignment.MiddleLeft,
            Font=new Font("Segoe UI",8)
        };

        footer.Controls.Add(v154Stats,0,0);

        var transfer=new Button
        {
            Dock=DockStyle.Fill,
            Text="ENVIAR A PRINCIPAL",
            BackColor=Color.FromArgb(24,115,78),
            ForeColor=Color.White,
            FlatStyle=FlatStyle.Flat,
            Font=new Font("Segoe UI",9,
                FontStyle.Bold)
        };

        transfer.FlatAppearance.BorderSize=0;

        transfer.Click+=(_,_)=>{
            V154Transfer(
                v154Draft.Select(x=>x.Path)
                    .ToList());
        };

        footer.Controls.Add(transfer,1,0);

        layout.Controls.Add(footer,0,4);

        v154AuxPage.Controls.Add(layout);

        // MENU CONTEXTUAL AUXILIAR

        var context=new ContextMenuStrip();

        context.Items.Add(
            "Preescuchar",null,
            (_,_)=>V154Preview());

        context.Items.Add(
            "Subir",null,
            (_,_)=>V154Move(-1));

        context.Items.Add(
            "Bajar",null,
            (_,_)=>V154Move(1));

        context.Items.Add(
            "Quitar",null,
            (_,_)=>V154Remove());

        v154AuxList.ContextMenuStrip=context;

        v154AuxList.MouseDown+=(_,e)=>{
            v154DragIndex=v154AuxList
                .IndexFromPoint(e.Location);

            v154DragStart=e.Location;

            if(v154DragIndex>=0)
                v154AuxList.SelectedIndex=
                    v154DragIndex;
        };

        v154AuxList.MouseMove+=(_,e)=>{
            if(e.Button!=MouseButtons.Left
                ||v154DragIndex<0)
                return;

            if(Math.Abs(e.X-v154DragStart.X)<6
                &&Math.Abs(e.Y-v154DragStart.Y)<6)
                return;

            var data=new DataObject();

            data.SetData(
                "DiciembreStudio.AuxIndex",
                v154DragIndex.ToString());

            v154AuxList.DoDragDrop(
                data,DragDropEffects.Move);

            v154DragIndex=-1;
        };

        v154AuxList.DragEnter+=(_,e)=>{
            V154DragEffect(e);
        };

        v154AuxList.DragOver+=(_,e)=>{
            V154DragEffect(e);
        };

        v154AuxList.DragDrop+=(_,e)=>{
            if(e.Data==null)return;

            if(e.Data.GetDataPresent(
                DataFormats.FileDrop))
            {
                var files=e.Data.GetData(
                    DataFormats.FileDrop)
                    as string[];

                if(files!=null)
                    V154AddFiles(files);

                return;
            }

            if(e.Data.GetDataPresent(
                "DiciembreStudio.AuxIndex"))
            {
                string value=Convert.ToString(
                    e.Data.GetData(
                    "DiciembreStudio.AuxIndex"));

                if(!int.TryParse(value,out int from))
                    return;

                Point target=v154AuxList.PointToClient(
                    new Point(e.X,e.Y));

                int to=v154AuxList.IndexFromPoint(
                    target);

                if(to<0)
                    to=v154Draft.Count-1;

                if(from<0||from>=v154Draft.Count
                    ||to<0||to==from)
                    return;

                var entry=v154Draft[from];

                v154Draft.RemoveAt(from);

                v154Draft.Insert(
                    Math.Min(to,v154Draft.Count),
                    entry);

                V154Changed();

                v154AuxList.SelectedIndex=
                    Math.Min(to,v154Draft.Count-1);
            }
        };

        v154AuxList.KeyDown+=(_,e)=>{
            if(e.KeyCode==Keys.Delete)
            {
                V154Remove();
                e.Handled=true;
            }
        };
    }

    

    // VERSION 1.5.4.1
    // MAXIMO ESPACIO PARA LAS CANCIONES

    

    // DICIEMBRE STUDIO PRO 1.5.5
    // EDICION RAPIDA DE PROGRAMACIONES

    const string V155ClipboardFormat=
        "DiciembreStudio.SongPath";

    bool v155Installed;

    V155KeyboardFilter v155Filter;

    Button V155FindButton(string title)
    {
        return V154Controls(this)
            .OfType<Button>()
            .FirstOrDefault(b=>
                string.Equals(
                    b.Text.Trim(),
                    title,
                    StringComparison
                        .OrdinalIgnoreCase));
    }

    Song V155MainAt(int index)
    {
        if(index<0
            ||index>=songs.Count
            ||musicList.Items.Count!=songs.Count)
            return null;

        return songs[index];
    }

    int V155MainIndex(Song song)
    {
        if(song==null)return -1;

        for(int i=0;i<songs.Count;i++)
        {
            if(ReferenceEquals(songs[i],song))
                return i;
        }

        return -1;
    }

    V154Entry V155AuxAt(int index)
    {
        if(index<0||index>=v154Draft.Count)
            return null;

        return v154Draft[index];
    }

    string V155MainPath(Song song)
    {
        if(song==null)return null;

        return V154ResolveFolderItem(song);
    }

    bool V155Protected(Song song)
    {
        return song!=null&&
            (ReferenceEquals(song,currentSong)
            ||ReferenceEquals(song,nextSong));
    }

    // COPIAR REFERENCIA MUSICAL
    // NO DUPLICA ARCHIVOS EN EL DISCO

    void V155Copy(string path)
    {
        if(!V154Valid(path)
            ||V154Command(path))
            return;

        try
        {
            var data=new DataObject();

            data.SetData(
                V155ClipboardFormat,path);

            Clipboard.SetDataObject(data,true);
        }
        catch(Exception ex)
        {
            MessageBox.Show(this,
                ex.Message,
                "Copiar cancion");
        }
    }

    List<string> V155ClipboardPaths()
    {
        var paths=new List<string>();

        try
        {
            var data=Clipboard.GetDataObject();

            if(data==null)return paths;

            if(data.GetDataPresent(
                V155ClipboardFormat))
            {
                var path=data.GetData(
                    V155ClipboardFormat)
                    as string;

                if(V154Valid(path)
                    &&!V154Command(path))
                    paths.Add(path);

                return paths;
            }

            if(data.GetDataPresent(
                DataFormats.FileDrop))
            {
                var files=data.GetData(
                    DataFormats.FileDrop)
                    as string[];

                if(files!=null)
                {
                    paths.AddRange(
                        files.Where(x=>
                            V154Valid(x)
                            &&!V154Command(x)));
                }
            }
        }
        catch{}

        return paths;
    }

    // PEGAR EN LISTA PRINCIPAL

    void V155PasteMain(Song anchor)
    {
        var paths=V155ClipboardPaths();

        if(paths.Count==0)return;

        int index;

        lock(audio.Sync)
        {
            if(anchor==null)
            {
                index=songs.Count;
            }
            else
            {
                index=V155MainIndex(anchor);

                if(index<0)return;

                index++;

                // RESPETAR PISTA YA CARGADA

                if(ReferenceEquals(
                    anchor,currentSong)
                    &&nextSong!=null)
                {
                    int nextIndex=
                        V155MainIndex(nextSong);

                    if(nextIndex>=index)
                        index=nextIndex+1;
                }
            }

            foreach(string path in paths)
            {
                songs.Insert(
                    index++,
                    new Song(path));
            }
        }

        RefreshLists();

        Save();

        if(index>0
            &&index-1<musicList.Items.Count)
        {
            musicList.SelectedIndex=index-1;
        }
    }

    // PEGAR EN LISTA AUXILIAR

    void V155PasteAux(V154Entry anchor)
    {
        var paths=V155ClipboardPaths();

        if(paths.Count==0)return;

        int index=anchor==null
            ?v154Draft.Count
            :v154Draft.IndexOf(anchor)+1;

        if(anchor!=null&&index==0)
            return;

        foreach(string path in paths)
        {
            v154Draft.Insert(
                index++,
                new V154Entry
                {
                    Path=path
                });
        }

        V154Changed();

        if(index>0
            &&index-1<v154AuxList.Items.Count)
        {
            v154AuxList.SelectedIndex=index-1;
        }
    }

    // REUTILIZAR BOTONES EXISTENTES

    void V155MainAction(
        Song target,string button)
    {
        if(target==null)return;

        int index=V155MainIndex(target);

        if(index<0
            ||index>=musicList.Items.Count
            ||musicList.Items.Count!=songs.Count)
            return;

        var control=V155FindButton(button);

        if(control==null||!control.Enabled)
            return;

        musicList.SelectedIndex=index;

        control.PerformClick();
    }

    void V155RemoveMain(Song target)
    {
        if(target==null)return;

        // PROTEGER REPRODUCCION Y CROSSFADE

        if(V155Protected(target))
            return;

        V155MainAction(target,"QUITAR");
    }

    void V155RemoveAux(V154Entry target)
    {
        if(target==null)return;

        int index=v154Draft.IndexOf(target);

        if(index<0)return;

        v154AuxList.SelectedIndex=index;

        V154Remove();
    }

    void V155Preview(string path)
    {
        if(!V154Valid(path)
            ||V154Command(path))
            return;

        try
        {
            V151Preview(path);
        }
        catch(Exception ex)
        {
            MessageBox.Show(this,
                ex.Message,"Preescucha");
        }
    }

    // CONSTRUCTOR DE OPCIONES DE MENU

    ToolStripMenuItem V155MenuItem(
        ContextMenuStrip menu,
        string title,
        Action action,
        string shortcut="")
    {
        var item=new ToolStripMenuItem
        {
            Text=title,
            ShortcutKeyDisplayString=shortcut
        };

        item.Click+=(_,_)=>action();

        menu.Items.Add(item);

        return item;
    }

    // MENU CONTEXTUAL PRINCIPAL

    void V155MainMenu()
    {
        var menu=new ContextMenuStrip
        {
            Font=new Font("Segoe UI",10),
            ShowImageMargin=false
        };

        Song target=null;

        bool mouseContext=false;

        var next=V155MenuItem(
            menu,
            "Seleccionar como siguiente pista",
            ()=>V155MainAction(
                target,"PONER SIGUIENTE"));

        var play=V155MenuItem(
            menu,
            "Reproducir ahora",
            ()=>V155MainAction(
                target,"REPRODUCIR"));

        menu.Items.Add(
            new ToolStripSeparator());

        var copy=V155MenuItem(
            menu,"Copiar cancion",
            ()=>V155Copy(
                V155MainPath(target)),
            "Ctrl+C");

        var paste=V155MenuItem(
            menu,"Pegar aqui",
            ()=>V155PasteMain(target),
            "Ctrl+V");

        var toAux=V155MenuItem(
            menu,"Copiar a lista auxiliar",
            ()=>{
                string path=
                    V155MainPath(target);

                if(V154Valid(path)
                    &&!V154Command(path))
                {
                    V154AddFiles(
                        new[]{path});
                }
            });

        menu.Items.Add(
            new ToolStripSeparator());

        var preview=V155MenuItem(
            menu,"Preescuchar cancion",
            ()=>V155Preview(
                V155MainPath(target)));

        V155MenuItem(
            menu,"Detener preescucha",
            ()=>V15StopPre());

        menu.Items.Add(
            new ToolStripSeparator());

        var remove=V155MenuItem(
            menu,"Quitar cancion",
            ()=>V155RemoveMain(target),
            "Supr");

        remove.ForeColor=Color.Firebrick;

        menu.Items.Add(
            new ToolStripSeparator());

        V155MenuItem(
            menu,"Agregar canciones",
            ()=>AddMusic());

        V155MenuItem(
            menu,"Abrir programacion",
            ()=>{
                var paths=V154ChooseList();

                if(paths!=null)
                    V154Transfer(paths);
            });

        V155MenuItem(
            menu,"Guardar programacion",
            ()=>V142SavePlaylist());

        musicList.MouseDown+=(_,e)=>{
            mouseContext=
                e.Button==MouseButtons.Right;

            if(!mouseContext)return;

            int index=musicList
                .IndexFromPoint(e.Location);

            target=V155MainAt(index);

            if(target!=null)
                musicList.SelectedIndex=index;
        };

        menu.Opening+=(_,e)=>{
            if(!mouseContext)
            {
                target=V155MainAt(
                    musicList.SelectedIndex);
            }

            mouseContext=false;

            bool selected=target!=null
                &&V155MainIndex(target)>=0;

            string path=
                V155MainPath(target);

            bool valid=V154Valid(path)
                &&!V154Command(path);

            next.Enabled=valid
                &&!ReferenceEquals(
                    target,currentSong);

            play.Enabled=valid;

            copy.Enabled=valid;

            paste.Enabled=
                V155ClipboardPaths().Count>0;

            paste.Text=selected
                ?"Pegar aqui"
                :"Pegar al final";

            toAux.Enabled=valid;

            preview.Enabled=valid;

            remove.Enabled=selected
                &&!V155Protected(target);
        };

        musicList.ContextMenuStrip=menu;
    }

    // MENU CONTEXTUAL AUXILIAR

    void V155AuxMenu()
    {
        var menu=new ContextMenuStrip
        {
            Font=new Font("Segoe UI",10),
            ShowImageMargin=false
        };

        V154Entry target=null;

        bool mouseContext=false;

        var copy=V155MenuItem(
            menu,"Copiar cancion",
            ()=>V155Copy(target?.Path),
            "Ctrl+C");

        var paste=V155MenuItem(
            menu,"Pegar aqui",
            ()=>V155PasteAux(target),
            "Ctrl+V");

        menu.Items.Add(
            new ToolStripSeparator());

        var preview=V155MenuItem(
            menu,"Preescuchar",
            ()=>V155Preview(target?.Path));

        V155MenuItem(
            menu,"Detener preescucha",
            ()=>V15StopPre());

        menu.Items.Add(
            new ToolStripSeparator());

        V155MenuItem(
            menu,"Agregar canciones",
            V154PickMusic);

        V155MenuItem(
            menu,"Agregar desde Carpetas",
            V154FromFolders);

        menu.Items.Add(
            new ToolStripSeparator());

        V155MenuItem(
            menu,"Insertar STOP",
            ()=>V154AddCommand(
                "DICIEMBRE_CMD_STOP"));

        V155MenuItem(
            menu,"Insertar FIN STREAM",
            ()=>V154AddCommand(
                "DICIEMBRE_CMD_FIN_STREAM"));

        menu.Items.Add(
            new ToolStripSeparator());

        V155MenuItem(
            menu,"Abrir lista auxiliar",
            V154OpenAux);

        V155MenuItem(
            menu,"Guardar lista auxiliar",
            V154SaveAux);

        V155MenuItem(
            menu,"Enviar a Principal",
            ()=>V154Transfer(
                v154Draft.Select(x=>x.Path)
                    .ToList()));

        menu.Items.Add(
            new ToolStripSeparator());

        var remove=V155MenuItem(
            menu,"Quitar cancion",
            ()=>V155RemoveAux(target),
            "Supr");

        remove.ForeColor=Color.Firebrick;

        v154AuxList.MouseDown+=(_,e)=>{
            mouseContext=
                e.Button==MouseButtons.Right;

            if(!mouseContext)return;

            int index=v154AuxList
                .IndexFromPoint(e.Location);

            target=V155AuxAt(index);

            if(target!=null)
                v154AuxList.SelectedIndex=index;
        };

        menu.Opening+=(_,e)=>{
            if(!mouseContext)
            {
                target=V155AuxAt(
                    v154AuxList.SelectedIndex);
            }

            mouseContext=false;

            bool selected=target!=null
                &&v154Draft.Contains(target);

            bool valid=selected
                &&V154Valid(target.Path)
                &&!V154Command(target.Path);

            copy.Enabled=valid;

            preview.Enabled=valid;

            paste.Enabled=
                V155ClipboardPaths().Count>0;

            paste.Text=selected
                ?"Pegar aqui"
                :"Pegar al final";

            remove.Enabled=selected;
        };

        v154AuxList.ContextMenuStrip=menu;
    }

    // ATAJOS SOLO EN LAS LISTAS
    // NO INTERFIEREN CON WHATSAPP

    sealed class V155KeyboardFilter
        :IMessageFilter
    {
        readonly Studio owner;

        public V155KeyboardFilter(Studio studio)
        {
            owner=studio;
        }

        public bool PreFilterMessage(
            ref Message message)
        {
            if(message.Msg!=0x0100
                ||owner.IsDisposed
                ||!owner.ContainsFocus)
                return false;

            bool main=
                owner.musicList.Focused;

            bool aux=
                owner.v154AuxList!=null
                &&owner.v154AuxList.Focused;

            if(!main&&!aux)return false;

            Keys key=(Keys)
                message.WParam.ToInt32();

            Keys mods=Control.ModifierKeys;

            if(mods==Keys.Control
                &&key==Keys.C)
            {
                if(main)
                    owner.V155Copy(
                        owner.V155MainPath(
                            owner.V155MainAt(
                                owner.musicList
                                    .SelectedIndex)));

                else
                    owner.V155Copy(
                        owner.V155AuxAt(
                            owner.v154AuxList
                                .SelectedIndex)
                                ?.Path);

                return true;
            }

            if(mods==Keys.Control
                &&key==Keys.V)
            {
                if(main)
                {
                    if(owner.V155ClipboardPaths()
                        .Count==0)
                        return false;

                    owner.V155PasteMain(
                        owner.V155MainAt(
                            owner.musicList
                                .SelectedIndex));
                }
                else
                {
                    owner.V155PasteAux(
                        owner.V155AuxAt(
                            owner.v154AuxList
                                .SelectedIndex));
                }

                return true;
            }

            if(mods==Keys.None
                &&key==Keys.Delete)
            {
                if(main)
                    owner.V155RemoveMain(
                        owner.V155MainAt(
                            owner.musicList
                                .SelectedIndex));

                else
                    owner.V155RemoveAux(
                        owner.V155AuxAt(
                            owner.v154AuxList
                                .SelectedIndex));

                return true;
            }

            return false;
        }
    }

    // QUITAR BOTONES INNECESARIOS

    void V155RemoveMovementButtons()
    {
        var remove=
            V155FindButton("QUITAR");

        if(remove!=null
            &&remove.Parent!=null)
        {
            var panel=remove.Parent;

            panel.SuspendLayout();

            try
            {
                foreach(var b in
                    panel.Controls
                        .OfType<Button>()
                        .ToArray())
                {
                    string text=
                        b.Text.Trim()
                            .ToUpperInvariant();

                    if(text=="SUBIR"
                        ||text=="BAJAR")
                        b.Visible=false;
                }
            }
            finally
            {
                panel.ResumeLayout(true);
            }
        }

        // RETIRAR SUBIR Y BAJAR
        // DEL MENU EDITAR AUXILIAR

        foreach(var strip in
            V154Controls(v154AuxPage)
                .OfType<ToolStrip>())
        {
            foreach(var dropdown in
                strip.Items
                    .OfType<ToolStripDropDownItem>()
                    .ToArray())
            {
                foreach(var item in
                    dropdown.DropDownItems
                        .Cast<ToolStripItem>()
                        .ToArray())
                {
                    string text=
                        item.Text.Trim()
                            .ToUpperInvariant();

                    if(text=="SUBIR CANCION"
                        ||text=="BAJAR CANCION")
                    {
                        dropdown.DropDownItems
                            .Remove(item);

                        item.Dispose();
                    }
                }
            }
        }
    }

    // INSTALAR MEJORAS

    

    // DICIEMBRE STUDIO PRO 1.6.0
    // GENERADOR MUSICAL INTELIGENTE
    // NO MODIFICA EL MOTOR DE AUDIO

    public sealed class V160Row
    {
        public string Genre {get;set;}="";
        public string Folder {get;set;}="";
        public int Weight {get;set;}
        public bool IsArtist {get;set;}
    }

    public sealed class V160Profile
    {
        public int Mode {get;set;}
        public int Minutes {get;set;}=360;
        public int ArtistGap {get;set;}=45;
        public int SongGap {get;set;}=240;
        public bool Unique {get;set;}=true;
        public string MusicRoot {get;set;}="";

        public List<V160Row> Rows
            {get;set;}=new();

        public string[] Artists
            {get;set;}=Array.Empty<string>();
    }

    public sealed class V160Meta
    {
        public long Size {get;set;}
        public long Modified {get;set;}

        public string Title
            {get;set;}="";

        public string[] Artists
            {get;set;}=Array.Empty<string>();

        public string Genre
            {get;set;}="";

        public double Seconds
            {get;set;}
    }

    sealed class V160Track
    {
        public string Path="";
        public string Genre="";
        public V160Meta Meta;
        public HashSet<string> ArtistKeys;
        public string SongKey;
        public string[] V1722Keys;
        public string[] RotationKeys;
    }

    sealed class V160Library
    {
        public List<V160Track> Tracks=new();
        public int Skipped;
        public int Duplicates;
        public int Unknown;
        public string Warning="";
        public string IndexStatus="";
        public HashSet<string> CatalogArtists=new(StringComparer.OrdinalIgnoreCase);
    }

    sealed class V160Result
    {
        public List<V160Track> Tracks=new();

        public Dictionary<string,int> Counts=
            new(StringComparer.OrdinalIgnoreCase);

        public double Seconds;

        public bool Complete;
    }

    Form v160Window;
    bool v160Installed;

    string V160Directory()
    {
        string dir=System.IO.Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder
                    .LocalApplicationData),
            "DiciembreStudio",
            "Programador");

        Directory.CreateDirectory(dir);

        return dir;
    }

    string V160CachePath()
    {
        return System.IO.Path.Combine(
            V160Directory(),
            "biblioteca.json");
    }

    string V160LastProfile()
    {
        return System.IO.Path.Combine(
            V160Directory(),
            "ultimo-perfil.json");
    }

    void V160WriteJson<T>(
        string file,T data)
    {
        string json=
            System.Text.Json.JsonSerializer
                .Serialize(data);

        string temp=file+".tmp";

        File.WriteAllText(temp,json);

        File.Move(temp,file,true);
    }

    string V160Key(string text)
    {
        if(string.IsNullOrWhiteSpace(text))
            return "";

        string normalized=text.Normalize(
            System.Text.NormalizationForm.FormD);

        var chars=normalized.Where(c=>
            System.Globalization.CharUnicodeInfo
                .GetUnicodeCategory(c)
            !=System.Globalization.UnicodeCategory
                .NonSpacingMark);

        return new string(chars.ToArray())
            .Trim().ToLowerInvariant();
    }

    string[] V160Artists(V160Track track)
    {
        var artists=track.Meta.Artists;

        if(artists==null||artists.Length==0)
        {
            string inferred=V163FilenameArtist(track.Path);
            return new[]{string.IsNullOrWhiteSpace(inferred)?"Sin artista":inferred};
        }

        return artists;
    }

    string V160SongKey(V160Track track)=>track.SongKey??=V171SongKey(track);
    string V171SongKey(V160Track track)
    {
        if(track.Meta.Artists==null
            ||track.Meta.Artists.Length==0
            ||string.IsNullOrWhiteSpace(
                track.Meta.Title))
        {
            string filename=System.IO.Path.GetFileNameWithoutExtension(track.Path);
            string inferred=V163FilenameArtist(track.Path);
            if(inferred.Length>0)
            {
                var parts=filename.Split(new[]{" - "," – "," — "},2,StringSplitOptions.None);
                return V160Key(inferred)+"|"+V160Key(parts[1]);
            }
            return track.Path.ToLowerInvariant();
        }

        string artists=string.Join("|",
            track.Meta.Artists
                .Select(V160Key)
                .OrderBy(x=>x));

        return artists+"|"+
            V160Key(track.Meta.Title);
    }

    // PERFIL INICIAL

    V160Profile V160Defaults()
    {
        return new V160Profile
        {
            Rows=new List<V160Row>
            {
                new V160Row
                {
                    Genre="Parrandera",
                    Weight=40
                },
                new V160Row
                {
                    Genre="Tropical",
                    Weight=30
                },
                new V160Row
                {
                    Genre="Vallenato",
                    Weight=15
                },
                new V160Row
                {
                    Genre="Viejoteca",
                    Weight=10
                },
                new V160Row
                {
                    Genre="Villancicos",
                    Weight=5
                },
                new V160Row
                {
                    Genre="Crossover",
                    Weight=0
                }
            }
        };
    }

    // LECTURA DE ETIQUETAS
    // LOS ARCHIVOS MUSICALES NO SE MODIFICAN

    V160Meta V160ReadMeta(string path)
    {
        var info=new FileInfo(path);

        using var file=TagLib.File.Create(path);

        var performers=file.Tag.Performers
            ??Array.Empty<string>();

        if(performers.Length==0)
        {
            performers=file.Tag.AlbumArtists
                ??Array.Empty<string>();
        }

        return new V160Meta
        {
            Size=info.Length,

            Modified=
                info.LastWriteTimeUtc.Ticks,

            Title=file.Tag.Title??"",

            Artists=performers
                .Where(x=>
                    !string.IsNullOrWhiteSpace(x))
                .Select(x=>x.Trim())
                .Distinct(
                    StringComparer.OrdinalIgnoreCase)
                .ToArray(),

            Genre=file.Tag.FirstGenre??"",

            Seconds=file.Properties
                .Duration.TotalSeconds
        };
    }

    // 1.6.9: indice persistente local. La consulta normal no enumera archivos musicales.
    static readonly SemaphoreSlim v169IndexGate=new(1,1);
    static string V169Root(string path)=>System.IO.Path.TrimEndingDirectorySeparator(System.IO.Path.GetFullPath(path));

    void V171IndexArtists(SqliteConnection db,string root,Dictionary<string,V160Meta> metadata,CancellationToken token)
    {
        using var tx=db.BeginTransaction();
        using(var clear=db.CreateCommand())
        {
            clear.Transaction=tx;clear.CommandText="DELETE FROM artist_map171 WHERE root=$root";
            clear.Parameters.AddWithValue("$root",root);clear.ExecuteNonQuery();
        }
        using(var insert=db.CreateCommand())
        {
            insert.Transaction=tx;insert.CommandText="INSERT OR IGNORE INTO artist_map171(root,artist,path,name) VALUES($root,$artist,$path,$name)";
            insert.Parameters.AddWithValue("$root",root);
            var key=insert.Parameters.Add("$artist",SqliteType.Text);var path=insert.Parameters.Add("$path",SqliteType.Text);var name=insert.Parameters.Add("$name",SqliteType.Text);
            int scanned=0;
            foreach(var pair in metadata)
            {
                token.ThrowIfCancellationRequested();
                if(++scanned%64==0)V1747IoGuard.Checkpoint(token);
                path.Value=pair.Key;
                var track=new V160Track {Path=pair.Key,Meta=pair.Value};
                foreach(string a in V171ArtistNames(track))
                {
                    string k=V161Normalize(a);if(k.Length==0)continue;
                    key.Value=k;name.Value=a;insert.ExecuteNonQuery();
                }
            }
        }
        using(var mark=db.CreateCommand())
        {
            mark.Transaction=tx;mark.CommandText="INSERT OR REPLACE INTO artist_roots171(root,updated) SELECT root,updated FROM roots WHERE root=$root";
            mark.Parameters.AddWithValue("$root",root);mark.ExecuteNonQuery();
        }
        token.ThrowIfCancellationRequested();tx.Commit();
    }

    Dictionary<string,V160Meta> V171ReadIndexed(SqliteConnection db,string root,V160Profile profile,CancellationToken token)
    {
        var result=new Dictionary<string,V160Meta>(StringComparer.OrdinalIgnoreCase);
        using var cmd=db.CreateCommand();cmd.Parameters.AddWithValue("$root",root);
        string sql="SELECT path,meta FROM tracks WHERE root=$root";
        if(profile.Mode==3)
        {
            // Select genre paths and named artists only. Each artist lookup uses the composite index.
            var clauses=new List<string>();int n=0;
            foreach(var r in profile.Rows.Where(x=>x.Weight>0&&!x.IsArtist))
            {
                string folder=V169Root(r.Folder);
                string prefix=folder.EndsWith(System.IO.Path.DirectorySeparatorChar)?folder:folder+System.IO.Path.DirectorySeparatorChar;
                string arg="$p"+(n++);cmd.Parameters.AddWithValue(arg,prefix);
                clauses.Add("substr(path,1,length("+arg+"))="+arg+" COLLATE V171PATH");
            }
            if(profile.Rows.Any(r=>r.IsArtist&&r.Weight>0))
            {
                string root171=V169Root(profile.MusicRoot);
                string prefix=root171.EndsWith(System.IO.Path.DirectorySeparatorChar)?root171:root171+System.IO.Path.DirectorySeparatorChar;
                cmd.Parameters.AddWithValue("$artistRoot",prefix);
                foreach(var r in profile.Rows.Where(x=>x.IsArtist&&x.Weight>0))
                {
                    string arg="$a"+(n++);cmd.Parameters.AddWithValue(arg,V161Normalize(r.Genre));
                    clauses.Add("(substr(path,1,length($artistRoot))=$artistRoot COLLATE V171PATH AND path IN (SELECT path FROM artist_map171 WHERE root=$root AND artist="+arg+"))");
                }
            }
            sql+=" AND ("+(clauses.Count==0?"0":string.Join(" OR ",clauses))+")";
        }
        cmd.CommandText=sql;
        using var reader=cmd.ExecuteReader();
        int readRows=0;
        while(reader.Read())
        {
            token.ThrowIfCancellationRequested();
            if(++readRows%128==0)V1747IoGuard.Checkpoint(token);
            var meta=JsonSerializer.Deserialize<V160Meta>(reader.GetString(1));
            if(meta!=null)result[reader.GetString(0)]=meta;
        }
        return result;
    }

    V160Library V160Scan(List<V160Row> rows,V160Profile profile,IProgress<string> progress,
        CancellationToken token,bool force=false)
    {
        v169IndexGate.Wait(token);
        try
        {
            using var background=V1747IoGuard.Background();
            V1747IoGuard.Checkpoint(token,0,progress);
            var library=new V160Library();
            var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var dbPath=System.IO.Path.Combine(V160Directory(),"biblioteca-169.sqlite");
            using var db=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=dbPath,DefaultTimeout=15}.ToString());
            db.Open();
            db.CreateCollation("V171PATH",(a,b)=>StringComparer.OrdinalIgnoreCase.Compare(a,b));
            using(var cmd=db.CreateCommand())
            {
                cmd.CommandText=@"CREATE TABLE IF NOT EXISTS roots(root TEXT PRIMARY KEY COLLATE NOCASE, updated TEXT NOT NULL);
                    CREATE TABLE IF NOT EXISTS tracks(root TEXT COLLATE NOCASE NOT NULL,path TEXT COLLATE NOCASE NOT NULL,
                    size INTEGER NOT NULL,modified INTEGER NOT NULL,meta TEXT NOT NULL,PRIMARY KEY(root,path));
                    CREATE TABLE IF NOT EXISTS artist_map171(root TEXT COLLATE NOCASE NOT NULL,artist TEXT NOT NULL,path TEXT COLLATE NOCASE NOT NULL,name TEXT NOT NULL,PRIMARY KEY(root,artist,path));
                    CREATE TABLE IF NOT EXISTS artist_roots171(root TEXT PRIMARY KEY COLLATE NOCASE,updated TEXT NOT NULL);";
                cmd.ExecuteNonQuery();
            }
            Dictionary<string,V160Meta> legacy=null;
            int reused=0, refreshed=0, freshRead=0;
            var extensions=new HashSet<string>(new[]{".mp3",".wav",".ogg",".opus",".flac",".m4a",".aac",".wma",".aiff"},StringComparer.OrdinalIgnoreCase);
            foreach(var row in rows)
            {
                V1747IoGuard.Checkpoint(token,0,progress);
                string root=V169Root(row.Folder);
                bool exists;
                using(var cmd=db.CreateCommand())
                {
                    cmd.CommandText="SELECT 1 FROM roots WHERE root=$root";
                    cmd.Parameters.AddWithValue("$root",root);
                    exists=cmd.ExecuteScalar()!=null;
                }
                bool mapped=false;
                using(var check=db.CreateCommand())
                {
                    check.CommandText="SELECT 1 FROM artist_roots171 a JOIN roots r ON a.root=r.root AND a.updated=r.updated WHERE a.root=$root";
                    check.Parameters.AddWithValue("$root",root);mapped=check.ExecuteScalar()!=null;
                }
                var old=new Dictionary<string,V160Meta>(StringComparer.OrdinalIgnoreCase);
                if(force||!exists||!mapped)
                using(var cmd=db.CreateCommand())
                {
                    cmd.CommandText="SELECT path,meta FROM tracks WHERE root=$root";
                    cmd.Parameters.AddWithValue("$root",root);
                    using var reader=cmd.ExecuteReader();
                    int readRows=0;
                    while(reader.Read())
                    {
                        token.ThrowIfCancellationRequested();
                        if(++readRows%128==0)V1747IoGuard.Checkpoint(token,0,progress);
                        var meta=JsonSerializer.Deserialize<V160Meta>(reader.GetString(1));
                        if(meta!=null)old[reader.GetString(0)]=meta;
                    }
                }
                var current=old;
                if(force||!exists)
                {
                    if(!Directory.Exists(root))throw new IOException("Carpeta no disponible: "+root);
                    if(legacy==null&&!exists)
                    {
                        legacy=new(StringComparer.OrdinalIgnoreCase);
                        try
                        {
                            if(File.Exists(V160CachePath()))
                            {
                                var data=JsonSerializer.Deserialize<Dictionary<string,V160Meta>>(File.ReadAllText(V160CachePath()));
                                if(data!=null)foreach(var pair in data)legacy[pair.Key]=pair.Value;
                            }
                        }
                        catch{}
                    }
                    current=new Dictionary<string,V160Meta>(StringComparer.OrdinalIgnoreCase);
                    var options=new EnumerationOptions{RecurseSubdirectories=true,IgnoreInaccessible=true,AttributesToSkip=FileAttributes.ReparsePoint};
                    int scanned=0;
                    progress.Report("Actualizando indice: "+row.Genre+"...");
                    foreach(var raw in Directory.EnumerateFiles(root,"*",options))
                    {
                        V1747IoGuard.Checkpoint(token,10,progress);
                        if(!extensions.Contains(System.IO.Path.GetExtension(raw)))continue;
                        string path=System.IO.Path.GetFullPath(raw);
                        if(++scanned%50==0)progress.Report("Indexando "+row.Genre+" | "+scanned+" archivos | "+freshRead+" etiquetas nuevas");
                        try
                        {
                            var info=new FileInfo(path);
                            if(!old.TryGetValue(path,out var meta)&&legacy!=null)legacy.TryGetValue(path,out meta);
                            if(meta==null||meta.Size!=info.Length||meta.Modified!=info.LastWriteTimeUtc.Ticks)
                            {
                                V1747IoGuard.Checkpoint(token,20,progress);
                                meta=V160ReadMeta(path);
                                freshRead++;
                            }
                            current[path]=meta;
                        }
                        catch(OperationCanceledException){throw;}
                        catch{library.Skipped++;}
                    }
                    V1747IoGuard.Checkpoint(token,0,progress);
                    // Una cancelacion o fallo de enumeracion no destruye el indice anterior.
                    using var tx=db.BeginTransaction();
                    using(var cmd=db.CreateCommand())
                    {
                        cmd.Transaction=tx;
                        cmd.CommandText="DELETE FROM tracks WHERE root=$root AND path=$path";
                        cmd.Parameters.AddWithValue("$root",root);
                        var pathParam=cmd.Parameters.Add("$path",SqliteType.Text);
                        int removed=0;
                        foreach(var path in old.Keys.Where(x=>!current.ContainsKey(x)))
                        {
                            token.ThrowIfCancellationRequested();
                            if(++removed%64==0)V1747IoGuard.Checkpoint(token,0,progress);
                            pathParam.Value=path;cmd.ExecuteNonQuery();
                        }
                    }
                    using(var cmd=db.CreateCommand())
                    {
                        cmd.Transaction=tx;
                        cmd.CommandText="INSERT OR REPLACE INTO tracks(root,path,size,modified,meta) VALUES($root,$path,$size,$modified,$meta)";
                        cmd.Parameters.AddWithValue("$root",root);
                        var pathParam=cmd.Parameters.Add("$path",SqliteType.Text);
                        var sizeParam=cmd.Parameters.Add("$size",SqliteType.Integer);
                        var modifiedParam=cmd.Parameters.Add("$modified",SqliteType.Integer);
                        var metaParam=cmd.Parameters.Add("$meta",SqliteType.Text);
                        int written=0;
                        foreach(var pair in current)
                        {
                            token.ThrowIfCancellationRequested();
                            if(++written%64==0)V1747IoGuard.Checkpoint(token,0,progress);
                            if(old.TryGetValue(pair.Key,out var prior)&&ReferenceEquals(prior,pair.Value))continue;
                            pathParam.Value=pair.Key;sizeParam.Value=pair.Value.Size;modifiedParam.Value=pair.Value.Modified;
                            metaParam.Value=JsonSerializer.Serialize(pair.Value);cmd.ExecuteNonQuery();
                        }
                    }
                    using(var cmd=db.CreateCommand())
                    {
                        cmd.Transaction=tx;
                        cmd.CommandText="INSERT OR REPLACE INTO roots(root,updated) VALUES($root,$updated)";
                        cmd.Parameters.AddWithValue("$root",root);
                        cmd.Parameters.AddWithValue("$updated",DateTime.UtcNow.ToString("O"));cmd.ExecuteNonQuery();
                    }
                    token.ThrowIfCancellationRequested();tx.Commit();refreshed++;
                }
                else {reused++;progress.Report("Consultando indice: "+row.Genre);}
                if(force||!exists||!mapped)
                {
                    progress.Report("Preparando indice de artistas: "+row.Genre);
                    V171IndexArtists(db,root,current,token);
                }
                // Use only relevant tracks, and load a distinct catalog for search/autocomplete.
                current=V171ReadIndexed(db,root,profile,token);
                if(profile.Mode==3)
                using(var names=db.CreateCommand())
                {
                    names.CommandText="SELECT DISTINCT name FROM artist_map171 WHERE root=$root";
                    names.Parameters.AddWithValue("$root",root);
                    using var nr=names.ExecuteReader();
                    while(nr.Read()){token.ThrowIfCancellationRequested();library.CatalogArtists.Add(nr.GetString(0));}
                }
                foreach(var pair in current)
                {
                    token.ThrowIfCancellationRequested();
                    if(!seen.Add(pair.Key)){library.Duplicates++;continue;}
                    var meta=pair.Value;
                    if(!double.IsFinite(meta.Seconds)||meta.Seconds<=0){library.Skipped++;continue;}
                    if(meta.Artists==null||meta.Artists.Length==0)library.Unknown++;
                    library.Tracks.Add(new V160Track{Path=pair.Key,Genre=row.Genre,Meta=meta});
                }
            }
            library.IndexStatus=$"Indice: {reused} carpetas reutilizadas, {refreshed} actualizadas, {freshRead} etiquetas leidas";
            return library;
        }
        finally {v169IndexGate.Release();}
    }

    // COMPROBAR SEPARACION DE ARTISTAS
    // Y REPETICION DE CANCIONES

    IEnumerable<string> V163RotationArtists(V160Track track,V160Profile profile)
    {
        if(track.RotationKeys!=null)return track.RotationKeys;
        var names=V160Artists(track).AsEnumerable();
        if(profile.Mode==3)
            names=names.Concat(profile.Rows.Where(r=>r.IsArtist&&V163MatchesArtist(track,r.Genre)).Select(r=>r.Genre));
        return track.RotationKeys=names.Select(V161Normalize).Where(a=>a.Length>0).Distinct().ToArray();
    }

    bool V160Eligible(
        V160Track track,
        V160Profile profile,
        double now,
        HashSet<string> used,
        Dictionary<string,double> lastSong,
        Dictionary<string,double> lastArtist)
    {
        foreach(string key in V1722Keys(track))
        {
            if(profile.Unique&&used.Contains(key))return false;
            if(profile.SongGap>0&&lastSong.TryGetValue(key,out double songEnd)&&now-songEnd<profile.SongGap*60)return false;
        }

        if(profile.ArtistGap>0)
        {
            foreach(string artist in
                V163RotationArtists(track,profile))
            {
                if(lastArtist.TryGetValue(
                    artist,
                    out double artistEnd)
                    &&now-artistEnd
                        <profile.ArtistGap*60)
                    return false;
            }
        }

        return true;
    }

    // ROTACION EQUILIBRADA POR PORCENTAJES

    V160Result V160Generate(
        V160Library library,
        V160Profile profile,
        System.Threading.CancellationToken token,IReadOnlyList<string> reserved=null)
    {
        using var background=V1747IoGuard.Background();
        V1747IoGuard.Checkpoint(token);
        var result=new V160Result();

        var weights=
            new Dictionary<string,int>(
                StringComparer.OrdinalIgnoreCase);

        bool artistMode=profile.Mode==1;

        bool mixed=profile.Mode==3;
        bool filterArtists=profile.Mode==1||profile.Mode==2;

        var selected=new HashSet<string>(
            profile.Artists.Select(V160Key));

        if(artistMode)
        {
            weights["Especial"]=100;
        }
        else
        {
            foreach(var row in profile.Rows)
            {
                if(row.Weight>0)
                    weights[mixed?V163GroupKey(row):row.Genre]=row.Weight;
            }
        }

        var groups=
            new Dictionary<string,List<V160Track>>(
                StringComparer.OrdinalIgnoreCase);

        foreach(var weight in weights)
        {
            groups[weight.Key]=new List<V160Track>();

            result.Counts[weight.Key]=0;
        }

        int scanned=0;
        foreach(var track in library.Tracks)
        {
            token.ThrowIfCancellationRequested();
            if(++scanned%128==0)V1747IoGuard.Checkpoint(token);
            track.RotationKeys=null;

            if(filterArtists
                &&!V160Artists(track).Any(
                    a=>selected.Contains(
                        V160Key(a))))
                continue;

            if(mixed)
            {
                foreach(var row in profile.Rows)
                    if(row.Weight>0&&V163MatchesRow(track,row,profile))
                        groups[V163GroupKey(row)].Add(track);
                continue;
            }

            string genre=artistMode
                ?"Especial":track.Genre;

            if(groups.TryGetValue(
                genre,out var group))
            {
                group.Add(track);
            }
        }

        if(mixed)
        {
            var empty=groups.Where(g=>g.Value.Count==0).Select(g=>g.Key).ToArray();
            if(empty.Length>0)
                throw new Exception("Sin canciones disponibles para: "+string.Join(", ",empty));
        }

        var used=new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        var lastSong=
            new Dictionary<string,double>();

        var lastArtist=
            new Dictionary<string,double>();

        V172SeedHistory(library,profile,lastSong,lastArtist,used,reserved,token);
        double target=profile.Minutes*60.0;

        while(result.Seconds<target)
        {
            V1747IoGuard.Checkpoint(token);

            // PRIORIZAR EL GENERO MAS ATRASADO
            // RESPECTO A SU PORCENTAJE

            var order=weights.Keys
                .OrderByDescending(g=>
                    weights[g]*
                    (result.Tracks.Count+1)/100.0
                    -result.Counts[g])
                .ThenBy(g=>Random.Shared.Next())
                .ToArray();

            V160Track chosen=null;

            string chosenGenre="";

            foreach(string genre in order)
            {
                var tracks=groups[genre];

                if(tracks.Count==0)
                    continue;

                int start=Random.Shared.Next(
                    tracks.Count);

                for(int i=0;i<tracks.Count;i++)
                {
                    if(i%500==0)
                        V1747IoGuard.Checkpoint(token);

                    var candidate=
                        tracks[
                            (start+i)%tracks.Count];

                    if(!V160Eligible(
                        candidate,profile,
                        result.Seconds,
                        used,lastSong,lastArtist))
                        continue;

                    chosen=candidate;

                    chosenGenre=genre;

                    break;
                }

                if(chosen!=null)
                    break;
            }

            // NO ROMPER REGLAS DE REPETICION
            // SI NO HAY CANCIONES DISPONIBLES

            if(chosen==null)
                break;

            result.Tracks.Add(chosen);

            result.Counts[chosenGenre]++;

            result.Seconds+=chosen.Meta.Seconds;

            foreach(string songKey in V1722Keys(chosen))
            {
                used.Add(songKey);
                lastSong[songKey]=result.Seconds;
            }

            foreach(string artist in
                V163RotationArtists(chosen,profile))
            {
                lastArtist[artist]=
                    result.Seconds;
            }
        }

        result.Complete=
            result.Seconds>=target;

        return result;
    }

    string V160Time(double seconds)
    {
        return
            ((int)(seconds/3600))
                .ToString("00")+":"+
            ((int)(seconds/60)%60)
                .ToString("00")+":"+
            ((int)seconds%60)
                .ToString("00");
    }

    string V163RootFile()=>System.IO.Path.Combine(V160Directory(),"raiz-musical.json");

    string V163LoadRoot()
    {
        try
        {
            var file=V163RootFile();
            if(File.Exists(file))
                return JsonSerializer.Deserialize<string>(File.ReadAllText(file))??"";
        }
        catch{}
        return "";
    }

    string V163GroupKey(V160Row row)=> (row.IsArtist?"Artista: ":"Genero: ")+row.Genre;

    string V160Signature(V160Profile profile)
    {
        return JsonSerializer.Serialize(new {
            profile.Mode, profile.MusicRoot,
            Rows=profile.Rows.Select(x=>new {x.Genre,x.Folder,x.IsArtist,Active=profile.Mode==1||x.Weight>0})
        });
    }

    bool V163InFolder(string path,string folder)
    {
        if(string.IsNullOrWhiteSpace(folder))return false;
        try
        {
            string root=System.IO.Path.TrimEndingDirectorySeparator(System.IO.Path.GetFullPath(folder));
            if(!root.EndsWith(System.IO.Path.DirectorySeparatorChar))
                root+=System.IO.Path.DirectorySeparatorChar;
            return System.IO.Path.GetFullPath(path).StartsWith(root,StringComparison.OrdinalIgnoreCase);
        }
        catch {return false;}
    }

    string V163FilenameArtist(string path)
    {
        string name=System.IO.Path.GetFileNameWithoutExtension(path);
        var parts=name.Split(new[]{" - "," – "," — "},2,StringSplitOptions.None);
        return parts.Length==2?parts[0].Trim():"";
    }

    IEnumerable<string> V171ArtistNames(V160Track track)
    {
        var artists=track.Meta.Artists??Array.Empty<string>();
        foreach(string a in artists)if(!string.IsNullOrWhiteSpace(a))yield return a;
        string filename=System.IO.Path.GetFileNameWithoutExtension(track.Path);
        var parts=filename.Split(new[]{" - "," – "," — "},2,StringSplitOptions.None);
        if(parts.Length==2)
        {
            // Keep existing prefix matching; reverse order is a fallback for missing tags.
            if(!string.IsNullOrWhiteSpace(parts[0]))yield return parts[0].Trim();
            if(artists.Length==0&&!string.IsNullOrWhiteSpace(parts[1]))yield return parts[1].Trim();
        }
    }

    HashSet<string> V171ArtistKeys(V160Track track)=>track.ArtistKeys??=new HashSet<string>(V171ArtistNames(track).Select(V161Normalize).Where(x=>x.Length>0),StringComparer.Ordinal);

    bool V163MatchesArtist(V160Track track,string artist)
    {
        string key=V161Normalize(artist);
        return key.Length>0&&V171ArtistKeys(track).Contains(key);
    }

    bool V163MatchesRow(V160Track track,V160Row row,V160Profile profile)
    {
        if(row.IsArtist)
            return V163InFolder(track.Path,profile.MusicRoot)&&V163MatchesArtist(track,row.Genre);
        if(!V163InFolder(track.Path,row.Folder))return false;
        // Un artista con cupo propio se reserva a ese cupo, no al genero.
        return !profile.Rows.Any(r=>r.IsArtist&&r.Weight>0&&
            V163InFolder(track.Path,profile.MusicRoot)&&V163MatchesArtist(track,r.Genre));
    }

    List<V160Row> V163ScanRows(V160Profile profile)
    {
        if(profile.Mode!=3&&profile.Rows.Any(r=>r.IsArtist))
            throw new Exception("Selecciona el modo Mixto por porcentajes para usar filas de artistas.");
        var rows=profile.Rows.Where(r=>!r.IsArtist&&(profile.Mode==1||r.Weight>0)&&!string.IsNullOrWhiteSpace(r.Folder)).ToList();
        if(profile.Mode==3)
        {
            if(profile.Rows.Any(r=>r.Weight>0&&!r.IsArtist&&string.IsNullOrWhiteSpace(r.Folder)))
                throw new Exception("Asigna carpeta a cada genero activo.");
            if(profile.Rows.Any(r=>r.IsArtist&&r.Weight>0)&&!Directory.Exists(profile.MusicRoot))
                throw new Exception("Selecciona una carpeta raiz musical disponible.");
            if(profile.Rows.Any(r=>r.IsArtist&&r.Weight>0)&&Directory.Exists(profile.MusicRoot))
                rows.Insert(0,new V160Row {Genre="Raiz musical",Folder=profile.MusicRoot});
        }
        if(rows.Count==0)throw new Exception("Selecciona al menos una carpeta musical.");
        foreach(var row in rows)
            if(!Directory.Exists(row.Folder))throw new Exception("Carpeta no disponible: "+row.Genre);
        // En modo mixto la pertenencia se calcula por ruta; no hace falta recorrer subcarpetas dos veces.
        if(profile.Mode==3)
        {
            var compact=new List<V160Row>();
            foreach(var row in rows.OrderBy(r=>System.IO.Path.GetFullPath(r.Folder).Length))
                if(!compact.Any(r=>V163InFolder(System.IO.Path.Combine(row.Folder,"__archivo__"),r.Folder)))
                    compact.Add(row);
            return compact;
        }
        return rows;
    }

    

    // DICIEMBRE STUDIO PRO 1.6.3
    // SEGURIDAD DE OPERACION EN VIVO

    bool v161Installed;

    V161Browser v161LastBrowser;

    V161SeekFilter v161SeekFilter;

    void V161Install()
    {
        if(v161Installed)return;

        v161Installed=true;

        // La lista no tiene acciones de reproduccion por clic.

        V161BuildBrowsers();

        v161SeekFilter=
            new V161SeekFilter(this);

        Application.AddMessageFilter(
            v161SeekFilter);

        FormClosed+=(_,_)=>{
            if(v161SeekFilter!=null)
            {
                Application.RemoveMessageFilter(
                    v161SeekFilter);

                v161SeekFilter.Dispose();
            }
        };
    }

    // ADELANTAR Y RETROCEDER
    // SOLO LA PISTA ACTIVA

    ProgressBar V161DeckProgress()
    {
        return progressA!=null&&progressA.Visible?progressA:null;
    }

    double V161SeekDuration(
        object target)
    {
        lock(audio.Sync)
        {
            if(target==null
                ||!ReferenceEquals(
                    current,target)
                ||current.Ended
                ||next!=null)
                return 0;

            return current.CanSeek?current.Duration:0;
        }
    }

    bool V161Seek(
        object target,double ratio)
    {
        try
        {
            lock(audio.Sync)
            {
                if(target==null
                    ||!ReferenceEquals(
                        current,target)
                    ||current.Ended
                    ||next!=null)
                    return false;

                if(!current.CanSeek)return false;
                double duration=current.Duration;

                if(duration<=0)
                    return false;

                double seconds=Math.Clamp(
                    ratio*duration,
                    0,
                    Math.Max(0,duration-0.25));

                return current.Seek(seconds);
            }
        }
        catch
        {
            return false;
        }
    }

    // CAPTURAR ARRASTRE DE LA BARRA
    // APLICAR SOLAMENTE AL SOLTAR

    sealed class V161SeekFilter:
        IMessageFilter,IDisposable
    {
        readonly Studio owner;

        readonly ToolTip tip=new ToolTip();

        ProgressBar bar;

        object target;

        double duration;

        public V161SeekFilter(Studio studio)
        {
            owner=studio;
        }

        double Ratio()
        {
            if(bar==null)return 0;

            Point p=bar.PointToClient(
                Cursor.Position);

            return Math.Clamp(
                p.X/
                (double)Math.Max(1,bar.Width-1),
                0,1);
        }

        void Cancel()
        {
            if(bar!=null
                &&!bar.IsDisposed)
            {
                bar.Capture=false;
                tip.Hide(bar);
            }

            bar=null;
            target=null;
        }

        public bool PreFilterMessage(
            ref Message m)
        {
            if(owner.IsDisposed)
                return false;

            // BOTON IZQUIERDO PRESIONADO

            if(m.Msg==0x0201)
            {
                var control=
                    Control.FromHandle(m.HWnd)
                        as ProgressBar;

                if(control==null)
                    return false;

                if(!ReferenceEquals(
                    control,
                    owner.V161DeckProgress()))
                    return false;

                Cancel();

                target=owner.current;

                duration=
                    owner.V161SeekDuration(
                        target);

                if(duration<=0)
                    return false;

                bar=control;

                bar.Capture=true;

                tip.Show(
                    "Mover posicion",
                    bar,5,-24,1000);

                return true;
            }

            if(bar==null)
                return false;

            // MOSTRAR TIEMPO AL ARRASTRAR

            if(m.Msg==0x0200)
            {
                if((Control.MouseButtons
                    &MouseButtons.Left)==0)
                {
                    Cancel();
                    return false;
                }

                string time=
                    TimeSpan.FromSeconds(
                        Ratio()*duration)
                        .ToString(@"hh\:mm\:ss");

                tip.Show(
                    time,bar,5,-24,1000);

                return true;
            }

            // APLICAR AL SOLTAR

            if(m.Msg==0x0202)
            {
                double ratio=Ratio();

                object track=target;

                Cancel();

                owner.V161Seek(
                    track,ratio);

                return true;
            }

            // CANCELAR SI SE PIERDE EL CONTROL

            if(m.Msg==0x001F
                ||m.Msg==0x0215)
            {
                Cancel();
            }

            return false;
        }

        public void Dispose()
        {
            Cancel();
            tip.Dispose();
        }
    }

    // DOS EXPLORADORES INDEPENDIENTES
    // SIN INDEXACION MUSICAL

    public sealed class V161FolderState
    {
        public string Root
            {get;set;}="";

        public string Path
            {get;set;}="";

        public string Query
            {get;set;}="";
    }

    sealed class V161File
    {
        public string Path="";

        public bool Folder;

        public int Score;

        public override string ToString()
        {
            string name=
                System.IO.Path.GetFileName(
                    Path.TrimEnd('\\','/'));

            return Folder
                ?"📁 "+name
                :"♫ "+name;
        }
    }

    static bool V161IsMusic(string path)
    {
        string ext=System.IO.Path
            .GetExtension(path)
            .ToLowerInvariant();

        return new[]{
            ".mp3",".wav",".ogg",".opus",
            ".flac",".m4a",".aac",".wma",
            ".aiff"
        }.Contains(ext);
    }

    // IGNORAR TILDES, MAYUSCULAS
    // Y SIGNOS DE PUNTUACION

    static string V161Normalize(
        string value)
    {
        string text=(value??"")
            .Normalize(
                System.Text.NormalizationForm
                    .FormD);

        var result=
            new System.Text.StringBuilder();

        foreach(char c in text)
        {
            if(System.Globalization
                .CharUnicodeInfo
                .GetUnicodeCategory(c)
                ==
                System.Globalization
                .UnicodeCategory.NonSpacingMark)
                continue;

            if(char.IsLetterOrDigit(c))
            {
                result.Append(
                    char.ToLowerInvariant(c));
            }
            else
            {
                result.Append(' ');
            }
        }

        return string.Join(" ",
            result.ToString().Split(
                ' ',
                StringSplitOptions
                    .RemoveEmptyEntries));
    }

    // DISTANCIA DE EDICION PARA
    // ERRORES PEQUENOS DE ESCRITURA

    static int V161Distance(
        string a,string b)
    {
        int[] prev=
            new int[b.Length+1];

        int[] curr=
            new int[b.Length+1];

        for(int j=0;j<=b.Length;j++)
            prev[j]=j;

        for(int i=1;i<=a.Length;i++)
        {
            curr[0]=i;

            for(int j=1;j<=b.Length;j++)
            {
                int cost=
                    a[i-1]==b[j-1]?0:1;

                curr[j]=Math.Min(
                    Math.Min(
                        curr[j-1]+1,
                        prev[j]+1),
                    prev[j-1]+cost);
            }

            var swap=prev;
            prev=curr;
            curr=swap;
        }

        return prev[b.Length];
    }

    // COINCIDENCIA EXACTA PRIMERO
    // DESPUES PALABRAS Y APROXIMACIONES

    static int V161Match(
        string filename,string query)
    {
        string name=
            V161Normalize(filename);

        if(name.Contains(query))
            return 0;

        var words=name.Split(
            ' ',
            StringSplitOptions
                .RemoveEmptyEntries);

        var terms=query.Split(
            ' ',
            StringSplitOptions
                .RemoveEmptyEntries);

        int score=0;

        foreach(string term in terms)
        {
            if(name.Contains(term))
            {
                score+=2;
                continue;
            }

            int limit=
                term.Length>=7?2:
                term.Length>=4?1:0;

            if(limit==0)
                return -1;

            int best=999;

            foreach(string word in words)
            {
                if(Math.Abs(
                    word.Length-term.Length)
                    >limit)
                    continue;

                best=Math.Min(
                    best,
                    V161Distance(
                        word,term));
            }

            if(best>limit)
                return -1;

            score+=10+best;
        }

        return score;
    }

    // LECTURA DIRECTA DE CARPETAS
    // SIN CACHE NI BASE DE DATOS

    static List<V161File> V161ReadFiles(
        string path,
        string query,
        System.Threading.CancellationToken token)
    {
        var results=
            new List<V161File>();

        if(!Directory.Exists(path))
            return results;

        bool search=
            !string.IsNullOrWhiteSpace(query);

        string normalized=
            V161Normalize(query);

        if(search&&normalized.Length==0)
            return results;

        var options=new EnumerationOptions
        {
            RecurseSubdirectories=search,

            IgnoreInaccessible=true,

            AttributesToSkip=
                FileAttributes.ReparsePoint
        };

        if(!search)
        {
            foreach(string folder in
                Directory.EnumerateDirectories(
                    path,"*",options))
            {
                token.ThrowIfCancellationRequested();

                results.Add(new V161File
                {
                    Path=folder,
                    Folder=true
                });
            }
        }

        foreach(string file in
            Directory.EnumerateFiles(
                path,"*",options))
        {
            token.ThrowIfCancellationRequested();

            if(!V161IsMusic(file))
                continue;

            int score=search
                ?V161Match(
                    System.IO.Path
                        .GetFileNameWithoutExtension(
                            file),
                    normalized)
                :0;

            if(score<0)
                continue;

            results.Add(new V161File
            {
                Path=file,
                Folder=false,
                Score=score
            });
        }

        return results
            .OrderByDescending(x=>x.Folder)
            .ThenBy(x=>x.Score)
            .ThenBy(x=>
                System.IO.Path.GetFileName(
                    x.Path),
                StringComparer
                    .OrdinalIgnoreCase)
            .ToList();
    }

    // 1.7.2.2: cabina y complacencias.
    Button v1722PadsButton,v1722HourButton;
    CheckBox v1722PadsSetting;
    bool v1722UpdatingPads,v1722SepAutomatic;
    Action v1722OpenAudio;
    Song v1722QuickHour;

    void V1722QuickState()
    {
        if(v1722QuickHour!=null&&!songs.Contains(v1722QuickHour)&&!(v172MotherResume?.Contains(v1722QuickHour)??false))v1722QuickHour=null;
        if(v1722PadsButton!=null)
        {
            bool enabled=config.V142Separators;
            string label=enabled?"AUTO PISADORES ON":"AUTO PISADORES OFF";
            if(v1722PadsButton.Text!=label){v1722PadsButton.Text=label;v1722PadsButton.BackColor=enabled?green:red;}
        }
        if(v1722HourButton!=null)
        {
            string label=v1722QuickHour!=null?"HORA EN COLA":v152Busy&&v171EventHour?"HORA AL AIRE":"HORA OFICIAL";
            if(v1722HourButton.Text!=label){v1722HourButton.Text=label;v1722HourButton.BackColor=label=="HORA OFICIAL"?blue:green;}
        }
    }
    void V1722TogglePads()
    {
        config.V142Separators=!config.V142Separators;
        v142Count=0;
        v142LastTrack=current;
        if(!config.V142Separators&&v1722SepAutomatic)V142StopSeparator();
        if(v1722PadsSetting!=null)
        {
            v1722UpdatingPads=true;
            try{v1722PadsSetting.Checked=config.V142Separators;}finally{v1722UpdatingPads=false;}
        }
        V1722QuickState();Save();
        notice=config.V142Separators?"Pisadores automaticos activados":"Pisadores automaticos desactivados";
    }
    int V1722Anchor()
    {
        var anchor=nextSong??(v152Busy?v152Resume:currentSong);
        return songs.IndexOf(anchor)+1;
    }
    void V1722ToggleHour()
    {
        if(v1722QuickHour!=null)
        {
            songs.Remove(v1722QuickHour);v172MotherResume?.Remove(v1722QuickHour);v1722QuickHour=null;
            notice="Hora manual cancelada";
        }
        else
        {
            if(v152Busy||adRunning||currentSong==null||current==null){notice="Espera una cancion al aire para programar la hora";return;}
            if(endAfterPlaylist){notice="Cancela FIN STREAM para insertar la hora";return;}
            int pos=V1722Anchor();
            if(pos<songs.Count&&songs[pos].Path==V152HourCommand){notice="Ya hay una hora programada como siguiente";return;}
            v1722QuickHour=new Song(V152HourCommand);
            songs.Insert(Math.Clamp(pos,0,songs.Count),v1722QuickHour);
            notice=next!=null?"Hora en cola tras la mezcla activa":"Hora en cola al final de la cancion";
        }
        RefreshLists();Save();V1722QuickState();
    }
    static string V1722Text(string value)=>V161Normalize(value).Replace(" ","");
    static string V1722Pair(string first,string second)
    {
        string a=V1722Text(first),b=V1722Text(second);
        if(a.Length==0||b.Length==0)return "";
        return "pair:"+(string.CompareOrdinal(a,b)<=0?a+"|"+b:b+"|"+a);
    }
    static string V1722FilePair(string path)
    {
        string file=Path.GetFileNameWithoutExtension(path)??"";
        file=System.Text.RegularExpressions.Regex.Replace(file,@"^\s*\d{1,5}\s*[-._]\s*", "");
        var pieces=file.Split(new[]{" - "," – "," — "},2,StringSplitOptions.None);
        return pieces.Length==2?V1722Pair(pieces[0],pieces[1]):"";
    }
    string[] V1722Keys(V160Track track)
    {
        if(track.V1722Keys!=null)return track.V1722Keys;
        var keys=new HashSet<string>(StringComparer.OrdinalIgnoreCase){"path:"+track.Path,V160SongKey(track)};
        string file=Path.GetFileNameWithoutExtension(track.Path)??"";
        string filename=V1722Text(file);
        string pair=V1722FilePair(track.Path);if(pair.Length>0){keys.Add(pair);if(filename.Length>0)keys.Add("name:"+filename);}
        if(track.Meta!=null&&!string.IsNullOrWhiteSpace(track.Meta.Title))
        {
            var artists=(track.Meta.Artists??Array.Empty<string>()).Where(a=>!string.IsNullOrWhiteSpace(a)).OrderBy(V1722Text).ToArray();
            string meta=V1722Pair(string.Join(" ",artists),track.Meta.Title);
            if(meta.Length>0)keys.Add(meta);
        }
        return track.V1722Keys=keys.ToArray();
    }
    static bool V1722SameRequest(string a,string b)
    {
        if(string.Equals(a,b,StringComparison.OrdinalIgnoreCase))return true;
        string p=V1722FilePair(a),q=V1722FilePair(b);
        return p.Length>0&&p==q;
    }
    void V1722AddRequests(IEnumerable<string> files)
    {
        if(endAfterPlaylist){notice="Cancela FIN STREAM para agregar complacencias";return;}
        var paths=files.Where(x=>File.Exists(x)&&V161IsMusic(x)).ToList();
        if(paths.Count==0)return;
        int pos=Math.Clamp(V1722Anchor(),0,songs.Count);
        // Do not jump over a STOP/FIN command; hour and existing requests keep order.
        while(pos<songs.Count&&(songs[pos].V1722Request||songs[pos].Path==V152HourCommand))pos++;
        int added=0,duplicates=0;
        var pendingRequests=songs.Where(x=>x.V1722Request).Select(x=>x.Path).ToList();
        foreach(string path in paths)
        {
            if(pendingRequests.Any(x=>V1722SameRequest(x,path))||
               (currentSong!=null&&!V15IsCommand(currentSong)&&V1722SameRequest(currentSong.Path,path))||
               (nextSong!=null&&!V15IsCommand(nextSong)&&V1722SameRequest(nextSong.Path,path))){duplicates++;continue;}
            // Move a matching ordinary pending entry rather than playing a second copy later.
            int existing=songs.FindIndex(pos,x=>!V15IsCommand(x)&&!x.V1722Request&&!Protected(x)&&V1722SameRequest(x.Path,path));
            if(existing>=0)songs.RemoveAt(existing);
            songs.Insert(pos++,new Song(path){V1722Request=true});
            pendingRequests.Add(path);added++;
        }
        RefreshLists();Save();
        notice=added+" complacencias en cola | "+duplicates+" duplicadas omitidas";
    }
    bool V1722RequestsNext()=>current!=null&&Successor()?.V1722Request==true;

    // AGREGAR A PRINCIPAL
    // SIN REINICIAR LA MUSICA

    void V161AddMain(
        IEnumerable<string> files,
        bool asNext=false)
    {
        var paths=files
            .Where(x=>
                File.Exists(x)&&
                V161IsMusic(x))
            .ToList();

        if(paths.Count==0)
            return;

        if(asNext)
        {
            if(paths.Count!=1)
            {
                MessageBox.Show(this,
                    "Selecciona una sola cancion.",
                    "Siguiente pista");
                return;
            }

            if(next!=null)
            {
                MessageBox.Show(this,
                    "Espera que termine la mezcla.",
                    "Siguiente pista");
                return;
            }
        }

        Song added=null;

        lock(audio.Sync)
        {
            foreach(string path in paths)
            {
                added=new Song(path);

                songs.Add(added);
            }
        }

        RefreshLists();

        Save();

        if(asNext&&added!=null)
        {
            V155MainAction(
                added,"PONER SIGUIENTE");
        }
    }

    bool V161FromActiveFolder()
    {
        if(v161LastBrowser==null)
            return false;

        var paths=
            v161LastBrowser.SelectedFiles();

        if(paths.Count==0)
        {
            MessageBox.Show(this,
                "Selecciona canciones en "+
                "Carpetas 1 o Carpetas 2.",
                "Lista auxiliar");

            return true;
        }

        V154AddFiles(paths);

        return true;
    }

    // CREAR DOS PESTANAS DE MUSICA

    void V161BuildBrowsers()
    {
        var tabs=V154Controls(this)
            .OfType<TabControl>()
            .FirstOrDefault(t=>
                t.TabPages.Cast<TabPage>()
                    .Any(p=>
                        p.Text.Trim()=="Carpetas"));

        if(tabs==null)
        {
            MessageBox.Show(this,
                "No se encontro la pestaña Carpetas.",
                "Studio 1.6.5");

            return;
        }

        var original=tabs.TabPages
            .Cast<TabPage>()
            .First(p=>
                p.Text.Trim()=="Carpetas");

        int index=tabs.TabPages
            .IndexOf(original);

        // CONSERVAR EL EXPLORADOR ANTERIOR
        // COMO RESPALDO INTERNO

        foreach(Control control in
            original.Controls)
        {
            control.Visible=false;
        }

        original.Text="Carpetas 1";

        var second=new TabPage("Carpetas 2")
        {
            BackColor=
                Color.FromArgb(17,29,43)
        };

        tabs.TabPages.Insert(
            index+1,second);

        var firstBrowser=
            new V161Browser(
                this,original,1);

        var secondBrowser=
            new V161Browser(
                this,second,2);

        v161LastBrowser=firstBrowser;

        tabs.SelectedIndexChanged+=(_,_)=>{
            if(tabs.SelectedTab==original)
                v161LastBrowser=firstBrowser;

            if(tabs.SelectedTab==second)
                v161LastBrowser=secondBrowser;
        };

        FormClosed+=(_,_)=>{
            firstBrowser.Cancel();
            secondBrowser.Cancel();
        };
    }

    // EXPLORADOR MUSICAL

    sealed class V161Browser
    {
        readonly Studio owner;

        readonly TabPage page;

        readonly int number;

        readonly ListBox list;

        readonly TextBox search;

        readonly Label status;

        readonly Stack<string> history=new();

        readonly V161FolderState state;

        System.Threading
            .CancellationTokenSource job;

        Point dragStart;

        bool dragAllowed;

        bool searching;

        public V161Browser(
            Studio studio,
            TabPage parent,
            int id)
        {
            owner=studio;
            page=parent;
            number=id;

            state=Load();
            page.UseVisualStyleBackColor=false;
            page.BackColor=V170Surface;
            page.ForeColor=V170Text;

            var layout=
                new TableLayoutPanel
                {
                    Dock=DockStyle.Fill,
                    ColumnCount=1,
                    RowCount=5,
                    Padding=new Padding(3),
                    Margin=new Padding(0),
                    BackColor=V170Surface
                };

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute,30));

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute,30));

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute,27));

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,100));

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute,32));

            // BARRA COMPACTA

            var navigation=new ToolStrip
            {
                Dock=DockStyle.Fill,

                GripStyle=
                    ToolStripGripStyle.Hidden,

                RenderMode=ToolStripRenderMode.System,
                BackColor=
                    Color.FromArgb(25,42,62),

                ForeColor=Color.White,

                CanOverflow=true
            };

            void Nav(
                string title,Action action)
            {
                var button=
                    new ToolStripButton(title);

                button.ForeColor=
                    Color.White;

                button.Click+=(_,_)=>{
                    owner.v161LastBrowser=this;

                    action();
                };

                navigation.Items.Add(button);
            }

            Nav("Atras",Back);

            Nav("Raiz",()=>{
                Go(state.Root);
            });

            Nav("Subir",Up);

            Nav("Elegir carpeta",ChooseRoot);

            Nav("Recargar",()=>{
                Refresh(searching);
            });

            layout.Controls.Add(
                navigation,0,0);

            // BUSCADOR

            var searchRow=
                new TableLayoutPanel
                {
                    Dock=DockStyle.Fill,
                    ColumnCount=3,
                    RowCount=1,
                    Margin=new Padding(0),
                    BackColor=V170Surface
                };

            searchRow.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,100));

            searchRow.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Absolute,78));

            searchRow.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Absolute,30));

            search=new TextBox
            {
                Dock=DockStyle.Fill,

                PlaceholderText=
                    "Artista o cancion...",

                Text=state.Query??"",
                BackColor=V170Input,
                ForeColor=V170Text,
                BorderStyle=BorderStyle.FixedSingle
            };

            searchRow.Controls.Add(
                search,0,0);

            var find=new Button
            {
                Text="BUSCAR",

                Dock=DockStyle.Fill,

                BackColor=
                    Color.FromArgb(25,110,90),

                ForeColor=Color.White,

                FlatStyle=FlatStyle.Flat,

                Margin=new Padding(1)
            };

            find.Click+=(_,_)=>{
                Refresh(true);
            };

            searchRow.Controls.Add(
                find,1,0);

            var clear=new Button
            {
                Text="X",
                FlatStyle=FlatStyle.Flat,
                BackColor=Color.FromArgb(45,67,92),
                ForeColor=V170Text,
                Dock=DockStyle.Fill,

                Margin=new Padding(1)
            };

            clear.Click+=(_,_)=>{
                search.Clear();

                Refresh(false);
            };

            searchRow.Controls.Add(
                clear,2,0);

            search.KeyDown+=(_,e)=>{
                if(e.KeyCode==Keys.Enter)
                {
                    Refresh(true);

                    e.Handled=true;

                    e.SuppressKeyPress=true;
                }

                if(e.KeyCode==Keys.Escape)
                {
                    search.Clear();

                    Refresh(false);

                    e.Handled=true;
                }
            };

            layout.Controls.Add(
                searchRow,0,1);

            status=new Label
            {
                Dock=DockStyle.Fill,

                ForeColor=
                    Color.FromArgb(255,203,104),

                AutoEllipsis=true,
                BackColor=V170Surface,

                TextAlign=
                    ContentAlignment.MiddleLeft
            };

            layout.Controls.Add(
                status,0,2);

            list=new ListBox
            {
                Dock=DockStyle.Fill,

                IntegralHeight=false,
                BorderStyle=BorderStyle.None,
                DrawMode=DrawMode.OwnerDrawFixed,
                ItemHeight=24,

                SelectionMode=
                    SelectionMode.MultiExtended,

                HorizontalScrollbar=true,

                BackColor=
                    Color.FromArgb(24,40,60),

                ForeColor=Color.White,

                Font=new Font(
                    "Segoe UI",10)
            };

            list.ItemHeight=Math.Max(22,list.Font.Height+5);
            list.DrawItem+=(_,e)=>{
                if(e.Index<0||e.Index>=list.Items.Count)return;
                bool selected=(e.State&DrawItemState.Selected)!=0;
                Color bg=selected?Color.FromArgb(30,91,148):
                    e.Index%2==0?Color.FromArgb(24,40,60):Color.FromArgb(29,49,73);
                using(var brush=new SolidBrush(bg))e.Graphics.FillRectangle(brush,e.Bounds);
                var item=list.Items[e.Index] as V161File;
                Color fg=item?.Folder==true?Color.FromArgb(255,203,104):V170Text;
                var rect=new Rectangle(e.Bounds.X+4,e.Bounds.Y,Math.Max(1,e.Bounds.Width-8),e.Bounds.Height);
                TextRenderer.DrawText(e.Graphics,list.Items[e.Index].ToString(),list.Font,rect,fg,
                    TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis);
                if((e.State&DrawItemState.Focus)!=0)e.DrawFocusRectangle();
            };
            layout.Controls.Add(list,0,3);

            // ACCESOS RAPIDOS

            var footer=new ToolStrip
            {
                Dock=DockStyle.Fill,

                GripStyle=
                    ToolStripGripStyle.Hidden,

                RenderMode=ToolStripRenderMode.System,
                BackColor=
                    Color.FromArgb(25,42,62),

                ForeColor=Color.White
            };

            var main=
                new ToolStripButton(
                    "+ Principal");

            main.ForeColor=Color.LightGreen;

            main.Click+=(_,_)=>{
                owner.V161AddMain(
                    SelectedFiles());
            };

            footer.Items.Add(main);

            var aux=
                new ToolStripButton(
                    "+ Auxiliar");

            aux.ForeColor=
                Color.LightSkyBlue;

            aux.Click+=(_,_)=>{
                owner.V154AddFiles(
                    SelectedFiles());
            };

            footer.Items.Add(aux);

            var all=
                new ToolStripButton(
                    "Agregar carpeta");

            all.ForeColor=Color.White;

            all.Click+=(_,_)=>{
                AddFolder();
            };

            footer.Items.Add(all);

            layout.Controls.Add(
                footer,0,4);

            page.Controls.Add(layout);

            layout.BringToFront();

            // MENU CONTEXTUAL

            var context=
                new ContextMenuStrip();

            context.Items.Add(
                "Agregar a principal",
                null,(_,_)=>{
                    owner.V161AddMain(
                        SelectedFiles());
                });

            context.Items.Add(
                "Poner como siguiente",
                null,(_,_)=>{
                    owner.V161AddMain(
                        SelectedFiles(),
                        true);
                });

            context.Items.Add(
                "Agregar a complacencias",
                null,(_,_)=>owner.V1722AddRequests(SelectedFiles()));

            context.Items.Add(
                "Agregar a auxiliar",
                null,(_,_)=>{
                    owner.V154AddFiles(
                        SelectedFiles());
                });

            context.Items.Add(
                new ToolStripSeparator());

            context.Items.Add(
                "Preescuchar cancion",
                null,(_,_)=>{
                    var path=SelectedFiles()
                        .FirstOrDefault();

                    if(path!=null)
                        owner.V155Preview(path);
                });

            context.Items.Add(
                "Detener preescucha",
                null,(_,_)=>{
                    owner.V15StopPre();
                });

            context.Items.Add(
                "Copiar cancion",
                null,(_,_)=>{
                    Copy();
                });

            context.Items.Add(
                "Abrir ubicacion del archivo",
                null,(_,_)=>{
                    var path=SelectedFiles()
                        .FirstOrDefault();

                    if(path==null)return;

                    try
                    {
                        System.Diagnostics
                            .Process.Start(
                                "explorer.exe",
                                "/select,\""+
                                path+"\"");
                    }
                    catch{}
                });

            list.ContextMenuStrip=context;

            list.Enter+=(_,_)=>{
                owner.v161LastBrowser=this;
            };

            list.MouseDown+=(_,e)=>{
                owner.v161LastBrowser=this;

                dragStart=e.Location;

                dragAllowed=
                    e.Button==MouseButtons.Left;

                if(e.Button==MouseButtons.Right)
                {
                    int i=list.IndexFromPoint(
                        e.Location);

                    if(i<0)
                        list.ClearSelected();

                    else if(!list.GetSelected(i))
                    {
                        list.ClearSelected();

                        list.SetSelected(i,true);
                    }
                }
            };

            // ARRASTRAR ARCHIVOS
            // A PRINCIPAL O AUXILIAR

            list.MouseMove+=(_,e)=>{
                if(!dragAllowed
                    ||e.Button!=MouseButtons.Left)
                    return;

                if(Math.Abs(
                    e.X-dragStart.X)<8
                    &&Math.Abs(
                        e.Y-dragStart.Y)<8)
                    return;

                dragAllowed=false;

                var files=SelectedFiles();

                if(files.Count==0)
                    return;

                var data=new DataObject();

                data.SetData(
                    DataFormats.FileDrop,
                    files.ToArray());

                list.DoDragDrop(
                    data,
                    DragDropEffects.Copy);
            };

            list.MouseUp+=(_,_)=>{
                dragAllowed=false;
            };

            // ABRIR CARPETAS CON DOBLE CLIC

            list.MouseDoubleClick+=(_,e)=>{
                if(e.Button!=MouseButtons.Left)
                    return;

                int i=list.IndexFromPoint(
                    e.Location);

                if(i<0)return;

                var item=
                    list.Items[i] as V161File;

                if(item==null)return;

                if(item.Folder)
                    Go(item.Path);

                else
                    owner.V161AddMain(
                        new[]{item.Path});
            };

            list.KeyDown+=(_,e)=>{
                if(e.Control&&e.KeyCode==Keys.C)
                {
                    Copy();

                    e.Handled=true;
                    e.SuppressKeyPress=true;
                }
            };

            Refresh(false);
        }

        string StateFile()
        {
            return System.IO.Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder
                        .LocalApplicationData),
                "DiciembreStudio",
                "carpetas-"+number+".json");
        }

        V161FolderState Load()
        {
            try
            {
                string file=StateFile();

                if(File.Exists(file))
                {
                    var loaded=
                        System.Text.Json
                            .JsonSerializer
                            .Deserialize<
                                V161FolderState>(
                                File.ReadAllText(
                                    file));

                    if(loaded!=null
                        &&Directory.Exists(
                            loaded.Root))
                    {
                        if(!Directory.Exists(
                            loaded.Path))
                        {
                            loaded.Path=
                                loaded.Root;
                        }

                        return loaded;
                    }
                }
            }
            catch{}

            string root=
                owner.folderRoot??"";

            return new V161FolderState
            {
                Root=root,
                Path=root
            };
        }

        void SaveState()
        {
            try
            {
                state.Query=search.Text;

                string file=StateFile();

                Directory.CreateDirectory(
                    System.IO.Path
                        .GetDirectoryName(file));

                owner.V160WriteJson(
                    file,state);
            }
            catch{}
        }

        public void Cancel()
        {
            job?.Cancel();
        }

        public List<string> SelectedFiles()
        {
            return list.SelectedItems
                .Cast<V161File>()
                .Where(x=>!x.Folder)
                .Select(x=>x.Path)
                .ToList();
        }

        void Copy()
        {
            var paths=SelectedFiles();

            if(paths.Count==0)
                return;

            try
            {
                var files=
                    new System.Collections
                        .Specialized
                        .StringCollection();

                files.AddRange(
                    paths.ToArray());

                Clipboard.SetFileDropList(
                    files);
            }
            catch{}
        }

        void ChooseRoot()
        {
            using var dialog=
                new FolderBrowserDialog
                {
                    Description=
                        "Carpeta musical "+number
                };

            if(Directory.Exists(state.Root))
                dialog.SelectedPath=state.Root;

            if(dialog.ShowDialog(owner)
                !=DialogResult.OK)
                return;

            state.Root=dialog.SelectedPath;
            state.Path=state.Root;

            history.Clear();

            search.Clear();

            Refresh(false);
        }

        void Go(string path)
        {
            if(!Directory.Exists(path))
                return;

            if(!string.Equals(
                state.Path,path,
                StringComparison.OrdinalIgnoreCase))
            {
                if(Directory.Exists(state.Path))
                    history.Push(state.Path);
            }

            state.Path=path;

            Refresh(false);
        }

        void Back()
        {
            if(searching)
            {
                Refresh(false);
                return;
            }

            if(history.Count>0)
            {
                state.Path=history.Pop();

                Refresh(false);
            }
        }

        void Up()
        {
            if(searching)
            {
                Refresh(false);
                return;
            }

            if(string.Equals(
                state.Root,state.Path,
                StringComparison.OrdinalIgnoreCase))
                return;

            try
            {
                var parent=Directory
                    .GetParent(state.Path);

                if(parent!=null)
                    Go(parent.FullName);
            }
            catch{}
        }

        async void Refresh(bool find)
        {
            Cancel();

            searching=find&&
                !string.IsNullOrWhiteSpace(
                    search.Text);

            var local=
                new System.Threading
                    .CancellationTokenSource();

            job=local;

            string query=searching
                ?search.Text.Trim():"";

            string path=searching
                ?state.Root:state.Path;

            if(!Directory.Exists(path))
            {
                status.Text=
                    "Selecciona una carpeta musical.";

                list.Items.Clear();

                job=null;

                local.Dispose();

                return;
            }

            SaveState();

            status.Text=searching
                ?"Buscando canciones..."
                :"Abriendo carpeta...";

            list.Items.Clear();

            try
            {
                var results=await Task.Run(
                    ()=>V161ReadFiles(
                        path,query,local.Token));

                if(page.IsDisposed
                    ||local.IsCancellationRequested
                    ||!ReferenceEquals(job,local))
                    return;

                int total=results.Count;

                // EVITAR SOBRECARGAR LA INTERFAZ

                var shown=searching
                    ?results.Take(2000).ToArray()
                    :results.ToArray();

                list.BeginUpdate();

                try
                {
                    list.Items.Clear();

                    list.Items.AddRange(shown);
                    int extent=0;
                    foreach(var item in shown)extent=Math.Max(extent,TextRenderer.MeasureText(item.ToString(),list.Font).Width+12);
                    list.HorizontalExtent=extent;
                }
                finally
                {
                    list.EndUpdate();
                }

                status.Text=searching
                    ?total+" resultados: "+query
                        +(total>shown.Length
                            ?" | Mostrando 2000"
                            :"")
                    :path;
            }
            catch(OperationCanceledException){}
            catch(Exception ex)
            {
                if(!page.IsDisposed
                    &&ReferenceEquals(job,local))
                {
                    status.Text=
                        "Error: "+ex.Message;
                }
            }
            finally
            {
                if(ReferenceEquals(job,local))
                    job=null;

                local.Dispose();
            }
        }

        async void AddFolder()
        {
            string path=state.Path;

            if(list.SelectedItem is V161File f
                &&f.Folder)
                path=f.Path;

            if(!Directory.Exists(path))
                return;

            if(MessageBox.Show(owner,
                "Agregar todos los archivos "+
                "musicales de esta carpeta "+
                "a Principal?",
                "Agregar carpeta",
                MessageBoxButtons.YesNo)
                !=DialogResult.Yes)
                return;

            try
            {
                var paths=await Task.Run(()=>{
                    var options=
                        new EnumerationOptions
                        {
                            RecurseSubdirectories=true,
                            IgnoreInaccessible=true,
                            AttributesToSkip=
                                FileAttributes
                                    .ReparsePoint
                        };

                    return Directory
                        .EnumerateFiles(
                            path,"*",options)
                        .Where(V161IsMusic)
                        .ToArray();
                });

                if(!owner.IsDisposed)
                    owner.V161AddMain(paths);
            }
            catch(Exception ex)
            {
                if(!owner.IsDisposed)
                    MessageBox.Show(
                        owner,ex.Message);
            }
        }
    }

void V160Install()
    {
        if(v160Installed)return;

        v160Installed=true;

        if(MainMenuStrip!=null)
        {
            var settings=MainMenuStrip.Items
                .OfType<ToolStripMenuItem>()
                .FirstOrDefault(x=>
                    x.Text.IndexOf(
                        "CONFIGURACION",
                        StringComparison
                            .OrdinalIgnoreCase)>=0);

            var item=new ToolStripMenuItem(
                "Generador musical PRO");

            item.ForeColor=Color.Black;

            item.Click+=(_,_)=>V160Open();

            if(settings!=null)
            {
                settings.DropDownItems.Add(
                    new ToolStripSeparator());

                settings.DropDownItems.Add(item);
            }
            else
            {
                item.ForeColor=Color.LightSkyBlue;

                MainMenuStrip.Items.Add(item);
            }
        }

        if(v154AuxList?.ContextMenuStrip!=null)
        {
            var menu=v154AuxList
                .ContextMenuStrip;

            menu.Items.Add(
                new ToolStripSeparator());

            menu.Items.Add(
                "Generar por generos o artistas",
                null,(_,_)=>V160Open());
        }
    }

    // VENTANA INDEPENDIENTE DEL GENERADOR

    void V160Open()
    {
        if(v160Window!=null
            &&!v160Window.IsDisposed)
        {
            v160Window.Activate();
            return;
        }

        var area=Screen.FromControl(this)
            .WorkingArea;

        var window=new Form
        {
            Text=
                "Diciembre Studio - Generador PRO",

            StartPosition=
                FormStartPosition.CenterParent,

            Size=new Size(
                Math.Min(1000,area.Width),
                Math.Min(650,area.Height)),

            BackColor=Color.FromArgb(18,30,44),

            ForeColor=Color.White,

            ShowInTaskbar=false
        };

        v160Window=window;

        var cancel=
            new System.Threading
                .CancellationTokenSource();

        V160Library library=null;

        string scanSignature="";

        bool rebuilding=false;

        bool busy=false;
        string[] indexedArtists=Array.Empty<string>();
        (string Name,string Key)[] artistSearchIndex=Array.Empty<(string,string)>();
        string[] artistMatches=Array.Empty<string>();
        string musicRoot=V163LoadRoot();

        var chosenArtists=
            new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

        var root=new TableLayoutPanel
        {
            Dock=DockStyle.Fill,
            ColumnCount=1,
            RowCount=6,
            Padding=new Padding(8)
        };

        root.RowStyles.Add(
            new RowStyle(SizeType.Absolute,40));

        root.RowStyles.Add(
            new RowStyle(SizeType.Absolute,40));

        root.RowStyles.Add(
            new RowStyle(SizeType.Absolute,40));

        root.RowStyles.Add(
            new RowStyle(SizeType.Percent,100));

        root.RowStyles.Add(
            new RowStyle(SizeType.Absolute,40));

        root.RowStyles.Add(
            new RowStyle(SizeType.Absolute,48));

        window.Controls.Add(root);

        FlowLayoutPanel Bar()
        {
            return new FlowLayoutPanel
            {
                Dock=DockStyle.Fill,
                WrapContents=false,
                AutoScroll=true,
                Margin=new Padding(0)
            };
        }

        void LabelText(
            Control parent,string text)
        {
            parent.Controls.Add(new Label
            {
                Text=text,
                AutoSize=true,
                ForeColor=Color.LightSkyBlue,
                Margin=new Padding(4,9,3,0)
            });
        }

        NumericUpDown Number(
            Control parent,
            int min,int max,
            int value,int width)
        {
            var field=new NumericUpDown
            {
                Minimum=min,
                Maximum=max,
                Value=value,
                Width=width,
                Margin=new Padding(3,5,3,0)
            };

            parent.Controls.Add(field);

            return field;
        }

        var top=Bar();

        root.Controls.Add(top,0,0);

        LabelText(top,"Modo");

        var mode=new ComboBox
        {
            DropDownStyle=
                ComboBoxStyle.DropDownList,

            Width=190
        };

        mode.Items.AddRange(new object[]
        {
            "Por generos",
            "Por artistas",
            "Generos + artistas (filtro)",
            "Mixto por porcentajes"
        });

        mode.SelectedIndex=0;

        top.Controls.Add(mode);

        LabelText(top,"Minutos");

        var minutes=Number(
            top,15,1440,360,65);

        minutes.Increment=15;

        LabelText(top,"Artista: min.");

        var artistGap=Number(
            top,0,360,45,55);

        LabelText(top,"Cancion: min.");

        var songGap=Number(
            top,0,1440,240,65);

        var options=Bar();

        root.Controls.Add(options,0,1);

        var unique=new CheckBox
        {
            Text="No repetir canciones",
            Checked=true,
            AutoSize=true,
            Margin=new Padding(3,9,3,0)
        };

        options.Controls.Add(unique);

        var total=new Label
        {
            AutoSize=true,
            ForeColor=Color.LightGreen,
            Margin=new Padding(10,9,3,0)
        };

        options.Controls.Add(total);

        var rootBar=Bar();
        root.Controls.Add(rootBar,0,2);
        LabelText(rootBar,"Raiz musical");
        var rootPath=new TextBox {ReadOnly=true,Width=350,Text=musicRoot,Margin=new Padding(3,5,3,0)};
        rootBar.Controls.Add(rootPath);

        var body=new TableLayoutPanel
        {
            Dock=DockStyle.Fill,
            ColumnCount=2,
            RowCount=1
        };

        body.ColumnStyles.Add(
            new ColumnStyle(
                SizeType.Percent,70));

        body.ColumnStyles.Add(
            new ColumnStyle(
                SizeType.Percent,30));

        root.Controls.Add(body,0,3);

        // PANEL DE GENEROS Y CARPETAS

        var left=new TableLayoutPanel
        {
            Dock=DockStyle.Fill,
            ColumnCount=1,
            RowCount=2
        };

        left.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,36));

        left.RowStyles.Add(
            new RowStyle(
                SizeType.Percent,100));

        body.Controls.Add(left,0,0);

        var categoryTools=Bar();

        left.Controls.Add(categoryTools,0,0);

        var grid=new DataGridView
        {
            Dock=DockStyle.Fill,

            AllowUserToAddRows=true,

            AllowUserToDeleteRows=true,

            RowHeadersVisible=false,

            AutoSizeColumnsMode=
                DataGridViewAutoSizeColumnsMode.Fill,

            SelectionMode=DataGridViewSelectionMode.CellSelect,
            EditMode=DataGridViewEditMode.EditOnEnter,
            ReadOnly=false,

            MultiSelect=false,

            BackgroundColor=
                Color.FromArgb(25,40,58)
        };

        grid.DefaultCellStyle.BackColor=
            Color.FromArgb(30,48,68);

        grid.DefaultCellStyle.ForeColor=
            Color.White;

        grid.Columns.Add(
            "Genre","Genero / artista");

        grid.Columns.Add(
            "Folder","Carpeta musical");

        grid.Columns.Add(
            "Weight","%");

        grid.Columns.Add("Kind","Tipo");
        grid.Columns.Add("Found","Pistas");
        grid.Columns[3].DisplayIndex=0;
        grid.Columns[3].ReadOnly=true;
        grid.Columns[4].ReadOnly=true;
        grid.Columns[0].FillWeight=100;
        grid.Columns[1].FillWeight=140;
        grid.Columns[2].FillWeight=30;
        grid.Columns[3].FillWeight=48;
        grid.Columns[4].FillWeight=37;
        bool IsArtistRow(DataGridViewRow row)=>string.Equals(Convert.ToString(row.Cells[3].Value),"Artista",StringComparison.OrdinalIgnoreCase);
        void ConfigureRow(DataGridViewRow row)
        {
            row.Cells[1].ReadOnly=IsArtistRow(row);
            row.Cells[1].Style.ForeColor=IsArtistRow(row)?Color.LightSkyBlue:Color.White;
        }
        grid.CellBeginEdit+=(_,e)=>{
            if(e.RowIndex>=0&&e.ColumnIndex==1&&IsArtistRow(grid.Rows[e.RowIndex]))e.Cancel=true;
        };
        grid.EditingControlShowing+=(_,e)=>{
            if(e.Control is TextBox editor)
            {
                editor.AutoCompleteMode=AutoCompleteMode.None;
                editor.AutoCompleteSource=AutoCompleteSource.None;
                if(grid.CurrentCell?.ColumnIndex==0&&grid.CurrentRow!=null&&IsArtistRow(grid.CurrentRow)&&indexedArtists.Length>0)
                {
                    var choices=new AutoCompleteStringCollection();choices.AddRange(indexedArtists.Take(500).ToArray());
                    editor.AutoCompleteCustomSource=choices;
                    editor.AutoCompleteSource=AutoCompleteSource.CustomSource;
                    editor.AutoCompleteMode=AutoCompleteMode.SuggestAppend;
                }
            }
        };
        grid.DefaultValuesNeeded+=(_,e)=>{
            e.Row.Cells[3].Value="Genero";
            e.Row.Cells[2].Value=0;
        };

        left.Controls.Add(grid,0,1);

        V154Button(
            categoryTools,"CARPETA",()=>{
                if(grid.CurrentRow==null)
                    return;
                if(IsArtistRow(grid.CurrentRow))
                {
                    MessageBox.Show(window,"Los artistas se buscan en la carpeta raiz musical.");
                    return;
                }
                grid.EndEdit();

                using var dialog=
                    new FolderBrowserDialog
                    {
                        Description=
                            "Selecciona carpeta musical"
                    };

                if(dialog.ShowDialog(window)
                    ==DialogResult.OK)
                {
                    if(grid.CurrentRow.IsNewRow)
                    {
                        int i=grid.Rows.Add(
                            "Nuevo genero",
                            dialog.SelectedPath,0,"Genero",null);

                        grid.CurrentCell=
                            grid.Rows[i].Cells[0];
                    }
                    else
                    {
                        grid.CurrentRow.Cells[1]
                            .Value=dialog.SelectedPath;
                    }
                }
            },90);

        V154Button(
            categoryTools,"+ GENERO",()=>{
                grid.EndEdit();
                int i=grid.Rows.Add("Nuevo genero","",0,"Genero",null);
                grid.CurrentCell=grid.Rows[i].Cells[0];
                grid.Focus();
                grid.BeginEdit(true);
            },90);

        V154Button(categoryTools,"+ ARTISTA",()=>{
            if(!grid.EndEdit())return;
            mode.SelectedIndex=3;
            int i=grid.Rows.Add("","Desde raiz",0,"Artista",null);
            ConfigureRow(grid.Rows[i]);
            grid.CurrentCell=grid.Rows[i].Cells[0];
            grid.Focus();
            grid.BeginEdit(true);
        },90);

        V154Button(
            categoryTools,"QUITAR",()=>{
                if(grid.CurrentRow!=null
                    &&!grid.CurrentRow.IsNewRow)
                {
                    grid.Rows.Remove(
                        grid.CurrentRow);
                }
            },75,true);

        // PANEL DE ARTISTAS

        var right=new TableLayoutPanel
        {
            Dock=DockStyle.Fill,
            ColumnCount=1,
            RowCount=3
        };

        right.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,30));

        right.RowStyles.Add(
            new RowStyle(
                SizeType.Percent,100));

        right.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,35));

        body.Controls.Add(right,1,0);

        var search=new TextBox
        {
            Dock=DockStyle.Fill,
            PlaceholderText="Buscar artista..."
        };

        right.Controls.Add(search,0,0);

        var artists=new CheckedListBox
        {
            Dock=DockStyle.Fill,
            CheckOnClick=true,
            IntegralHeight=false,
            BackColor=
                Color.FromArgb(25,40,58),
            ForeColor=Color.White
        };

        right.Controls.Add(artists,0,1);

        var artistTools=Bar();

        right.Controls.Add(artistTools,0,2);

        var artistSearchTimer=new System.Windows.Forms.Timer {Interval=300};
        int artistSearchVersion=0;
        async void RefreshArtists()
        {
            int version=++artistSearchVersion;
            if(window.IsDisposed)return;
            string filter=V161Normalize(search.Text);
            var snapshot=library==null?Array.Empty<(string Name,string Key)>():artistSearchIndex;
            var matches=await Task.Run(()=>snapshot.Where(x=>x.Key.Contains(filter,StringComparison.Ordinal)).Select(x=>x.Name).ToArray());
            if(window.IsDisposed||version!=artistSearchVersion)return;
            artistMatches=matches;
            rebuilding=true;
            artists.BeginUpdate();
            try
            {
                artists.Items.Clear();
                foreach(string name in matches.Take(300))artists.Items.Add(name,mode.SelectedIndex!=3&&chosenArtists.Contains(name));
            }
            finally{artists.EndUpdate();rebuilding=false;}
            search.AccessibleDescription=matches.Length+" coincidencias; se muestran hasta 300. Escribe para filtrar.";
        }
        artistSearchTimer.Tick+=(_,_)=>{artistSearchTimer.Stop();RefreshArtists();};
        search.TextChanged+=(_,_)=>{artistSearchTimer.Stop();artistSearchTimer.Start();};

        artists.ItemCheck+=(_,e)=>{
            if(rebuilding)return;
            if(mode.SelectedIndex==3){e.NewValue=e.CurrentValue;return;}

            string name=Convert.ToString(
                artists.Items[e.Index]);

            if(e.NewValue==CheckState.Checked)
                chosenArtists.Add(name);
            else
                chosenArtists.Remove(name);
        };

        var markArtists=V154Button(
            artistTools,"MARCAR TODOS",()=>{
                if(mode.SelectedIndex==3)return;
                foreach(string name in artistMatches)chosenArtists.Add(name);
                RefreshArtists();
            },110);

        var clearArtists=V154Button(
            artistTools,"LIMPIAR",()=>{
                chosenArtists.Clear();

                RefreshArtists();
            },75);

        // ESTADISTICAS

        var status160=new Label
        {
            Dock=DockStyle.Fill,
            ForeColor=Color.LightSkyBlue,
            TextAlign=ContentAlignment.MiddleLeft,
            Text="Configura tus carpetas musicales."
        };

        var statusHost=new TableLayoutPanel {Dock=DockStyle.Fill,ColumnCount=1,RowCount=2,Margin=new Padding(0)};
        statusHost.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        statusHost.RowStyles.Add(new RowStyle(SizeType.Absolute,9));
        var indexProgress=new ProgressBar {Dock=DockStyle.Fill,Style=ProgressBarStyle.Marquee,MarqueeAnimationSpeed=0,Visible=false,Margin=new Padding(0)};
        statusHost.Controls.Add(status160,0,0);
        statusHost.Controls.Add(indexProgress,0,1);
        root.Controls.Add(statusHost,0,5);

        void InvalidateScan()
        {
            library=null;
            scanSignature="";
            foreach(DataGridViewRow row in grid.Rows)
                if(!row.IsNewRow)row.Cells[4].Value=null;
            RefreshArtists();
            status160.Text="Analiza la biblioteca para actualizar las canciones.";
        }

        V154Button(rootBar,"CAMBIAR RAIZ",()=>{
            if(busy)return;
            using var dialog=new FolderBrowserDialog {Description="Selecciona la carpeta raiz de toda la musica"};
            if(Directory.Exists(musicRoot))dialog.SelectedPath=musicRoot;
            if(dialog.ShowDialog(window)!=DialogResult.OK)return;
            try
            {
                V160WriteJson(V163RootFile(),dialog.SelectedPath);
                musicRoot=dialog.SelectedPath;
                indexedArtists=Array.Empty<string>();
                rootPath.Text=musicRoot;
                InvalidateScan();
                status160.Text="Raiz guardada. Analiza la biblioteca de nuevo.";
            }
            catch(Exception ex){MessageBox.Show(window,ex.Message,"No se pudo guardar la raiz");}
        },115);

        void UpdateTotal()
        {
            int sum=0;

            foreach(DataGridViewRow row
                in grid.Rows)
            {
                if(row.IsNewRow)continue;

                if(int.TryParse(
                    Convert.ToString(
                        row.Cells[2].Value),
                    out int weight))
                {
                    sum+=weight;
                }
            }

            total.Text=
                "TOTAL: "+sum+" %";

            total.ForeColor=sum==100
                ?Color.LightGreen
                :Color.OrangeRed;
        }

        grid.CellValueChanged+=(_,e)=>{
            UpdateTotal();
            if(e.RowIndex>=0&&e.ColumnIndex>=0&&e.ColumnIndex<=3&&library!=null)
            {
                if(e.ColumnIndex!=2)InvalidateScan();
            }
        };
        mode.SelectedIndexChanged+=(_,_)=>{
            bool mixed=mode.SelectedIndex==3;
            markArtists.Enabled=!mixed;
            clearArtists.Enabled=!mixed;
            search.PlaceholderText=mixed?"Consultar artistas (solo lista)":"Buscar artista...";
            if(library!=null)InvalidateScan();
        };

        grid.RowsRemoved+=(_,_)=>{
            UpdateTotal();
            if(library!=null)InvalidateScan();
        };

        grid.RowsAdded+=(_,_)=>{
            UpdateTotal();
            if(library!=null)InvalidateScan();
        };

        V160Profile ReadProfile()
        {
            if(!grid.EndEdit())
                throw new Exception("Termina de editar la celda actual.");

            var profile=new V160Profile
            {
                Mode=mode.SelectedIndex,
                MusicRoot=musicRoot,

                Minutes=(int)minutes.Value,

                ArtistGap=(int)artistGap.Value,

                SongGap=(int)songGap.Value,

                Unique=unique.Checked,

                Artists=chosenArtists.ToArray()
            };

            foreach(DataGridViewRow row
                in grid.Rows)
            {
                if(row.IsNewRow)continue;

                string genre=Convert.ToString(
                    row.Cells[0].Value)
                    ?.Trim()??"";

                string folder=Convert.ToString(
                    row.Cells[1].Value)
                    ?.Trim()??"";

                bool isArtist=IsArtistRow(row);
                if(genre.Length==0)
                {
                    if(folder.Length>0||isArtist)
                        throw new Exception(
                            "Falta nombre del genero o artista.");

                    continue;
                }

                if(!int.TryParse(
                    Convert.ToString(
                        row.Cells[2].Value),
                    out int weight)
                    ||weight<0||weight>100)
                {
                    throw new Exception(
                        "Porcentaje incorrecto: "+
                        genre);
                }

                profile.Rows.Add(new V160Row
                {
                    Genre=genre,
                    Folder=isArtist?"":folder,
                    IsArtist=isArtist,
                    Weight=weight
                });
            }

            if(profile.Rows
                .GroupBy(x=>(x.IsArtist?"A|":"G|")+V161Normalize(x.Genre))
                .Any(g=>g.Count()>1))
            {
                throw new Exception(
                    "No repitas nombres del mismo tipo.");
            }

            return profile;
        }

        void LoadProfile(V160Profile profile)
        {
            mode.SelectedIndex=Math.Clamp(
                profile.Mode,0,3);
            if(string.IsNullOrWhiteSpace(musicRoot)&&!string.IsNullOrWhiteSpace(profile.MusicRoot))
            {
                musicRoot=profile.MusicRoot;
                rootPath.Text=musicRoot;
                try {V160WriteJson(V163RootFile(),musicRoot);}catch{}
            }

            minutes.Value=Math.Clamp(
                profile.Minutes,15,1440);

            artistGap.Value=Math.Clamp(
                profile.ArtistGap,0,360);

            songGap.Value=Math.Clamp(
                profile.SongGap,0,1440);

            unique.Checked=profile.Unique;

            chosenArtists.Clear();

            foreach(string artist in
                profile.Artists
                    ??Array.Empty<string>())
            {
                chosenArtists.Add(artist);
            }

            grid.Rows.Clear();

            foreach(var row in
                profile.Rows
                    ??new List<V160Row>())
            {
                int index=grid.Rows.Add(
                    row.Genre,
                    row.IsArtist?"Desde raiz":row.Folder,
                    row.Weight,
                    row.IsArtist?"Artista":"Genero",null);
                ConfigureRow(grid.Rows[index]);
            }

            library=null;

            scanSignature="";

            RefreshArtists();

            UpdateTotal();

            status160.Text=
                "Perfil cargado. ANALIZAR usa el indice; ACTUALIZAR revisa el disco.";
        }

        Button cancelButton=null;
        void SetBusy(bool value)
        {
            if(value)
            {
                cancel.Dispose();
                cancel=new CancellationTokenSource();
            }
            busy=value;
            top.Enabled=options.Enabled=rootBar.Enabled=body.Enabled=!value;
            foreach(Control control in root.GetControlFromPosition(0,4).Controls)
                control.Enabled=!value||ReferenceEquals(control,cancelButton);
            if(cancelButton!=null)cancelButton.Enabled=value;
            indexProgress.Visible=value;
            indexProgress.MarqueeAnimationSpeed=value?30:0;
            window.UseWaitCursor=false;
        }

        void SaveLast(V160Profile profile)
        {
            try
            {
                V160WriteJson(
                    V160LastProfile(),profile);
            }
            catch(Exception ex)
            {
                status160.Text=
                    "Error guardando perfil: "+
                    ex.Message;
            }
        }

        // BARRA DE OPERACIONES

        var actions=Bar();
        actions.WrapContents=true;
        root.RowStyles[4].Height=76;
        root.Controls.Add(actions,0,4);

        V154Button(
            actions,"ABRIR PERFIL",()=>{
                using var dialog=
                    new OpenFileDialog
                    {
                        Filter=
                            "Perfil musical|*.json"
                    };

                if(dialog.ShowDialog(window)
                    !=DialogResult.OK)
                    return;

                try
                {
                    var profile=
                        System.Text.Json
                        .JsonSerializer
                        .Deserialize<V160Profile>(
                            File.ReadAllText(
                                dialog.FileName));

                    if(profile!=null)
                        LoadProfile(profile);
                }
                catch(Exception ex)
                {
                    MessageBox.Show(
                        window,ex.Message);
                }
            },110);

        V154Button(
            actions,"GUARDAR PERFIL",()=>{
                try
                {
                    var profile=ReadProfile();

                    using var dialog=
                        new SaveFileDialog
                        {
                            Filter=
                                "Perfil musical|*.json",

                            DefaultExt="json",

                            FileName=
                                "Programacion.json"
                        };

                    if(dialog.ShowDialog(window)
                        ==DialogResult.OK)
                    {
                        V160WriteJson(
                            dialog.FileName,
                            profile);

                        SaveLast(profile);
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show(
                        window,ex.Message);
                }
            },125);

        // Consultar el indice o actualizarlo explicitamente.
        async Task<bool> Analyze(bool force)
        {
            if(busy)return false;
            try
            {
                var profile=ReadProfile();
                SetBusy(true);
                library=null;scanSignature="";
                status160.Text=force?"Actualizando biblioteca...":"Consultando biblioteca guardada...";
                var token=cancel.Token;
                long lastReport=0;
                var progress=new Progress<string>(text=>{if(!window.IsDisposed&&busy&&!token.IsCancellationRequested&&Environment.TickCount64-lastReport>=200){lastReport=Environment.TickCount64;status160.Text=text;}});
                var scanned=await Task.Run(()=>{
                    using var background=V1747IoGuard.Background();
                    var rows=V163ScanRows(profile);
                    var found=V160Scan(rows,profile,progress,token,force);
                    var counts=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
                    var names=found.Tracks.SelectMany(V160Artists).Concat(found.CatalogArtists).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x=>x).ToArray();
                    var nameIndex=names.Select(a=>(Name:a,Key:V161Normalize(a))).ToArray();
                    if(profile.Mode==3)
                    {
                        foreach(var r in profile.Rows)
                        {
                            int count=0,examined=0;
                            foreach(var t in found.Tracks)
                            {
                                token.ThrowIfCancellationRequested();
                                if(++examined%128==0)V1747IoGuard.Checkpoint(token,0,progress);
                                if(r.Weight>0&&V163MatchesRow(t,r,profile))count++;
                            }
                            counts[V163GroupKey(r)]=count;
                        }
                    }
                    var hints=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
                    foreach(var r in profile.Rows.Where(r=>r.IsArtist&&r.Weight>0&&counts.TryGetValue(V163GroupKey(r),out int c)&&c==0))
                    {
                        token.ThrowIfCancellationRequested();string key=V161Normalize(r.Genre);
                        var near=nameIndex.Where(a=>Math.Abs(a.Key.Length-key.Length)<=2)
                            .Select(a=>(a.Name,Distance:V161Distance(a.Key,key)))
                            .Where(a=>a.Distance<=2).OrderBy(a=>a.Distance).Take(3).Select(a=>a.Name).ToArray();
                        if(near.Length>0)hints[r.Genre]=r.Genre+": ¿"+string.Join(" / ",near)+"?";
                    }
                    return (Library:found,Counts:counts,Names:names,NameIndex:nameIndex,Hints:hints);
                },token);
                if(window.IsDisposed||token.IsCancellationRequested)return false;
                library=scanned.Library;indexedArtists=scanned.Names;artistSearchIndex=scanned.NameIndex;
                scanSignature=V160Signature(profile);
                var suggestions=new List<string>();
                foreach(DataGridViewRow row in grid.Rows)
                {
                    if(row.IsNewRow)continue;
                    row.Cells[4].ToolTipText="";
                    var name=Convert.ToString(row.Cells[0].Value)?.Trim()??"";
                    var key=(IsArtistRow(row)?"Artista: ":"Genero: ")+name;
                    row.Cells[4].Value=scanned.Counts.TryGetValue(key,out int count)?(object)count:null;
                    if(profile.Mode==3&&IsArtistRow(row)&&count==0&&int.TryParse(Convert.ToString(row.Cells[2].Value),out int weight)&&weight>0)
                    {
                        if(scanned.Hints.TryGetValue(name,out string hint)){row.Cells[4].ToolTipText=hint;suggestions.Add(hint);}
                    }
                }
                RefreshArtists();SaveLast(profile);
                status160.Text=library.Tracks.Count+" canciones | "+indexedArtists.Length+" artistas | "+library.Skipped+" omitidas\n"+library.IndexStatus;
                if(suggestions.Count>0)status160.Text+=" | Revisa: "+string.Join("; ",suggestions.Take(3));
                if(library.Warning.Length>0)status160.Text+=" | "+library.Warning;
                return true;
            }
            catch(OperationCanceledException){if(!window.IsDisposed)status160.Text="Operacion cancelada. Se conserva el ultimo indice confirmado.";return false;}
            catch(Exception ex){if(!window.IsDisposed)MessageBox.Show(window,ex.Message);return false;}
            finally{if(!window.IsDisposed&&busy)SetBusy(false);}
        }
        V154Button(actions,"ANALIZAR MUSICA",async ()=>{await Analyze(false);},132);
        V154Button(actions,"ACTUALIZAR INDICE",async ()=>{await Analyze(true);},140);
        cancelButton=V154Button(actions,"CANCELAR",()=>{cancel.Cancel();status160.Text="Cancelando...";},88,true);
        cancelButton.Enabled=false;

        // GENERAR PROGRAMACION

        var generate=V154Button(
            actions,"GENERAR EN AUXILIAR",
            async ()=>{
                if(busy)return;

                try
                {
                    var profile=ReadProfile();

                    if(library==null||scanSignature!=V160Signature(profile))
                    {
                        if(!await Analyze(false)||window.IsDisposed)return;
                        profile=ReadProfile();
                    }
                    if(library==null||library.Tracks.Count==0)throw new Exception("No hay canciones en el indice.");

                    if(profile.Mode!=1)
                    {
                        if(profile.Rows.Sum(
                            x=>x.Weight)!=100)
                        {
                            throw new Exception(
                                "Los porcentajes "+
                                "deben sumar 100.");
                        }

                        if(profile.Rows.Any(x=>
                            x.Weight>0
                            &&!x.IsArtist
                            &&string.IsNullOrWhiteSpace(
                                x.Folder)))
                        {
                            throw new Exception(
                                "Asigna una carpeta "+
                                "a cada genero activo.");
                        }
                    }

                    if((profile.Mode==1||profile.Mode==2)
                        &&profile.Artists.Length==0)
                    {
                        throw new Exception(
                            "Selecciona los artistas.");
                    }

                    SetBusy(true);

                    status160.Text=
                        "Generando programacion...";

                    var generationToken=cancel.Token;
                    var result=await Task.Run(()=>{
                        var generated=V160Generate(library,profile,generationToken);
                        foreach(var track in generated.Tracks)
                        {
                            generationToken.ThrowIfCancellationRequested();
                            if(!File.Exists(track.Path))throw new IOException("Archivo no disponible: "+track.Path+". Usa ACTUALIZAR INDICE.");
                        }
                        return generated;
                    },generationToken);

                    if(window.IsDisposed)return;

                    if(result.Tracks.Count==0)
                    {
                        MessageBox.Show(
                            window,
                            "No hay canciones que "+
                            "cumplan las condiciones.",
                            "Generador");

                        return;
                    }

                    string report=
                        "Canciones: "+
                        result.Tracks.Count+
                        "\nDuracion: "+
                        V160Time(result.Seconds)+
                        "\nObjetivo: "+
                        V160Time(
                            profile.Minutes*60)+
                        "\n\nDistribucion real:\n";

                    foreach(var item
                        in result.Counts)
                    {
                        double percentage=
                            item.Value*100.0/
                            result.Tracks.Count;

                        report+=item.Key+": "+
                            item.Value+" pistas ("+
                            percentage.ToString("0.0")+
                            " %)\n";
                    }

                    if(profile.Mode==3)
                        report+="\nLos porcentajes son por numero de canciones; la separacion y disponibilidad pueden variar la distribucion.\n";
                    if(!result.Complete)
                    {
                        report+=
                            "\nNo hay suficientes "+
                            "canciones para completar "+
                            "el tiempo respetando "+
                            "las reglas de repeticion.\n";
                    }

                    var destination=V168ChooseAux(window);
                    if(destination==null)return;
                    report+="\nDestino: "+v168AuxPages[destination].Name+"\n";
                    report+=
                        "\nSI: Reemplazar borrador auxiliar."+
                        "\nNO: Agregar al final de auxiliar."+
                        "\nCANCELAR: Conservar todo igual.";

                    var answer=MessageBox.Show(
                        window,report,
                        "Programacion generada",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Information);

                    if(answer==DialogResult.Cancel)
                        return;

                    V168SwitchAux(destination);
                    v154Tabs.SelectedTab=destination;
                    if(answer==DialogResult.Yes)
                        v154Draft.Clear();

                    foreach(var track
                        in result.Tracks)
                    {
                        v154Draft.Add(
                            new V154Entry
                            {
                                Path=track.Path,

                                Seconds=
                                    track.Meta.Seconds
                            });
                    }

                    v154DraftName=
                        "Programacion PRO "+
                        DateTime.Now.ToString(
                            "dd-MM HH:mm");

                    V154Changed();

                    SaveLast(profile);

                    v154Tabs.SelectedTab=
                        v154AuxPage;

                    status160.Text=
                        "Auxiliar: "+
                        result.Tracks.Count+
                        " canciones generadas.";

                    window.Close();
                }
                catch(OperationCanceledException){}
                catch(Exception ex)
                {
                    if(!window.IsDisposed)
                        MessageBox.Show(
                            window,ex.Message);
                }
                finally
                {
                    if(!window.IsDisposed)
                        SetBusy(false);
                }
            },175);

        generate.BackColor=
            Color.FromArgb(24,115,78);

        // RECUPERAR ULTIMO PERFIL

        try
        {
            string file=V160LastProfile();

            if(File.Exists(file))
            {
                var profile=
                    System.Text.Json
                    .JsonSerializer
                    .Deserialize<V160Profile>(
                        File.ReadAllText(file));

                LoadProfile(
                    profile??V160Defaults());
            }
            else
            {
                LoadProfile(V160Defaults());
            }
        }
        catch
        {
            LoadProfile(V160Defaults());
        }

        window.FormClosed+=(_,_)=>{
            artistSearchTimer.Stop();artistSearchTimer.Dispose();artistSearchVersion++;
            cancel.Cancel();

            if(ReferenceEquals(
                v160Window,window))
                v160Window=null;
        };

        window.Show(this);
    }

void V155Install()
    {
        if(v155Installed
            ||v154AuxList==null)
            return;

        v155Installed=true;

        V155MainMenu();

        V155AuxMenu();

        V155RemoveMovementButtons();

        v155Filter=
            new V155KeyboardFilter(this);

        Application.AddMessageFilter(
            v155Filter);

        FormClosed+=(_,_)=>{
            if(v155Filter!=null)
            {
                Application.RemoveMessageFilter(
                    v155Filter);

                v155Filter=null;
            }
        };
    }

void V1541CompactAuxiliary()
    {
        if(v154AuxList==null
            ||v154AuxPage==null)
            return;

        var previous=
            v154AuxList.Parent
            as TableLayoutPanel;

        if(previous==null)
            return;

        v154AuxPage.SuspendLayout();

        try
        {
            // CONSERVAR LISTA Y ESTADISTICAS

            previous.Controls.Remove(
                v154AuxList);

            if(v154Stats!=null)
            {
                v154Stats.Parent?.Controls.Remove(
                    v154Stats);
            }

            // RETIRAR TODAS LAS FILAS
            // DE BOTONES ANTERIORES

            v154AuxPage.Controls.Remove(
                previous);

            previous.Dispose();

            // NUEVA DISTRIBUCION:
            // BARRA DE 28 PX + LISTA

            var layout=new TableLayoutPanel
            {
                Dock=DockStyle.Fill,
                ColumnCount=1,
                RowCount=2,
                Padding=new Padding(0),
                Margin=new Padding(0)
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,100));

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute,28));

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,100));

            var toolbar=new ToolStrip
            {
                Dock=DockStyle.Fill,

                AutoSize=false,

                GripStyle=
                    ToolStripGripStyle.Hidden,

                BackColor=Color.FromArgb(
                    24,43,64),

                ForeColor=Color.White,

                LayoutStyle=ToolStripLayoutStyle
                    .HorizontalStackWithOverflow,

                CanOverflow=true,

                ShowItemToolTips=true,

                Font=new Font(
                    "Segoe UI",9),

                Padding=new Padding(2,0,2,0),

                Margin=new Padding(0)
            };

            void AddAction(
                ToolStripItemCollection items,
                string title,
                Action action)
            {
                var item=new ToolStripMenuItem
                {
                    Text=title,

                    ForeColor=Color.Black
                };

                item.Click+=(_,_)=>action();

                items.Add(item);
            }

            // MENU ARCHIVO

            var archivo=
                new ToolStripDropDownButton(
                    "Archivo");

            AddAction(
                archivo.DropDownItems,
                "Abrir lista",
                V154OpenAux);

            AddAction(
                archivo.DropDownItems,
                "Guardar lista",
                V154SaveAux);

            archivo.DropDownItems.Add(
                new ToolStripSeparator());

            AddAction(
                archivo.DropDownItems,
                "Vaciar auxiliar",
                V154ClearAux);

            toolbar.Items.Add(archivo);

            // AGREGAR MUSICA

            var agregar=new ToolStripButton
            {
                Text="+ Canciones",

                ForeColor=Color.LightGreen,

                ToolTipText=
                    "Agregar canciones a Auxiliar"
            };

            agregar.Click+=(_,_)=>{
                V154PickMusic();
            };

            toolbar.Items.Add(agregar);

            // MENU DE EDICION

            var editar=
                new ToolStripDropDownButton(
                    "Editar");

            AddAction(
                editar.DropDownItems,
                "Agregar desde Carpetas",
                V154FromFolders);

            editar.DropDownItems.Add(
                new ToolStripSeparator());

            AddAction(
                editar.DropDownItems,
                "Subir cancion",
                ()=>V154Move(-1));

            AddAction(
                editar.DropDownItems,
                "Bajar cancion",
                ()=>V154Move(1));

            AddAction(
                editar.DropDownItems,
                "Quitar cancion",
                V154Remove);

            AddAction(
                editar.DropDownItems,
                "Preescuchar",
                V154Preview);

            editar.DropDownItems.Add(
                new ToolStripSeparator());

            AddAction(
                editar.DropDownItems,
                "Insertar STOP",
                ()=>V154AddCommand(
                    "DICIEMBRE_CMD_STOP"));

            AddAction(
                editar.DropDownItems,
                "Insertar FIN STREAM",
                ()=>V154AddCommand(
                    "DICIEMBRE_CMD_FIN_STREAM"));

            toolbar.Items.Add(editar);

            // TRANSFERENCIA MANUAL

            var enviar=new ToolStripButton
            {
                Text="Enviar",

                ForeColor=Color.LightSkyBlue,

                ToolTipText=
                    "Enviar programacion a Principal"
            };

            enviar.Click+=(_,_)=>{
                V154Transfer(
                    v154Draft.Select(x=>x.Path)
                        .ToList());
            };

            toolbar.Items.Add(enviar);

            // ESTADISTICAS SIN OCUPAR
            // OTRA FILA

            var info=new ToolStripLabel
            {
                Text="Info",

                ForeColor=Color.LightSkyBlue,

                ToolTipText=
                    "Lista auxiliar independiente",

                Overflow=
                    ToolStripItemOverflow.AsNeeded
            };

            toolbar.Items.Add(info);

            if(v154Stats!=null)
            {
                v154Stats.Dock=DockStyle.None;

                v154Stats.Visible=false;

                v154AuxPage.Controls.Add(
                    v154Stats);

                v154Stats.TextChanged+=(_,_)=>{
                    info.ToolTipText=
                        v154Stats.Text;

                    v154AuxPage.ToolTipText=
                        v154Stats.Text;

                    int count=v154Draft.Count(
                        x=>!V154Command(x.Path));

                    info.Text=count+" pistas";
                };
            }

            v154Tabs.ShowToolTips=true;

            // CLICK DERECHO EN LA LISTA

            var context=
                v154AuxList.ContextMenuStrip;

            if(context==null)
            {
                context=new ContextMenuStrip();

                v154AuxList.ContextMenuStrip=
                    context;
            }

            context.Items.Add(
                new ToolStripSeparator());

            AddAction(
                context.Items,
                "Agregar canciones",
                V154PickMusic);

            AddAction(
                context.Items,
                "Agregar desde Carpetas",
                V154FromFolders);

            AddAction(
                context.Items,
                "Insertar STOP",
                ()=>V154AddCommand(
                    "DICIEMBRE_CMD_STOP"));

            AddAction(
                context.Items,
                "Insertar FIN STREAM",
                ()=>V154AddCommand(
                    "DICIEMBRE_CMD_FIN_STREAM"));

            context.Items.Add(
                new ToolStripSeparator());

            AddAction(
                context.Items,
                "Guardar auxiliar",
                V154SaveAux);

            AddAction(
                context.Items,
                "Enviar a Principal",
                ()=>V154Transfer(
                    v154Draft.Select(x=>x.Path)
                        .ToList()));

            // CONSERVAR TODOS LOS EVENTOS
            // ORIGINALES DE LA LISTA

            v154AuxList.Dock=DockStyle.Fill;

            v154AuxList.Margin=new Padding(0);

            v154AuxList.IntegralHeight=false;

            layout.Controls.Add(
                toolbar,0,0);

            layout.Controls.Add(
                v154AuxList,0,1);

            v154AuxPage.Padding=
                new Padding(0);

            v154AuxPage.Controls.Add(layout);

            layout.BringToFront();
        }
        finally
        {
            v154AuxPage.ResumeLayout(true);
        }
    }

void V154DragEffect(DragEventArgs e)
    {
        if(e.Data==null)
        {
            e.Effect=DragDropEffects.None;
            return;
        }

        if(e.Data.GetDataPresent(
            DataFormats.FileDrop))
            e.Effect=DragDropEffects.Copy;

        else if(e.Data.GetDataPresent(
            "DiciembreStudio.AuxIndex"))
            e.Effect=DragDropEffects.Move;

        else e.Effect=DragDropEffects.None;
    }

    IEnumerable<Control> V154Controls(Control root)
    {
        foreach(Control child in root.Controls)
        {
            yield return child;

            foreach(Control nested in
                V154Controls(child))
                yield return nested;
        }
    }

    void V154PlaceQuickButtons()
    {
        // UBICAR ACCESOS JUNTO A ELIMINAR SILENCIOS
        // SOLO CUANDO EXISTE ESPACIO SUFICIENTE

        var check=V154Controls(this)
            .OfType<CheckBox>()
            .FirstOrDefault(x=>
                x.Text.IndexOf(
                    "Eliminar silencios",
                    StringComparison.OrdinalIgnoreCase)
                >=0);

        if(check!=null
            &&check.Parent is FlowLayoutPanel flow
            &&flow.Controls.GetChildIndex(check)
                ==flow.Controls.Count-1
            &&flow.ClientSize.Width-check.Right>230
            &&flow.ClientSize.Height-check.Top>=34
            &&!flow.GetFlowBreak(check))
        {
            V154Button(flow,
                "ABRIR LISTA",
                V154OpenActive,105);

            V154Button(flow,
                "GUARDAR LISTA",
                V154SaveActive,115);

            return;
        }

        // UBICACION ALTERNATIVA SEGURA:
        // BARRA SUPERIOR DE CONFIGURACION

        if(MainMenuStrip!=null)
        {
            var open=new ToolStripMenuItem(
                "ABRIR LISTA");

            open.ForeColor=Color.LightSkyBlue;

            open.Alignment=
                ToolStripItemAlignment.Right;

            open.Click+=(_,_)=>V154OpenActive();

            var save=new ToolStripMenuItem(
                "GUARDAR LISTA");

            save.ForeColor=Color.LightSkyBlue;

            save.Alignment=
                ToolStripItemAlignment.Right;

            save.Click+=(_,_)=>V154SaveActive();

            MainMenuStrip.Items.Add(save);
            MainMenuStrip.Items.Add(open);
        }
    }

    void V154OpenActive()
    {
        if(v154Tabs.SelectedTab==v154AuxPage)
        {
            V154OpenAux();
            return;
        }

        var paths=V154ChooseList();

        if(paths!=null)
            V154Transfer(paths);
    }

    void V154SaveActive()
    {
        if(v154Tabs.SelectedTab==v154AuxPage)
            V154SaveAux();

        else
            V142SavePlaylist();
    }

    void V154PickMusic()
    {
        using var dialog=new OpenFileDialog
        {
            Multiselect=true,
            Filter=
              "Musica|*.mp3;*.wav;*.ogg;*.opus;"+
              "*.flac;*.m4a;*.aac;*.wma;*.aiff",
            Title="Agregar a lista auxiliar"
        };

        if(dialog.ShowDialog(this)==DialogResult.OK)
            V154AddFiles(dialog.FileNames);
    }

    string V154ResolveFolderItem(object item)
    {
        if(item==null)return null;

        var candidates=new List<string>();

        if(item is string text)
            candidates.Add(text);

        if(item is FileInfo file)
            candidates.Add(file.FullName);

        var flags=System.Reflection.BindingFlags
            .Instance|
            System.Reflection.BindingFlags.Public|
            System.Reflection.BindingFlags.NonPublic;

        foreach(string name in new[]{
            "Path","FullPath","FilePath",
            "FullName","File","Name","Tag"
        })
        {
            try
            {
                var prop=item.GetType()
                    .GetProperty(name,flags);

                if(prop!=null)
                {
                    object value=prop.GetValue(item);

                    if(value is string str)
                        candidates.Add(str);

                    if(value is FileInfo info)
                        candidates.Add(info.FullName);
                }

                var field=item.GetType()
                    .GetField(name,flags);

                if(field!=null)
                {
                    object value=field.GetValue(item);

                    if(value is string str)
                        candidates.Add(str);

                    if(value is FileInfo info)
                        candidates.Add(info.FullName);
                }
            }
            catch{}
        }

        candidates.Add(item.ToString());

        foreach(string candidate in candidates)
        {
            try
            {
                if(V154Valid(candidate)
                    &&!V154Command(candidate))
                    return candidate;

                string path=System.IO.Path.Combine(
                    folderPath??"",candidate);

                if(V154Valid(path)
                    &&!V154Command(path))
                    return path;
            }
            catch{}
        }

        return null;
    }

    
    void V154FromFolders()
    {
        if(V161FromActiveFolder())
            return;
    
        var files=new List<string>();

        foreach(object item in
            folderList.SelectedItems)
        {
            string path=
                V154ResolveFolderItem(item);

            if(path!=null)
                files.Add(path);
        }

        if(files.Count==0)
        {
            MessageBox.Show(this,
                "Selecciona canciones en Carpetas. "+
                "Si no se reconoce el archivo, "+
                "usa AGREGAR o arrastra desde Windows.",
                "Lista auxiliar");

            return;
        }

        V154AddFiles(files);
    }

    void V154AddFiles(IEnumerable<string> files)
    {
        int added=0;

        foreach(string path in files)
        {
            if(!V154Valid(path)
                ||V154Command(path))
                continue;

            v154Draft.Add(new V154Entry
            {
                Path=System.IO.Path.GetFullPath(path)
            });

            added++;
        }

        if(added==0)return;

        V154Changed();

        v154AuxList.SelectedIndex=
            v154Draft.Count-1;
    }

    void V154AddCommand(string command)
    {
        if(!V154Command(command))return;

        int selected=v154AuxList.SelectedIndex;

        int index=selected>=0
            ?selected+1:v154Draft.Count;

        v154Draft.Insert(index,new V154Entry
        {
            Path=command,
            Seconds=0
        });

        V154Changed();

        v154AuxList.SelectedIndex=index;
    }

    void V154Move(int direction)
    {
        int index=v154AuxList.SelectedIndex;

        int to=index+direction;

        if(index<0||to<0||to>=v154Draft.Count)
            return;

        var entry=v154Draft[index];

        v154Draft.RemoveAt(index);

        v154Draft.Insert(to,entry);

        V154Changed();

        v154AuxList.SelectedIndex=to;
    }

    void V154Remove()
    {
        int index=v154AuxList.SelectedIndex;

        if(index<0||index>=v154Draft.Count)
            return;

        v154Draft.RemoveAt(index);

        V154Changed();

        if(v154Draft.Count>0)
            v154AuxList.SelectedIndex=
                Math.Min(index,v154Draft.Count-1);
    }

    void V154ClearAux()
    {
        if(MessageBox.Show(this,
            "Vaciar solamente la lista auxiliar?",
            "Lista auxiliar",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)
            !=DialogResult.Yes)
            return;

        v154Draft.Clear();

        v154DraftName="Nueva programacion";

        V154Changed();
    }

    void V154Preview()
    {
        int index=v154AuxList.SelectedIndex;

        if(index<0||index>=v154Draft.Count)
            return;

        string path=v154Draft[index].Path;

        if(V154Command(path))return;

        try
        {
            V151Preview(path);
        }
        catch(Exception ex)
        {
            MessageBox.Show(this,ex.Message,
                "Preescucha");
        }
    }

    void V154Redraw()
    {
        if(v154AuxList==null)return;

        int selected=v154AuxList.SelectedIndex;
        int top=v154AuxList.TopIndex;

        v154AuxList.BeginUpdate();

        try
        {
            v154AuxList.Items.Clear();

            foreach(var entry in v154Draft)
                v154AuxList.Items.Add(entry);

            if(v154Draft.Count>0)
            {
                v154AuxList.TopIndex=Math.Min(
                    top,v154Draft.Count-1);

                if(selected>=0)
                    v154AuxList.SelectedIndex=
                        Math.Min(selected,
                            v154Draft.Count-1);
            }
        }
        finally
        {
            v154AuxList.EndUpdate();
        }

        V154UpdateStats();
    }

    void V154UpdateStats()
    {
        if(v154Stats==null)return;

        int count=v154Draft.Count(
            x=>!V154Command(x.Path));

        double seconds=v154Draft
            .Where(x=>x.Seconds.HasValue
                &&x.Seconds.Value>0)
            .Sum(x=>x.Seconds.Value);

        string time=TimeSpan.FromSeconds(
            seconds).ToString(@"hh\:mm\:ss");

        bool pending=v154Draft.Any(
            x=>!x.Seconds.HasValue
                &&!V154Command(x.Path));

        v154Stats.Text=v154DraftName+
            "\n"+count+" pistas | "+time+
            (pending?" + calculando":"")+
            (v154SaveError.Length>0
                ?" | Error de guardado":"");
    }

    async void V154ScanDurations()
    {
        if(v154Reading)return;

        v154Reading=true;

        try
        {
            while(!IsDisposed&&!closing)
            {
                var pending=v154Draft
                    .Where(x=>!x.Seconds.HasValue
                        &&!V154Command(x.Path))
                    .Take(12).ToArray();

                if(pending.Length==0)
                    break;

                var values=await Task.Run(()=>{
                    var result=new double[
                        pending.Length];

                    for(int i=0;i<pending.Length;i++)
                    {
                        result[i]=-1;

                        try
                        {
                            object raw=
                                ReadPlaylistDuration(
                                    pending[i].Path);

                            double duration=
                                raw is TimeSpan span
                                ?span.TotalSeconds
                                :Convert.ToDouble(raw);

                            if(double.IsFinite(duration)
                                &&duration>=0)
                                result[i]=duration;
                        }
                        catch{}
                    }

                    return result;
                });

                if(IsDisposed||closing)
                    return;

                for(int i=0;i<pending.Length;i++)
                    pending[i].Seconds=values[i];

                V154Redraw();
            }
        }
        catch{}
        finally
        {
            v154Reading=false;
        }
    }

    void V154WriteM3U(
        string file,
        IEnumerable<string> paths)
    {
        string directory=System.IO.Path
            .GetDirectoryName(file);

        if(!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        string temp=file+".tmp";

        File.WriteAllLines(
            temp,
            new[]{"#EXTM3U"}.Concat(paths),
            new System.Text.UTF8Encoding(false));

        File.Move(temp,file,true);
    }

    List<string> V154ReadM3U(
        string file,out int missing)
    {
        var paths=new List<string>();

        missing=0;

        string directory=System.IO.Path
            .GetDirectoryName(
                System.IO.Path.GetFullPath(file));

        foreach(string line in File.ReadLines(file))
        {
            string path=line.Trim().Trim('"');

            if(path.Length==0
                ||path.StartsWith("#"))
                continue;

            if(V154Command(path))
            {
                paths.Add(path);
                continue;
            }

            try
            {
                if(!System.IO.Path.IsPathRooted(path))
                    path=System.IO.Path.Combine(
                        directory,path);

                if(V154Valid(path))
                    paths.Add(
                        System.IO.Path.GetFullPath(path));

                else missing++;
            }
            catch
            {
                missing++;
            }
        }

        return paths;
    }

    void V154AutoSave()
    {
        try
        {
            V154WriteM3U(
                V154AutoFile(),
                v154Draft.Select(x=>x.Path));

            v154SaveError="";
        }
        catch(Exception ex)
        {
            v154SaveError=ex.Message;
        }
    }

    void V154Changed()
    {
        V154AutoSave();

        V154Redraw();

        V154ScanDurations();
    }

    List<string> V154ChooseList()
    {
        using var dialog=new OpenFileDialog
        {
            Filter=
                "Listas M3U|*.m3u8;*.m3u",
            Title="Abrir programacion"
        };

        if(dialog.ShowDialog(this)
            !=DialogResult.OK)
            return null;

        try
        {
            int missing;

            var paths=V154ReadM3U(
                dialog.FileName,out missing);

            if(missing>0)
                MessageBox.Show(this,
                    missing+
                    " archivos no encontrados "+
                    "o incompatibles.",
                    "Abrir lista");

            return paths;
        }
        catch(Exception ex)
        {
            MessageBox.Show(this,ex.Message,
                "Error al abrir lista");

            return null;
        }
    }

    void V154OpenAux()
    {
        var paths=V154ChooseList();

        if(paths==null)return;

        if(v154Draft.Count>0
            &&MessageBox.Show(this,
                "Reemplazar el borrador auxiliar?",
                "Lista auxiliar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)
                !=DialogResult.Yes)
            return;

        v154Draft.Clear();

        foreach(string path in paths)
            v154Draft.Add(new V154Entry
            {
                Path=path
            });

        v154DraftName="Lista auxiliar cargada";

        V154Changed();
    }

    void V154SaveAux()
    {
        using var dialog=new SaveFileDialog
        {
            Filter="Lista M3U8|*.m3u8",
            DefaultExt="m3u8",
            AddExtension=true,
            FileName="Programacion auxiliar.m3u8",
            Title="Guardar programacion auxiliar"
        };

        if(dialog.ShowDialog(this)
            !=DialogResult.OK)
            return;

        try
        {
            V154WriteM3U(
                dialog.FileName,
                v154Draft.Select(x=>x.Path));

            v154DraftName=System.IO.Path
                .GetFileName(dialog.FileName);

            V154UpdateStats();
        }
        catch(Exception ex)
        {
            MessageBox.Show(this,ex.Message,
                "Error al guardar");
        }
    }

    void V154Transfer(List<string> paths)
    {
        if(paths==null||paths.Count==0)
        {
            MessageBox.Show(this,
                "La lista esta vacia.",
                "Programacion");
            return;
        }

        var mode=MessageBox.Show(this,
            "SI: Agregar al final de Principal.\n\n"+
            "NO: Reemplazar las canciones pendientes "+
            "conservando las pistas activas "+
            "y la siguiente ya cargada.\n\n"+
            "CANCELAR: No modificar nada.",
            "Enviar a lista principal",
            MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Question);

        if(mode==DialogResult.Cancel)
            return;

        if(paths.Any(V154Command))
        {
            if(MessageBox.Show(this,
                "La lista contiene comandos STOP "+
                "o FIN STREAM que podran ejecutarse "+
                "al aire. Deseas continuar?",
                "Confirmar comandos",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)
                !=DialogResult.Yes)
                return;
        }

        var valid=paths.Where(V154Valid).ToList();

        if(valid.Count==0)
            return;

        // NO SE REINICIA EL AUDIO
        // NO SE LLAMA A STARTSONG
        // NO SE TOCAN EL STREAM NI EL CROSSFADE

        lock(audio.Sync)
        {
            if(mode==DialogResult.No)
            {
                songs.Clear();

                if(currentSong!=null)
                    songs.Add(currentSong);

                if(nextSong!=null
                    &&!ReferenceEquals(
                        currentSong,nextSong))
                    songs.Add(nextSong);
            }

            foreach(string path in valid)
                songs.Add(new Song(path));
        }

        RefreshLists();

        Save();

        MessageBox.Show(this,
            valid.Count+
            " elementos enviados a Principal.\n"+
            "La lista auxiliar se conserva.",
            "Programacion musical");
    }

void V153InstallNavigation(
        TabControl primary)
    {
        var keep=new HashSet<string>(
            StringComparer.OrdinalIgnoreCase)
        {
            "WhatsApp",
            "Carpetas",
            "Publicidad",
            "Servidor"
        };

        var names=new Dictionary<string,string>(
            StringComparer.OrdinalIgnoreCase)
        {
            {"Sonido",
             "Procesador de sonido"},

            {"Automatizacion",
             "Automatizacion y separadores"},

            {"Control PRO",
             "Control PRO y Auto DJ"},

            {"Hora",
             "Hora automatica"},

            {"Tandas",
             "Tandas publicitarias"},

            {"Proteccion",
             "Proteccion contra silencios"},

            {"Historial",
             "Historial de reproduccion"},
            {"Lista Madre", "Lista Madre 24/7 y Eventos PRO"}
        };

        var pages=primary.TabPages
            .Cast<TabPage>()
            .ToArray();

        var advanced=pages
            .Where(page=>
                !keep.Contains(page.Text.Trim()))
            .ToArray();

        if(advanced.Length==0)
            return;

        var area=Screen.FromControl(this)
            .WorkingArea;

        var window=new Form
        {
            Text=
                "Diciembre Studio PRO - Configuracion",

            StartPosition=
                FormStartPosition.CenterParent,

            Size=new Size(
                Math.Min(850,area.Width),
                Math.Min(650,area.Height)),

            MinimumSize=new Size(
                Math.Min(500,area.Width),
                Math.Min(350,area.Height)),

            BackColor=Color.FromArgb(
                16,24,34),

            ForeColor=Color.White,

            ShowInTaskbar=false,

            AutoScaleMode=AutoScaleMode.None,

            KeyPreview=true
        };

        AddOwnedForm(window);

        var layout=new TableLayoutPanel
        {
            Dock=DockStyle.Fill,
            ColumnCount=1,
            RowCount=3,
            Margin=new Padding(0),
            Padding=new Padding(5)
        };

        layout.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,42));

        layout.RowStyles.Add(
            new RowStyle(
                SizeType.Percent,100));

        layout.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,44));

        var title=new Label
        {
            Text="CONFIGURACION GENERAL",

            Dock=DockStyle.Fill,

            Font=new Font(
                "Segoe UI",14,
                FontStyle.Bold),

            ForeColor=Color.FromArgb(
                255,200,100),

            TextAlign=
                ContentAlignment.MiddleLeft
        };

        layout.Controls.Add(title,0,0);

        var settingsTabs=new V170DarkTabs()
        {
            Dock=DockStyle.Fill,

            Multiline=true,

            Padding=new Point(9,5)
        };

        layout.Controls.Add(
            settingsTabs,0,1);

        var footer=new FlowLayoutPanel
        {
            Dock=DockStyle.Fill,

            FlowDirection=
                FlowDirection.RightToLeft,

            WrapContents=false
        };

        layout.Controls.Add(footer,0,2);

        Btn(
            footer,
            "VOLVER A CABINA",
            ()=>window.Hide(),
            green,180);

        window.Controls.Add(layout);

        // CERRAR LA VENTANA SIN DESTRUIR
        // LOS CONTROLES NI SUS AJUSTES

        window.FormClosing+=(_,e)=>{
            if(e.CloseReason==
                CloseReason.UserClosing
                &&!closing)
            {
                e.Cancel=true;
                window.Hide();
            }
        };

        // CONSERVAR LOS ATAJOS PRIORITARIOS

        window.KeyDown+=(_,e)=>{
            if(e.Modifiers==Keys.None&&
                V151IsShortcut(e.KeyCode))
            {
                V151Action(e.KeyCode);

                e.Handled=true;
                e.SuppressKeyPress=true;
            }

            if(e.KeyCode==Keys.Escape)
            {
                window.Hide();

                e.Handled=true;
            }
        };

        // NUEVO MENU SUPERIOR

        var menuBar=MainMenuStrip;

        if(menuBar==null)
        {
            menuBar=new MenuStrip
            {
                Dock=DockStyle.Top,

                AutoSize=true,

                GripStyle=
                    ToolStripGripStyle.Hidden,

                BackColor=Color.FromArgb(
                    26,38,52),

                ForeColor=Color.White
            };

            Controls.Add(menuBar);

            Controls.SetChildIndex(
                menuBar,
                Controls.Count-1);

            MainMenuStrip=menuBar;
        }

        var settings=new ToolStripMenuItem
        {
            Text="⚙ CONFIGURACION",

            Alignment=
                ToolStripItemAlignment.Right,

            ForeColor=Color.FromArgb(
                255,210,125)
        };

        menuBar.Items.Add(settings);

        // ABRIR PESTANA SELECCIONADA

        void OpenPage(TabPage page)
        {
            if(closing||
                window.IsDisposed)
                return;

            settingsTabs.SelectedTab=page;

            if(!window.Visible)
                window.Show();

            if(window.WindowState==
                FormWindowState.Minimized)
            {
                window.WindowState=
                    FormWindowState.Normal;
            }

            window.Activate();
        }

        // MOVER SOLO PESTANAS AVANZADAS
        // SIN RECREAR SUS CONTROLES

        primary.SuspendLayout();

        settingsTabs.SuspendLayout();

        try
        {
            foreach(var page in advanced)
            {
                string original=
                    page.Text.Trim();

                primary.TabPages.Remove(page);

                settingsTabs.TabPages.Add(page);

                string caption=
                    names.TryGetValue(
                        original,out string value)
                    ?value:original;

                var item=new ToolStripMenuItem
                {
                    Text=caption,

                    ForeColor=Color.Black
                };

                TabPage target=page;
                if(original=="Sonido")v1722OpenAudio=()=>{var audioTabs=target.Controls.OfType<TabControl>().FirstOrDefault();if(audioTabs!=null)audioTabs.SelectedIndex=0;OpenPage(target);};

                item.Click+=(_,_)=>{
                    OpenPage(target);
                };

                settings.DropDownItems.Add(item);
            }
        }
        finally
        {
            settingsTabs.ResumeLayout();

            primary.ResumeLayout();
        }

        settings.DropDownItems.Add(
            new ToolStripSeparator());

        // ACCESO DIRECTO A CONSOLA FLOTANTE

        var floating=new ToolStripMenuItem(
            "Abrir consola flotante");

        floating.ForeColor=Color.Black;

        floating.Click+=(_,_)=>{
            V15OpenFloating();
        };

        settings.DropDownItems.Add(floating);

        // ACCESO DIRECTO A PANTALLA COMPLETA

        var full=new ToolStripMenuItem(
            "Pantalla completa - F11");

        full.ForeColor=Color.Black;

        full.Click+=(_,_)=>{
            V15FullScreenToggle();
        };

        settings.DropDownItems.Add(full);

        var resetLayout=new ToolStripMenuItem("Restablecer distribución de paneles");
        resetLayout.ForeColor=Color.Black;
        resetLayout.Click+=(_,_)=>V166ResetLayout();
        settings.DropDownItems.Add(resetLayout);

        // MANTENER WHATSAPP COMO PESTANA PRINCIPAL

        var whatsapp=primary.TabPages
            .Cast<TabPage>()
            .FirstOrDefault(page=>
                page.Text=="WhatsApp");

        if(whatsapp!=null)
            primary.SelectedTab=whatsapp;

        
    primary.Multiline=true;
    
    V154InstallLists();
    
    V155Install();
    
    V160Install();
    V161Install();
    V168InstallAuxiliary();
    V168StyleTabs(primary,false);
    V168StyleTabs(settingsTabs,false);
    
    
    
    

        PerformLayout();
    }

    void TickStudio152Base()


    {
        TickStudioOriginal142();

        if(closing)return;

        try
        {
            
        V142AutomationTick();
        V1722QuickState();
    

            
    V142UpdateStats();

    V15Tick();
    
        }
        catch(Exception ex)
        {
            if(v142AutoStatus!=null)
                v142AutoStatus.Text=
                    ex.GetBaseException().Message;
        }
    }

    

    Label V15TimeLabel(Color color)
    {
        return new Label
        {
            Text="--:--",
            Dock=DockStyle.Fill,
            AutoSize=false,
            ForeColor=color,
            BackColor=Color.FromArgb(
                12,20,28),
            Font=new Font(
                "Consolas",19,
                FontStyle.Bold),
            TextAlign=
                ContentAlignment.MiddleCenter,
            Margin=new Padding(2)
        };
    }

    sealed class V15Meter:Control
    {
        float left;
        float right;

        public V15Meter()
        {
            DoubleBuffered=true;
            BackColor=Color.FromArgb(
                10,18,24);
        }

        public void SetLevels(
            float l,float r)
        {
            if(Math.Abs(left-l)<0.01f&&
                Math.Abs(right-r)<0.01f)
                return;

            left=l;
            right=r;

            Invalidate();
        }

        protected override void OnPaint(
            PaintEventArgs e)
        {
            base.OnPaint(e);

            int half=Math.Max(
                1,Height/2);

            DrawChannel(
                e.Graphics,"L",left,0,half);

            DrawChannel(
                e.Graphics,"R",right,
                half,half);
        }

        void DrawChannel(
            Graphics g,string name,
            float peak,int y,int h)
        {
            if(h<3||Width<25)return;

            TextRenderer.DrawText(
                g,name,Font,
                new Rectangle(0,y,12,h),
                Color.LightGray,
                TextFormatFlags.VerticalCenter);

            float db=20f*
                MathF.Log10(
                    Math.Max(
                        0.0001f,peak));

            float ratio=Math.Clamp(
                (db+50f)/50f,0f,1f);

            int width=Width-16;

            int segments=16;

            int size=Math.Max(
                1,width/segments);

            for(int i=0;i<segments;i++)
            {
                Color color=
                    Color.FromArgb(
                        35,46,54);

                if(i<ratio*segments)
                {
                    color=i>=15
                        ?Color.Red
                        :i>=12
                        ?Color.Gold
                        :Color.MediumSpringGreen;
                }

                using var brush=
                    new SolidBrush(color);

                g.FillRectangle(
                    brush,
                    14+i*size,
                    y+1,
                    Math.Max(1,size-1),
                    Math.Max(1,h-2));
            }
        }
    }

    void V15MeterTap(
        float[] buffer,
        int offset,int count)
    {
        float l=0,r=0;

        int end=Math.Min(
            buffer.Length,offset+count);

        for(int i=offset;i+1<end;i+=2)
        {
            l=Math.Max(
                l,Math.Abs(buffer[i]));

            r=Math.Max(
                r,Math.Abs(buffer[i+1]));
        }

        V15PeakMax(ref v15PeakL,l);
        V15PeakMax(ref v15PeakR,r);
    }

    static void V15PeakMax(
        ref float target,float value)
    {
        if(!float.IsFinite(value))
            return;

        float previous;

        do
        {
            previous=Volatile.Read(
                ref target);

            if(value<=previous)
                return;
        }
        while(
            Interlocked.CompareExchange(
                ref target,value,previous)
            !=previous);
    }

    string V15FormatTime(double seconds)
    {
        if(!double.IsFinite(seconds)||
            seconds<0)
            return "--:--";

        long value=(long)Math.Ceiling(
            Math.Min(seconds,359999));

        return (value/60).ToString("00")+
            ":"+(value%60).ToString("00");
    }

    void V15Tick()
    {
        long now=Environment.TickCount64;

        if(now-v15LastMeter>=200)
        {
            v15LastMeter=now;

            float l=Interlocked.Exchange(
                ref v15PeakL,0f);

            float r=Interlocked.Exchange(
                ref v15PeakR,0f);

            v15Meter?.SetLevels(l,r);

            if(v15TimeA!=null)
            {
                string a="--:--";

                if(current!=null)
                {
                    double duration=
                        TrackSeconds(
                            current,"Duration");

                    double position=
                        TrackSeconds(
                            current,"Position");

                    if(duration>0&&position>=0)
                        a=V15FormatTime(
                            Math.Max(
                                0,duration-position));
                }

                if(v15TimeA.Text!=a)
                    v15TimeA.Text=a;
            }

            if(v15TimeB!=null)
            {
                Song song=nextSong;

                if(song==null&&songs.Count>0)
                    song=Successor();

                string b=song==null
                    ?"--:--"
                    :V15FormatTime(
                        CachedDuration(song.Path));

                if(v15TimeB.Text!=b)
                    v15TimeB.Text=b;
            }

            if(v15PreOutput!=null&&
                v15PreOutput.PlaybackState==
                    PlaybackState.Stopped)
                V15StopPre();
        }

        if(now-v15LastDj>=3000)
        {
            v15LastDj=now;

            V15AutoDjTick();

            foreach(var track in
                v15PadTracks.Keys.ToArray())
            {
                if(track.Ended)
                    v15PadTracks.Remove(track);
            }
        }
    }

    // DOS COLUMNAS DE AUTOMATIZACION

    void V15AutomationColumns(TabPage page)
    {
        var old=page.Controls
            .OfType<FlowLayoutPanel>()
            .FirstOrDefault();

        if(old==null)return;

        var items=old.Controls
            .Cast<Control>().ToArray();

        var table=new TableLayoutPanel
        {
            Dock=DockStyle.Fill,
            ColumnCount=2,
            RowCount=1,
            BackColor=Color.FromArgb(
                18,27,38),
            Margin=new Padding(0)
        };

        table.ColumnStyles.Add(
            new ColumnStyle(
                SizeType.Percent,50));

        table.ColumnStyles.Add(
            new ColumnStyle(
                SizeType.Percent,50));

        var left=Flow();
        var right=Flow();

        foreach(var panel in
            new[]{left,right})
        {
            panel.FlowDirection=
                FlowDirection.TopDown;

            panel.WrapContents=false;
            panel.AutoScroll=true;
            panel.Dock=DockStyle.Fill;
        }

        bool second=false;

        foreach(Control c in items)
        {
            if(c.Text==
                "MARCA DE INTRODUCCION")
                second=true;

            old.Controls.Remove(c);

            (second?right:left)
                .Controls.Add(c);
        }

        page.Controls.Remove(old);
        old.Dispose();

        table.Controls.Add(left,0,0);
        table.Controls.Add(right,1,0);

        page.Controls.Add(table);

        left.Controls.Add(
            LabelFor("VOLUMEN SEPARADORES"));

        V15VolumeSlider(
            left,
            config.V15SeparatorVolume,
            value=>{
                config.V15SeparatorVolume=
                    value;

                lock(audio.Sync)
                {
                    if(v142SepTrack!=null)
                        v142SepTrack.Gain=
                            value/100f;
                }

                Save();
            });

        right.Controls.Add(
            LabelFor("VOLUMEN PISADORES"));

        var padSlider=V15VolumeSlider(
            right,
            config.V15PadVolume,
            value=>{
                config.V15PadVolume=value;

                V15UpdatePadVolume();

                Save();
            });

        padSlider.Enabled=false;

        void Fit(FlowLayoutPanel panel)
        {
            int width=Math.Max(
                90,panel.ClientSize.Width-25);

            foreach(Control c in
                panel.Controls)
            {
                if(c is NumericUpDown number)
                {
                    number.ForeColor=
                        Color.Black;

                    number.BackColor=
                        Color.White;

                    number.Width=
                        Math.Min(110,width);
                }
                else if(c is Label label)
                {
                    label.MaximumSize=
                        new Size(width,0);
                }
                else if(c is CheckBox check)
                {
                    check.Width=width;

                    check.Height=40;
                }
                else
                {
                    c.Width=width;
                }
            }
        }

        left.Resize+=(_,_)=>Fit(left);

        right.Resize+=(_,_)=>Fit(right);

        Fit(left);
        Fit(right);
    }

    TrackBar V15VolumeSlider(
        Control parent,int initial,
        Action<int> change)
    {
        var label=LabelFor(
            Math.Clamp(initial,0,100)+"%");

        parent.Controls.Add(label);

        var slider=new TrackBar
        {
            Minimum=0,
            Maximum=100,
            Value=Math.Clamp(initial,0,100),
            TickFrequency=10,
            Width=220
        };

        slider.ValueChanged+=(_,_)=>{
            label.Text=slider.Value+"%";

            change(slider.Value);
        };

        parent.Controls.Add(slider);

        return slider;
    }

    // VOLUMEN DE PISADORES

    Track[] V15TrackSnapshot()
    {
        var flags=
            System.Reflection.BindingFlags
                .Instance|
            System.Reflection.BindingFlags
                .Public|
            System.Reflection.BindingFlags
                .NonPublic;

        var result=new HashSet<Track>();

        foreach(var field in
            audio.GetType().GetFields(flags))
        {
            if(field.GetValue(audio)
                is IEnumerable<Track> tracks)
            {
                foreach(var track in tracks)
                    result.Add(track);
            }
        }

        return result.ToArray();
    }

    
    void V15PadAction(Action original)
    {
        if(v152Busy)return;
    
        lock(audio.Sync)
        {
            var before=new HashSet<Track>(
                V15TrackSnapshot());

            original();

            foreach(var track in
                V15TrackSnapshot())
            {
                if(before.Contains(track))
                    continue;

                float gain=track.Gain;

                v15PadTracks[track]=gain;

                track.Gain=gain*
                    Math.Clamp(
                        config.V15PadVolume,
                        0,100)/100f;

                track.ActualGain=track.Gain;
            }
        }
    }

    void V15UpdatePadVolume()
    {
        lock(audio.Sync)
        {
            foreach(var pair in
                v15PadTracks.ToArray())
            {
                if(pair.Key.Ended)
                {
                    v15PadTracks.Remove(
                        pair.Key);

                    continue;
                }

                pair.Key.Gain=pair.Value*
                    Math.Clamp(
                        config.V15PadVolume,
                        0,100)/100f;
            }
        }
    }

    // PANEL CONTROL PRO

    void V15BuildControls(TabPage page)
    {
        config.V15Folders??=new();

        var p=Flow();

        p.FlowDirection=
            FlowDirection.TopDown;

        p.WrapContents=false;
        p.AutoScroll=true;

        page.Controls.Add(p);

        var heading=LabelFor(
            "CONTROL PROFESIONAL",14);

        heading.ForeColor=gold;

        p.Controls.Add(heading);

        Btn(p,"CONSOLA FLOTANTE",
            V15OpenFloating,green,285);

        Btn(p,"PANTALLA COMPLETA - F11",
            V15FullScreenToggle,blue,285);

        if(v15TimeA==null)
        {
            v15TimeA=V15TimeLabel(
                Color.MediumSpringGreen);

            v15TimeA.Dock=DockStyle.None;
            v15TimeA.Size=new Size(180,40);

            p.Controls.Add(v15TimeA);
        }

        p.Controls.Add(LabelFor(
            "PREESCUCHA PRIVADA",13));

        v15PreDevices=new ComboBox
        {
            DropDownStyle=
                ComboBoxStyle.DropDownList,
            Width=285
        };

        p.Controls.Add(v15PreDevices);

        Btn(p,"BUSCAR SALIDAS DE AUDIO",
            V15RefreshDevices,blue,285);

        var safe=new CheckBox
        {
            Text=
                "Salida independiente: no va al aire",
            ForeColor=Color.White,
            Width=320,
            Height=35
        };

        v162PreSafe=safe;
        safe.CheckedChanged+=(_,_)=>{
            v15PreConfirmed=safe.Checked;

            if(!safe.Checked)
                V15StopPre();
        };

        p.Controls.Add(safe);

        v15PreDevices.SelectedIndexChanged+=
            (_,_)=>{
                V15StopPre();

                safe.Checked=false;

                if(v15PreDevices.SelectedItem
                    is V15Endpoint item)
                {
                    config.V15PreDevice=item.Id;

                    Save();
                }
            };

        Btn(p,"PREESCUCHAR SELECCION",
            V15StartPre,green,285);

        Btn(p,"DETENER PREESCUCHA",
            V15StopPre,red,285);

        v15PreStatus=LabelFor(
            "Selecciona audifonos independientes");

        v15PreStatus.MaximumSize=
            new Size(320,0);

        p.Controls.Add(v15PreStatus);

        V15VolumeSlider(
            p,config.V15PreVolume,
            value=>{
                config.V15PreVolume=value;

                if(v15PreReader!=null)
                    v15PreReader.Volume=
                        value/100f;

                Save();
            });

        p.Controls.Add(LabelFor(
            "COMANDOS DE PROGRAMACION",13));

        Btn(p,"+ COMANDO STOP",()=>{
            V15InsertCommand(V15StopCommand);
        },red,285);

        Btn(p,"+ COMANDO FIN STREAM",()=>{
            V15InsertCommand(V15EndCommand);
        },red,285);

        p.Controls.Add(LabelFor(
            "AUTO DJ INTELIGENTE",13));

        var genres=new ComboBox
        {
            DropDownStyle=
                ComboBoxStyle.DropDownList,

            Width=285
        };

        genres.Items.AddRange(
            new object[]{
                "Parrandera",
                "Tropical",
                "Vallenato",
                "Villancicos",
                "Viejoteca",
                "Crossover"
            });

        genres.SelectedItem=config.V15Genre;

        if(genres.SelectedIndex<0)
            genres.SelectedIndex=0;

        p.Controls.Add(genres);

        var folder=LabelFor(
            V15CurrentFolder());

        folder.MaximumSize=
            new Size(320,0);

        p.Controls.Add(folder);

        genres.SelectedIndexChanged+=(_,_)=>{
            config.V15Genre=
                genres.SelectedItem.ToString();

            folder.Text=V15CurrentFolder();

            Save();

            _=V15ScanDj();
        };

        Btn(p,"CARPETA DEL GENERO",()=>{
            using var dlg=
                new FolderBrowserDialog();

            string currentFolder=
                V15CurrentFolder();

            if(Directory.Exists(currentFolder))
                dlg.SelectedPath=currentFolder;

            if(dlg.ShowDialog()!=
                DialogResult.OK)
                return;

            config.V15Folders[
                config.V15Genre]=
                    dlg.SelectedPath;

            folder.Text=dlg.SelectedPath;

            Save();

            _=V15ScanDj();
        },blue,285);

        var auto=new CheckBox
        {
            Text="Auto DJ: rellenar lista",
            Checked=config.V15AutoDj,
            ForeColor=Color.White,
            Width=320
        };

        auto.CheckedChanged+=(_,_)=>{
            config.V15AutoDj=auto.Checked;

            Save();
        };

        p.Controls.Add(auto);

        Btn(p,"AGREGAR MUSICA AUTO DJ",()=>{
            V15FillDj(10);
        },green,285);

        Btn(p,"RECARGAR BIBLIOTECA",()=>{
            _=V15ScanDj();
        },blue,285);

        v15DjStatus=LabelFor(
            "Biblioteca sin cargar");

        v15DjStatus.ForeColor=
            Color.LightGreen;

        p.Controls.Add(v15DjStatus);

        Shown+=(_,_)=>{
            
    V15RefreshDevices();

    V151Install();
    
        };
    }

    // CONSOLA FLOTANTE

    IEnumerable<Button> V15Buttons(
        Control parent)
    {
        foreach(Control c in parent.Controls)
        {
            if(c is Button button)
                yield return button;

            foreach(var child in
                V15Buttons(c))
                yield return child;
        }
    }

    void V15ClickButton(string name)
    {
        var button=V15Buttons(this)
            .FirstOrDefault(b=>
                b.Text==name||
                b.Text.EndsWith(" "+name,
                    StringComparison.Ordinal));

        if(button!=null&&button.Enabled)
            button.PerformClick();
    }

    void V15OpenFloating()
    {
        if(v15Floating!=null&&
            !v15Floating.IsDisposed)
        {
            v15Floating.Activate();
            return;
        }

        v15Floating=new Form
        {
            Text="Diciembre Control",
            TopMost=true,
            ShowInTaskbar=false,

            FormBorderStyle=
                FormBorderStyle.SizableToolWindow,

            Size=new Size(435,380),

            BackColor=Color.FromArgb(
                12,20,28)
        };

        var controls=Flow();

        controls.FlowDirection=
            FlowDirection.LeftToRight;

        controls.AutoScroll=true;

        v15Floating.Controls.Add(controls);

        foreach(string name in
            new[]{
                "PLAY","PAUSA","STOP",
                "SIGUIENTE",
                "REINICIAR + SUBIR",
                "BAJAR MUSICA",
                "SUBIR MUSICA"
            })
        {
            string command=name;

            Btn(controls,name,
                ()=>V15ClickButton(command),
                name=="STOP"?red:blue,
                185);
        }

        Btn(controls,"SEPARADOR",()=>{
            V142PlaySeparator(false);
        },green,185);

        Btn(controls,"DETENER SEPARADOR",
            V142StopSeparator,red,185);

        var bank=V168Bank;
        v15Floating.Text="Diciembre Control | "+bank.Name;
        for(int i=0;i<V168PadCount;i++)
        {
            int n=i;
            Btn(controls,V168PadName(bank,n),()=>V168LaunchPad(bank,n),blue,185);
        }

        v15Floating.Show(this);
    }

    // PANTALLA COMPLETA

    void V15FullScreenToggle()
    {
        if(!v15FullScreen)
        {
            v15OldBorder=FormBorderStyle;
            v15OldState=WindowState;
            v15OldBounds=Bounds;

            WindowState=
                FormWindowState.Normal;

            FormBorderStyle=
                FormBorderStyle.None;

            WindowState=
                FormWindowState.Maximized;

            v15FullScreen=true;
        }
        else
        {
            WindowState=
                FormWindowState.Normal;

            FormBorderStyle=v15OldBorder;
            Bounds=v15OldBounds;
            WindowState=v15OldState;

            v15FullScreen=false;
        }
    }

    // PREESCUCHA INDEPENDIENTE

    sealed class V15Endpoint
    {
        public string Id;
        public string Name;

        public override string ToString()
        {
            return Name;
        }
    }

    void V15RefreshDevices()
    {
        if(v15PreDevices==null)return;

        V15StopPre();

        v15PreConfirmed=false;
        if(v162PreSafe!=null) v162PreSafe.Checked=false;

        v15PreDevices.Items.Clear();

        try
        {
            using var en=
                new MMDeviceEnumerator();

            foreach(var device in
                en.EnumerateAudioEndPoints(
                    DataFlow.Render,
                    DeviceState.Active))
            {
                try
                {
                    if(!V162PreviewAllowed(device.ID))
                        continue;

                    v15PreDevices.Items.Add(
                        new V15Endpoint
                        {
                            Id=device.ID,
                            Name=device.FriendlyName
                        });
                }
                finally
                {
                    device.Dispose();
                }
            }

            for(int i=0;
                i<v15PreDevices.Items.Count;i++)
            {
                var item=
                    (V15Endpoint)
                    v15PreDevices.Items[i];

                if(item.Id==config.V15PreDevice)
                {
                    v15PreDevices.SelectedIndex=i;
                    break;
                }
            }
        }
        catch(Exception ex)
        {
            v15PreStatus.Text=ex.Message;
        }
    }

    
    void V15StartPre()
    {
        int index=musicList.SelectedIndex;

        if(index<0||index>=songs.Count||
            V15IsCommand(songs[index]))
        {
            v15PreStatus.Text=
                "Selecciona una cancion";

            return;
        }

        V151Preview(songs[index].Path);
    }

    void V151StartPrePath(string path)
    
    {
        V15StopPre();

        if(!v15PreConfirmed)
        {
            v15PreStatus.Text=
                "Confirma salida privada primero";

            return;
        }

        if(v15PreDevices.SelectedItem
            is not V15Endpoint endpoint)
        {
            v15PreStatus.Text=
                "Selecciona audifonos";

            return;
        }

        if(!V162PreviewAllowed(endpoint.Id))
        {
            v15PreStatus.Text=
                "Salida utilizada por la radio";

            return;
        }

        
        if(string.IsNullOrWhiteSpace(path)||
            !File.Exists(path)||
            !V142AudioFile(path))
        {
            v15PreStatus.Text=
                "Archivo no disponible";

            return;
        }

try
        {
            using var en=
                new MMDeviceEnumerator();

            v15PreEndpoint=
                en.GetDevice(endpoint.Id);

            v15PreReader=AudioFiles.Open(path);

            v15PreReader.Volume=
                Math.Clamp(
                    config.V15PreVolume,
                    0,100)/100f;

            v15PreOutput=new WasapiOut(
                v15PreEndpoint,
                AudioClientShareMode.Shared,
                false,200);

            var tapped=new MeteringSampleProvider(v15PreReader);
            tapped.StreamVolume+=(_,e)=>v173PrePeak=e.MaxSampleValues.Length>0?e.MaxSampleValues.Max():0;
            v15PreOutput.Init(new SampleToWaveProvider16(tapped));

            v15PreOutput.Play();

            v15PreStatus.Text=
                "PREESCUCHA: "+
                Path.GetFileNameWithoutExtension(path);
        }
        catch(Exception ex)
        {
            V15StopPre();

            v15PreStatus.Text=
                ex.GetBaseException().Message;
        }
    }

    

    void V151Install()
    {
        KeyPreview=true;

        // El menu principal V155 ya contiene preescucha.
        V151ContextMenu(
            folderList,
            V151FolderPath);

        KeyDown+=(_,e)=>{
            if(e.Modifiers!=Keys.None||
                !V151IsShortcut(e.KeyCode))
                return;

            e.Handled=true;

            if(v151Pressed.Add(e.KeyCode))
                V151Action(e.KeyCode);
        };

        KeyUp+=(_,e)=>{
            v151Pressed.Remove(e.KeyCode);
        };

        Deactivate+=(_,_)=>{
            v151Pressed.Clear();
        };

        var button=V15Buttons(this)
            .FirstOrDefault(b=>
                b.Text=="CONSOLA FLOTANTE");

        if(button!=null&&
            button.Parent!=null)
        {
            v151GlobalCheck=new CheckBox
            {
                Text=
                    "Atajos globales Ctrl + Alt + F2-F5",
                ForeColor=Color.White,
                Width=320,
                Height=35
            };

            button.Parent.Controls.Add(
                v151GlobalCheck);

            button.Parent.Controls.SetChildIndex(
                v151GlobalCheck,1);

            v151GlobalCheck.CheckedChanged+=
                (_,_)=>V151RegisterHotkeys();
        }

        HandleCreated+=(_,_)=>{
            V151RegisterHotkeys();
        };

        HandleDestroyed+=(_,_)=>{
            V151ReleaseHotkeys();
        };

        FormClosed+=(_,_)=>{
            V151ReleaseHotkeys();
        };
    }

    static bool V151IsShortcut(Keys key)
    {
        return key==Keys.F2||
            key==Keys.F3||
            key==Keys.F4||
            key==Keys.F5;
    }

    void V151Action(Keys key)
    {
        if(closing)return;

        switch(key)
        {
            case Keys.F2:
                V15ClickButton(
                    "REINICIAR + SUBIR");
                break;

            case Keys.F3:
                V15ClickButton(
                    "SIGUIENTE");
                break;

            case Keys.F4:
                V15ClickButton(
                    "BAJAR MUSICA");
                break;

            case Keys.F5:
                V15ClickButton(
                    "SUBIR MUSICA");
                break;
        }
    }

    // ATAJOS GLOBALES DE WINDOWS

    sealed class V151Hotkeys:
        NativeWindow,IDisposable
    {
        const int BaseId=0x5150;

        readonly Action<Keys> action;

        readonly List<int> registered=new();

        [System.Runtime.InteropServices.DllImport(
            "user32.dll",SetLastError=true)]
        static extern bool RegisterHotKey(
            IntPtr window,int id,
            uint modifiers,uint key);

        [System.Runtime.InteropServices.DllImport(
            "user32.dll",SetLastError=true)]
        static extern bool UnregisterHotKey(
            IntPtr window,int id);

        public V151Hotkeys(
            IntPtr handle,
            Action<Keys> callback)
        {
            action=callback;

            AssignHandle(handle);
        }

        public bool Register()
        {
            for(int i=0;i<4;i++)
            {
                int id=BaseId+i;

                uint key=(uint)(
                    (int)Keys.F2+i);

                // CTRL + ALT + NOREPEAT

                if(!RegisterHotKey(
                    Handle,id,0x4003,key))
                    return false;

                registered.Add(id);
            }

            return true;
        }

        protected override void WndProc(
            ref Message m)
        {
            if(m.Msg==0x0312)
            {
                int id=m.WParam.ToInt32();

                if(registered.Contains(id))
                {
                    action((Keys)(
                        (int)Keys.F2+
                        id-BaseId));

                    return;
                }
            }

            base.WndProc(ref m);
        }

        public void Dispose()
        {
            if(Handle!=IntPtr.Zero)
            {
                foreach(int id in registered)
                {
                    UnregisterHotKey(
                        Handle,id);
                }

                ReleaseHandle();
            }

            registered.Clear();
        }
    }

    void V151ReleaseHotkeys()
    {
        v151HotkeyWindow?.Dispose();

        v151HotkeyWindow=null;
    }

    void V151RegisterHotkeys()
    {
        V151ReleaseHotkeys();

        if(v151GlobalCheck==null||
            !v151GlobalCheck.Checked||
            !IsHandleCreated||
            closing)
            return;

        try
        {
            v151HotkeyWindow=
                new V151Hotkeys(
                    Handle,V151Action);

            if(!v151HotkeyWindow.Register())
            {
                V151ReleaseHotkeys();

                v151GlobalCheck.Checked=false;

                notice=
                    "Atajo ocupado por otro programa";

                return;
            }

            notice="Atajos globales activos";
        }
        catch(Exception ex)
        {
            V151ReleaseHotkeys();

            v151GlobalCheck.Checked=false;

            notice=ex.Message;
        }
    }

    // CLIC DERECHO EN LA PROGRAMACION

    string V151MusicPath()
    {
        int i=musicList.SelectedIndex;

        if(i<0||i>=songs.Count||
            V15IsCommand(songs[i]))
            return null;

        return songs[i].Path;
    }

    // CLIC DERECHO EN CARPETAS

    string V151FolderPath()
    {
        object item=folderList.SelectedItem;

        if(item==null)return null;

        try
        {
            var flags=
                System.Reflection.BindingFlags.Instance|
                System.Reflection.BindingFlags.Public|
                System.Reflection.BindingFlags.NonPublic;

            foreach(string name in new[]{
                "Path","FullPath",
                "FilePath","FullName"
            })
            {
                object value=
                    item.GetType()
                    .GetProperty(name,flags)
                    ?.GetValue(item)
                    ??item.GetType()
                    .GetField(name,flags)
                    ?.GetValue(item);

                if(value is string path&&
                    File.Exists(path))
                    return path;
            }

            string text=item.ToString();

            if(File.Exists(text))
                return text;

            if(!string.IsNullOrWhiteSpace(
                folderPath))
            {
                string path=Path.Combine(
                    folderPath,text);

                if(File.Exists(path))
                    return path;
            }
        }
        catch{}

        return null;
    }

    void V151ContextMenu(
        ListBox list,Func<string> getPath)
    {
        if(list==null)return;

        var menu=list.ContextMenuStrip
            ??new ContextMenuStrip();

        var preview=new ToolStripMenuItem(
            "Preescuchar cancion");

        var stop=new ToolStripMenuItem(
            "Detener preescucha");

        preview.Click+=(_,_)=>{
            string path=getPath();

            if(!string.IsNullOrWhiteSpace(path))
                V151Preview(path);
        };

        stop.Click+=(_,_)=>{
            V15StopPre();

            v151PreviewForm?.Close();
        };

        list.MouseDown+=(_,e)=>{
            if(e.Button==MouseButtons.Right)
            {
                int index=list.IndexFromPoint(
                    e.Location);

                if(index>=0)
                    list.SelectedIndex=index;
                else
                    list.ClearSelected();
            }
        };

        menu.Opening+=(_,_)=>{
            string path=getPath();

            preview.Enabled=
                !string.IsNullOrWhiteSpace(path)
                &&File.Exists(path)
                &&V142AudioFile(path);

            stop.Enabled=
                v15PreOutput!=null;
        };

        menu.Items.Insert(0,preview);

        menu.Items.Insert(1,stop);

        list.ContextMenuStrip=menu;
    }

    // REPRODUCTOR PRIVADO

    bool V162PreviewAllowed(string id)
    {
        if(string.IsNullOrWhiteSpace(id))return false;
        if(V173Mode())return !v173MicOpen;
        if(id==audio.Device.ID)return false;
        if(streamDevice!=null && id==streamDevice.ID) return false;
        if(sourceCombo?.SelectedItem is AudioChoice source && !source.Internal && source.Loopback && source.Id==id)
            return false;
        return true;
    }

    bool V162EnsurePreviewDevice()
    {
        if(v15PreDevices==null) return false;
        if(V173Mode()){
            if(v173MicOpen){MessageBox.Show(this,"Cierra el microfono antes de preescuchar por el monitor.");return false;}
            if(v15PreConfirmed&&v15PreDevices.SelectedItem is V15Endpoint existing&&existing.Id==audio.Device.ID)return true;
            V15RefreshDevices();
            foreach(var item in v15PreDevices.Items)if(item is V15Endpoint monitorEndpoint&&monitorEndpoint.Id==audio.Device.ID){v15PreDevices.SelectedItem=monitorEndpoint;config.V15PreDevice=monitorEndpoint.Id;v15PreConfirmed=true;if(v162PreSafe!=null)v162PreSafe.Checked=true;return true;}
            return false;
        }
        if(v15PreConfirmed && v15PreDevices.SelectedItem is V15Endpoint ready && V162PreviewAllowed(ready.Id))
            return true;
        V15RefreshDevices();
        if(v15PreDevices.Items.Count==0)
        {
            MessageBox.Show(this,"Conecta audifonos USB o Bluetooth (una salida distinta a la radio). No se usara la salida al aire.","Preescucha privada");
            return false;
        }
        using var dialog=new Form
        {
            Text="Configurar preescucha privada",Size=new Size(465,245),
            FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,
            StartPosition=FormStartPosition.CenterParent,BackColor=dark,ForeColor=Color.White
        };
        var panel=new FlowLayoutPanel { Dock=DockStyle.Fill, FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(10) };
        dialog.Controls.Add(panel);
        panel.Controls.Add(LabelFor("Elige una salida de auriculares independiente"));
        var devices=new ComboBox { Width=415,DropDownStyle=ComboBoxStyle.DropDownList };
        foreach(var item in v15PreDevices.Items) devices.Items.Add(item);
        devices.SelectedIndex=Math.Max(0,v15PreDevices.SelectedIndex);
        panel.Controls.Add(devices);
        var confirm=new CheckBox {Text="Confirmo que esta salida no entra a la emision",Width=420,ForeColor=Color.White};
        panel.Controls.Add(confirm);
        panel.Controls.Add(LabelFor("Usa auriculares; evita que el microfono capte el audio."));
        var ok=new Button {Text="CONFIRMAR Y ESCUCHAR",Width=240,Height=35,Enabled=false,DialogResult=DialogResult.OK};
        confirm.CheckedChanged+=(_,_)=>ok.Enabled=confirm.Checked;
        devices.SelectedIndexChanged+=(_,_)=>confirm.Checked=false;
        panel.Controls.Add(ok);
        dialog.AcceptButton=ok;
        if(dialog.ShowDialog(this)!=DialogResult.OK || devices.SelectedItem is not V15Endpoint endpoint || !V162PreviewAllowed(endpoint.Id)) return false;
        v15PreDevices.SelectedItem=endpoint;
        if(v162PreSafe!=null) v162PreSafe.Checked=true;
        v15PreConfirmed=true;
        config.V15PreDevice=endpoint.Id;
        Save();
        return true;
    }

    void V151Preview(string path)
    {
        if(!V162EnsurePreviewDevice()) return;
        V151StartPrePath(path);

        if(v15PreOutput==null||
            v15PreReader==null)
        {
            MessageBox.Show(
                this,
                v15PreStatus.Text,
                "Preescucha privada");

            return;
        }

        if(v151PreviewForm!=null&&
            !v151PreviewForm.IsDisposed)
        {
            v151PreviewTitle.Text=
                Path.GetFileNameWithoutExtension(
                    path);

            v151PreviewForm.Activate();

            return;
        }

        var window=new Form
        {
            Text="Diciembre - Preescucha privada",

            Size=new Size(465,350),

            MinimumSize=new Size(425,320),

            FormBorderStyle=
                FormBorderStyle.SizableToolWindow,

            StartPosition=
                FormStartPosition.CenterParent,

            ShowInTaskbar=false,

            BackColor=Color.FromArgb(
                15,23,32),

            ForeColor=Color.White
        };

        v151PreviewForm=window;

        var panel=Flow();

        panel.FlowDirection=
            FlowDirection.TopDown;

        panel.WrapContents=false;

        panel.AutoScroll=true;

        window.Controls.Add(panel);

        v151PreviewTitle=LabelFor(
            Path.GetFileNameWithoutExtension(path),
            13);

        v151PreviewTitle.ForeColor=
            Color.MediumSpringGreen;

        v151PreviewTitle.MaximumSize=
            new Size(385,0);

        panel.Controls.Add(
            v151PreviewTitle);

        var position=new TrackBar
        {
            Minimum=0,
            Maximum=1000,
            TickStyle=TickStyle.None,
            Width=380
        };

        panel.Controls.Add(position);

        var time=LabelFor("00:00 / 00:00");

        panel.Controls.Add(time);

        var buttons=new FlowLayoutPanel
        {
            Width=390,
            Height=42,
            WrapContents=false
        };

        panel.Controls.Add(buttons);

        Btn(buttons,"PLAY",()=>{
            v15PreOutput?.Play();
        },green,115);

        Btn(buttons,"PAUSA",()=>{
            v15PreOutput?.Pause();
        },blue,115);

        Btn(buttons,"STOP",()=>{
            V15StopPre();
            window.Close();
        },red,115);

        var volume=new TrackBar
        {
            Minimum=0,
            Maximum=100,

            Value=Math.Clamp(
                config.V15PreVolume,0,100),

            TickFrequency=10,

            Width=230
        };

        var volumeLabel=LabelFor(
            "Volumen privado: "+
            volume.Value+"%");

        panel.Controls.Add(volumeLabel);

        panel.Controls.Add(volume);

        bool dragging=false;

        position.MouseDown+=(_,_)=>{
            dragging=true;
        };

        void Seek()
        {
            if(v15PreReader==null)return;

            double seconds=
                v15PreReader.TotalTime.TotalSeconds*
                position.Value/1000.0;

            try
            {
                v15PreReader.CurrentTime=
                    TimeSpan.FromSeconds(
                        seconds);
            }
            catch{}
        }

        position.MouseUp+=(_,_)=>{
            Seek();
            dragging=false;
        };

        position.KeyUp+=(_,_)=>{
            Seek();
        };

        volume.ValueChanged+=(_,_)=>{
            config.V15PreVolume=
                volume.Value;

            volumeLabel.Text=
                "Volumen privado: "+
                volume.Value+"%";

            if(v15PreReader!=null)
                v15PreReader.Volume=
                    volume.Value/100f;
        };

        var timer=
            new System.Windows.Forms.Timer
            {
                Interval=250
            };

        timer.Tick+=(_,_)=>{
            if(v15PreReader==null)
            {
                time.Text="Preescucha detenida";
                return;
            }

            double duration=
                v15PreReader.TotalTime.TotalSeconds;

            double elapsed=
                v15PreReader.CurrentTime.TotalSeconds;

            if(!dragging&&duration>0)
            {
                position.Value=Math.Clamp(
                    (int)(elapsed/duration*1000),
                    0,1000);
            }

            time.Text=
                V15FormatTime(elapsed)+
                " / "+
                V15FormatTime(duration);
        };

        window.FormClosed+=(_,_)=>{
            timer.Stop();
            timer.Dispose();

            V15StopPre();

            v151PreviewForm=null;

            if(!closing)
                Save();
        };

        timer.Start();

        window.Show(this);
    }

    void V15StopPre()

    {
        try{v15PreOutput?.Stop();}catch{}

        try{v15PreOutput?.Dispose();}catch{}

        try{v15PreReader?.Dispose();}catch{}

        try{v15PreEndpoint?.Dispose();}catch{}

        v173PrePeak=0;
        v15PreOutput=null;
        v15PreReader=null;
        v15PreEndpoint=null;

        if(v15PreStatus!=null)
            v15PreStatus.Text=
                "Preescucha detenida";
    }

    // COMANDOS INDEPENDIENTES

    static bool V15CommandPath(string path)
    {
        
    return path==V15StopCommand||
        path==V15EndCommand||
        path==V152HourCommand;
    
    }

    bool V15IsCommand(Song song)
    {
        return song!=null&&
            V15CommandPath(song.Path);
    }

    
    string V15SongTitle(Song song)
    {
        if(song.Path==V152HourCommand)
            return "[COMANDO] HORA OFICIAL";
    
        if(song.Path==V15StopCommand)
            return "[COMANDO] DETENER MUSICA";

        if(song.Path==V15EndCommand)
            return "[COMANDO] FIN STREAM";

        return song.ToString();
    }

    void V15InsertCommand(string command)
    {
        int selected=musicList.SelectedIndex;

        int index=selected>=0
            ?Math.Min(
                songs.Count,selected+1)
            :songs.Count;

        lock(audio.Sync)
        {
            songs.Insert(
                index,new Song(command));
        }

        RefreshLists();

        musicList.SelectedIndex=index;

        Save();

        notice="Comando agregado";
    }

    
    void V15ExecuteCommand(Song command)
    {
        if(command!=null&&
            command.Path==V152HourCommand)
        {
            V152ExecuteHour(command);

            return;
        }
    
        if(command==null||adRunning)
            return;
        v1747Requested=null;v1746AutoStart=false;V1746DiscardPreparation();
        V172Disarm();Save();

        bool end=
            command.Path==V15EndCommand;

        V142StopSeparator();

        lock(audio.Sync)
        {
            audio.Remove(current);
            audio.Remove(next);

            current=null;
            next=null;

            currentSong=null;
            nextSong=null;

            paused=false;
        }

        endAfterPlaylist=false;

        if(end)
        {
            DisconnectRadio();

            notice="COMANDO FIN STREAM ejecutado";
        }
        else
        {
            notice="COMANDO STOP ejecutado";
        }

        RefreshLists();
    }

    // AUTO DJ POR GENEROS

    string V15CurrentFolder()
    {
        config.V15Folders??=new();

        return config.V15Folders.TryGetValue(
            config.V15Genre,out string folder)
            ?folder:"";
    }

    async Task V15ScanDj()
    {
        int version=Interlocked.Increment(
            ref v15ScanVersion);

        string folder=V15CurrentFolder();

        v15DjFiles=new();

        if(v15DjStatus!=null)
            v15DjStatus.Text=
                "Leyendo biblioteca...";

        if(!Directory.Exists(folder))
        {
            if(v15DjStatus!=null)
                v15DjStatus.Text=
                    "Selecciona carpeta del genero";

            return;
        }

        try
        {
            var files=await Task.Run(()=>{
                var options=
                    new EnumerationOptions
                    {
                        RecurseSubdirectories=true,
                        IgnoreInaccessible=true,
                        AttributesToSkip=
                            FileAttributes.ReparsePoint
                    };

                var result=new List<string>();

                foreach(var file in
                    Directory.EnumerateFiles(
                        folder,"*",options))
                {
                    if(version!=Volatile.Read(
                        ref v15ScanVersion))
                        break;

                    if(V142AudioFile(file))
                        result.Add(file);

                    if(result.Count>=20000)
                        break;
                }

                return result;
            });

            if(closing||
                version!=v15ScanVersion)
                return;

            v15DjFiles=files;

            v15DjStatus.Text=
                config.V15Genre+": "+
                files.Count+" canciones";
        }
        catch(Exception ex)
        {
            if(!closing&&
                version==v15ScanVersion)
                v15DjStatus.Text=ex.Message;
        }
    }

    void V15FillDj(int amount)
    {
        if(v15DjFiles.Count==0)
        {
            notice="Biblioteca Auto DJ vacia";
            return;
        }

        int currentIndex=
            currentSong==null
            ?-1:songs.IndexOf(currentSong);

        var pending=songs
            .Skip(Math.Max(
                0,currentIndex+1))
            .ToList();

        if(endAfterPlaylist||
            pending.Any(V15IsCommand))
        {
            notice="Auto DJ: cierre programado";

            return;
        }

        var used=new HashSet<string>(
            songs.Select(x=>x.Path),
            StringComparer.OrdinalIgnoreCase);

        var candidates=v15DjFiles
            .Where(path=>!used.Contains(path))
            .ToList();

        if(candidates.Count==0)
        {
            var recent=new HashSet<string>(
                pending.Select(x=>x.Path)
                .Concat(songs.TakeLast(30)
                    .Select(x=>x.Path)),
                StringComparer.OrdinalIgnoreCase);

            if(currentSong!=null)
                recent.Add(currentSong.Path);

            candidates=v15DjFiles
                .Where(path=>
                    !recent.Contains(path))
                .ToList();
        }

        int added=0;

        lock(audio.Sync)
        {
            for(int i=0;
                i<amount&&candidates.Count>0;i++)
            {
                int position=
                    Random.Shared.Next(
                        candidates.Count);

                string path=candidates[position];

                candidates.RemoveAt(position);

                var song=new Song(path);

                songs.Add(song);

                v15AutomaticSongs.Add(song);

                added++;
            }

            if(currentIndex>60&&
                songs.Count>500)
            {
                for(int i=currentIndex-30;
                    i>=0;i--)
                {
                    if(v15AutomaticSongs
                        .Remove(songs[i]))
                    {
                        songs.RemoveAt(i);
                    }
                }
            }
        }

        if(added>0)
        {
            RefreshLists();

            Save();

            notice="Auto DJ: "+
                added+" canciones agregadas";
        }
    }

    void V15AutoDjTick()
    {
        if(config.V172Enabled||!config.V15AutoDj||
            current==null||
            paused||
            adRunning||
            endAfterPlaylist||
            v15DjFiles.Count==0)
            return;

        int index=songs.IndexOf(currentSong);

        var pending=songs.Skip(
            Math.Max(0,index+1)).ToList();

        if(pending.Any(V15IsCommand))
            return;

        if(pending.Count<=2)
            V15FillDj(8);
    }

    void TickStudioOriginal142()


    {
        long scheduleNow=
            Environment.TickCount64;

        if(scheduleNow-lastScheduleRefresh>=2000)
        {
            lastScheduleRefresh=scheduleNow;

            RefreshPlaylistHours();
        }
    
        if(closing) return;

        PollWhatsApp();
        V173Check();

        Schedule();

        AnalyzeSong(currentSong);
        AnalyzeSong(nextSong??Successor());

        CheckReconnect();
        V1746AutoStartTick();
        V1747RequestTick();

        lock(audio.Sync)
        {
            foreach(var pair in v168PadTracks.ToArray())
                for(int i=0;i<V168PadCount;i++)
                    if(pair.Value[i]?.Ended==true)
                    {
                        audio.Remove(pair.Value[i]);pair.Value[i]=null;
                        if(ReferenceEquals(pair.Key,V168Bank))UpdatePad(i);
                    }

            if(pending&&current==null&&
                !adRunning&&!WhatsAppAudio())
                BeginAds(false);

            if(adRunning)
            {
                if(ad==null||ad.Ended)
                {
                    if(ad!=null&&ad.Ended)v171LegacyCompleted++;
                    NextAd();
                }
            }
            else if(current!=null&&!paused)
            {
                double end=EndAt(current,currentSong);

                double remaining=end-current.Position;

                bool finished=V171MusicFinished();
                V1746WarmNext(remaining);

                if(finished)
                {
                    if(next!=null)
                        Promote();
                    else if(pending&&!WhatsAppAudio())
                        BeginAds(true);
                    else
                        V1746AdvanceNatural();
                }
                else
                {
                    if(next==null&&
                        remaining<=fade.Value&&
                        fade.Value>0&&
                        (!pending||WhatsAppAudio()))
                        BeginMix();

                    if(next!=null)
                    {
                        double fraction=Math.Clamp(
                            (next.Position-mixBegin)/
                            mixSeconds,0,1);

                        V1746SetMusicGains(current,(float)Math.Cos(fraction*Math.PI/2));
                        V1746SetMusicGains(next,(float)Math.Sin(fraction*Math.PI/2));

                        if(fraction>=1)Promote();
                    }
                    else
                        V1746SetMusicGains(current);
                }
            }

        }
        // No WinForms meter painting while the audio callback is waiting for Sync.
        UpdateDeckMeters();

        deckA.Text=v152Busy
                ?(v171EventHour?"DECK A | HORA OFICIAL":"DECK A | PUBLICIDAD")
                :adRunning
                ? "DECK A | PUBLICIDAD"
                : current==null
                    ? "DECK A | Detenido"
                    : "DECK A | "+currentSong+
                      "\n"+Clock(current.Position)+
                      " / "+Clock(current.Duration)+
                      (paused?" | PAUSA":"");

            deckB.Text="DECK B | "+
                (v152Busy?v152Resume:nextSong??Successor())?.ToString();

            if(next!=null)
                deckB.Text+="\\nEN MEZCLA "+
                Clock(next.Position)+" / "+
                Clock(next.Duration);

        meter.Value=Math.Clamp(
            (int)(audio.Peak*100),0,100);

        UpdateSourceMeter();

        status.Text=radio.Status;

        status.ForeColor=radio.Active&&!radio.Status.StartsWith("CONECTANDO")
            ? Color.LightGreen : Color.OrangeRed;

        musicLevel.Text=
    "Base "+gain.Value+"% | "+
    (int)(MusicGain()*100)+"%";


        adStatus.Text=(
            (adRunning||(v152Busy&&!v171EventHour)) ? "PUBLICIDAD EN CURSO" :
            (pending||v152Pending.Any(j=>!j.Hour)) ? "TANDA EN ESPERA" :
            NextAdTime())+
            " | "+commercials.Count+" cuñas | "+notice;
    }

    protected override void OnFormClosing(
        FormClosingEventArgs e)
    {
        closing=true;
        reconnectWanted=false;
        searchCancel?.Cancel();
        v172Cancel?.Cancel();
        timer.Stop();

        Save();

        StopProbe();

        V1749Stop();
        if(multi1749!=null&&!multi1749.IsDisposed)multi1749.Close();
        radio.Dispose();
        V174StopRemote();
        V173Shutdown();
        if(v173Window!=null&&!v173Window.IsDisposed)v173Window.Close();

        streamDevice?.Dispose();

        StopAll();

        audio.Dispose();

        base.OnFormClosing(e);
    }
}
