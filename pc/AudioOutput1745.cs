using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Threading;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace DiciembreStudio;

// A private PCM16 queue for the local output only. No encoder/network access.
// All reads are complete; on starvation the missing part is silence, never old audio.
sealed class V1745MonitorQueue : IWaveProvider
{
    readonly byte[] ring;
    readonly object gate=new();
    int head,used;
    long missing,dropped;
    public WaveFormat WaveFormat {get;}=new WaveFormat(44100,16,2);
    public V1745MonitorQueue(int milliseconds)
    {
        ring=new byte[44100*4*milliseconds/1000/4*4];
    }
    public void Write(byte[] source,int count)
    {
        if(count<0||count>source.Length||count>ring.Length||count%4!=0)
            throw new ArgumentOutOfRangeException(nameof(count));
        lock(gate)
        {
            int discard=Math.Max(0,count-(ring.Length-used));
            if(discard>0)
            {
                head=(head+discard)%ring.Length;
                used-=discard;dropped+=discard;
            }
            int tail=(head+used)%ring.Length;
            int first=Math.Min(count,ring.Length-tail);
            Buffer.BlockCopy(source,0,ring,tail,first);
            if(count>first)Buffer.BlockCopy(source,first,ring,0,count-first);
            used+=count;
        }
    }
    public int Read(byte[] target,int offset,int count)
    {
        lock(gate)
        {
            int n=Math.Min(used,count)&~3;
            int first=Math.Min(n,ring.Length-head);
            Buffer.BlockCopy(ring,head,target,offset,first);
            if(n>first)Buffer.BlockCopy(ring,0,target,offset+first,n-first);
            head=(head+n)%ring.Length;used-=n;
            if(n<count){Array.Clear(target,offset+n,count-n);missing+=count-n;}
            return count;
        }
    }
    public string Report()
    {
        lock(gate)return $"Cola MONITOR: {used/176.4:F0} ms | faltante: {missing/176.4:F0} ms | descartado: {dropped/176.4:F0} ms";
    }
    public void ResetCounters(){lock(gate){missing=dropped=0;}}
}

// Only in the opt-in alternative output modes. DirectSound requests large blocks;
// a separate, 20-ms mix clock avoids consuming a half-second of WA/MIC in one call.
sealed class V1745MonitorPump : IWaveProvider, IDisposable
{
    readonly V1745MonitorQueue queue;
    readonly IWaveProvider source;
    readonly ManualResetEvent stop=new(false);
    Thread thread;
    long reads,clockMisses;
    volatile string error="";
    public WaveFormat WaveFormat=>queue.WaveFormat;
    public long Reads=>Interlocked.Read(ref reads);
    public string Error=>error;
    public V1745MonitorPump(ISampleProvider engine,int milliseconds,bool directSound)
    {
        source=new SampleToWaveProvider16(engine);
        queue=new V1745MonitorQueue(milliseconds*2+600);
        int prefill=milliseconds+(directSound?milliseconds/2:0)+100;
        queue.Write(new byte[44100*4*prefill/1000/4*4],44100*4*prefill/1000/4*4);
    }
    public int Read(byte[] buffer,int offset,int count)
    {
        int n=queue.Read(buffer,offset,count);
        Interlocked.Increment(ref reads);
        return n;
    }
    public void Start()
    {
        if(thread!=null)throw new InvalidOperationException("Reloj ya iniciado");
        queue.ResetCounters();
        thread=new Thread(Render){IsBackground=true,Name="Diciembre monitor clock",Priority=ThreadPriority.AboveNormal};
        thread.SetApartmentState(ApartmentState.MTA);
        thread.Start();
    }
    void Render()
    {
        var block=new byte[44100*4/50]; // exactamente 20 ms
        long step=Stopwatch.Frequency/50;
        long due=Stopwatch.GetTimestamp();
        try
        {
            while(!stop.WaitOne(0))
            {
                long now=Stopwatch.GetTimestamp(),remain=due-now;
                if(remain>0)
                {
                    if(stop.WaitOne(Math.Max(1,(int)Math.Ceiling(remain*1000.0/Stopwatch.Frequency))))return;
                    continue;
                }
                if(now-due>3*step)
                {
                    Interlocked.Add(ref clockMisses,(now-due)/step);
                    due=now; // no replay of old captures; do not burst after a long stall.
                }
                int n=source.Read(block,0,block.Length);
                if(n<block.Length)Array.Clear(block,n,block.Length-n);
                queue.Write(block,block.Length);
                due+=step;
            }
        }
        catch(Exception e){error=e.GetBaseException().Message;}
    }
    public string Report()=>queue.Report()+
        $" | bloques de reloj perdidos: {Interlocked.Read(ref clockMisses)}"+
        (string.IsNullOrEmpty(error)?"":" | error de reloj: "+error);
    public bool Stop()
    {
        stop.Set();
        return thread==null||thread.Join(2500);
    }
    public void Dispose()
    {
        if(Stop())stop.Dispose(); // a stalled worker retains its wait handle until process exit
    }
}

