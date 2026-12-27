using NUnit.Framework;
using UnityEngine;
using System.IO;

namespace OceanRush.Tests
{
    public class BayTests
    {
        [TestCase(Trick.Front)]
        [TestCase(Trick.Back)]
        [TestCase(Trick.Spin)]
        [TestCase(Trick.Grab)]
        public void BankOnlyOnContact(Trick trick)
        {
            SurfMotion m=default;
            for(int i=0;i<1000 && !m.Flying;i++) m.Step(.01f,default);
            var cmd=new RideCommand(Vector2.zero,false,false,trick==Trick.Front?1:trick==Trick.Back?-1:0,trick==Trick.Spin,trick==Trick.Grab);
            m.Step(.18f,cmd);
            Assert.AreEqual(100,m.Landing.Pending);
            m.Step(.45f,cmd);
            Assert.AreEqual(0,m.Landing.Score);
            Assert.AreEqual(trick,m.Landing.PendingTrick);
            for(int i=0;i<200 && m.Flying;i++) m.Step(.01f,default);
            Assert.AreEqual(1,m.Landing.Tricks);
            Assert.Greater(m.Landing.Score,0);
        }

        [Test] public void LateSpinAndGrabDoNotPay()
        {
            foreach(bool spin in new[]{true,false})
            {
                SurfMotion m=default;
                for(int i=0;i<1200;i++)
                {
                    m.Step(.01f,default);
                    if(!m.Flying) continue;
                    var forecast=m;
                    forecast.Step(.1f,default);
                    if(!forecast.Flying) break;
                }
                Assert.IsTrue(m.Flying);
                m.Step(.6f,new RideCommand(Vector2.zero,false,false,0,spin,!spin));
                Assert.IsFalse(m.Flying);
                Assert.AreEqual(0,m.Landing.Tricks);
            }
        }
        [Test] public void RepeatsAndCrash()
        {
            Landing l=default;
            for(int i=0;i<15;i++)
            {
                l.TakeOff();l.Credit(Trick.Front);
                if(i>0) Assert.Less(l.Pending,400);
                l.Resolve(0);
            }
            Assert.AreEqual(15,l.Combo);
            l.TakeOff();l.Credit(Trick.Back);
            Assert.AreEqual(400,l.Pending);
            int before=l.Score;
            l.Resolve(41);
            Assert.AreEqual(0,l.Combo);
            Assert.AreEqual(before,l.Score);
            Assert.AreEqual(15,l.BestCombo);
        }
        [Test] public void HundredSeeds()
        {
            for(int seed=0;seed<100;seed++)
            {
                var r=new BayRoute{Seed=seed,Width=1.8f};
                var p=new BreakProfile(WaveStyle.Rolling,seed,true);
                for(int id=1;id<=90;id++)
                {
                    float z=id*BayRoute.Gap;
                    foreach(bool risk in new[]{false,true})
                    {
                        float x=r.X(id,risk);
                        float dx=id==1?x:x-r.X(id-1,risk);
                        Assert.Less(Mathf.Abs(x),SurfMotion.Limit);
                        Assert.Less(Mathf.Abs(dx),6*BayRoute.Gap/19f);
                    }
                    Assert.IsTrue(r.Collect(z,r.X(id,id%2==0)));
                    Assert.IsFalse(r.Collect(z,r.X(id,false)));
                    if(id%5==0)
                    {
                        float a=Swell.Surface(0,z-.001f,1,p);
                        float b=Swell.Surface(0,z+.001f,1,p);
                        Assert.Less(Mathf.Abs(a-b),.004f);
                    }
                }
                Assert.AreEqual(90,r.Stars);
                Assert.AreEqual(45,r.Risk);
            }
            Assert.Greater(BayRoute.Intensity(1100),BayRoute.Intensity(200));
        }

        [Test] public void LevelDataAndUnlocks()
        {
            var levels=BayCatalog.Read();
            Assert.AreEqual(60,levels.Length);
            var s=BaySave.Fresh();
            for(int i=0;i<5;i++)
            {
                var l=levels[i];
                Assert.AreEqual(3,l.goals.Length);
                foreach(var g in l.goals) { Assert.Greater(g.count,0); new BayRoute().Count(g.kind,default); }
                s.Finish(i,2,false,20);
                Assert.AreEqual(i+1,s.unlocked);
                s.Finish(i,1,true,10);
                Assert.AreEqual(2,s.medals[i]);
            }
            Assert.AreEqual(6,s.unlocked);
            Assert.AreEqual(20,s.record);
        }

        [Test] public void RecoverSave()
        {
            var path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid().ToString());
            try
            {
                var store=new BayStore(path);
                File.WriteAllText(path,"{\"version\":1,\"record\":543,\"unlocked\":3}");
                var s=store.Load();Assert.AreEqual(3,s.version);Assert.AreEqual(543,s.record);
                s.mute=true;store.Save(s);
                File.WriteAllText(path+".tmp","{");
                Assert.IsTrue(store.Load().mute);
                s.record=999;store.Save(s);
                File.Copy(path,path+".tmp",true);File.Delete(path);
                Assert.AreEqual(999,store.Load().record);
                File.WriteAllText(path+".tmp","{");
                File.WriteAllText(path,"broken");
                Assert.AreEqual(543,store.Load().record);
                Assert.AreEqual(3,store.Load().unlocked);
            }
            finally { foreach(var ext in new[]{"",".tmp",".bak"}) File.Delete(path+ext); }
        }
    }
}
