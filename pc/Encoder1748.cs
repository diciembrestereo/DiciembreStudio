using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace DiciembreStudio;

// Defaults deliberately preserve the existing Icecast AAC/64k/stereo output.
public sealed class V1748EncoderOptions
{
    public string Protocol {get;set;}="Icecast";
    public string Codec {get;set;}="AAC";
    public int Bitrate {get;set;}=64;
    public int Channels {get;set;}=2;
    public string Station {get;set;}="Diciembre Stereo";
    public bool ShoutPortPlusOne {get;set;}=true;
    public int StreamId {get;set;}=0;
    public bool He=>Codec=="AAC+"||Codec=="AAC+ v2";
    public bool Shout=>Protocol=="SHOUTcast";
    public static int[] Rates(string codec,int channels)=>codec=="AAC+"?new[]{48,64}:codec=="AAC+ v2"?new[]{24,32,48}:channels==1
        ?new[]{32,48,64,96,128,192}:new[]{32,48,64,96,128,192,320};

    public V1748EncoderOptions Clean()
    {
        var protocol=Protocol=="SHOUTcast"?"SHOUTcast":"Icecast";
        var codec=protocol=="SHOUTcast"||Codec=="MP3"?"MP3":He?Codec:"AAC";
        int channels=He&&protocol!="SHOUTcast"?2:Channels==1?1:2;
        int rate=Rates(codec,channels).OrderBy(x=>Math.Abs((long)x-Bitrate)).First();
        string station=(Station??"").Replace("\r"," ").Replace("\n"," ").Replace("\0","").Trim();
        if(station.Length==0)station="Diciembre Studio";
        if(station.Length>120)station=station.Substring(0,120);
        return new V1748EncoderOptions{Protocol=protocol,Codec=codec,Bitrate=rate,Channels=channels,Station=station,
            ShoutPortPlusOne=ShoutPortPlusOne,StreamId=Math.Clamp(StreamId,0,9999)};
    }
    public string Description=>$"{Protocol} | {Codec} {Bitrate} kbps | {(Channels==1?"Mono":"Estereo")}";
    public int SourcePort(int port)
    {
        int result=port+(Shout&&ShoutPortPlusOne?1:0);
        if(port<1||result>65535)throw new ArgumentException("Puerto de fuente invalido.");
        return result;
    }
    public static string ServerHost(string host)
    {
        host=(host??"").Trim().Trim('[',']');
        if(Uri.CheckHostName(host)==UriHostNameType.Unknown||host.Any(char.IsWhiteSpace))
            throw new ArgumentException("Escribe solo el dominio o IP del servidor, sin http:// ni ruta.");
        return host;
    }
    public static string IceUrl(string host,int port,string mount,string user,string password)
    {
        if(string.IsNullOrWhiteSpace(user))throw new ArgumentException("Completa el usuario Icecast.");
        mount=(mount??"").Trim();
        if(!mount.StartsWith("/"))mount="/"+mount;
        if(mount=="/")throw new ArgumentException("Completa el mount point de Icecast.");
        var uri=new UriBuilder("http",ServerHost(host),port,mount).Uri;
        return "icecast://"+Uri.EscapeDataString(user)+":"+Uri.EscapeDataString(password)+"@"+(uri.IsDefaultPort?uri.Authority+":"+port:uri.Authority)+uri.AbsolutePath;
    }
    public string[] OutputArgs(string url=null)
    {
        var o=Clean();
        var args=new List<string>{"-c:a",o.Codec=="MP3"?"libmp3lame":"aac","-b:a",o.Bitrate+"k","-ar","44100","-ac",o.Channels.ToString()};
        if(!o.Shout)args.AddRange(new[]{"-content_type",o.Codec=="MP3"?"audio/mpeg":"audio/aac","-ice_name",o.Station});
        if(o.Codec=="MP3")args.AddRange(new[]{"-write_xing","0","-id3v2_version","0"});
        args.AddRange(new[]{"-f",o.Codec=="MP3"?"mp3":"adts",o.Shout?"pipe:1":url??throw new ArgumentNullException(nameof(url))});
        return args.ToArray();
    }
}

public sealed class V1748ServerAccount
{
    public string Name {get;set;}="";
    public string Host {get;set;}="";
    public int Port {get;set;}=8000;
    public string Mount {get;set;}="/live";
    public string User {get;set;}="source";
    public bool Remember {get;set;}=true;
    public string ProtectedPassword {get;set;}="";
    public string PasswordServer {get;set;}="";
    public V1748EncoderOptions Encoder {get;set;}=new();
}

