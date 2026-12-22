using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiciembreStudio;

public sealed class V172Event
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "Especial";
    public string Profile { get; set; } = "";
    public bool Enabled { get; set; } = true;
    public int Days { get; set; } = 127;
    public int Start { get; set; } = 480;
    public int End { get; set; } = 600;
    public DateTime? FromDate {get;set;}
    public DateTime? ToDate {get;set;}
}

partial class Studio
{
    const string V172Mother = "MADRE";
    string v172Active = "";
    List<Song> v172MotherResume;
    Label v172Status;
    CheckBox v172Enabled;
    bool v172Updating;
    long v172Check, v172Retry;
    int v172Epoch;
    Task<V172Prepared> v172Work;
    CancellationTokenSource v172Cancel;
    readonly Dictionary<string,V172Prepared> v172Ready = new();
    string v172Message = "Desactivado";
    string V172HistoryPath => Path.Combine(dataDir,"historial-musical-172.jsonl");
    static readonly object v172HistorySync = new();
    sealed class V172Played
    {
        public string Path {get;set;} = "";
        public DateTime Utc {get;set;}
    }
    sealed class V172Prepared
    {
        public string Key;
        public List<string> Paths = new();
        public bool Complete;
        public DateTime Utc;
    }
    void V172Record(Song song)
    {
        if(song==null||V15IsCommand(song))return;
        try
        {
            lock(v172HistorySync)
                File.AppendAllText(V172HistoryPath,JsonSerializer.Serialize(new V172Played{Path=song.Path,Utc=DateTime.UtcNow})+Environment.NewLine);
        }
        catch(Exception ex){Debug172("Historial: "+ex.Message);}
    }
    void Debug172(string text)=>System.Diagnostics.Debug.WriteLine(text);

    // The generator runs on a worker. Seed the rotation with actual play records,
    // not with merely generated lists. Use the same normalized keys as 1.7.1.
    void V172SeedHistory(V160Library library,V160Profile profile,Dictionary<string,double> lastSong,
        Dictionary<string,double> lastArtist,HashSet<string> used,IReadOnlyList<string> reserved,CancellationToken token)
    {
        var lookup=new Dictionary<string,V160Track>(StringComparer.OrdinalIgnoreCase);
        foreach(var t in library.Tracks)lookup[t.Path]=t;
        var now=DateTime.UtcNow;
        int gap=Math.Max(profile.SongGap,profile.ArtistGap);
        var entries=new Dictionary<string,DateTime>(StringComparer.OrdinalIgnoreCase);
        if(gap>0)
        {
            try
            {
                if(File.Exists(V172HistoryPath))
                {
                    using var stream=new FileStream(V172HistoryPath,FileMode.Open,FileAccess.Read,FileShare.ReadWrite);
                    using var reader=new StreamReader(stream);
                    string line;
                    while((line=reader.ReadLine())!=null)
                    {
                        token.ThrowIfCancellationRequested();
                        V172Played item;
                        try{item=JsonSerializer.Deserialize<V172Played>(line);}catch(JsonException){continue;}
                        if(item==null||string.IsNullOrWhiteSpace(item.Path)||item.Utc<now.AddMinutes(-gap)||item.Utc>now.AddMinutes(1))continue;
                        if(!entries.TryGetValue(item.Path,out var old)||old<item.Utc)entries[item.Path]=item.Utc;
                    }
                }
            }
            catch(IOException ex){Debug172(ex.Message);}
        }
        void Seed(string path,double at,bool isReserved)
        {
            token.ThrowIfCancellationRequested();
            if(string.IsNullOrWhiteSpace(path)||V15CommandPath(path))return;
            if(!lookup.TryGetValue(path,out var track))
            {
                V1747IoGuard.Checkpoint(token,20);
                try{track=new V160Track{Path=path,Meta=V160ReadMeta(path)};}
                catch{track=new V160Track{Path=path,Meta=new V160Meta()};}
            }
            foreach(string key in V1722Keys(track))
            {
                if(isReserved)used.Add(key);
                if(!lastSong.TryGetValue(key,out var old)||old<at)lastSong[key]=at;
            }
            foreach(string artist in V163RotationArtists(track,profile))
                if(!lastArtist.TryGetValue(artist,out var prev)||prev<at)lastArtist[artist]=at;
        }
        foreach(var item in entries)Seed(item.Key,Math.Min(0,(item.Value-now).TotalSeconds),false);
        if(reserved!=null)foreach(string path in reserved)Seed(path,0,true);
    }