sealed class V1745Output : IDisposable
{
    readonly IWavePlayer player;
    readonly V1745MonitorPump pump;
    volatile bool disposed;
    volatile string failure="";
    public string Mode {get;}
    public int BufferMs {get;}
    public string Failure=>!string.IsNullOrEmpty(failure)?failure:pump?.Error??"";
    public static int NormalizeBuffer(int value)=>value is 200 or 500 or 1000?value:200;
    public static string NormalizeMode(string value)=>string.Equals(value,"DirectSound",StringComparison.OrdinalIgnoreCase)?"DirectSound":"WASAPI";
    static Guid DirectSoundGuid(MMDevice device)
    {
        // Match the endpoint's documented GUID, not an ambiguous display name.
        var key=PropertyKeys.PKEY_AudioEndpoint_GUID;
        var value=device.Properties[key]?.Value?.ToString();
        if(!Guid.TryParse(value,out Guid id))
        {
            string endpoint=device.ID;
            if(!Guid.TryParse(endpoint.Substring(endpoint.LastIndexOf('.')+1),out id))
                throw new InvalidOperationException("No se pudo identificar el dispositivo DirectSound");
        }
        if(id==Guid.Empty||!DirectSoundOut.Devices.Any(d=>d.Guid==id))
            throw new InvalidOperationException("La salida seleccionada no tiene equivalente DirectSound");
        return id;
    }
    public V1745Output(MMDevice device,ISampleProvider engine,string mode,int milliseconds)
    {
        Mode=NormalizeMode(mode);BufferMs=NormalizeBuffer(milliseconds);
        try
        {
            bool ds=Mode=="DirectSound";
            // DirectSoundOut usa dos mitades de desiredLatency. La seleccion es el total nominal.
            player=ds?new DirectSoundOut(DirectSoundGuid(device),BufferMs/2):new WasapiOut(device,AudioClientShareMode.Shared,false,BufferMs);
            player.PlaybackStopped+=OnStopped;
            // Keep the exact old timing path for the default setting.
            if(ds||BufferMs!=200)
                pump=new V1745MonitorPump(engine,BufferMs,ds);
            IWaveProvider provider=pump!=null?(IWaveProvider)pump:new SampleToWaveProvider16(engine);
            player.Init(provider);
            player.Play();
            if(ds)
            {
                // DirectSound initializes on its playback thread rather than in Init().
                var watch=Stopwatch.StartNew();
                while(pump.Reads==0&&watch.ElapsedMilliseconds<3500)Thread.Sleep(20);
                if(pump.Reads==0)throw new InvalidOperationException("DirectSound no inicio la lectura");
            }
            pump?.Start();
        }
        catch
        {
            Dispose();
            throw;
        }
    }
    void OnStopped(object sender,StoppedEventArgs e)
    {
        if(!disposed)failure=e.Exception?.GetBaseException().Message??"Salida detenida";
    }
    public string Report()=>$"{Mode} | bufer solicitado: {BufferMs} ms"+
        (pump==null?" | reloj original":" | reloj PCM 20 ms independiente del dispositivo")+
        (string.IsNullOrEmpty(failure)?"":" | salida detenida: "+failure)+
        (pump==null?"":"\n"+pump.Report());
    public void Dispose()
    {
        if(disposed)return;
        disposed=true;
        try{player?.Stop();}catch{}
        try{player?.Dispose();}catch{}
        if(player!=null)player.PlaybackStopped-=OnStopped;
        pump?.Dispose();
    }
}