// SHOUTcast DNAS legacy SOURCE / v1-compatible ingress. A separate worker transfers
// already encoded MP3; the render callback and PCM queue are unchanged.
static class V1748Shoutcast
{
    public static string Login(string password,int id)
    {
        if(string.IsNullOrWhiteSpace(password)||password.Any(c=>c=='\r'||c=='\n'||c=='\0'))
            throw new ArgumentException("Contrasena SHOUTcast invalida.");
        return id>0?password+":#"+id:password;
    }
    public static async Task<string> ReadLine(Stream stream,CancellationToken token)
    {
        var bytes=new List<byte>();var one=new byte[1];
        while(bytes.Count<4096)
        {
            if(await stream.ReadAsync(one.AsMemory(),token)==0)throw new IOException("Servidor cerro la conexion.");
            if(one[0]==10)return Encoding.UTF8.GetString(bytes.ToArray()).TrimEnd('\r');
            bytes.Add(one[0]);
        }
        throw new IOException("Respuesta SHOUTcast demasiado larga.");
    }
    public static async Task Run(Stream encoded,string host,int port,string password,V1748EncoderOptions options,Action accepted,CancellationToken token)
    {
        using var client=new TcpClient();
        using(var limit=CancellationTokenSource.CreateLinkedTokenSource(token))
        {
            limit.CancelAfter(TimeSpan.FromSeconds(12));
            await client.ConnectAsync(V1748EncoderOptions.ServerHost(host),options.SourcePort(port),limit.Token);
            client.NoDelay=true;
            var network=client.GetStream();
            byte[] login=Encoding.UTF8.GetBytes(Login(password,options.StreamId)+"\r\n");
            try{await network.WriteAsync(login.AsMemory(),limit.Token);}
            finally{System.Security.Cryptography.CryptographicOperations.ZeroMemory(login);}
            string response=await ReadLine(network,limit.Token);
            if(!response.Equals("OK2",StringComparison.OrdinalIgnoreCase))
                throw new IOException("Fuente no aceptada. Revisa puerto SOURCE, clave y STREAM ID.");
            var header=Encoding.UTF8.GetBytes("icy-name:"+options.Station+"\r\nicy-genre:Various\r\nicy-pub:0\r\nicy-br:"+options.Bitrate+
                "\r\ncontent-type:audio/mpeg\r\n\r\n");
            await network.WriteAsync(header.AsMemory(),limit.Token);
        }
        accepted?.Invoke();
        var sink=client.GetStream();
        var data=new byte[8192];
        while(!token.IsCancellationRequested)
        {
            int n=await encoded.ReadAsync(data.AsMemory(),token);
            if(n==0)return;
            using var deadline=CancellationTokenSource.CreateLinkedTokenSource(token);
            deadline.CancelAfter(TimeSpan.FromSeconds(12));
            await sink.WriteAsync(data.AsMemory(0,n),deadline.Token);
        }
    }
}

