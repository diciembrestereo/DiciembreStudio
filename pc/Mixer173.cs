using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Diagnostics;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using NAudio.Wave;
using NAudio.CoreAudioApi;

namespace DiciembreStudio;

// Fixed-format capture; producer never runs on the render thread.
sealed class V173Capture : IDisposable
{
    readonly BufferedWaveProvider buffer;
    readonly bool mono;
    Process process;
    WaveInEvent mic;
    readonly TaskCompletionSource<bool> ready=new(TaskCreationOptions.RunContinuationsAsynchronously);
    byte[] scratch=Array.Empty<byte>();
    volatile bool disposed;
    public string Error="";
    public volatile float Peak,RawPeak;
    public bool Running { get { try{return !disposed&&(mic!=null||process!=null&&!process.HasExited&&ready.Task.IsCompletedSuccessfully&&ready.Task.Result);}catch{return false;} } }
    V173Capture(bool mono){this.mono=mono;buffer=new BufferedWaveProvider(new WaveFormat(44100,16,mono?1:2)){BufferDuration=TimeSpan.FromMilliseconds(500),DiscardOnBufferOverflow=true,ReadFully=true};}
    public static V173Capture Microphone(int device)
    {
        var c=new V173Capture(true);
        try{
            c.mic=new WaveInEvent{DeviceNumber=device,WaveFormat=new WaveFormat(44100,16,1),BufferMilliseconds=20,NumberOfBuffers=3};
            c.mic.DataAvailable+=(_,e)=>{if(!c.disposed)c.Push(e.Buffer,e.BytesRecorded);};
            c.mic.RecordingStopped+=(_,e)=>{if(!c.disposed){c.Error=e.Exception?.Message??"Microfono detenido";c.disposed=true;}};
            c.mic.StartRecording();return c;
        }catch{c.Dispose();throw;}
    }
    public static V173Capture Application(int pid)
    {
        if(Environment.OSVersion.Version.Build<20438)throw new InvalidOperationException("Captura por aplicacion: requiere Windows 11 compatible.");
        var c=new V173Capture(false);
        try{
            var exe=Path.Combine(AppContext.BaseDirectory,"MixerCapture.exe");
            if(!File.Exists(exe))throw new FileNotFoundException("Falta MixerCapture.exe en la instalacion");
            var info=new ProcessStartInfo(exe){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};
            info.ArgumentList.Add(pid.ToString());
            c.process=Process.Start(info)??throw new Exception("No se pudo iniciar captura");
            var p=c.process;
            p.ErrorDataReceived+=(_,e)=>{if(e.Data=="READY")c.ready.TrySetResult(true);else if(e.Data!=null){c.Error=e.Data;c.ready.TrySetResult(false);}};
            p.BeginErrorReadLine();
            _=Task.Run(async()=>{var bytes=new byte[4096];int carry=0;try{while(!c.disposed){int n=await p.StandardOutput.BaseStream.ReadAsync(bytes.AsMemory(carry,bytes.Length-carry));if(n==0)break;n+=carry;int valid=n-n%4;if(valid>0)c.Push(bytes,valid);carry=n-valid;if(carry>0)Buffer.BlockCopy(bytes,valid,bytes,0,carry);}}catch(Exception e){if(!c.disposed)c.Error=e.Message;}finally{c.ready.TrySetResult(false);}});
            return c;
        }catch{c.Dispose();throw;}
    }
    public bool WaitReady()=>ready.Task.Wait(6500)&&ready.Task.Result&&Running;
    void Push(byte[] bytes,int n){if(n<=0)return;try{if(buffer.BufferedBytes>buffer.BufferLength*3/4)buffer.ClearBuffer();buffer.AddSamples(bytes,0,n);}catch{}}
    public void Mix(float[] dst,int offset,int count,float gain)
    {
        if(disposed){Peak=0;RawPeak=0;return;}
        int frames=count/2,need=frames*(mono?2:4);
        if(scratch.Length<need)scratch=new byte[need];
        buffer.Read(scratch,0,need);float peak=0,rawPeak=0;
        for(int f=0;f<frames;f++){
            int k=f*(mono?2:4);float rawL=BitConverter.ToInt16(scratch,k)/32768f;
            float rawR=mono?rawL:BitConverter.ToInt16(scratch,k+2)/32768f;
            rawPeak=Math.Max(rawPeak,Math.Max(Math.Abs(rawL),Math.Abs(rawR)));
            float l=rawL*gain,r=rawR*gain;
            dst[offset+2*f]+=l;dst[offset+2*f+1]+=r;peak=Math.Max(peak,Math.Max(Math.Abs(l),Math.Abs(r)));
        }Peak=peak;RawPeak=rawPeak;
    }
    public void Dispose(){disposed=true;try{mic?.StopRecording();}catch{}try{mic?.Dispose();}catch{}mic=null;try{if(process!=null&&!process.HasExited)process.Kill(true);}catch{}try{process?.Dispose();}catch{}process=null;}
}