static class V1745Smoke
{
    public static int Run()
    {
        string path=Path.Combine(Path.GetTempPath(),"DiciembreAudioOutputSelfTest.txt");
        try
        {
            void Assert(bool ok,string message){if(!ok)throw new Exception(message);}
            var q=new V1745MonitorQueue(1);
            var input=Enumerable.Repeat((byte)17,120).ToArray();
            var fresh=Enumerable.Repeat((byte)31,120).ToArray();
            q.Write(input,120);q.Write(fresh,120);
            var data=new byte[200];
            Assert(q.Read(data,0,200)==200,"lectura completa");
            Assert(data.Take(56).All(b=>b==17)&&data.Skip(56).Take(120).All(b=>b==31)&&data.Skip(176).All(b=>b==0),"orden, desborde o silencio incorrecto");
            Assert(V1745Output.NormalizeBuffer(500)==500&&V1745Output.NormalizeBuffer(1000)==1000&&V1745Output.NormalizeBuffer(-1)==200,"bufer");
            Assert(V1745Output.NormalizeMode("DirectSound")=="DirectSound"&&V1745Output.NormalizeMode("desconocido")=="WASAPI","API");
            Assert(Studio.V1745EvaluateWaRoute(true,true,false)=="OK","ruta aislada");
            Assert(Studio.V1745EvaluateWaRoute(true,true,true)=="DIRECTA","audio doble");
            Assert(Studio.V1745EvaluateWaRoute(true,false,false)=="ESPERA","sesion inactiva");
            Assert(Studio.V1745EvaluateWaRoute(false,true,false)=="NO DISPONIBLE","ruta desconectada");
            File.WriteAllText(path,"OK: cola PCM, silencio, desborde, opciones y clasificacion WA; sin dispositivo.");
            return 0;
        }
        catch(Exception e){File.WriteAllText(path,e.ToString());return 1;}
    }
}