static class V1748EncoderSmoke
{
    public static int Run()
    {
        string log=Path.Combine(Path.GetTempPath(),"DiciembreEncoderSelfTest.txt");
        try
        {
            void Assert(bool ok,string message){if(!ok)throw new Exception(message);}
            var basic=new V1748EncoderOptions().Clean();
            Assert(basic.Codec=="AAC"&&basic.Bitrate==64&&basic.Channels==2,"Compatibilidad AAC");
            var url=V1748EncoderOptions.IceUrl("localhost",8000,"live","source","a@b:c");
            Assert(url.Contains("a%40b%3Ac")&&url.EndsWith("/live"),"URL Icecast");
            Assert(basic.OutputArgs(url).Contains("adts"),"AAC ADTS");
            var mp3=new V1748EncoderOptions{Codec="MP3",Bitrate=128}.Clean();
            Assert(mp3.OutputArgs(url).Contains("libmp3lame")&&mp3.OutputArgs(url).Contains("audio/mpeg"),"MP3 Icecast");
            var shout=new V1748EncoderOptions{Protocol="SHOUTcast",Codec="AAC",ShoutPortPlusOne=true,StreamId=2,Bitrate=128}.Clean();
            Assert(shout.Codec=="MP3"&&shout.OutputArgs().Last()=="pipe:1"&&shout.SourcePort(8000)==8001,"SHOUTcast SOURCE");
            Assert(V1748Shoutcast.Login("test",2)=="test:#2","ID de stream");
            using var cancel=new CancellationTokenSource(TimeSpan.FromSeconds(15));
            var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
            try
            {
                int port=((IPEndPoint)listener.LocalEndpoint).Port;shout.ShoutPortPlusOne=false;
                byte[] pcm={11,22,33,44,55};
                var server=Task.Run(async()=>{
                    using var peer=await listener.AcceptTcpClientAsync(cancel.Token);
                    using var stream=peer.GetStream();
                    Assert(await V1748Shoutcast.ReadLine(stream,cancel.Token)=="test:#2","Login SOURCE");
                    await stream.WriteAsync(Encoding.ASCII.GetBytes("OK2\r\nicy-caps:11\r\n\r\n").AsMemory(),cancel.Token);
                    var headers=new List<string>();
                    while(true){string line=await V1748Shoutcast.ReadLine(stream,cancel.Token);if(line.Length==0)break;headers.Add(line);}
                    Assert(headers.Contains("icy-br:128")&&headers.Contains("content-type:audio/mpeg"),"Cabeceras SOURCE");
                    var data=new byte[pcm.Length];
                    await stream.ReadExactlyAsync(data.AsMemory(),cancel.Token);
                    Assert(data.SequenceEqual(pcm),"Flujo no alterado");
                },cancel.Token);
                using var encoded=new MemoryStream(pcm);
                bool accepted=false;
                V1748Shoutcast.Run(encoded,"127.0.0.1",port,"test",shout,()=>accepted=true,cancel.Token).GetAwaiter().GetResult();
                server.GetAwaiter().GetResult();Assert(accepted,"Aceptacion SOURCE");
            }
            finally{listener.Stop();}
            File.WriteAllText(log,"OK: opciones AAC/MP3, URL, SOURCE SHOUTcast simulado y transporte de bytes. No prueba servidores comerciales.");
            return 0;
        }
        catch(Exception e){File.WriteAllText(log,e.ToString());return 1;}
    }
}

partial class Studio
{
    ComboBox v1748Protocol,v1748Codec,v1748Rate,v1748Channels,v1748Accounts;
    TextBox v1748Station;
    NumericUpDown v1748Id;
    CheckBox v1748PlusOne;
    Label v1748Hint;
    Button v1748Probe;
    bool v1748Updating,v1748Testing;
    bool? v1748LastLock;
    readonly List<Control> v1748Edit=new();

