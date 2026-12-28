using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace OceanRush.Tests
{
    public sealed class Fix16Tests
    {
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static readonly FieldInfo LandingField=typeof(SurfMotion).GetField("landing",Private);
        static readonly MethodInfo ImpactMethod=typeof(SurfMotion).GetMethod("Impact",Private);
        static readonly Rect Area=new Rect(0,0,2400,1080);

        static SurfMotion With(SurfMotion m,Landing l)
        {
            object boxed=m;LandingField.SetValue(boxed,l);return (SurfMotion)boxed;
        }
        static SurfMotion Land(SurfMotion m,float error,params Trick[] tricks)
        {
            var l=m.Landing;l.TakeOff();
            foreach(var t in tricks)l.Credit(t);
            object boxed=With(m,l);
            ImpactMethod.Invoke(boxed,new object[]{error});
            return (SurfMotion)boxed;
        }
        static GhostRun Ghost(int score)
        {
            var g=new GhostRun{version="0.12.0",stage=0,seed=0,score=score};
            for(int i=0;i<400;i++)g.frames.Add(new GhostRun.Frame{t=i*.05f,p=Vector3.forward*i,q=Quaternion.identity});
            return g;
        }

        [Test]
        public void GhostCacheLoadsOnceAndWritesInBackground()
        {
            string path=Path.Combine(Path.GetTempPath(),"oceanrush-ghost-"+System.Guid.NewGuid().ToString("N")+".json");
            try
            {
                File.WriteAllText(path,JsonUtility.ToJson(Ghost(100)));
                var cache=new GhostCache();
                var first=cache.Request(path);
                Assert.AreSame(first,cache.Request(path));
                Assert.IsTrue(first.Wait(5000));
                Assert.AreEqual(100,first.Result.score);
                Assert.AreEqual(400,first.Result.frames.Count);
                var better=Ghost(250);
                cache.Store(path,better);
                better.frames.Clear();
                Assert.AreEqual(250,cache.Request(path).Result.score);
                Assert.IsTrue(cache.Flush(5000));
                Assert.IsNull(cache.Failure);
                var saved=GhostCache.Read(path);
                Assert.AreEqual(250,saved.score);
                Assert.IsTrue(saved.Compatible(0,0,"0.12.0"));
                File.WriteAllText(path,"{broken");
                Assert.IsNull(GhostCache.Read(path));
            }
            finally { File.Delete(path);File.Delete(path+".tmp"); }
        }

        [Test]
        public void LoadingScreenCoversPlayerBootOnly()
        {
            Assert.IsTrue(SurfRide.DeferBoot(false,false));
            Assert.IsFalse(SurfRide.DeferBoot(true,false));
            Assert.IsFalse(SurfRide.DeferBoot(false,true));
            Assert.AreEqual("Yükleniyor…",SurfRide.LoadingLabel(false));
            Assert.AreEqual("Loading…",SurfRide.LoadingLabel(true));
            var art=Resources.Load<Texture2D>(SurfRide.LoadingArt);
            Assert.IsNotNull(art);
            Assert.Greater(art.width,art.height);
            Assert.Greater(SurfRide.LoadingTint.b,SurfRide.LoadingTint.r*3);
        }

        [Test]
        public void AndroidVersionIsRaisedAndGhostsFollowIt()
        {
            Assert.AreEqual("0.12.0",AndroidPrototype.Version);
            Assert.AreEqual(14,AndroidPrototype.VersionCode);
            Assert.AreEqual("0.12.0",PlayerSettings.bundleVersion);
            Assert.AreEqual(14,PlayerSettings.Android.bundleVersionCode);
            var old=Ghost(10);old.version="0.11.0";
            Assert.IsFalse(old.Compatible(0,0,AndroidPrototype.Version));
            Assert.IsTrue(Ghost(10).Compatible(0,0,AndroidPrototype.Version));
        }

        [Test]
        public void HudShowsFlowStreak()
        {
            var root=new GameObject("Hud host",typeof(RectTransform));
            try
            {
                var hud=new RideHud(root.transform);
                var m=Land(new SurfMotion(),5);
                m=Land(m,5);m=Land(m,5);
                hud.Refresh(m,LaunchMode.Natural,0);
                var plate=root.transform.Find("Ride instruments/Streak");
                Assert.IsNotNull(plate);
                var label=plate.Find("Flow").GetComponent<Text>();
                Assert.AreEqual("SERİ 3/6",label.text);
                int lit=0;
                for(int i=1;i<plate.childCount;i++)if(plate.GetChild(i).GetComponent<Image>().color.a>.5f)lit++;
                Assert.AreEqual(3,lit);
                hud.Translate(true);hud.Refresh(m,LaunchMode.Natural,0);
                Assert.AreEqual("FLOW 3/6",label.text);
                m=Land(m,60);hud.Refresh(m,LaunchMode.Natural,0);
                Assert.AreEqual("FLOW 0/6",label.text);
            }
            finally { Object.DestroyImmediate(root); }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void EasySpinCatchesShortAndRepeatedSwipes(bool leftHand)
        {
            float x=leftHand?400:2000;
            var input=new RideInput{EasySpin=true,LeftHand=leftHand};
            input.Airborne(true,false);
            input.Begin(1,new Vector2(x,300),Area);
            input.Move(1,new Vector2(x-50,300),1080);
            Assert.IsFalse(input.Consume().Grab,"A drifting thumb is not a grab");
            input.Move(1,new Vector2(x-90,340),1080);
            var first=input.Consume();
            Assert.IsTrue(first.Spin);
            Assert.AreEqual(-1,first.SpinSign);
            input.Move(1,new Vector2(x-260,340),1080);
            Assert.IsFalse(input.Consume().Spin,"One long swipe is one spin");
            for(int i=0;i<5;i++)input.Move(1,new Vector2(x-260,340),1080);
            input.Move(1,new Vector2(x-350,340),1080);
            var second=input.Consume();
            Assert.IsTrue(second.Spin);
            Assert.AreEqual(-1,second.SpinSign);
            input.Move(1,new Vector2(x-260,340),1080);
            Assert.AreEqual(1,input.Consume().SpinSign);
        }

        [Test]
        public void EasySpinRearmsAtTakeoffAndKeepsGrabs()
        {
            var input=new RideInput{EasySpin=true};
            input.Airborne(false,false);
            input.Begin(1,new Vector2(2000,300),Area);
            input.Move(1,new Vector2(2000,450),1080);
            Assert.AreEqual(-1,input.Consume().Flip);
            input.Airborne(true,false);
            input.Move(1,new Vector2(2100,450),1080);
            Assert.AreEqual(1,input.Consume().SpinSign);
            input.End(1);input.Consume();
            input.Begin(2,new Vector2(2000,300),Area);
            var hold=input.Consume();
            Assert.IsTrue(hold.Grab);Assert.IsFalse(hold.Heel);
            input.Move(2,new Vector2(2010,305),1080);
            Assert.IsTrue(input.Consume().Grab);
            input.Move(2,new Vector2(2010,420),1080);
            Assert.AreEqual(-1,input.Consume().Flip);
        }

        [Test]
        public void SecondSpinWaitsForTheFirstToFinish()
        {
            var l=new Landing();
            for(int i=0;i<3;i++){l.TakeOff();l.Resolve(5);}
            var m=With(new SurfMotion(),l);
            for(int i=0;i<1200 && !m.Flying;i++)m.Step(1f/120,default);
            Assert.IsTrue(m.Flying);
            var input=new RideInput{EasySpin=true};
            for(int f=0;f<80 && m.Flying;f++)
            {
                input.Airborne(m.Flying,m.SpinKind!=Trick.None || m.Flip!=0);
                var c=f==0 || f==8?new RideCommand(Vector2.zero,spin:true,spinSign:-1):default;
                m.Step(1f/60,input.Buffered(c));
            }
            Assert.IsTrue(m.Landing.Scored(Trick.Reverse));
            Assert.IsTrue(m.Landing.Scored(Trick.Spin540));
        }

        [Test]
        public void SkillPadNamesTheNextSpin()
        {
            var l=new Landing();
            for(int i=0;i<3;i++){l.TakeOff();l.Resolve(5);}
            l.TakeOff();
            StringAssert.Contains("TUTUŞ",SurfRide.AirPad(l,Trick.None,false));
            StringAssert.DoesNotContain("540",SurfRide.AirPad(l,Trick.None,false));
            StringAssert.StartsWith("‹ 540°",SurfRide.AirPad(l,Trick.Reverse,false));
            l.Credit(Trick.Spin);
            StringAssert.Contains("SWIPE AGAIN",SurfRide.AirPad(l,Trick.None,true));
            l.Credit(Trick.Spin540);
            StringAssert.DoesNotContain("540",SurfRide.AirPad(l,Trick.None,true));
        }

        [Test]
        public void NearPassCueWarnsThenRewards()
        {
            var m=new SurfMotion{Profile=new BreakProfile(WaveStyle.Rolling,137,false,0,RideLine.OpenRight)};
            m.Reset();m.Course=true;
            bool warned=false,paid=false;
            for(int i=0;i<3600 && !m.Landing.Fallen && m.Distance<127;i++)
            {
                float target=m.Distance<53?0:3.56f;
                float steer=Mathf.Clamp((target-m.Lateral)*1.4f-m.CrossSpeed*.14f,-1,1);
                m.Step(1f/120,new RideCommand(new Vector2(steer,0)),LaunchMode.Release);
                int state=SurfRide.NearPassState(m);
                warned|=state==1;paid|=state==2;
            }
            Assert.IsTrue(warned);Assert.IsTrue(paid);
            Assert.AreEqual(1,m.NearPasses);
            Assert.AreEqual("YAKIN GEÇİŞ +75",SurfRide.NearPassLabel(2,false));
            Assert.AreEqual("CLOSE PASS +75",SurfRide.NearPassLabel(2,true));
        }

        [Test]
        public void WhaleIsBulkierAndEncountersAreNamed()
        {
            var q=new Vector3(.1f,.1f,.1f);
            var bulk=SurfRide.WhaleBulk(q);
            Assert.Greater(bulk.x,q.x*1.2f);Assert.Greater(bulk.y,q.y*1.2f);Assert.AreEqual(q.z,bulk.z);
            var back=SurfRide.WhaleTint(new Color32(255,255,255,255),.1f);
            Assert.Greater(back.b,back.r);
            Assert.AreEqual(255,SurfRide.WhaleTint(new Color32(255,255,255,255),-.15f).r);
            Assert.AreEqual("Balina göründü",SurfRide.EncounterLabel(2,false));
            Assert.AreEqual("Dolphin alongside",SurfRide.EncounterLabel(1,true));
            Assert.AreEqual("",SurfRide.EncounterLabel(0,false));
            Assert.IsTrue(SurfRide.InView(new Vector3(.5f,.5f,10)));
            Assert.IsFalse(SurfRide.InView(new Vector3(-.2f,.5f,10)));
            Assert.IsFalse(SurfRide.InView(new Vector3(.5f,.5f,-3)));
            Assert.IsFalse(SurfRide.EncounterSlot(true).Overlaps(RideHud.CompassArea));
            Assert.AreEqual(RideHud.CompassArea.yMax,SurfRide.EncounterSlot(false).yMax,.0001f);
        }

        [Test]
        public void RideCuesStayClearOfTheSurferAndEachOther()
        {
            var surfer=new Rect(.32f,.15f,.36f,.55f);
            var cues=new[]{RideHud.CompassArea,RideHud.EncounterArea,RideHud.StreakArea,RideHud.NearPassArea};
            var fixedHud=new[]{new Rect(.025f,.86f,.205f,.1f),new Rect(.25f,.88f,.47f,.075f),new Rect(.74f,.88f,.235f,.075f),
                new Rect(.31f,.765f,.38f,.07f),new Rect(.30f,.67f,.40f,.068f),new Rect(.816f,.463f,.158f,.115f),new Rect(.026f,.463f,.158f,.115f)};
            for(int i=0;i<cues.Length;i++)
            {
                Assert.IsFalse(cues[i].Overlaps(surfer),"cue "+i);
                foreach(var f in fixedHud)Assert.IsFalse(cues[i].Overlaps(f),"cue "+i+" over "+f);
                for(int j=i+1;j<cues.Length;j++)Assert.IsFalse(cues[i].Overlaps(cues[j]));
            }
        }

        [Test]
        public void RunReportCountsRideMechanics()
        {
            var m=new SurfMotion{PerfectLandingSlow=true};
            m=Land(m,1,Trick.Front);
            m=Land(m,2,Trick.Front);
            m=Land(m,6,Trick.Spin);
            m=Land(m,6,Trick.Spin,Trick.Spin540);
            m.EquipPower(4);
            m=Land(m,45);
            m.Skills.Stroke(.02f,0,1,1,-.3f,10,false);
            var l=m.Landing;
            Assert.AreEqual(2,l.Perfects);
            Assert.AreEqual(2,m.Slowdowns);
            Assert.AreEqual(4,l.BestFlow);
            Assert.AreEqual(3,l.Flow);
            Assert.AreEqual(1,m.BalanceSaves);
            Assert.AreEqual(2,l.LongestChain);
            Assert.AreEqual(2,l.RepeatCuts);
            Assert.AreEqual(150+125,l.RepeatLost);
            Assert.AreEqual("Ön takla, 360, 540, Snap",RunTally.Moves(m,false));
            string report=RunTally.Report(m);
            StringAssert.Contains("Kusursuz iniş: 2 / yavaşlama: 2 / en yüksek seri (Flow): 4",report);
            StringAssert.Contains("Denge kurtarma: 1 / yakın geçiş: 0 / en uzun zincir: 2",report);
            StringAssert.Contains("Tekrar indirimi: 2 kez, −275 puan",report);
            m.Reset();
            Assert.AreEqual(0,m.Landing.Perfects+m.Slowdowns+m.BalanceSaves);
            Assert.AreEqual("—",RunTally.Moves(m,true));
        }
    }
}
