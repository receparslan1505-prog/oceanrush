using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.IO;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        public bool testingLegacy {get; private set;}
        bool automated;
        public BayRoute route {get; private set;}
        BayStore store;
        LocalErrorLog errorLog;
        BaySave profile;
        BayLevel[] levels;
        BayLevel level;
        int selected=-1,earned;
        bool lobby,finished,primary;
        RectTransform sheet,rail;
        Text hint,metrics,home;
        float nextHud,recordUntil;
        public int Points => route.Points(motion);
        public bool Done => finished;
        public bool Passed => primary;
        public bool Lobby => lobby;
        public int OpenLevels => profile.unlocked;

        void InitializeBay(Transform safe)
        {
#if UNITY_EDITOR
            testingLegacy=UnityEditor.SessionState.GetBool("OceanRush.PreviewActive",false);
#endif
            automated=testingLegacy;
            levels=BayCatalog.Read();
            string profilePath=Path.Combine(Application.persistentDataPath,"oceanrush.json");
            store=new BayStore(profilePath);
            if(!automated && !File.Exists(profilePath) && !File.Exists(profilePath+".tmp") && !File.Exists(profilePath+".bak"))
            {
                try { ChampionshipStore.Default().Clear(); }
                catch(System.Exception ex) when(ex is IOException || ex is System.UnauthorizedAccessException)
                { Debug.LogWarning("Ocean Rush championship reset failed: "+ex.Message); }
            }
            profile=testingLegacy?BaySave.Fresh():store.Load();
            profile.EnableChallenges(System.DateTime.UtcNow,extras:true);
            Persist();
            route=new BayRoute { Width=1.8f,Seed=seed };
            BuildAudio(); BuildBay(); BuildExplore();
            BuildPanel(safe);
            BuildHarbour();
            var c=RideHud.CompassArea;
            compass=Line(rail,"Navigation",c.x,c.y,c.width,c.height,Ink,true);
            Round((RectTransform)compass.transform.parent);
            compass.color=Aqua;
            BuildCues();
            input.EasySpin=true;
            lobby=!testingLegacy;
            RefreshPanel();
        }
        bool Persist()
        {
            if(automated) return false;
            try { store.Save(profile); return true; }
            catch(System.Exception ex) when(ex is IOException || ex is System.UnauthorizedAccessException)
            { Debug.LogWarning("Ocean Rush save failed: "+ex.Message); return false; }
        }
        public void PlayCourse(int index)=>PlayCourse(index,null);
        void PlayCourse(int index,SharedRoute? stage)
        {
            if(index>=0 && !profile.CanPlay(index)) return;
            cupRoute=stage;
            mode=index>=0?SessionMode.Career:index==-2?SessionMode.Sprint:index==-3?SessionMode.Practice:index==-4?SessionMode.Explore:SessionMode.Endless;
            if(index>=0) profile.world=index/20;
            notice="";
            testingLegacy=false;
            selected=index;
            level=index<0?null:levels[index];
            waveStyle=stage?.Style??(Exploring || mode==SessionMode.Practice?breakStyle:level?.style??(WaveStyle)profile.world);
            seed=stage?.Seed??(Exploring?137:level?.seed??Random.Range(0,997));
            launchMode=LaunchMode.Natural;
            lobby=false;
            Restart();
        }
        void ResetBay()
        {
            replay.Clear();
            if(replayDeck)Destroy(replayDeck.gameObject);
            replayDeck=null;
            FinishSample();
            runId=profile.paidRun+1;deltaXp=deltaCoins=0;
            finished=primary=false; earned=0; nextHud=recordUntil=0;
            route=new BayRoute{Width=level?.width??1.8f,Seed=seed,World=RideWorld};
            var line=cupRoute?.Line??(!lobby && (mode==SessionMode.Practice || Exploring)?rideLine:RideLine.Classic);
            route.Line=line;
            motion.Profile=new BreakProfile(waveStyle,seed,mode==SessionMode.Endless && !testingLegacy,RideWorld,line);
            if(motion.Profile.Traverse)launchMode=LaunchMode.Release;
            if(!lobby)ApplyCollection();
            ResetExplore();
            RefreshPanel();
        }
        void BayStep(float dt,bool wasFlying)
        {
            bool landed=wasFlying && !motion.Flying;
            var l=motion.Landing;
            bool collect=!testingLegacy && !l.Fallen && route.Collect(motion.Distance,motion.Lateral,motion.Magnet);
            JetStep();
            ExploreStep();
            MoveBay(dt);
            SoundStep(!wasFlying && motion.Flying,landed,collect);
            if(l.Fallen || (level!=null && motion.Time>=level.seconds && !motion.Flying) || ((mode==SessionMode.Sprint || Exploring) && motion.Time>=TimedSeconds))
            {
                FinishSample();
                if(!l.Fallen && level!=null)
                {
                    finished=true;
                    foreach(var g in level.goals)
                        if(route.Count(g.kind,motion)>=g.count) earned++;
                    primary=route.Count(level.goals[0].kind,motion)>=level.goals[0].count;
                }
                if(cupRoute.HasValue || !l.Fallen && (mode==SessionMode.Sprint || Exploring)) finished=true;
                if(primary) SaveTrace();
                if(finished) page=cupRoute.HasValue?Page.Cup:Page.Result;
                BankRun();
                if(finished && page==Page.Result)PrepareReplay();
                RefreshPanel();
            }
            else if(RecordBreakUpdates(Exploring,mode==SessionMode.Practice,Points,profile.record,landed,collect))
            {
                profile.record=Points;
                recordUntil=(float)motion.Time+1.1f;
            }
            if(motion.Time>=nextHud || collect || landed || l.Fallen)
            {
                nextHud=(float)motion.Time+.12f;
                metrics.text=$"{(int)motion.Distance} m    /    {route.Stars} {L("YILDIZ","STARS")}    /    ×{l.Combo}";
                if(level!=null) hint.text=$"{Mathf.Max(0,level.seconds-(int)motion.Time)} s    {Coach()}\n{Goals()}";
                else if(mode==SessionMode.Sprint) hint.text=$"{Mathf.Max(0,TimedSeconds-(int)motion.Time)} s   •   {Points}";
                else hint.text=motion.Time<8?(profile.leftHand?L("Sağ • yön     Sol • hız","Right • steer     Left • boost"):L("Sol • yön     Sağ • hız","Left • steer     Right • boost")):WorldName;
                if(Exploring) hint.text=ExploreHint();
                if(motion.Profile.Traverse && !l.Fallen && motion.Time<7 && !motion.Barrels)
                    hint.text=L("Yukarı • tepe    Aşağı • dip    Yana • açıl","Up • crest    Down • trough    Side • leave");
                else if(discoveryUntil>motion.Time) hint.text=discovery;
                if(l.Fallen)
                    hint.text=$"{RideHud.FallReason(l.Cause,profile.english)}   •   +{deltaCoins} {L("altın","gold")}   +{deltaXp} XP";
                else if(motion.ReefUntil>motion.Time)
                    hint.text=motion.ReefEvent switch{
                        1=>L("Yakın geçiş +","Close pass +")+SurfMotion.ReefNearScore,2=>L("Sürtünme • Hız kaybı","Scrape • Speed lost"),
                        3=>L("Kalkan kırıldı","Shield spent"),_=>L("Kayaya çarptın • Tekrar dokun","Rock impact • Tap to retry")};
                else if(recordUntil>motion.Time)
                    hint.text=L("Yeni rekor","New best")+(level==null?"":"\n"+Goals());
                else if(motion.Course && !l.Fallen && !motion.Barrels)
                {
                    float p=motion.Distance%Reef.Period;
                    if(Mathf.Abs(cascade.position.z-motion.Distance)<18 && Mathf.Abs(motion.Lateral-6*motion.Profile.Side)<3)
                        hint.text=L("Şelale • Turkuaz çizgiler akıntı bölgesi","Falls • Turquoise marks the current");
                    else if(p>53 && p<101 && motion.SplitIslandAt(motion.Distance))
                        hint.text=L("← Adanın iki yanı açık →","← Pass either side →");
                    if(p>147 && p<186 || p>198 && p<248)hint.text=L("Çıkış • Ortadaki altın yıldızları izle","Exit • Follow the gold stars");
                }
            }
        }
        string Coach()
        {
            if(profile.english) return level.hintEn;
            if(!profile.leftHand) return level.hint;
            return selected switch
            {
                0=>"Sağ tarafta yana sürükle, altın yıldızları izle.",
                1=>"Solda basılı tut, tepeye hızla gir ve havalan.",
                2=>"Havalanınca solda yukarı veya aşağı kaydır.",
                3=>"Havada sağdan küçük düzeltmeler yap. 20° altına in.",
                4=>"Havada solda yatay kaydır veya basılı tut. İki iniş bağla.",
                _=>level.hint
            };
        }
        void BankRun()
        {
            if(Replaying || mode==SessionMode.Practice || lobby || testingLegacy) return;
            var now=System.DateTime.UtcNow;
            if(Exploring)
            {
                int best=profile.exploreBest,distance=profile.exploreDistance;
                profile.exploreBest=Mathf.Max(best,Points);
                profile.exploreDistance=Mathf.Max(distance,(int)motion.Distance);
                bool rode=motion.Distance>=1;
                if(rode)DailyStreak.CheckIn(profile,now);
                if(best!=profile.exploreBest || distance!=profile.exploreDistance || rode)Persist();
                return;
            }
            int gold=profile.coins,xp=profile.xp;
            if(profile.Settle(runId,finished?selected:-1,earned,primary,Points,route.Stars,motion.Landing.Tricks,motion.Landing.BestCombo,now))
            {
                profile.TrackChallengeExtras(runId,(int)motion.Distance,motion.Landing.Clean);
                if(motion.Distance>=1)DailyStreak.CheckIn(profile,now);
                bool submitted=cupRoute.HasValue && finished && cup.Submit(cup.Current,Points);
                if(submitted && cup.Finished)cup.ClaimPrize(profile);
                deltaCoins=profile.coins-gold;deltaXp=profile.xp-xp;
                bool saved=Persist();
                if(submitted)
                {
                    if(saved)SaveCup();
                    else notice=L("Profil kaydedilemedi","Could not save profile");
                }
            }
        }
        string NameOf(string kind)=>profile.english?kind:kind switch{
            "jump"=>"Kalkış","land"=>"İniş","trick"=>"Numara","flip"=>"Takla","turn"=>"Dönüş",
            "stars"=>"Yıldız","clean"=>"Hassas iniş","combo"=>"Kombo","distance"=>"Metre",_=>"Puan"
        };
        string Goals()
        {
            string s="";
            foreach(var g in level.goals)
                s+=$"   {NameOf(g.kind)} {Mathf.Min(route.Count(g.kind,motion),g.count)}/{g.count}";
            return s;
        }
        static readonly Color Ink=new Color(.025f,.10f,.17f,.94f);
        static readonly Color Aqua=new Color(.17f,.93f,.77f);
        static Text Line(Transform parent,string key,float x,float y,float w,float h,Color color,bool box=false)
        {
            var rect=RideHud.Box(key,parent,x,y,w,h);
            if(box) RideHud.ColorBox(rect,color);
            var label=RideHud.Label(box?RideHud.Box("Text",rect,.04f,.15f,.92f,.7f):rect);
            label.color=box?Color.white:color;
            return label;
        }
    }
}