    // Profiles are the exact JSON exported by the existing Generador PRO.
    string V172ChooseProfile(string previous)
    {
        using var dlg=new OpenFileDialog{Filter="Perfil del Generador PRO (*.json)|*.json",CheckFileExists=true};
        if(File.Exists(previous))dlg.FileName=previous;
        if(dlg.ShowDialog(this)!=DialogResult.OK)return previous;
        V172ReadProfile(dlg.FileName);
        return dlg.FileName;
    }
    V160Profile V172ReadProfile(string file)
    {
        if(!File.Exists(file))throw new IOException("Perfil no disponible: "+file);
        var profile=JsonSerializer.Deserialize<V160Profile>(File.ReadAllText(file));
        if(profile==null||profile.Rows==null||profile.Rows.Count==0||profile.Rows.Any(r=>r==null)||profile.Minutes<1||profile.Minutes>1440||profile.Artists==null||profile.Mode<0||profile.Mode>3||profile.ArtistGap<0||profile.SongGap<0||profile.ArtistGap>1440||profile.SongGap>10080)
            throw new InvalidDataException("Perfil musical no valido.");
        return profile;
    }
    void V172Build(TabPage page)
    {
        config.V172Events??=new();
        config.V172Events.RemoveAll(e=>e==null);
        config.V172MotherProfile??="";
        var p=V152Panel(page);
        p.Controls.Add(LabelFor("LISTA MADRE 24/7 / EVENTOS PRO",14));
        v172Enabled=V152Check(p,"Activar automatizacion 24/7",config.V172Enabled);
        var mother=LabelFor(config.V172MotherProfile.Length==0?"Sin perfil musical":config.V172MotherProfile);
        mother.MaximumSize=new Size(330,0);p.Controls.Add(mother);
        Btn(p,"ELEGIR PERFIL LISTA MADRE",()=>{
            config.V172MotherProfile=V172ChooseProfile(config.V172MotherProfile);
            mother.Text=config.V172MotherProfile;if(v172Active==V172Mother)v172Active="";V172Invalidate();Save();
        },blue,285);
        Btn(p,"USAR ULTIMO PERFIL GENERADOR",()=>{
            V172ReadProfile(V160LastProfile());
            // Copy it: subsequent manual generation must not silently change the mother.
            var dest=Path.Combine(V160Directory(),"perfil-madre-172.json");
            V160WriteJson(dest,V172ReadProfile(V160LastProfile()));
            config.V172MotherProfile=dest;mother.Text=dest;if(v172Active==V172Mother)v172Active="";V172Invalidate();Save();
        },blue,285);
        p.Controls.Add(LabelFor("Preparar especiales 5 minutos antes. Prioridad: orden de la lista. Horario: Hora automatica."));
        var list=new ListBox{Width=330,Height=115};p.Controls.Add(list);
        var name=new TextBox{Width=285};p.Controls.Add(LabelFor("Nombre del evento"));p.Controls.Add(name);
        var enabled=V152Check(p,"Evento habilitado",true);
        var start=new TextBox{Width=110,Text="08:00"};var end=new TextBox{Width=110,Text="10:00"};
        p.Controls.Add(LabelFor("Desde HH:mm"));p.Controls.Add(start);p.Controls.Add(LabelFor("Hasta HH:mm"));p.Controls.Add(end);
        var fromDate=new DateTimePicker{Width=285,Format=DateTimePickerFormat.Short,ShowCheckBox=true,Checked=false};
        var toDate=new DateTimePicker{Width=285,Format=DateTimePickerFormat.Short,ShowCheckBox=true,Checked=false};
        p.Controls.Add(LabelFor("Desde fecha (opcional)"));p.Controls.Add(fromDate);
        p.Controls.Add(LabelFor("Hasta fecha (opcional, inclusive)"));p.Controls.Add(toDate);
        var days=new CheckedListBox{Width=285,Height=130,CheckOnClick=true};
        days.Items.AddRange(new object[]{"Domingo","Lunes","Martes","Miercoles","Jueves","Viernes","Sabado"});p.Controls.Add(days);
        var profileLabel=LabelFor("Sin perfil");profileLabel.MaximumSize=new Size(330,0);p.Controls.Add(profileLabel);
        string draftProfile="";
        void LoadSelected()
        {
            if(list.SelectedIndex<0||list.SelectedIndex>=config.V172Events.Count)return;
            var e=config.V172Events[list.SelectedIndex];name.Text=e.Name;enabled.Checked=e.Enabled;
            start.Text=$"{e.Start/60:00}:{e.Start%60:00}";end.Text=$"{e.End/60:00}:{e.End%60:00}";
            for(int i=0;i<7;i++)days.SetItemChecked(i,(e.Days&(1<<i))!=0);
            fromDate.Value=e.FromDate??V152Now().Date;fromDate.Checked=e.FromDate.HasValue;
            toDate.Value=e.ToDate??V152Now().Date;toDate.Checked=e.ToDate.HasValue;
            draftProfile=e.Profile;profileLabel.Text=draftProfile;
        }
        void RefreshEvents(int index)
        {
            list.Items.Clear();foreach(var e in config.V172Events)list.Items.Add((e.Enabled?"[ON] ":"[OFF] ")+e.Name+" | "+$"{e.Start/60:00}:{e.Start%60:00}-{e.End/60:00}:{e.End%60:00}");
            if(index>=0&&index<list.Items.Count)list.SelectedIndex=index;
        }
        list.SelectedIndexChanged+=(_,_)=>LoadSelected();
        Btn(p,"+ NUEVO EVENTO",()=>{
            config.V172Events.Add(new V172Event{Enabled=false});RefreshEvents(config.V172Events.Count-1);V172Invalidate();Save();
        },blue,285);
        Btn(p,"ELEGIR PERFIL DEL EVENTO",()=>{draftProfile=V172ChooseProfile(draftProfile);profileLabel.Text=draftProfile;},blue,285);
        Btn(p,"GUARDAR EVENTO",()=>{
            int index=list.SelectedIndex;if(index<0)throw new Exception("Crea o selecciona un evento.");
            if(!TimeSpan.TryParseExact(start.Text.Trim(),@"hh\:mm",null,out var a)||!TimeSpan.TryParseExact(end.Text.Trim(),@"hh\:mm",null,out var b)||a==b)throw new Exception("Indica horas HH:mm diferentes.");
            int mask=0;for(int i=0;i<7;i++)if(days.GetItemChecked(i))mask|=1<<i;
            if(mask==0)throw new Exception("Selecciona al menos un dia.");
            if(fromDate.Checked&&toDate.Checked&&fromDate.Value.Date>toDate.Value.Date)throw new Exception("Las fechas del evento no son validas.");
            V172ReadProfile(draftProfile);
            var e=config.V172Events[index];e.Name=string.IsNullOrWhiteSpace(name.Text)?"Especial":name.Text.Trim();e.Start=(int)a.TotalMinutes;e.End=(int)b.TotalMinutes;e.Days=mask;e.Enabled=enabled.Checked;e.Profile=draftProfile;
            e.FromDate=fromDate.Checked?fromDate.Value.Date:null;e.ToDate=toDate.Checked?toDate.Value.Date:null;
            RefreshEvents(index);V172Invalidate();Save();
        },green,285);
        Btn(p,"ELIMINAR EVENTO",()=>{
            int i=list.SelectedIndex;if(i<0)return;
            if(MessageBox.Show(this,"Eliminar el evento seleccionado?","Eventos PRO",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
            config.V172Events.RemoveAt(i);RefreshEvents(Math.Min(i,list.Items.Count-1));V172Invalidate();Save();
        },red,285);
        v172Status=LabelFor(config.V172Enabled?"Esperando perfil musical":"Desactivado");v172Status.MaximumSize=new Size(330,0);p.Controls.Add(v172Status);
        v172Enabled.CheckedChanged+=(_,_)=>{
            if(v172Updating)return;
            if(v172Enabled.Checked)
            {
                try{V172ReadProfile(config.V172MotherProfile);config.V172Enabled=true;V172Invalidate();Save();}
                catch(Exception ex){V172Disarm();MessageBox.Show(this,ex.Message,"Lista Madre");}
            }
            else
            {
                if(v152Busy||adRunning||next!=null)
                {
                    v172Updating=true;try{v172Enabled.Checked=true;}finally{v172Updating=false;}
                    MessageBox.Show(this,"Espera el final de la tanda o mezcla antes de desactivar la automatizacion.","Lista Madre");return;
                }
                V172Disarm();Save();RefreshLists();
            }
        };
        RefreshEvents(0);
    }
    void V172Invalidate()
    {
        v172Epoch++;v172Cancel?.Cancel();v172Ready.Clear();v172Retry=0;v172Check=0;
    }
    void V172Disarm()
    {
        if(!config.V172Enabled&&v172Active.Length==0)return;
        config.V172Enabled=false;V172Invalidate();
        if(v172MotherResume!=null)
        {
            if(v172MotherResume.Count>0){songs.Clear();songs.AddRange(v172MotherResume);}
            v172MotherResume=null;
        }
        v172Active="";v172Message="Automatizacion desactivada";
        if(v172Enabled!=null){v172Updating=true;try{v172Enabled.Checked=false;}finally{v172Updating=false;}}
        if(v172Status!=null)v172Status.Text=v172Message;
    }
    List<string> V172SavedMusic()=> (v172MotherResume??songs).Select(s=>s.Path).ToList();
    bool V172InWindow(V172Event e,DateTime now)
    {
        if(e==null||!e.Enabled||string.IsNullOrWhiteSpace(e.Profile)||e.Start<0||e.Start>=1440||e.End<0||e.End>=1440||e.Start==e.End)return false;
        int minute=now.Hour*60+now.Minute;
        int elapsed=(minute-e.Start+1440)%1440;
        int length=(e.End-e.Start+1440)%1440;
        var day=minute<e.Start?now.AddDays(-1):now;
        return elapsed<length&&(!e.FromDate.HasValue||day.Date>=e.FromDate.Value.Date)&&(!e.ToDate.HasValue||day.Date<=e.ToDate.Value.Date)&&(e.Days&(1<<(int)day.DayOfWeek))!=0;
    }
    V172Event V172EventAt(DateTime now)=>config.V172Events?.FirstOrDefault(e=>V172InWindow(e,now));
    string V172Desired(DateTime now)=>V172EventAt(now)?.Id??V172Mother;
    string V172ProfileFor(string key)=>key==V172Mother?config.V172MotherProfile:config.V172Events?.FirstOrDefault(e=>e.Id==key)?.Profile;
    bool V172ReadyFor(string key)=>key==V172Mother&&v172MotherResume?.Count>0||v172Ready.TryGetValue(key,out var r)&&r.Paths.Count>0;
    bool V172SwitchDue()=>!V1722RequestsNext()&&config.V172Enabled&&v172Active!=V172Desired(V152Now())&&V172ReadyFor(V172Desired(V152Now()));
    bool V172Safe()=>v1747Requested==null&&!paused&&!adRunning&&!pending&&!v152Busy&&v152Pending.Count==0&&next==null&&!endAfterPlaylist&&!V152OtherAudio();
    int V172Remaining()=>Math.Max(0,songs.Count-Math.Max(0,songs.IndexOf(currentSong)+1));
    void V172Request(string key,bool refill)
    {
        if(v172Work!=null||Environment.TickCount64<v172Retry)return;
        string file=V172ProfileFor(key);
        if(string.IsNullOrWhiteSpace(file)){v172Message="Falta perfil: "+key;v172Retry=Environment.TickCount64+30000;return;}
        var reserved=(refill?songs.Skip(Math.Max(0,songs.IndexOf(currentSong))).Select(s=>s.Path):new[]{currentSong?.Path,nextSong?.Path}).Where(x=>!string.IsNullOrWhiteSpace(x)).ToArray();
        v172Cancel=new CancellationTokenSource();var token=v172Cancel.Token;int epoch=v172Epoch;
        v172Message="Preparando "+(key==V172Mother?"Lista Madre":"especial")+" en segundo plano...";
        var progress=new V172QuietProgress();
        v172Work=Task.Run(()=>{
            using var background=V1747IoGuard.Background();
            var profile=V172ReadProfile(file);
            var lib=V160Scan(V163ScanRows(profile),profile,progress,token,false);
            var result=V160Generate(lib,profile,token,reserved);
            token.ThrowIfCancellationRequested();
            var paths=result.Tracks.Select(t=>t.Path).Where(File.Exists).ToList();
            return new V172Prepared{Key=key,Paths=paths,Complete=result.Complete,Utc=DateTime.UtcNow};
        },token);
        v172WorkEpoch=epoch;
    }
    sealed class V172QuietProgress:IProgress<string>{public void Report(string value){}}
    int v172WorkEpoch;
    void V172Collect()
    {
        if(v172Work==null||!v172Work.IsCompleted)return;
        var job=v172Work;v172Work=null;v172Cancel?.Dispose();v172Cancel=null;
        try
        {
            var result=job.GetAwaiter().GetResult();
            if(v172WorkEpoch!=v172Epoch||!config.V172Enabled)return;
            if(result.Paths.Count==0){v172Message="Sin pistas que cumplan el perfil; se conserva la emision actual.";v172Retry=Environment.TickCount64+30000;return;}
            v172Ready[result.Key]=result;
            v172Message=result.Complete?"Programacion preparada":"Programacion parcial: separacion / biblioteca insuficiente";
        }
        catch(OperationCanceledException){}
        catch(Exception ex){v172Message="No se pudo preparar: "+ex.GetBaseException().Message;v172Retry=Environment.TickCount64+30000;}
    }
    void V172Switch(string key)
    {
        var oldList=songs.ToList();var oldSong=currentSong;var oldActive=v172Active;var oldResume=v172MotherResume;
        List<Song> replacement;
        if(key==V172Mother&&v172MotherResume?.Count>0)
        {
            replacement=v172MotherResume.Where(s=>V15IsCommand(s)||File.Exists(s.Path)).ToList();
            if(replacement.Count==0){v172MotherResume=null;return;}
            v172MotherResume=null;
        }
        else
        {
            if(!v172Ready.TryGetValue(key,out var ready))return;
            replacement=ready.Paths.Where(File.Exists).Select(x=>new Song(x)).ToList();
            v172Ready.Remove(key);
            if(replacement.Count==0){v172Message="Archivos del evento no disponibles";return;}
            if(key!=V172Mother&&v172MotherResume==null)
                v172MotherResume=songs.Skip(Math.Max(0,songs.IndexOf(currentSong)+1)).ToList();
            if(key==V172Mother)v172MotherResume=null;
        }
        // Do not touch the audio chain until the natural boundary and the replacement is ready.
        songs.Clear();songs.AddRange(replacement);v172Active=key;
        endAfterPlaylist=false;StartSong(songs[0]);
        if(current==null&&!V15IsCommand(songs[0])&& !v152Busy)
        {
            // If files exist but cannot be decoded, roll back to the original list.
            songs.Clear();songs.AddRange(oldList);v172Active=oldActive;v172MotherResume=oldResume;
            int index=oldList.IndexOf(oldSong);if(oldList.Count>0)StartSong(oldList[(index+1)%oldList.Count]);
            Save();v172Message="No se pudo abrir el especial; se conserva la lista anterior.";v172Retry=Environment.TickCount64+30000;return;
        }
        Save();
        v172Message=key==V172Mother?"Lista Madre al aire":"Evento al aire: "+(config.V172Events.FirstOrDefault(e=>e.Id==key)?.Name??"Especial");
    }
    void V172Tick()
    {
        V172Collect();
        if(!config.V172Enabled||closing)return;
        var now=V152Now();string desired=V172Desired(now);
        if(!V1722RequestsNext()&&v172Active!=desired&&V172ReadyFor(desired)&&V172Safe()&&(current==null||V171MusicFinished())&&!V15IsCommand(Successor()))
        {
            V172Switch(desired);
        }
        long tick=Environment.TickCount64;
        if(tick-v172Check<1000)return;v172Check=tick;
        foreach(var key in v172Ready.Where(p=>DateTime.UtcNow-p.Value.Utc>TimeSpan.FromMinutes(10)).Select(p=>p.Key).ToArray())v172Ready.Remove(key);
        if(v172Active==desired&&v172Ready.TryGetValue(desired,out var refill)&&!v152Busy&&!adRunning)
        {
            v172Ready.Remove(desired);
            if(endAfterPlaylist||songs.Skip(Math.Max(0,songs.IndexOf(currentSong)+1)).Any(V15IsCommand))return;
            // Keep the live decks and pending list intact; only prune already-played entries.
            int index=songs.IndexOf(currentSong);
            if(index>0)songs.RemoveRange(0,index);
            var existing=new HashSet<string>(songs.Select(s=>s.Path),StringComparer.OrdinalIgnoreCase);
            var more=refill.Paths.Where(path=>File.Exists(path)&&existing.Add(path)).Select(path=>new Song(path)).ToList();
            songs.AddRange(more);RefreshLists();Save();
            if(more.Count==0){v172Message="Sin nuevas pistas; se conserva la lista actual";v172Retry=tick+30000;}
            else v172Message="Recarga: "+more.Count+" canciones";
        }
        if(v172Active!=desired&&!V172ReadyFor(desired))V172Request(desired,false);
        else if(v172Active==desired)
        {
            string upcoming=V172Desired(now.AddMinutes(5));
            if(upcoming!=desired&&!V172ReadyFor(upcoming))V172Request(upcoming,false);
            else if(V172Remaining()<=5&&!songs.Skip(Math.Max(0,songs.IndexOf(currentSong)+1)).Any(V15IsCommand))V172Request(desired,true);
            if(current==null&&songs.Count>0&&V172Safe()&&!v1746AutoStart)
            {
                var candidate=V1746First();
                if(candidate!=null)
                {
                    if(V15IsCommand(candidate))StartSong(candidate);
                    else if(V1746Prepare(candidate))StartSong(candidate,V1746TakeReady(candidate));
                }
            }
        }
        if(v172Status!=null)v172Status.Text=(v172Active==V172Mother?"LISTA MADRE":v172Active.Length>0?"EVENTO":"ESPERANDO")+" | "+v172Message;
    }
}