partial class Studio
{
    bool v1745RouteBusy,v1745RouteVerified;
    int v1745RouteVersion;
    long v1745NextRoute;
    string v1745RouteState="DESACTIVADO";
    string v1745LastOutputError="";
    public static string V1745EvaluateWaRoute(bool targetAvailable,bool onTarget,bool onOther)
        =>!targetAvailable?"NO DISPONIBLE":onOther?"DIRECTA":onTarget?"OK":"ESPERA";
    void V1745ResetWaRoute()
    {
        unchecked{v1745RouteVersion++;}
        v1745RouteVerified=false;v1745NextRoute=0;
        v1745RouteState=config.V1745WaReturnEnabled?"ESPERA CAPTURA":"DESACTIVADO";
        audio.V1731ReturnWa=false;
    }
    string V1745WaRouteReport()=>$"WA retorno: {v1745RouteState} | preferencia guardada: {(config.V1745WaReturnEnabled?"SI":"NO")}";
    void V1745CheckOutputHealth()
    {
        string err=audio.V1745OutputFailure;
        if(!string.IsNullOrEmpty(err)&&err!=v1745LastOutputError)
        {
            v1745LastOutputError=err;
            notice="Salida MONITOR detenida. Revisa DIAGNOSTICO AUDIO; reinicia fuera del aire.";
        }
    }
    // Detect active sessions of the WA browser process and its descendants.
    // Do not change or mute any Windows audio session.
    static string V1745InspectWaRoute(int pid,string target,string monitor)
    {
        if(string.IsNullOrEmpty(target)||string.Equals(target,monitor,StringComparison.OrdinalIgnoreCase))
            return "NO DISPONIBLE";
        var parents=new System.Collections.Generic.Dictionary<int,int>();
        IntPtr snap=CreateToolhelp32Snapshot(2,0);
        if(snap==new IntPtr(-1))return "ERROR VERIFICACION";
        try
        {
            var e=new V173ProcessEntry{size=(uint)System.Runtime.InteropServices.Marshal.SizeOf<V173ProcessEntry>()};
            if(!Process32FirstW(snap,ref e))return "ERROR VERIFICACION";
            do{parents[(int)e.pid]=(int)e.parent;}while(Process32NextW(snap,ref e));
        }
        finally{CloseHandle(snap);}
        if(!parents.ContainsKey(pid))return "ESPERA CAPTURA";
        bool IsWa(int child)
        {
            var seen=new System.Collections.Generic.HashSet<int>();
            while(child>0&&seen.Add(child))
            {
                if(child==pid)return true;
                if(!parents.TryGetValue(child,out child))break;
            }
            return false;
        }
        bool exists=false,onTarget=false,onOther=false;
        using var en=new MMDeviceEnumerator();
        foreach(var dev in en.EnumerateAudioEndPoints(DataFlow.Render,DeviceState.Active))
        {
            using(dev)
            {
                bool selected=string.Equals(dev.ID,target,StringComparison.OrdinalIgnoreCase);
                exists|=selected;
                var sessions=dev.AudioSessionManager.Sessions;
                for(int i=0;i<sessions.Count;i++)
                {
                    using var session=sessions[i];
                    if(session.State!=NAudio.CoreAudioApi.Interfaces.AudioSessionState.AudioSessionStateActive)continue;
                    if(!IsWa((int)session.GetProcessID))continue;
                    if(selected)onTarget=true;else onOther=true;
                }
            }
        }
        return V1745EvaluateWaRoute(exists,onTarget,onOther);
    }
    async void V1745CheckWaRoute()
    {
        if(!config.V1745WaReturnEnabled||!V173Mode())return;
        var capture=v173Wa;
        if(capture?.Running!=true)
        {
            if(v1745RouteVerified||audio.V1731ReturnWa)V1745ResetWaRoute();
            v1745RouteState="ESPERA CAPTURA";
            return;
        }
        long now=Environment.TickCount64;
        if(v1745RouteBusy||now<v1745NextRoute)return;
        v1745RouteBusy=true;v1745NextRoute=now+(v1745RouteVerified&&!v1731WaAudioLast?5000:1500);
        int version=v1745RouteVersion,pid=v173WaPid;
        string target=config.V1745WaIsolatedDevice,monitor="";
        try
        {
            monitor=audio.Device.ID;
            string state=await System.Threading.Tasks.Task.Run(()=>V1745InspectWaRoute(pid,target,monitor));
            if(closing||IsDisposed||version!=v1745RouteVersion||!config.V1745WaReturnEnabled||
                !V173Mode()||!ReferenceEquals(capture,v173Wa)||capture.Running!=true||pid!=v173WaPid)return;
            if(state=="OK")v1745RouteVerified=true;
            else if(state!="ESPERA")v1745RouteVerified=false;
            // Inactive sessions retain the verification only for the same live capture;
            // a new capture must prove the routing again.
            audio.V1731ReturnWa=v1745RouteVerified;
            v1745RouteState=state=="ESPERA"&&v1745RouteVerified?"OK / EN ESPERA":state;
        }
        catch
        {
            if(!closing&&!IsDisposed&&version==v1745RouteVersion&&ReferenceEquals(capture,v173Wa))
            {
                audio.V1731ReturnWa=false;v1745RouteVerified=false;v1745RouteState="ERROR VERIFICACION";
            }
        }
        finally{v1745RouteBusy=false;}
    }
    void V1745MonitorSettings()
    {
        using var dialog=new System.Windows.Forms.Form{Text="AUDIO OUTPUT PRO - Monitor y preescucha",Size=new System.Drawing.Size(590,510),MinimumSize=new System.Drawing.Size(530,440),StartPosition=System.Windows.Forms.FormStartPosition.CenterParent,BackColor=dark,ForeColor=System.Drawing.Color.White};
        var flow=Flow(true);flow.FlowDirection=System.Windows.Forms.FlowDirection.TopDown;flow.WrapContents=false;dialog.Controls.Add(flow);
        var actual=LabelFor("Salida actual: "+audio.Device.FriendlyName+"\n"+audio.V1745OutputReport(),9);actual.MaximumSize=new System.Drawing.Size(510,0);flow.Controls.Add(actual);
        flow.Controls.Add(LabelFor("Dispositivo MONITOR y PREESCUCHA"));
        var endpoints=new System.Windows.Forms.ComboBox{Width=500,DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList};flow.Controls.Add(endpoints);
        endpoints.Items.Add(new V15Endpoint{Id="",Name="Predeterminada de Windows"});endpoints.SelectedIndex=0;
        using(var en=new MMDeviceEnumerator())foreach(var dev in en.EnumerateAudioEndPoints(DataFlow.Render,DeviceState.Active))
        {
            using(dev){var item=new V15Endpoint{Id=dev.ID,Name=dev.FriendlyName};endpoints.Items.Add(item);if(item.Id==config.V1731MonitorDevice)endpoints.SelectedItem=item;}
        }
        flow.Controls.Add(LabelFor("Motor de salida"));
        var mode=new System.Windows.Forms.ComboBox{Width=230,DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList};
        mode.Items.AddRange(new object[]{"WASAPI","DirectSound"});mode.SelectedItem=V1745Output.NormalizeMode(config.V1745OutputMode);flow.Controls.Add(mode);
        flow.Controls.Add(LabelFor("Bufer nominal (ms)"));
        var latency=new System.Windows.Forms.ComboBox{Width=130,DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList};
        latency.Items.AddRange(new object[]{200,500,1000});latency.SelectedItem=V1745Output.NormalizeBuffer(config.V1745BufferMs);flow.Controls.Add(latency);
        var hint=LabelFor("WASAPI 200 conserva el reloj anterior. DirectSound y buferes mayores prueban un reloj PCM independiente de 20 ms. Mas bufer = mas retardo local. Aplicar solo reiniciando fuera del aire.",9);hint.MaximumSize=new System.Drawing.Size(510,0);flow.Controls.Add(hint);
        var duck=new System.Windows.Forms.CheckBox{Text="Atenuar monitor durante preescucha",Checked=config.V1731PreviewDuck,AutoSize=true,ForeColor=System.Drawing.Color.White};flow.Controls.Add(duck);
        var level=new System.Windows.Forms.NumericUpDown{Minimum=0,Maximum=100,Value=Math.Clamp(config.V1731PreviewLevel,0,100),Width=75};flow.Controls.Add(LabelFor("Nivel local restante (%)"));flow.Controls.Add(level);
        duck.CheckedChanged+=(_,_)=>{config.V1731PreviewDuck=duck.Checked;V173Apply();Save();};
        level.ValueChanged+=(_,_)=>{config.V1731PreviewLevel=(int)level.Value;V173Apply();Save();};
        Btn(flow,"GUARDAR SALIDA",()=>{
            if(radio.Active||reconnectWanted)throw new Exception("Desconecta la radio antes de cambiar la salida.");
            if(!V173Mode())throw new Exception("Activa MIXER PRO primero.");
            if(endpoints.SelectedItem is not V15Endpoint device||mode.SelectedItem is not string api||latency.SelectedItem is not int ms)return;
            if(config.V1745WaReturnEnabled&&device.Id!=""&&string.Equals(device.Id,config.V1745WaIsolatedDevice,StringComparison.OrdinalIgnoreCase))
                throw new Exception("MONITOR y WA aislado deben usar salidas diferentes.");
            var old=(config.V1731MonitorDevice,config.V1745OutputMode,config.V1745BufferMs);
            config.V1731MonitorDevice=device.Id;config.V1745OutputMode=api;config.V1745BufferMs=ms;
            try{V162SaveSettingsCore();}catch{(config.V1731MonitorDevice,config.V1745OutputMode,config.V1745BufferMs)=old;throw;}
            System.Windows.Forms.MessageBox.Show(dialog,"Configuracion guardada. Cierra y vuelve a abrir Studio fuera del aire. Revisa la salida efectiva en Diagnostico AUDIO.");
        },green,200);
        dialog.ShowDialog(this);
    }
    void V1745ReturnSettings()
    {
        if(!V173Mode())throw new Exception("Activa MIXER PRO primero.");
        using var dialog=new System.Windows.Forms.Form{Text="RETORNO WA / AUX PRO",Size=new System.Drawing.Size(620,530),MinimumSize=new System.Drawing.Size(560,460),StartPosition=System.Windows.Forms.FormStartPosition.CenterParent,BackColor=dark,ForeColor=System.Drawing.Color.White};
        var flow=Flow(true);flow.FlowDirection=System.Windows.Forms.FlowDirection.TopDown;flow.WrapContents=false;dialog.Controls.Add(flow);
        void Explain(string t){var l=LabelFor(t,10);l.MaximumSize=new System.Drawing.Size(535,0);flow.Controls.Add(l);}
        Explain("WhatsApp: dirige SOLO WebView2/WhatsApp de Studio a una salida sin altavoces (ej. CABLE Input instalado, sin Escuchar ni retorno externo). Studio permanece en sus altavoces. No cambies su salida general ni silencies WhatsApp. Si Windows agrupa ambos en una sola entrada, no actives el retorno.");
        Btn(flow,"MEZCLADOR WINDOWS",()=>Process.Start(new ProcessStartInfo("ms-settings:apps-volume"){UseShellExecute=true}),blue,210);
        var endpoints=new System.Windows.Forms.ComboBox{Width=510,DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList};flow.Controls.Add(endpoints);
        endpoints.Items.Add(new V15Endpoint{Id="",Name="Sin retorno aislado"});endpoints.SelectedIndex=0;
        using(var en=new MMDeviceEnumerator())foreach(var dev in en.EnumerateAudioEndPoints(DataFlow.Render,DeviceState.Active))
        {
            using(dev)
            {
                if(string.Equals(dev.ID,audio.Device.ID,StringComparison.OrdinalIgnoreCase))continue;
                var item=new V15Endpoint{Id=dev.ID,Name=dev.FriendlyName};endpoints.Items.Add(item);
                if(item.Id==config.V1745WaIsolatedDevice)endpoints.SelectedItem=item;
            }
        }
        var wa=new System.Windows.Forms.CheckBox{Text="Activar retorno WA verificado (guardar preferencia)",Checked=config.V1745WaReturnEnabled,AutoSize=true,ForeColor=System.Drawing.Color.White};
        flow.Controls.Add(wa);
        bool offAir=!radio.Active&&!reconnectWanted;
        endpoints.Enabled=wa.Enabled=offAir;
        Btn(flow,"PREPARAR WA LOCAL",()=>{
            if(radio.Active||reconnectWanted)throw new Exception("Realiza la preparacion fuera del aire.");
            V173PrepareWa();System.Windows.Forms.MessageBox.Show(dialog,"Captura preparada. Reproduce una nota y comprueba la ruta.");
        },blue,200).Enabled=offAir;
        Btn(flow,"GUARDAR / VERIFICAR",()=>{
            if(radio.Active||reconnectWanted)throw new Exception("Realiza la configuracion fuera del aire.");
            if(endpoints.SelectedItem is not V15Endpoint selected)return;
            if(wa.Checked&&(string.IsNullOrEmpty(selected.Id)||selected.Id==audio.Device.ID))
                throw new Exception("Elige una salida aislada diferente del MONITOR.");
            if(wa.Checked&&System.Windows.Forms.MessageBox.Show(dialog,"Confirma que la salida seleccionada no tiene altavoces, ni Escuchar, ni retorno externo. Prueba con MONITOR en cero y verifica antes de salir al aire.","Confirmar aislamiento",System.Windows.Forms.MessageBoxButtons.YesNo,System.Windows.Forms.MessageBoxIcon.Warning)!=System.Windows.Forms.DialogResult.Yes)return;
            var old=(config.V1745WaIsolatedDevice,config.V1745WaReturnEnabled);
            config.V1745WaIsolatedDevice=selected.Id;config.V1745WaReturnEnabled=wa.Checked;
            try{V162SaveSettingsCore();}catch{(config.V1745WaIsolatedDevice,config.V1745WaReturnEnabled)=old;throw;}
            V1745ResetWaRoute();V1745CheckWaRoute();
        },green,210).Enabled=offAir;
        var status=LabelFor(V1745WaRouteReport(),10);status.MaximumSize=new System.Drawing.Size(535,0);flow.Controls.Add(status);
        Explain("OK: retorno por MONITOR. DIRECTA: Windows aun reproduce WA fuera del mixer. ESPERA: reproduce una nota. NO DISPONIBLE: revisa la salida. Se revalida en cada captura y durante las notas. Usa una nota larga para comprobar OK la primera vez.");
        var aux=new System.Windows.Forms.CheckBox{Text="Retorno AUX al monitor (aislado, confirmacion manual)",AutoSize=true,ForeColor=System.Drawing.Color.White,Checked=audio.V1731ReturnAux,Enabled=offAir};flow.Controls.Add(aux);
        bool updating=false;
        aux.CheckedChanged+=(_,_)=>{
            if(updating)return;
            if(aux.Checked&&(!(!radio.Active&&!reconnectWanted&&v173Aux?.Running==true)||System.Windows.Forms.MessageBox.Show(dialog,"Confirma que AUX usa una salida sin altavoces y que el audio directo no se oye.","Confirmar AUX",System.Windows.Forms.MessageBoxButtons.YesNo,System.Windows.Forms.MessageBoxIcon.Warning)!=System.Windows.Forms.DialogResult.Yes))
            {updating=true;aux.Checked=false;updating=false;}
            audio.V1731ReturnAux=aux.Checked;
        };
        using var clock=new System.Windows.Forms.Timer{Interval=300};
        clock.Tick+=(_,_)=>status.Text=V1745WaRouteReport();
        clock.Start();dialog.ShowDialog(this);clock.Stop();
    }
}
