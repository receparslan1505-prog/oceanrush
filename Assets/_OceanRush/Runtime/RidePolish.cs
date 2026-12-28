using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace OceanRush
{
    // Keeps parsed ghost rides in memory and moves their disk work off the frame.
    public sealed class GhostCache
    {
        readonly Dictionary<string,Task<GhostRun>> runs=new Dictionary<string,Task<GhostRun>>();
        Task writes=Task.CompletedTask;
        public string Failure {get;private set;}

        public static GhostRun Read(string path)
        {
            try
            {
                var info=new FileInfo(path);
                if(!info.Exists || info.Length>1500000)return null;
                return JsonUtility.FromJson<GhostRun>(File.ReadAllText(path));
            }
            catch(Exception ex) when(ex is IOException || ex is ArgumentException || ex is UnauthorizedAccessException)
            { return null; }
        }
        public Task<GhostRun> Request(string path)
        {
            if(runs.TryGetValue(path,out var known))return known;
            var load=writes.ContinueWith(_=>Read(path),TaskScheduler.Default);
            runs[path]=load;
            return load;
        }
        public void Store(string path,GhostRun run)
        {
            var copy=new GhostRun{version=run.version,seed=run.seed,stage=run.stage,score=run.score,frames=new List<GhostRun.Frame>(run.frames)};
            runs[path]=Task.FromResult(copy);
            writes=writes.ContinueWith(_=>
            {
                try
                {
                    File.WriteAllText(path+".tmp",JsonUtility.ToJson(copy));
                    if(File.Exists(path))File.Replace(path+".tmp",path,null);
                    else File.Move(path+".tmp",path);
                }
                catch(Exception ex) when(ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException)
                { Failure=ex.Message; }
            },TaskScheduler.Default);
        }
        public bool Flush(int milliseconds)=>writes.Wait(milliseconds);
    }

    public static class RunTally
    {
        public static string Moves(SurfMotion m,bool english)
        {
            var text=new StringBuilder();
            foreach(var row in TrickBook.All)
            {
                if(!(row.Air?m.Landing.Used(row.Kind):m.Skills.Used(row.Surface)))continue;
                if(text.Length>0)text.Append(", ");
                text.Append(english?row.NameEn:row.Name);
            }
            return text.Length>0?text.ToString():"—";
        }
        public static string Report(SurfMotion m)
        {
            var l=m.Landing;
            return $"Kusursuz iniş: {l.Perfects} / yavaşlama: {m.Slowdowns} / en yüksek seri (Flow): {l.BestFlow} / en yüksek kombo: {l.BestCombo}\n"+
                $"Denge kurtarma: {m.BalanceSaves} / yakın geçiş: {m.NearPasses} / en uzun zincir: {l.LongestChain}\n"+
                $"Tekrar indirimi: {l.RepeatCuts} kez, −{l.RepeatLost} puan\n"+
                $"Numaralar: {Moves(m,false)}";
        }
    }

    public sealed partial class SurfRide
    {
        GhostCache ghostCache;
        Task<GhostRun> ghostLoad;
        GhostCache Ghosts=>ghostCache??=new GhostCache();
        bool UseGhostCache=>!automated && Application.isMobilePlatform;
        void TakeGhost()
        {
            if(ghostLoad==null || !ghostLoad.IsCompleted)return;
            var old=ghostLoad.Status==TaskStatus.RanToCompletion?ghostLoad.Result:null;
            ghostLoad=null;
            if(old!=null && old.Compatible(selected,seed,Application.version)){previousRun=old;cursor=0;}
        }
        void PrefetchGhosts()
        {
            if(!UseGhostCache || profile==null)return;
            int first=profile.world*20+(page==Page.Career?chapter:(profile.access[profile.world]-1)/5)*5;
            for(int i=first;i<first+5 && i<levels.Length;i++)
                if(profile.CanPlay(i))Ghosts.Request(Path.Combine(Application.persistentDataPath,"ghost-"+i+".json"));
        }
        void FlushGhosts()
        {
            if(ghostCache==null)return;
            ghostCache.Flush(500);
            if(ghostCache.Failure!=null)Debug.LogWarning("Replay unavailable: "+ghostCache.Failure);
        }

        // Loading screen.
        public const string LoadingArt="OceanRushLoading";
        public static readonly Color LoadingTint=new Color(.03f,.16f,.24f);
        internal static string LoadingLabel(bool english)=>english?"Loading…":"Yükleniyor…";
        internal const string WarmGlyphs="0123456789°+×/•←→↑ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZQWX";
        internal static bool DeferBoot(bool editor,bool batch)=>!editor && !batch;
        GameObject loading;
        Text loadingText;
        RectTransform loadingBar;
        int bootStage;
        readonly List<GameObject> warmed=new List<GameObject>();
        readonly List<(Transform t,Vector3 p)> staged=new List<(Transform,Vector3)>();

        void ShowLoading()
        {
            loading=new GameObject("Loading screen",typeof(RectTransform),typeof(Canvas));
            var canvas=loading.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=100;
            var back=RideHud.Box("Back",loading.transform,0,0,1,1);
            RideHud.ColorBox(back,LoadingTint);
            var art=Resources.Load<Texture2D>(LoadingArt);
            if(art)
            {
                var image=RideHud.Box("Art",back,0,0,1,1).gameObject.AddComponent<RawImage>();
                image.texture=art;image.raycastTarget=false;
                float screen=Screen.width/(float)Mathf.Max(1,Screen.height),source=art.width/(float)art.height;
                if(screen>source){float h=source/screen;image.uvRect=new Rect(0,(1-h)*.5f,1,h);}
                else {float w=screen/source;image.uvRect=new Rect((1-w)*.5f,0,w,1);}
            }
            else
            {
                var name=RideHud.Label(RideHud.Box("Name",back,.2f,.5f,.6f,.14f));
                name.text="OCEAN RUSH";name.color=Color.white;
            }
            loadingText=RideHud.Label(RideHud.Box("Status",back,.3f,.2f,.4f,.06f));
            loadingText.text=LoadingLabel(Application.systemLanguage!=SystemLanguage.Turkish);
            loadingText.color=Color.white;
            loadingText.gameObject.SetActive(!art);
            var track=RideHud.Box("Track",back,.35f,.17f,.3f,.012f);
            RideHud.ColorBox(track,new Color(1,1,1,.2f));
            loadingBar=RideHud.Box("Fill",track,0,0,.35f,1);
            RideHud.ColorBox(loadingBar,Aqua);
            bootStage=1;
        }

        bool BootStep()
        {
            if(bootStage==0)return false;
            switch(bootStage++)
            {
                case 1: return true;
                case 2:
                    BuildRide();
                    loadingText.text=LoadingLabel(profile.english);
                    loadingBar.anchorMax=new Vector2(.8f,1);
                    PrefetchGhosts();
                    initialTemp=BatteryTemperature();
                    WarmPulse();
                    var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                    foreach(int size in new[]{24,32,40,48})font.RequestCharactersInTexture(WarmGlyphs,size,FontStyle.Bold);
                    WarmRide();
                    return true;
                case 3: return true;
                default:
                    CoolRide();
                    Destroy(loading);loading=null;bootStage=0;
                    startup=Time.realtimeSinceStartup;
                    return false;
            }
        }

        // Draw hidden ride objects once under the loading screen so their first use is cheap.
        void WarmRide()
        {
            warmed.Clear();staged.Clear();
            var spot=view.transform.position+view.transform.forward*12;
            foreach(var r in GetComponentsInChildren<Renderer>(true))
            {
                if(r.transform.IsChildOf(Deck))continue;
                for(var t=r.transform;t && t!=transform;t=t.parent)
                    if(!t.gameObject.activeSelf)
                    {
                        t.gameObject.SetActive(true);warmed.Add(t.gameObject);
                        if(t.parent==transform && t.GetComponent<Renderer>()){staged.Add((t,t.position));t.position=spot;}
                    }
            }
            rail.gameObject.SetActive(true);
            hud.Visible(true);
            metrics.text="0 m    /    0 YILDIZ    /    ×0";
            hint.text=levels[0].hint;
            compass.transform.parent.gameObject.SetActive(true);
            compass.text="← Mavi resif 44 m";compassKey=-1;
            nearCue.transform.parent.gameObject.SetActive(true);
            nearCue.text=NearPassLabel(2,profile.english);
            meetCue.transform.parent.gameObject.SetActive(true);
            meetCue.text=EncounterLabel(2,profile.english);
        }
        void CoolRide()
        {
            foreach(var s in staged)if(s.t)s.t.position=s.p;
            staged.Clear();
            foreach(var go in warmed)if(go)go.SetActive(false);
            warmed.Clear();
            nearShown=meetShown=-1;
            Advance(0,default);
            RefreshPanel();
        }

        // Ride cues.
        Text nearCue,meetCue;
        Image nearPlate;
        int nearShown=-1,meetShown=-1,encounter;
        float encounterUntil;

        void BuildCues()
        {
            var n=RideHud.NearPassArea;
            nearCue=Line(rail,"Near pass",n.x,n.y,n.width,n.height,Orange,true);
            var plate=(RectTransform)nearCue.transform.parent;
            Round(plate);nearPlate=plate.GetComponent<Image>();
            plate.gameObject.SetActive(false);
            var e=RideHud.EncounterArea;
            meetCue=Line(rail,"Encounter",e.x,e.y,e.width,e.height,Ink,true);
            Round((RectTransform)meetCue.transform.parent);
            meetCue.color=new Color(1,.86f,.45f);
            meetCue.transform.parent.gameObject.SetActive(false);
        }
        internal static int NearPassState(SurfMotion m)
        {
            if(!m.Course || m.Landing.Fallen)return 0;
            if(m.ReefEvent==1 && m.ReefUntil>m.Time)return 2;
            return m.NearReef?1:0;
        }
        internal static string NearPassLabel(int state,bool en)=>state==2?
            (en?"CLOSE PASS +":"YAKIN GEÇİŞ +")+SurfMotion.ReefNearScore:
            state==1?(en?"Rock edge • Keep clear":"Kaya kenarı • Temiz geç"):"";
        internal static string EncounterLabel(int kind,bool en)=>kind switch
        {
            1=>en?"Dolphin alongside":"Yunus eşlik ediyor",
            2=>en?"Whale sighted":"Balina göründü",
            3=>en?"Orca sighted":"Orka göründü",
            _=>""
        };
        bool OnScreen(Vector3 p)=>InView(view.WorldToViewportPoint(p));
        internal static bool InView(Vector3 v)=>v.z>0 && v.x>.03f && v.x<.97f && v.y>.1f && v.y<.95f;
        internal static Rect EncounterSlot(bool compassShown)
        {
            var e=RideHud.EncounterArea;
            if(!compassShown)e.y=RideHud.CompassArea.yMax-e.height;
            return e;
        }
        void NoteEncounter(int kind,float t)
        {
            if(t==0){encounter=0;encounterUntil=0;}
            if(kind==0)return;
            if(kind>=encounter || t>=encounterUntil){encounter=kind;encounterUntil=t+1.5f;}
        }
        // Sample the same water surface and reef volumes as the ride, after this frame's camera move.
        internal static bool WhaleInSight(Vector3 eye,Vector3 target,SurfMotion m)
        {
            if(m.Profile.Traverse)
            {
                var start=new Vector2(eye.x*m.Profile.Side,eye.z);
                var end=new Vector2(target.x*m.Profile.Side,target.z);
                foreach(var rock in Reef.Layout)
                {
                    float z=rock.At(m.Distance);
                    if(rock.Roof && Mathf.Max(eye.y,target.y)<9)continue;
                    if(!rock.Roof && rock.X==0 && !m.SplitIslandAt(z))continue;
                    if(rock.Clearance(start,end,z)<=0)return false;
                }
            }
            int steps=Mathf.CeilToInt(Vector3.Distance(eye,target)*2);
            for(int i=1;i<=steps;i++)
            {
                var p=Vector3.Lerp(eye,target,(float)i/steps);
                if(p.y<=Swell.Surface(p.x,p.z,(float)m.Time,m.Profile)+.12f)return false;
            }
            return true;
        }
        void CueStep()
        {
            if(!nearCue)return;
            bool live=!lobby && !motion.Landing.Fallen;
            int near=live?NearPassState(motion):0;
            int nearKey=near+(profile.english?10:0);
            if(nearKey!=nearShown)
            {
                nearShown=nearKey;
                nearPlate.gameObject.SetActive(near>0);
                if(near>0)
                {
                    nearCue.text=NearPassLabel(near,profile.english);
                    nearPlate.color=near==2?new Color(1,.72f,.12f,.97f):new Color(.85f,.3f,.1f,.92f);
                    nearCue.color=near==2?Ink:Color.white;
                }
            }
            if(near==2)
            {
                float age=1.1f-(float)(motion.ReefUntil-motion.Time);
                nearPlate.rectTransform.localScale=Vector3.one*(profile.reducedMotion?1:1+.18f*Mathf.Clamp01(1-age*3));
            }
            else if(nearPlate.rectTransform.localScale.x!=1)nearPlate.rectTransform.localScale=Vector3.one;
            int meet=live && motion.Time<encounterUntil?encounter:0;
            var whale=creatures[2];
            if(live && whale.gameObject.activeSelf && OnScreen(whale.position) && WhaleInSight(view.transform.position,whale.position,motion))
            {
                meet=2;
                Discover(2);
            }
            int meetKey=meet+(profile.english?10:0);
            if(meetKey!=meetShown)
            {
                meetShown=meetKey;
                meetCue.transform.parent.gameObject.SetActive(meet>0);
                if(meet>0)meetCue.text=EncounterLabel(meet,profile.english);
            }
            if(meet>0)
            {
                var slot=EncounterSlot(compass.transform.parent.gameObject.activeSelf);
                var r=(RectTransform)meetCue.transform.parent;
                r.anchorMin=slot.min;r.anchorMax=slot.max;
            }
        }

        // Whale silhouette.
        Transform spout;
        internal static Vector3 WhaleBulk(Vector3 q)
        {
            float body=Mathf.Clamp01(1-Mathf.Abs(q.z-.08f)/.5f);
            q.x*=1+.32f*body;
            q.y*=1+.28f*body;
            return q;
        }
        internal static Color32 WhaleTint(Color32 c,float y)
        {
            float belly=Mathf.InverseLerp(-.02f,-.12f,y);
            var tint=Color.Lerp(new Color(.42f,.58f,.86f),Color.white,belly);
            return new Color32((byte)(c.r*tint.r),(byte)(c.g*tint.g),(byte)(c.b*tint.b),255);
        }
        void BuildSpout()
        {
            var s=new Shape();
            var mist=Shape.Tint("DDF6FB");
            for(int i=0;i<14;i++)
            {
                float h=i/13f,a=i*2.4f,spread=.012f+.05f*h*h;
                float size=.016f+.022f*h;
                s.Oval(new Vector3(Mathf.Cos(a)*spread,.02f+.2f*h,Mathf.Sin(a)*spread),new Vector3(size,size*1.5f,size),mist,0,6);
            }
            spout=Sculpture("Blow",creatures[2]);
            spout.GetComponent<MeshFilter>().sharedMesh=Keep(s,"Whale blow");
            spout.localPosition=new Vector3(0,.17f,.22f);
        }
        void SpoutStep(float f,float t)
        {
            float burst=Mathf.Clamp01(Mathf.Sin(Mathf.InverseLerp(.35f,.7f,f)*Mathf.PI));
            bool on=burst>.1f;
            if(spout.gameObject.activeSelf!=on)spout.gameObject.SetActive(on);
            if(!on)return;
            spout.rotation=Quaternion.Euler(0,t*40,0);
            spout.localScale=Vector3.one*(.6f+.6f*burst);
        }
    }
}
