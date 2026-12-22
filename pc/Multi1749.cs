using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
namespace DiciembreStudio;

// Separate process chain for HE-AAC. FFmpeg only converts PCM and transports ADTS.
sealed class He1749 : IDisposable
{
    readonly List<Process> children=new();
    readonly CancellationTokenSource cancel=new();
    Process Launch(string file,IEnumerable<string> args,bool output){
        var i=new ProcessStartInfo{FileName=file,UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=output,RedirectStandardError=true};
        foreach(var a in args)i.ArgumentList.Add(a);
        var p=Process.Start(i)??throw new IOException("No se pudo iniciar encoder HE-AAC");
        children.Add(p);p.ErrorDataReceived+=(_,_)=>{};p.BeginErrorReadLine();return p;
    }
    public He1749(Process pcm,string url,V1748EncoderOptions o){
        try{
            var enc=Launch(Path.Combine(AppContext.BaseDirectory,"He1749.exe"),new[]{o.Codec=="AAC+ v2"?"29":"5",(o.Bitrate*1000).ToString()},true);
            var sink=Launch(AudioFiles.Ffmpeg(),new[]{"-hide_banner","-loglevel","error","-f","aac","-i","pipe:0","-c:a","copy","-content_type","audio/aac","-ice_name",o.Station,"-f","adts",url},false);
            var token=cancel.Token;
            async Task Pump(Process a,Process b){try{await a.StandardOutput.BaseStream.CopyToAsync(b.StandardInput.BaseStream,8192,token);}catch{}finally{try{if(!pcm.HasExited)pcm.Kill();}catch{}try{b.StandardInput.Close();}catch{}}}
            _=Task.Run(()=>Pump(pcm,enc));_=Task.Run(()=>Pump(enc,sink));
            _=Task.Run(async()=>{try{while(!token.IsCancellationRequested){if(enc.HasExited||sink.HasExited){try{pcm.Kill();}catch{}break;}await Task.Delay(500,token);}}catch{}});
        }catch{Dispose();throw;}
    }
    public void Dispose(){cancel.Cancel();foreach(var p in children){try{if(!p.HasExited)p.Kill();}catch{}p.Dispose();}children.Clear();cancel.Dispose();}
}

partial class Studio
{
    Form multi1749;
    readonly RadioStream[] extra1749={new(),new(),new()};
    void V1749Stop(){foreach(var r in extra1749)r.Stop();}
    void V1749Open(){
        if(multi1749!=null&&!multi1749.IsDisposed){multi1749.Activate();return;}
        var w=new Form{Text="MULTI STREAM PRO | 3 salidas adicionales",Size=new Size(780,390),StartPosition=FormStartPosition.CenterParent,BackColor=dark,ForeColor=Color.White};multi1749=w;
        var layout=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(12)};w.Controls.Add(layout);
        layout.Controls.Add(new Label{Text="Salida principal en Servidor. Estas 3 salidas usan Mixer PRO. Guarda las cuentas primero.",AutoSize=true});
        var tick=new System.Windows.Forms.Timer{Interval=1000};
        var starts=new List<Action>();var stops=new List<Action>();
        for(int i=0;i<3;i++){
            var r=extra1749[i];var row=new FlowLayoutPanel{Width=720,Height=65,WrapContents=true};layout.Controls.Add(row);
            var account=new ComboBox{Width=190,DropDownStyle=ComboBoxStyle.DropDownList};foreach(var a in config.V1748Accounts)account.Items.Add(a.Name);if(account.Items.Count>i)account.SelectedIndex=i;
            var key=new TextBox{Width=125,UseSystemPasswordChar=true,PlaceholderText="Clave opcional"};var auto=new CheckBox{Text="Reconectar",Checked=true,AutoSize=true};var status=new Label{Width=680,Height=22};
            var go=new Button{Text="Conectar",Width=85};var stop=new Button{Text="Parar",Width=70};row.Controls.AddRange(new Control[]{account,key,auto,go,stop,status});
            bool wanted=false;DateTime retry=DateTime.MinValue;V1748ServerAccount chosen=null;string secret="";string error="";
            void Start(){r.Start(null,chosen.Host,chosen.Port,chosen.Mount,chosen.User,secret,true,audio,BuildAirFilters(),chosen.Encoder,false);}
            void Halt(){wanted=false;r.Stop();secret="";key.Clear();account.Enabled=key.Enabled=true;error="";}
            void Connect(){if(wanted||r.Active)return;try{
                chosen=config.V1748Accounts.FirstOrDefault(a=>a.Name==Convert.ToString(account.SelectedItem))??throw new Exception("Selecciona una cuenta guardada");
                secret=key.Text;
                if(secret.Length==0&&chosen.Remember&&chosen.PasswordServer==V162ServerKey(chosen.Host,chosen.Port,chosen.Mount,chosen.User)){
                    var b=System.Security.Cryptography.ProtectedData.Unprotect(Convert.FromBase64String(chosen.ProtectedPassword),null,System.Security.Cryptography.DataProtectionScope.CurrentUser);try{secret=System.Text.Encoding.UTF8.GetString(b);}finally{System.Security.Cryptography.CryptographicOperations.ZeroMemory(b);}}
                if(V173Mode())V173PrepareWa();Start();wanted=true;account.Enabled=key.Enabled=false;retry=DateTime.UtcNow.AddSeconds(15);error="";
            }catch{Halt();error="No se pudo iniciar: revisa cuenta, clave y encoder";}}
            go.Click+=(_,_)=>Connect();stop.Click+=(_,_)=>Halt();starts.Add(Connect);stops.Add(Halt);
            tick.Tick+=(_,_)=>{if(wanted&&!r.Active&&DateTime.UtcNow>=retry){if(!auto.Checked){Halt();error="Conexion interrumpida";}else{retry=DateTime.UtcNow.AddSeconds(15);try{Start();error="";}catch{error="Reintentando conexion";}}}if(r.Active)retry=DateTime.UtcNow.AddSeconds(15);status.Text=error.Length>0?error:r.Status;};
        }
        var buttons=new FlowLayoutPanel{Width=720,Height=40};layout.Controls.Add(buttons);var all=new Button{Text="Conectar 3",Width=120};var off=new Button{Text="Parar 3",Width=120};buttons.Controls.AddRange(new Control[]{all,off});all.Click+=(_,_)=>starts.ForEach(a=>a());off.Click+=(_,_)=>stops.ForEach(a=>a());
        w.FormClosing+=(_,e)=>{if(!closing){e.Cancel=true;w.Hide();}};w.FormClosed+=(_,_)=>{tick.Stop();tick.Dispose();stops.ForEach(a=>a());};tick.Start();w.Show(this);
    }
}
