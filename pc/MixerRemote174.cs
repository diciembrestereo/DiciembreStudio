using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using QRCoder;

namespace DiciembreStudio;

// LAN only: no PCM, encoder, device capture, WebView, or playback on server threads.
sealed class V174RemoteServer : IDisposable
{
    readonly TcpListener listener;
    readonly CancellationTokenSource stop=new();
    readonly string token=Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
    readonly byte[] address,mask;
    readonly object gate=new();
    readonly int[] pending={-1,-1,-1,-1,-1,-1,-1,-1};
    readonly long[] stamp=new long[8];
    volatile string snapshot="{\"ready\":false}";
    volatile bool disposed;
    long lastSeen;
    public string Url {get;}
    public bool Recent=>Environment.TickCount64-Interlocked.Read(ref lastSeen)<2000 && Interlocked.Read(ref lastSeen)!=0;
    public V174RemoteServer(IPAddress ip,IPAddress subnet)
    {
        address=ip.GetAddressBytes();mask=subnet.GetAddressBytes();
        listener=new TcpListener(ip,0);listener.Start(8);
        Url="http://"+ip+":"+((IPEndPoint)listener.LocalEndpoint).Port+"/#"+token;
        _=Task.Run(Serve);
    }
    public void Publish(string json)=>snapshot=json;
    public void Clear(){lock(gate)Array.Fill(pending,-1);}
    public void Drain(int[] output)
    {
        long now=Environment.TickCount64;
        lock(gate)for(int i=0;i<8;i++){output[i]=now-stamp[i]<1200?pending[i]:-1;pending[i]=-1;}
    }
    bool Local(IPAddress ip)
    {
        var b=ip.GetAddressBytes();if(b.Length!=4)return false;
        for(int i=0;i<4;i++)if((b[i]&mask[i])!=(address[i]&mask[i]))return false;
        return true;
    }
    async Task Serve()
    {
        while(!stop.IsCancellationRequested)
        {
            try
            {
                using var client=await listener.AcceptTcpClientAsync(stop.Token).ConfigureAwait(false);
                if(client.Client.RemoteEndPoint is not IPEndPoint ep||!Local(ep.Address))continue;
                client.NoDelay=true;
                using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop.Token);
                deadline.CancelAfter(1800);
                await Request(client.GetStream(),deadline.Token).ConfigureAwait(false);
            }
            catch(OperationCanceledException){if(stop.IsCancellationRequested)break;}
            catch(ObjectDisposedException){break;}
            catch(Exception){if(stop.IsCancellationRequested)break;await Task.Delay(30).ConfigureAwait(false);}
        }
    }
    async Task Request(NetworkStream stream,CancellationToken ct)
    {
        byte[] bytes=new byte[8192];int used=0,end=-1;
        while(used<bytes.Length&&end<0)
        {
            int n=await stream.ReadAsync(bytes.AsMemory(used),ct).ConfigureAwait(false);if(n==0)return;
            int start=Math.Max(0,used-3);used+=n;
            for(int i=start;i+3<used;i++)if(bytes[i]==13&&bytes[i+1]==10&&bytes[i+2]==13&&bytes[i+3]==10){end=i;break;}
        }
        if(end<0)return;
        var lines=Encoding.ASCII.GetString(bytes,0,end).Split("\r\n");
        var parts=lines[0].Split(' ');if(parts.Length!=3)return;
        var method=parts[0];var path=parts[1];
        string supplied="",host="",origin="";bool body=false;
        foreach(string line in lines.Skip(1))
        {
            int colon=line.IndexOf(':');if(colon<1)return;
            string name=line[..colon].Trim(),value=line[(colon+1)..].Trim();
            if(name.Equals("X-Diciembre-Key",StringComparison.OrdinalIgnoreCase))supplied=value;
            if(name.Equals("Host",StringComparison.OrdinalIgnoreCase))host=value;
            if(name.Equals("Origin",StringComparison.OrdinalIgnoreCase))origin=value;
            if(name.Equals("Transfer-Encoding",StringComparison.OrdinalIgnoreCase)||(name.Equals("Content-Length",StringComparison.OrdinalIgnoreCase)&&value!="0"))body=true;
        }
        var expected=new Uri(Url).Authority;
        if(!host.Equals(expected,StringComparison.OrdinalIgnoreCase)||body||used!=end+4||(!string.IsNullOrEmpty(origin)&&origin!="http://"+expected))
        {await Reply(stream,403,"text/plain","Forbidden",ct);return;}
        if(method=="GET"&&path=="/"){await Reply(stream,200,"text/html; charset=utf-8",Page,ct);return;}
        if(supplied.Length!=token.Length||!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(supplied),Encoding.ASCII.GetBytes(token)))
        {await Reply(stream,403,"text/plain","Clave incorrecta",ct);return;}
        if(method=="POST"&&path.StartsWith("/sync/",StringComparison.Ordinal))
        {
            var fields=path[6..].Split(',');var values=new int[8];Array.Fill(values,-1);
            if(fields.Length!=8){await Reply(stream,400,"text/plain","Invalid",ct);return;}
            for(int i=0;i<8;i++)if(!int.TryParse(fields[i],out values[i])||values[i]<-1||values[i]>(i<6?100:1)){await Reply(stream,400,"text/plain","Invalid",ct);return;}
            long now=Environment.TickCount64;
            lock(gate)if(!disposed)for(int i=0;i<8;i++)if(values[i]>=0){pending[i]=values[i];stamp[i]=now;}
            Interlocked.Exchange(ref lastSeen,now);
            await Reply(stream,200,"application/json; charset=utf-8",snapshot,ct);return;
        }
        await Reply(stream,404,"text/plain","Not found",ct);
    }
    static async Task Reply(NetworkStream stream,int code,string type,string data,CancellationToken ct)
    {
        byte[] body=Encoding.UTF8.GetBytes(data);
        string reason=code==200?"OK":code==400?"Bad Request":code==403?"Forbidden":"Not Found";
        var h=Encoding.ASCII.GetBytes($"HTTP/1.1 {code} {reason}\r\nContent-Type: {type}\r\nContent-Length: {body.Length}\r\nConnection: close\r\nCache-Control: no-store\r\nX-Content-Type-Options: nosniff\r\nX-Frame-Options: DENY\r\nReferrer-Policy: no-referrer\r\nContent-Security-Policy: default-src 'none'; script-src 'unsafe-inline'; style-src 'unsafe-inline'; connect-src 'self'; frame-ancestors 'none'; base-uri 'none'\r\n\r\n");
        await stream.WriteAsync(h,ct).ConfigureAwait(false);await stream.WriteAsync(body,ct).ConfigureAwait(false);
    }
    public void Dispose(){if(disposed)return;disposed=true;Clear();stop.Cancel();listener.Stop();}

    internal const string Page="""
<!doctype html><html lang="es"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1,viewport-fit=cover"><title>Diciembre Mixer Remote</title>
<style>
*{box-sizing:border-box}html,body{width:100%;height:100%;margin:0;background:#101b29;color:#eaf1f8;font:14px system-ui,sans-serif}body{display:flex;flex-direction:column;height:100dvh;padding:env(safe-area-inset-top) env(safe-area-inset-right) env(safe-area-inset-bottom) env(safe-area-inset-left);overflow:hidden}header{flex:none;display:flex;align-items:center;justify-content:space-between;padding:5px 8px;background:#17283a;gap:6px;flex-wrap:wrap}header strong{font-size:clamp(10px,2vw,15px)}#status{font-size:11px;color:#f4c86e;text-align:right}.tools{display:flex;gap:5px;align-items:center}.tools button{width:auto;min-height:28px;padding:5px 8px}.tools button.active{background:#22644f}main{flex:1;min-height:0;display:grid;grid-template-columns:repeat(6,minmax(0,1fr));grid-template-rows:minmax(0,1fr);gap:4px;padding:5px;overflow:auto}.strip{background:#22364a;border-radius:8px;display:flex;flex-direction:column;align-items:center;padding:5px 2px;min-width:0;min-height:0;gap:3px}.strip:nth-child(5){background:#224e77}.strip:nth-child(6){background:#22644f}.label{font-weight:700;font-size:clamp(9px,2vw,14px);white-space:nowrap}.track{flex:1;min-height:28px;display:flex;justify-content:center;align-items:stretch;gap:5px;width:100%;padding:2px}.meter{width:9px;position:relative;background:#111b27;border-radius:3px;overflow:hidden}.meter i{position:absolute;bottom:0;width:100%;background:#51d69c;height:0%;transition:height .15s linear}.fader{writing-mode:vertical-lr;direction:rtl;width:32px;min-height:0;height:100%;margin:0;accent-color:#a5d9f4;touch-action:none;cursor:pointer}.val{font-weight:700;font-variant-numeric:tabular-nums}button{flex:none;border:0;background:#394f66;color:white;border-radius:5px;padding:5px 2px;width:95%;font-weight:700;font-size:10px;touch-action:manipulation;min-height:25px}button.muted{background:#a73747}button.on{background:#a73747}input:disabled,button:disabled{opacity:.4}footer{flex:none;font-size:10px;text-align:center;color:#a7b9c8;padding:2px 6px;min-height:15px}#notice:empty{display:none}#notice{color:#f4c86e}@media(orientation:portrait){main{grid-template-columns:repeat(3,minmax(0,1fr));grid-template-rows:repeat(2,minmax(0,1fr))}.label{font-size:12px}}@media(max-height:330px) and (orientation:landscape){header{padding:3px 5px}footer{font-size:9px}.strip{gap:1px;padding:3px 1px}button{min-height:21px;padding:3px 1px}.val{font-size:11px}.track{min-height:20px}}
</style></head><body><header><strong>DICIEMBRE MIXER REMOTE</strong><span id="status" aria-live="polite">Sin conexión</span><div class="tools"><button id="full">PANTALLA COMPLETA</button><button id="wake" aria-pressed="false">NO APAGAR</button></div></header><main id="mix"></main><footer><span id="screenHint">Solo control local · Sin audio al celular</span><div id="notice" aria-live="polite"></div></footer>
<script>
'use strict';const names=['MÚSICA','MIC','AUX PC','PREVIA','MONITOR','MASTER'];const token=location.hash.slice(1);const el=document.getElementById('status'),notice=document.getElementById('notice');const sliders=[],labels=[],meters=[],buttons=[],inputs=[],last=[75,70,70,50,100,100],pending=Array(8).fill(-1),editing=Array(6).fill(false),held=Array(6).fill(0);let ready=false,busy=false,epoch=0,controller=null;let liveState={};
function show(i,v){sliders[i].value=v;labels[i].textContent=v+'%';buttons[i].classList.toggle('muted',v===0);buttons[i].textContent=v===0?'RESTAURAR':'MUTE';if(v>0)last[i]=v;}
function queue(i,v){if(!ready)return;pending[i]=v;held[i]=performance.now()+650;show(i,v);}
names.forEach((name,i)=>{const p=document.createElement('section');p.className='strip';p.innerHTML='<div class="label"></div><div class="track"><div class="meter"><i></i></div><input class="fader" type="range" min="0" max="100" value="0" disabled></div><span class="val">0%</span><button disabled>MUTE</button>';p.querySelector('.label').textContent=name;const s=p.querySelector('input'),b=p.querySelector('button');s.setAttribute('aria-label',name);sliders.push(s);labels.push(p.querySelector('.val'));meters.push(p.querySelector('i'));buttons.push(b);s.addEventListener('pointerdown',()=>editing[i]=true);s.addEventListener('pointerup',()=>editing[i]=false);s.addEventListener('pointercancel',()=>editing[i]=false);s.addEventListener('change',()=>{editing[i]=false;queue(i,+s.value)});s.addEventListener('input',()=>queue(i,+s.value));b.addEventListener('click',()=>queue(i,+s.value===0?last[i]:0));if(i===1||i===2){const c=document.createElement('button');c.textContent='ABRIR '+(i===1?'MIC':'AUX');c.disabled=true;c.addEventListener('click',()=>{if(!ready||c.disabled)return;const on=i===1?liveState.mic:liveState.aux;if(!on&&i===1&&!confirm('¿Abrir micrófono? Se escuchará al aire si hay transmisión.'))return;pending[i+5]=on?0:1;c.disabled=true;});inputs.push(c);p.append(c);}document.getElementById('mix').append(p)});
function disconnect(text){ready=false;pending.fill(-1);editing.fill(false);held.fill(0);sliders.forEach(s=>s.disabled=true);buttons.forEach(b=>b.disabled=true);inputs.forEach(b=>b.disabled=true);meters.forEach(m=>m.style.height='0%');el.textContent=text;el.style.color='#f4c86e';notice.textContent='';}
async function tick(){if(busy||document.hidden)return;if(!/^[A-F0-9]{48}$/.test(token)){disconnect('Escanea el QR del PC');return;}busy=true;const generation=epoch,data=pending.splice(0,8,...Array(8).fill(-1));const abort=new AbortController();controller=abort;const timer=setTimeout(()=>abort.abort(),1500);try{const res=await fetch('/sync/'+data.join(','),{method:'POST',headers:{'X-Diciembre-Key':token},cache:'no-store',signal:abort.signal});if(!res.ok)throw Error();const s=await res.json();if(generation!==epoch||document.hidden)return;if(!s.ready){disconnect('Activa MIXER PRO en el PC');return;}ready=true;liveState=s;el.textContent=(s.live?'AL AIRE':'LOCAL')+' · MIC '+(s.mic?'ON':'OFF')+' · AUX '+(s.aux?'ON':'OFF');el.style.color='#76e0aa';notice.textContent=s.notice||'';for(let i=0;i<6;i++){sliders[i].disabled=false;buttons[i].disabled=false;if(!editing[i]&&pending[i]<0&&performance.now()>held[i])show(i,s.values[i]);meters[i].style.height=s.peaks[i]+'%';}for(let j=0;j<2;j++){const on=j===0?s.mic:s.aux;const b=inputs[j];b.textContent=(on?'CERRAR ':'ABRIR ')+(j===0?'MIC':'AUX');b.classList.toggle('on',!!on);b.disabled=!s.inputs||(!on&&(j===0?!s.micSelected:!s.auxSelected||!s.auxCanOpen));}}catch{if(generation===epoch)disconnect('Sin conexión · reintentando');}finally{clearTimeout(timer);controller=null;busy=false;}}
const full=document.getElementById('full'),wake=document.getElementById('wake'),hint=document.getElementById('screenHint');let wakeWanted=false,wakeHandle=null,wakeBusy=false;
function screenHint(text){hint.textContent=text;}
function fullState(){full.textContent=document.fullscreenElement?'SALIR DE COMPLETA':'PANTALLA COMPLETA';}
full.addEventListener('click',async()=>{try{if(document.fullscreenElement)await document.exitFullscreen();else await document.documentElement.requestFullscreen();}catch{screenHint('Pantalla completa no disponible en este navegador.');}});document.addEventListener('fullscreenchange',fullState);
function wakeState(active){wake.classList.toggle('active',active);wake.setAttribute('aria-pressed',String(active));wake.textContent=active?'PANTALLA FIJA':'NO APAGAR';}
async function lockScreen(){if(!wakeWanted||document.hidden||wakeBusy||wakeHandle)return;if(!navigator.wakeLock){wakeWanted=false;wakeState(false);screenHint('HTTP local: usa la app Android o mantener pantalla activa en ajustes.');return;}wakeBusy=true;try{const lock=await navigator.wakeLock.request('screen');if(!wakeWanted||document.hidden){await lock.release();return;}wakeHandle=lock;wakeState(true);screenHint('Pantalla encendida mientras la consola esté visible.');lock.addEventListener('release',()=>{if(wakeHandle===lock){wakeHandle=null;wakeState(false);if(wakeWanted)screenHint('Bloqueo liberado; toca NO APAGAR para reintentar.');}});}catch{wakeWanted=false;wakeState(false);screenHint('No se pudo mantener encendida. Usa la app Android.');}finally{wakeBusy=false;}}
wake.addEventListener('click',async()=>{if(wakeHandle){wakeWanted=false;await wakeHandle.release();screenHint('Bloqueo de pantalla normal.');}else{wakeWanted=true;await lockScreen();}});
setInterval(tick,250);document.addEventListener('visibilitychange',()=>{if(document.hidden){epoch++;controller?.abort();disconnect('En pausa');}else{tick();lockScreen();}});window.addEventListener('online',tick);tick();
</script></body></html>
""";
}