    V1748EncoderOptions V1748ReadEncoder()
    {
        if(v1748Protocol==null)return (config.V1748Encoder??new()).Clean();
        return new V1748EncoderOptions{
            Protocol=Convert.ToString(v1748Protocol.SelectedItem),
            Codec=Convert.ToString(v1748Codec.SelectedItem),
            Bitrate=v1748Rate.SelectedItem is int rate?rate:64,
            Channels=v1748Channels.SelectedIndex==0?1:2,
            Station=v1748Station.Text,StreamId=(int)v1748Id.Value,ShoutPortPlusOne=v1748PlusOne.Checked
        }.Clean();
    }
    void V1748ApplyOptions(V1748EncoderOptions value)
    {
        var o=(value??new()).Clean();
        v1748Updating=true;
        try
        {
            v1748Protocol.SelectedItem=o.Protocol;
            v1748Codec.SelectedItem=o.Codec;
            v1748Channels.SelectedIndex=o.Channels==1?0:1;
            v1748Station.Text=o.Station;v1748Id.Value=o.StreamId;v1748PlusOne.Checked=o.ShoutPortPlusOne;
            v1748Rate.Items.Clear();foreach(int b in V1748EncoderOptions.Rates(o.Codec,o.Channels))v1748Rate.Items.Add(b);
            v1748Rate.SelectedItem=o.Bitrate;
        }
        finally{v1748Updating=false;}
        V1748LockControls(true);
    }
    void V1748OptionChanged()
    {
        if(v1748Updating)return;
        var o=V1748ReadEncoder();
        V1748ApplyOptions(o);
    }
    void V1748LockControls(bool force=false)
    {
        bool locked=radio.Active||reconnectWanted;
        if(!force&&v1748LastLock==locked)return;
        v1748LastLock=locked;
        if(v1748Protocol==null||v1748Hint==null)return;
        bool shout=Convert.ToString(v1748Protocol.SelectedItem)=="SHOUTcast";
        foreach(var control in v1748Edit)if(!control.IsDisposed)control.Enabled=!locked;
        v1748Codec.Enabled=!locked&&!shout;
        v1748Id.Enabled=v1748PlusOne.Enabled=!locked&&shout;
        mount.Enabled=user.Enabled=!locked&&!shout;
        v1748Probe.Enabled=!locked&&!v1748Testing;
        v1748Hint.Text=shout
            ?"SOURCE compatible v1 (MP3). Puerto base +1 o puerto SOURCE exacto. ID 0: sin sufijo. No verifica DNAS v2 nativo."
            :"Icecast: dominio, puerto, mount y usuario. Conexion clasica; comprueba la señal desde tu servidor.";
    }
    void V1748Build(FlowLayoutPanel parent)
    {
        ComboBox Combo(string label,params object[] values)
        {
            parent.Controls.Add(LabelFor(label));
            var c=new ComboBox{Width=240,DropDownStyle=ComboBoxStyle.DropDownList};
            c.Items.AddRange(values);parent.Controls.Add(c);v1748Edit.Add(c);return c;
        }
        parent.Controls.Add(LabelFor("ENCODER PRO"));
        parent.Controls.Add(LabelFor(File.Exists(Path.Combine(AppContext.BaseDirectory,"ffmpeg.exe"))?"Codificador local incluido":"Codificador local no encontrado (modo desarrollo)",9));
        v1748Protocol=Combo("Tipo de servidor","Icecast","SHOUTcast");
        v1748Codec=Combo("Formato de audio","AAC","AAC+","AAC+ v2","MP3");
        v1748Channels=Combo("Canales","Mono","Estereo");
        v1748Rate=Combo("Calidad (kbps)");
        v1748Station=Field(parent,"Nombre de emisora","Diciembre Stereo");v1748Edit.Add(v1748Station);
        v1748PlusOne=new CheckBox{Text="SHOUTcast: usar puerto base + 1",ForeColor=Color.White,Width=280};
        parent.Controls.Add(v1748PlusOne);v1748Edit.Add(v1748PlusOne);
        parent.Controls.Add(LabelFor("SHOUTcast Stream ID (0 = sin ID)"));
        v1748Id=new NumericUpDown{Minimum=0,Maximum=9999,Width=100};parent.Controls.Add(v1748Id);v1748Edit.Add(v1748Id);
        v1748Hint=LabelFor("",9);parent.Controls.Add(v1748Hint);
        v1748Probe=Btn(parent,"PROBAR PUERTO",V1748TestPort,blue,200);
        parent.Controls.Add(LabelFor("CUENTAS GUARDADAS"));
        v1748Accounts=Combo("Seleccionar cuenta");
        v1748Edit.Add(Btn(parent,"ABRIR CUENTA",V1748OpenAccount,blue,200));
        v1748Edit.Add(Btn(parent,"GUARDAR CUENTA",V1748SaveAccount,green,200));
        v1748Edit.Add(Btn(parent,"ELIMINAR CUENTA",V1748DeleteAccount,red,200));
        v1748Edit.AddRange(new Control[]{host,port,mount,user,password,v162RememberPassword});
        config.V1748Accounts??=new();
        config.V1748Accounts=config.V1748Accounts.Where(a=>a!=null&&!string.IsNullOrWhiteSpace(a.Name)).ToList();
        V1748RefreshAccounts();
        V1748ApplyOptions(config.V1748Encoder);
        v1748Protocol.SelectedIndexChanged+=(_,_)=>V1748OptionChanged();
        v1748Codec.SelectedIndexChanged+=(_,_)=>V1748OptionChanged();
        v1748Channels.SelectedIndexChanged+=(_,_)=>V1748OptionChanged();
    }
    async void V1748TestPort()
    {
        if(v1748Testing||radio.Active||reconnectWanted)return;
        v1748Testing=true;V1748LockControls(true);
        try
        {
            string server=V1748EncoderOptions.ServerHost(host.Text);
            int number=V1748ReadEncoder().SourcePort((int)port.Value);
            using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(6));
            using var tcp=new TcpClient();await tcp.ConnectAsync(server,number,timeout.Token);
            if(!closing)MessageBox.Show(this,"Puerto accesible. No comprueba contrasena, mount ni recepcion de audio.","Prueba de servidor");
        }
        catch{if(!closing)MessageBox.Show(this,"No se pudo acceder al puerto. Revisa direccion, puerto y conexion.","Prueba de servidor");}
        finally{v1748Testing=false;if(!closing)V1748LockControls(true);}
    }
    void V1748RefreshAccounts(string name=null)
    {
        v1748Accounts.Items.Clear();
        foreach(var a in config.V1748Accounts.OrderBy(x=>x.Name,StringComparer.OrdinalIgnoreCase))v1748Accounts.Items.Add(a.Name);
        if(name!=null)v1748Accounts.SelectedItem=name;
        else if(v1748Accounts.Items.Count>0)v1748Accounts.SelectedIndex=0;
    }
    V1748ServerAccount V1748SelectedAccount()=>config.V1748Accounts.FirstOrDefault(a=>string.Equals(a.Name,Convert.ToString(v1748Accounts.SelectedItem),StringComparison.OrdinalIgnoreCase));
    string V1748AskName()
    {
        using var w=new Form{Text="Guardar cuenta de streaming",StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(380,123),BackColor=dark,ForeColor=Color.White,FormBorderStyle=FormBorderStyle.FixedDialog,MinimizeBox=false,MaximizeBox=false};
        var label=new Label{Text="Nombre para identificar el servidor",Location=new Point(12,12),AutoSize=true};
        var input=new TextBox{Location=new Point(12,36),Width=350,MaxLength=70,Text=Convert.ToString(v1748Accounts.SelectedItem)??""};
        var ok=new Button{Text="Guardar",DialogResult=DialogResult.OK,Location=new Point(180,76),Width=90};
        var cancel=new Button{Text="Cancelar",DialogResult=DialogResult.Cancel,Location=new Point(272,76),Width=90};
        w.Controls.AddRange(new Control[]{label,input,ok,cancel});w.AcceptButton=ok;w.CancelButton=cancel;
        return w.ShowDialog(this)==DialogResult.OK?input.Text.Trim():"";
    }
    void V1748SaveAccount()
    {
        if(radio.Active||reconnectWanted)return;
        string name=V1748AskName();if(name.Length==0)return;
        try
        {
            V1748EncoderOptions.ServerHost(host.Text);
            V1748ReadEncoder().SourcePort((int)port.Value);
        }
        catch(Exception e){MessageBox.Show(this,e.Message,"Servidor");return;}
        var existing=config.V1748Accounts.FirstOrDefault(a=>a.Name.Equals(name,StringComparison.OrdinalIgnoreCase));
        if(existing!=null&&MessageBox.Show(this,"Actualizar la cuenta "+existing.Name+"?","Guardar cuenta",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
        if(!V162SaveServer(false))return;
        var account=new V1748ServerAccount{Name=name,Host=config.Host,Port=config.Port,Mount=config.Mount,User=config.User,
            Remember=config.V162RememberPassword,ProtectedPassword=config.V162PasswordProtected,PasswordServer=config.V162PasswordServer,Encoder=V1748ReadEncoder()};
        if(existing!=null)config.V1748Accounts.Remove(existing);config.V1748Accounts.Add(account);
        try{V162SaveSettingsCore();V1748RefreshAccounts(name);notice="Cuenta guardada: "+name;}
        catch{config.V1748Accounts.Remove(account);if(existing!=null)config.V1748Accounts.Add(existing);MessageBox.Show(this,"No se pudo guardar la cuenta.","Servidor");}
    }
    void V1748OpenAccount()
    {
        if(radio.Active||reconnectWanted)return;
        var a=V1748SelectedAccount();if(a==null)return;
        password.Clear();host.Text=a.Host;port.Value=Math.Clamp(a.Port,1,65535);mount.Text=a.Mount;user.Text=a.User;
        v162RememberPassword.Checked=a.Remember;
        config.Host=host.Text;config.Port=(int)port.Value;config.Mount=mount.Text;config.User=user.Text;
        config.V162RememberPassword=a.Remember;config.V162PasswordProtected=a.ProtectedPassword;config.V162PasswordServer=a.PasswordServer;
        password.Text=V162LoadPassword();V1748ApplyOptions(a.Encoder);
        Save();notice="Cuenta cargada: "+a.Name;
    }
    void V1748DeleteAccount()
    {
        if(radio.Active||reconnectWanted)return;
        var a=V1748SelectedAccount();if(a==null)return;
        if(MessageBox.Show(this,"Eliminar la cuenta guardada "+a.Name+"?","Cuentas",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
        config.V1748Accounts.Remove(a);
        try{V162SaveSettingsCore();V1748RefreshAccounts();}
        catch{config.V1748Accounts.Add(a);MessageBox.Show(this,"No se pudo eliminar la cuenta.","Servidor");}
    }
}