partial class Studio
{
    Form v173Window;
    System.Windows.Forms.Timer v1743MixerClock;
    V173Capture v173Wa,v173Aux,v173Mic;
    int v173WaPid;
    bool v173MicOpen=>v173Mic!=null&&v173Mic.Running;
    bool V173Mode()=>sourceCombo?.SelectedItem is AudioChoice c&&c.Key=="mixer173";
    volatile bool v173LocalMute=true;
    volatile float v173PrePeak;
    bool v173WaWarned;
    bool v1731WaAudioLast;
    void V173Check()
    {
        if(!V173Mode())return;
        V173Apply();
        bool capturedVoice=audio.V173Wa!=null&&Environment.TickCount64<Interlocked.Read(ref audio.V1731WaUntil);
        if(capturedVoice&&!v1731WaAudioLast){v1745NextRoute=0;if(!waPlaying){waManualOverride=false;V142StopSeparator();}}
        v1731WaAudioLast=capturedVoice;
        if(v173Mic!=null&&!v173Mic.Running){V173CloseMic();notice="MIC desconectado";}
        if(v173Aux!=null&&!v173Aux.Running){V173CloseAux();notice="AUX desconectado";}
        bool waValid=false;
        try{waValid=v173Wa?.Running==true&&waCore!=null&&(int)waCore.BrowserProcessId==v173WaPid;}catch{}
        if(radio.Active&&!waValid){
            if(!v173WaWarned){V173CloseWa();notice="WhatsApp sin captura: reconecta fuera del aire o vuelve a fuente anterior";v173WaWarned=true;}
        }else v173WaWarned=false;
        V1745CheckWaRoute();
        V1745CheckOutputHealth();
    }
    void V173Apply()
    {
        audio.V1743Cabina=config.V1743Cabina;
        bool mode=V173Mode();
        float local=mode?Math.Clamp(config.V173Monitor,0,100)/100f:1;
        if(mode&&v173LocalMute&&v173MicOpen)local=0;
        else if(mode&&config.V1731PreviewDuck&&v15PreOutput?.PlaybackState==PlaybackState.Playing)
            local*=Math.Clamp(config.V1731PreviewLevel,0,100)/100f;
        audio.V173Monitor=local;
        audio.V1731WaGain=Math.Clamp(config.V1731WaVolume,0,100)/100f;
        audio.V173Master=mode?Math.Clamp(config.V173Master,0,100)/100f:1;
        audio.V173MicGain=Math.Clamp(config.V173Mic,0,100)/100f;
        audio.V173AuxGain=Math.Clamp(config.V173Aux,0,100)/100f;
    }
    void V173Stop(ref V173Capture capture,Action clear){var old=capture;capture=null;lock(audio.Sync)clear();old?.Dispose();}
    void V173CloseMic(){V173Stop(ref v173Mic,()=>audio.V173Mic=null);V173Apply();}
    void V173CloseAux(){V173Stop(ref v173Aux,()=>{audio.V173Aux=null;audio.V1731ReturnAux=false;});}
    void V173CloseWa(){V173Stop(ref v173Wa,()=>{audio.V173Wa=null;audio.V1731ReturnWa=false;Interlocked.Exchange(ref audio.V1731WaUntil,0);});v173WaPid=0;v1731WaAudioLast=false;V1745ResetWaRoute();}
    void V173Shutdown(){V173CloseMic();V173CloseAux();V173CloseWa();}
    void V173SourceChanged(){if(!V173Mode())V173Shutdown();V173Apply();}
    void V173PrepareWa()
    {
        if(!V173Mode())return;
        if(waCore==null)throw new InvalidOperationException("Espera que WhatsApp termine de cargar antes de conectar MIXER PRO.");
        int pid=checked((int)waCore.BrowserProcessId);
        if(v173Wa?.Running==true&&pid==v173WaPid)return;
        V173CloseWa();var c=V173Capture.Application(pid);
        if(!c.WaitReady()){string error=c.Error;c.Dispose();throw new Exception("Captura WhatsApp no disponible: "+error+". Usa la fuente anterior.");}
        v173Wa=c;v173WaPid=pid;v173WaWarned=false;lock(audio.Sync)audio.V173Wa=c;
    }
    void V173OpenMic(int index)
    {
        if(!V173Mode())throw new Exception("Selecciona MIXER PRO como fuente con streaming desconectado.");
        V15StopPre();V142StopSeparator();V173CloseMic();
        var c=V173Capture.Microphone(index);v173Mic=c;lock(audio.Sync)audio.V173Mic=c;V173Apply();
    }
    // Reject Studio, WebView, and ancestor processes to avoid capturing private audio.
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct V173ProcessEntry {public uint size,usage,pid;public IntPtr heap;public uint module,threads,parent;public int priority;public uint flags;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=260)]public string exe;}
    [DllImport("kernel32.dll",SetLastError=true)] static extern IntPtr CreateToolhelp32Snapshot(uint flags,uint pid);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,ExactSpelling=true,SetLastError=true)] static extern bool Process32FirstW(IntPtr snap,ref V173ProcessEntry entry);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,ExactSpelling=true,SetLastError=true)] static extern bool Process32NextW(IntPtr snap,ref V173ProcessEntry entry);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
    bool V173AuxAllowed(int pid)
    {
        var parents=new Dictionary<int,int>();IntPtr snap=CreateToolhelp32Snapshot(2,0);
        if(snap==new IntPtr(-1))return false;
        try{var e=new V173ProcessEntry{size=(uint)Marshal.SizeOf<V173ProcessEntry>()};if(!Process32FirstW(snap,ref e))return false;do{parents[(int)e.pid]=(int)e.parent;}while(Process32NextW(snap,ref e));}finally{CloseHandle(snap);}
        bool Within(int child,int root){var seen=new HashSet<int>();while(child>0&&seen.Add(child)){if(child==root)return true;if(!parents.TryGetValue(child,out child))break;}return false;}
        int own=Environment.ProcessId;int wa=waCore==null?0:(int)waCore.BrowserProcessId;
        if(!parents.ContainsKey(pid)||Within(own,pid)||Within(pid,own)||(wa>0&&(Within(wa,pid)||Within(pid,wa))))return false;
        try{using var p=Process.GetProcessById(pid);return !p.HasExited&&!string.IsNullOrWhiteSpace(p.MainWindowTitle)&&!p.ProcessName.Equals("explorer",StringComparison.OrdinalIgnoreCase)&&!p.ProcessName.Equals("msedgewebview2",StringComparison.OrdinalIgnoreCase);}catch{return false;}
    }
    sealed class V173App{public int Pid;public string Name;public override string ToString()=>Name;}
    void V173OpenAux(int pid)
    {
        if(!V173Mode()||!V173AuxAllowed(pid))throw new Exception("Selecciona una aplicacion externa independiente de Studio.");
        V173CloseAux();var c=V173Capture.Application(pid);
        if(!c.WaitReady()){string error=c.Error;c.Dispose();throw new Exception("AUX no disponible: "+error);}
        v173Aux=c;lock(audio.Sync)audio.V173Aux=c;
    }
    void V1731MonitorSettings()=>V1745MonitorSettings();
    void V1731ReturnSettings()=>V1745ReturnSettings();
    void V1742AudioDiagnostics()
    {
        string report="AUDIO OUTPUT PRO 1.7.4.8 - "+DateTime.Now.ToString("HH:mm:ss")+"\n"+
            audio.V1745OutputReport()+"\n"+V1745WaRouteReport()+"\n"+V1746Report()+"\n\n"+
            audio.V1744EngineReport()+"\n\n"+audio.V1743CabinaReport()+"\n\n"+audio.V1742RenderReport()+"\n\n"+radio.V1742Report()+"\n\n"+
            $"WA captura: {v173Wa?.Running==true} | retorno: {audio.V1731ReturnWa} | voz: {config.V1731WaVolume}% | fondo: {config.WaAbsolute}%\n"+
            "Las medidas son indicios, no una prueba de cortes al aire. Encoder medido solo con mezcla interna. Si WA directo sigue audible, revisa RETORNO WA/AUX fuera del aire.";
        using var dialog=new Form{Text="Diagnostico de audio",Size=new Size(740,480),StartPosition=FormStartPosition.CenterParent,BackColor=dark,ForeColor=Color.White};
        var reportBox=new TextBox{Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Dock=DockStyle.Fill,Text=report,Font=new Font("Consolas",10)};
        dialog.Controls.Add(reportBox);
        var copy=new Button{Text="COPIAR DIAGNOSTICO",Dock=DockStyle.Bottom,Height=38};
        copy.Click+=(_,_)=>{try{Clipboard.SetText(report);}catch{}};dialog.Controls.Add(copy);
        dialog.ShowDialog(this);
    }
    void V173OpenMixer()
    {
        if(v173Window!=null&&!v173Window.IsDisposed){v173Window.Show();v173Window.WindowState=FormWindowState.Normal;v173Window.Activate();return;}
        var w=new Form{Text="DICIEMBRE MIXER PRO - 1.7.4.8 beta",Size=new Size(900,620),MinimumSize=new Size(720,535),BackColor=dark,ForeColor=Color.White,StartPosition=FormStartPosition.CenterParent};v173Window=w;
        var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=4,Padding=new Padding(8)};w.Controls.Add(layout);
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute,50));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,145));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,60));
        var top=Flow(false);layout.Controls.Add(top,0,0);var state=LabelFor("");top.Controls.Add(state);
        Btn(top,"USAR MIXER PRO",()=>{if(radio.Active||reconnectWanted){MessageBox.Show(w,"Desconecta el streaming antes de cambiar la fuente.");return;}for(int i=0;i<sourceCombo.Items.Count;i++)if(((AudioChoice)sourceCombo.Items[i]).Key=="mixer173"){sourceCombo.SelectedIndex=i;break;}V173Apply();Save();},green,155);
        var channels=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=6,RowCount=1};layout.Controls.Add(channels,0,1);
        var sliders=new List<TrackBar>();var meters=new List<ProgressBar>();var labels=new List<Label>();
        string[] names={"MUSICA","MIC","AUX PC","PREESCUCHA","MONITOR","MASTER"};
        int Value(int i)=>i switch{0=>gain.Value,1=>config.V173Mic,2=>config.V173Aux,3=>config.V15PreVolume,4=>config.V173Monitor,_=>config.V173Master};
        void Set(int i,int value){switch(i){case 0:gain.Value=value;break;case 1:config.V173Mic=value;break;case 2:config.V173Aux=value;break;case 3:config.V15PreVolume=value;if(v15PreReader!=null)v15PreReader.Volume=value/100f;break;case 4:config.V173Monitor=value;break;case 5:config.V173Master=value;break;}V173Apply();}
        bool syncing=false;
        for(int i=0;i<6;i++){
            int j=i;channels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100f/6));
            var strip=new TableLayoutPanel{Dock=DockStyle.Fill,BackColor=i==4?Color.FromArgb(36,77,120):i==5?green:panel,RowCount=4,ColumnCount=1,Margin=new Padding(3),Padding=new Padding(5)};channels.Controls.Add(strip,i,0);
            strip.RowStyles.Add(new RowStyle(SizeType.Absolute,28));strip.RowStyles.Add(new RowStyle(SizeType.Percent,100));strip.RowStyles.Add(new RowStyle(SizeType.Absolute,25));strip.RowStyles.Add(new RowStyle(SizeType.Absolute,25));
            strip.Controls.Add(new Label{Text=names[i],ForeColor=Color.White,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleCenter},0,0);
            var f=new TrackBar{Orientation=Orientation.Vertical,Minimum=0,Maximum=100,TickFrequency=10,Value=Math.Clamp(Value(i),0,100),Dock=DockStyle.Fill};sliders.Add(f);strip.Controls.Add(f,0,1);
            var label=new Label{Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleCenter,ForeColor=Color.White};labels.Add(label);strip.Controls.Add(label,0,2);
            var meter=new ProgressBar{Maximum=100,Dock=DockStyle.Fill};meters.Add(meter);strip.Controls.Add(meter,0,3);
            f.ValueChanged+=(_,_)=>{label.Text=f.Value+"%";if(!syncing)Set(j,f.Value);};f.MouseUp+=(_,_)=>Save();f.KeyUp+=(_,_)=>Save();
        }
        var bottom=Flow(true);bottom.AutoScroll=true;layout.Controls.Add(bottom,0,2);
        var mic=new ComboBox{Width=160,DropDownStyle=ComboBoxStyle.DropDownList};for(int i=0;i<WaveInEvent.DeviceCount;i++)mic.Items.Add(WaveInEvent.GetCapabilities(i).ProductName);bottom.Controls.Add(mic);mic.SelectedIndexChanged+=(_,_)=>v174MicSelection=mic.SelectedIndex;
        var micBtn=Btn(bottom,"ABRIR MIC",()=>{if(v173MicOpen)V173CloseMic();else if(mic.SelectedIndex>=0)V173OpenMic(mic.SelectedIndex);else throw new Exception("Selecciona la entrada fisica de tu microfono.");},red,105);
        var autoMute=new CheckBox{Text="Silenciar monitor con MIC",Checked=v173LocalMute,ForeColor=Color.White,AutoSize=true};autoMute.CheckedChanged+=(_,_)=>{v173LocalMute=autoMute.Checked;V173Apply();};bottom.Controls.Add(autoMute);
        var apps=new ComboBox{Width=200,DropDownStyle=ComboBoxStyle.DropDownList};bottom.Controls.Add(apps);apps.SelectedIndexChanged+=(_,_)=>v174AuxSelection=apps.SelectedItem is V173App selected?selected.Pid:-1;
        void RefreshApps(){apps.Items.Clear();foreach(var p in Process.GetProcesses()){using(p){try{if(V173AuxAllowed(p.Id))apps.Items.Add(new V173App{Pid=p.Id,Name=p.MainWindowTitle+" ("+p.Id+")"});}catch{}}}if(apps.Items.Count>0)apps.SelectedIndex=0;}
        Btn(bottom,"APPS",RefreshApps,blue,65);
        var auxBtn=Btn(bottom,"ABRIR AUX",()=>{if(v173Aux?.Running==true)V173CloseAux();else if(apps.SelectedItem is V173App a)V173OpenAux(a.Pid);else throw new Exception("Selecciona una aplicacion.");},blue,110);
        Btn(bottom,"SALIDA AUDIO PRO",V1731MonitorSettings,blue,160);
        Btn(bottom,"RETORNO WA/AUX",V1731ReturnSettings,blue,160);
        Btn(bottom,"MIXER REMOTE",V174OpenRemote,green,145);
        Btn(bottom,"DIAGNOSTICO AUDIO",V1742AudioDiagnostics,blue,175);
        var cabina=new CheckBox{Text="MODO CABINA PRO",Checked=config.V1743Cabina,AutoSize=true,ForeColor=Color.LightGreen};
        bottom.Controls.Add(cabina);
        cabina.CheckedChanged+=(_,_)=>{config.V1743Cabina=cabina.Checked;audio.V1743Cabina=config.V1743Cabina;clockCabinaInterval();Save();};
        void clockCabinaInterval(){if(v1743MixerClock!=null)v1743MixerClock.Interval=config.V1743Cabina?200:100;}

        var help=new Label{Dock=DockStyle.Fill,ForeColor=Color.Gainsboro,Text="MONITOR y PREESCUCHA fuera del encoder. WA Voz % en pestaña WhatsApp. Retorno WA/AUX: requiere salida original aislada; si no, se oyen por Windows. MIC sin retorno local. No uses altavoces con MIC abierto.",AutoEllipsis=true};layout.Controls.Add(help,0,3);
        var clock=new System.Windows.Forms.Timer{Interval=config.V1743Cabina?200:100};v1743MixerClock=clock;clock.Tick+=(_,_)=>{if(closing||w.IsDisposed||!w.Visible)return;bool mode=V173Mode();state.Text=mode?"MIXER PRO | "+(radio.Active?"ENCODER ACTIVO":"LOCAL")+" | WA "+(v173Wa?.Running==true?(audio.V1731ReturnWa?"RETORNO":"DIRECTA/ESPERA"):"sin captura"):"Fuente anterior activa (solo musica y preescucha)";micBtn.Enabled=mode;auxBtn.Enabled=mode;micBtn.Text=v173MicOpen?"MIC AL AIRE":"ABRIR MIC";auxBtn.Text=v173Aux?.Running==true?"CERRAR AUX":"ABRIR AUX";syncing=true;for(int i=0;i<6;i++){sliders[i].Enabled=mode||i==0||i==3;sliders[i].Value=Math.Clamp(Value(i),0,100);labels[i].Text=sliders[i].Value+"%";}syncing=false;float[] peaks={audio.V173MusicPeak,v173Mic?.Peak??0,v173Aux?.Peak??0,v173PrePeak,audio.V173MonitorPeak,audio.Peak};for(int i=0;i<6;i++)meters[i].Value=Math.Clamp((int)(peaks[i]*100),0,100);};
        w.FormClosing+=(_,e)=>{if(!closing&&e.CloseReason==CloseReason.UserClosing&&v174Server!=null){e.Cancel=true;w.Hide();}};
        w.FormClosed+=(_,_)=>{v174MicSelection=-1;v174AuxSelection=-1;clock.Stop();clock.Dispose();v1743MixerClock=null;if(!closing){V173CloseMic();V173CloseAux();Save();}v173Window=null;};clock.Start();w.Show(this);
    }
}