partial class Studio
{
    sealed class V174Lan
    {
        public IPAddress Ip,Mask;public string Name;public override string ToString()=>Name+" - "+Ip;
    }
    V174RemoteServer v174Server;
    Form v174Window;
    System.Windows.Forms.Timer v174Timer;
    readonly int[] v174Pending=new int[8];
    bool v174AllowInputs;
    int v174MicSelection=-1, v174AuxSelection=-1;
    string v174CommandNotice="";
    long v174NoticeUntil;
    void V174InputCommand(int index,int wanted)
    {
        if(wanted<0||!v174AllowInputs||!V173Mode())return;
        try{
            if(index==6){
                if(wanted==0&&v173MicOpen)V173CloseMic();
                else if(wanted==1&&!v173MicOpen){
                    if(v174MicSelection<0||v174MicSelection>=NAudio.Wave.WaveInEvent.DeviceCount)throw new Exception("Selecciona MIC en el PC.");
                    V173OpenMic(v174MicSelection);
                }
            }else{
                if(wanted==0&&v173Aux?.Running==true)V173CloseAux();
                else if(wanted==1&&v173Aux?.Running!=true){
                    if(radio.Active||reconnectWanted)throw new Exception("Abre AUX desde el PC o prepara AUX fuera del aire.");
                    if(v174AuxSelection<=0)throw new Exception("Selecciona AUX en el PC.");
                    V173OpenAux(v174AuxSelection);
                }
            }
        }catch(Exception ex){v174CommandNotice=ex.Message;v174NoticeUntil=Environment.TickCount64+6000;}
    }
    int V174Value(int i)=>i switch{0=>gain.Value,1=>config.V173Mic,2=>config.V173Aux,3=>config.V15PreVolume,4=>config.V173Monitor,_=>config.V173Master};
    void V174Set(int i,int value)
    {
        value=Math.Clamp(value,0,100);
        if(V174Value(i)==value)return;
        switch(i){case 0:gain.Value=value;break;case 1:config.V173Mic=value;break;case 2:config.V173Aux=value;break;case 3:config.V15PreVolume=value;if(v15PreReader!=null)v15PreReader.Volume=value/100f;break;case 4:config.V173Monitor=value;break;case 5:config.V173Master=value;break;}
        V173Apply();
    }
    void V174Pulse()
    {
        var server=v174Server;if(server==null||closing)return;
        if(!V173Mode()){server.Clear();server.Publish("{\"ready\":false}");return;}
        server.Drain(v174Pending);
        for(int i=0;i<6;i++)if(v174Pending[i]>=0)V174Set(i,v174Pending[i]);
        V174InputCommand(6,v174Pending[6]);V174InputCommand(7,v174Pending[7]);
        float[] peaks={audio.V173MusicPeak,v173Mic?.Peak??0,v173Aux?.Peak??0,v173PrePeak,audio.V173MonitorPeak,audio.Peak};
        int Meter(float p)=>float.IsFinite(p)?Math.Clamp((int)(p*100),0,100):0;
        server.Publish(JsonSerializer.Serialize(new{ready=true,live=radio.Active,mic=v173MicOpen,aux=v173Aux?.Running==true,inputs=v174AllowInputs,micSelected=v174MicSelection>=0,auxSelected=v174AuxSelection>0,auxCanOpen=!radio.Active&&!reconnectWanted,notice=Environment.TickCount64<v174NoticeUntil?v174CommandNotice:"",values=Enumerable.Range(0,6).Select(V174Value).ToArray(),peaks=peaks.Select(Meter).ToArray()}));
    }
    static bool V174Private(IPAddress ip){var b=ip.GetAddressBytes();return b.Length==4&&(b[0]==10||b[0]==172&&b[1]>=16&&b[1]<=31||b[0]==192&&b[1]==168);}
    void V174StopRemote()
    {
        v174Timer?.Stop();v174Timer?.Dispose();v174Timer=null;
        var s=v174Server;v174Server=null;s?.Dispose();v174AllowInputs=false;
    }
    void V174OpenRemote()
    {
        if(v174Window!=null&&!v174Window.IsDisposed){v174Window.Show();v174Window.WindowState=FormWindowState.Normal;v174Window.Activate();return;}
        var w=new Form{Text="DICIEMBRE MIXER REMOTE - 1.7.4.8 beta",Size=new Size(610,640),MinimumSize=new Size(520,580),BackColor=dark,ForeColor=Color.White,StartPosition=FormStartPosition.CenterParent};v174Window=w;
        var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=7,Padding=new Padding(10)};w.Controls.Add(layout);
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute,45));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,37));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,42));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,35));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,35));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,75));
        var info=new Label{Text="Activa MIXER PRO. Conecta el celular al mismo WiFi privado.",Dock=DockStyle.Fill,ForeColor=Color.White};layout.Controls.Add(info,0,0);
        var ips=new ComboBox{Dock=DockStyle.Fill,DropDownStyle=ComboBoxStyle.DropDownList};layout.Controls.Add(ips,0,1);
        foreach(var n in NetworkInterface.GetAllNetworkInterfaces().OrderBy(n=>n.NetworkInterfaceType==NetworkInterfaceType.Wireless80211?0:1))
        {
            if(n.OperationalStatus!=OperationalStatus.Up||n.NetworkInterfaceType==NetworkInterfaceType.Loopback||n.NetworkInterfaceType==NetworkInterfaceType.Tunnel)continue;
            foreach(var a in n.GetIPProperties().UnicastAddresses)if(a.Address.AddressFamily==AddressFamily.InterNetwork&&V174Private(a.Address)&&a.IPv4Mask!=null)ips.Items.Add(new V174Lan{Ip=a.Address,Mask=a.IPv4Mask,Name=n.Name});
        }
        if(ips.Items.Count>0)ips.SelectedIndex=0;
        var commands=Flow(false);layout.Controls.Add(commands,0,2);
        var qr=new PictureBox{Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.Zoom,BackColor=Color.White};layout.Controls.Add(qr,0,3);
        var address=new TextBox{Dock=DockStyle.Fill,ReadOnly=true};layout.Controls.Add(address,0,4);
        var allow=new CheckBox{Text="Permitir MIC/AUX remoto (seleccionar entradas en MIXER PRO)",ForeColor=Color.White,AutoSize=true,Checked=false};layout.Controls.Add(allow,0,5);
        allow.CheckedChanged+=(_,_)=>{v174AllowInputs=allow.Checked;v174Server?.Clear();};
        var status=new Label{Dock=DockStyle.Fill,ForeColor=Color.Gainsboro,Text="Desactivado. Solo red privada de confianza (HTTP sin cifrar). No abrir puertos del router."};layout.Controls.Add(status,0,6);
        void ClearQr(){var old=qr.Image;qr.Image=null;old?.Dispose();address.Clear();}
        void Stop(){V174StopRemote();allow.Checked=false;ClearQr();ips.Enabled=true;status.Text="Desactivado. La transmision y los niveles no cambian.";}
        Btn(commands,"ACTIVAR REMOTE",()=>{
            if(v174Server!=null)return;
            if(!V173Mode()){MessageBox.Show(w,"Activa MIXER PRO en el PC primero, fuera del aire.");return;}
            if(ips.SelectedItem is not V174Lan lan){MessageBox.Show(w,"No hay una IP local privada disponible.");return;}
            try{
                v174Server=new V174RemoteServer(lan.Ip,lan.Mask);address.Text=v174Server.Url;
                using var generator=new QRCodeGenerator();using var data=generator.CreateQrCode(address.Text,QRCodeGenerator.ECCLevel.Q);using var png=new PngByteQRCode(data);using var memory=new MemoryStream(png.GetGraphic(7));using var image=Image.FromStream(memory);qr.Image=new Bitmap(image);
                ips.Enabled=false;V174Pulse();v174Timer=new System.Windows.Forms.Timer{Interval=250};v174Timer.Tick+=(_,_)=>{try{V174Pulse();if(w.Visible)status.Text=v174Server?.Recent==true?"Celular conectado. Puedes cerrar esta ventana; DETENER desactiva Remote.":"Escanea el QR. Solo red privada. No abrir puertos del router.";}catch(Exception ex){Stop();status.Text="Remote detenido: "+ex.Message;}};v174Timer.Start();
                status.Text="Escanea el QR. Permite acceso solo en redes privadas.";
            }catch(Exception ex){Stop();MessageBox.Show(w,"No se pudo iniciar Remote: "+ex.Message);}
        },green,150);
        Btn(commands,"DETENER",Stop,red,100);
        Btn(commands,"COPIAR URL",()=>{if(address.TextLength>0)Clipboard.SetText(address.Text);},blue,115);
        w.FormClosing+=(_,e)=>{if(!closing&&e.CloseReason==CloseReason.UserClosing&&v174Server!=null){e.Cancel=true;w.Hide();}};
        w.FormClosed+=(_,_)=>{V174StopRemote();ClearQr();v174Window=null;};w.Show(this);
    }
}
