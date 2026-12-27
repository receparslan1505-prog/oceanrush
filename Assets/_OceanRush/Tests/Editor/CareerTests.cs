using NUnit.Framework;
using UnityEngine;
using System;
using System.IO;

namespace OceanRush.Tests
{
    public class CareerTests
    {
        static readonly DateTime Day=new DateTime(2026,12,27);
        [Test] public void EcoSurfacePreservesContactAndCoversHorizon()
        {
            const int side=81;
            var low=new Vector3[side*side];
            var high=new Vector3[Swell.Side*Swell.Side];
            Swell.Fill(low,1.1f,37.8f,2.3f);
            Swell.Fill(high,1.1f,37.8f,2.3f);
            for(int j=-19;j<=19;j++)
            for(int i=-19;i<=19;i++)
                Assert.AreEqual(high[high.Length/2+j*Swell.Side+i],low[low.Length/2+j*side+i]);
            Assert.LessOrEqual(low[0].x,high[0].x);
            Assert.GreaterOrEqual(low[low.Length-1].z,high[high.Length-1].z);
            var indices=Swell.Indices(side);
            Assert.AreEqual(80*80*6,indices.Length);
            Assert.IsTrue(Array.TrueForAll(indices,i=>i>=0 && i<low.Length));
        }
        [Test] public void DuplicateResultAndCalendar()
        {
            var s=BaySave.Fresh();
            Assert.IsTrue(s.Settle(1,0,3,true,600,5,20,10,Day));
            int gold=s.coins,xp=s.xp;
            Assert.IsFalse(s.Settle(1,0,3,true,600,5,20,10,Day));
            Assert.AreEqual((gold,xp,3),(s.coins,s.xp,s.medals[0]));
            for(int i=0;i<3;i++)
            {
                Assert.IsTrue(s.Claim(i,Day)); Assert.IsFalse(s.Claim(i,Day));
            }
            s.Calendar(Day.AddDays(1));
            Assert.AreEqual((0,0,4),(s.todayStars,s.weekTricks,s.claimed));
            s.Settle(2,-1,0,false,20,6,21,20,Day.AddDays(1));
            Assert.IsTrue(s.Claim(0,Day.AddDays(1)));
            Assert.IsTrue(s.Claim(1,Day.AddDays(1)));
            Assert.IsFalse(s.Claim(2,Day.AddDays(1)));
        }
        [Test] public void BuyEquipReload()
        {
            string p=Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString());
            try
            {
                var store=new BayStore(p);
                var s=BaySave.Fresh();
                Assert.IsFalse(s.CanPlay(20));
                Assert.IsFalse(s.Equip(Category.Board,1));
                s.coins=20000;
                foreach(Category c in Enum.GetValues(typeof(Category)))
                for(int id=0;id<Catalog.Names[(int)c].Length;id++)
                {
                    int before=s.coins;
                    Assert.IsTrue(s.Equip(c,id));Assert.IsTrue(s.Equip(c,id));
                    Assert.AreEqual(before-Catalog.Price(c,id),s.coins);
                    store.Save(s);s=store.Load();
                    Assert.IsTrue(s.Owns(c,id));Assert.AreEqual(id,s.Selected(c));
                }
                Assert.IsTrue(s.CanPlay(20));Assert.IsFalse(s.CanPlay(21));
                s.Settle(5,20,2,true,100,7,2,3,Day);
                Assert.IsTrue(s.Claim(0,Day));store.Save(s);
                var restored=store.Load();
                Assert.IsTrue(restored.CanPlay(21));
                Assert.IsFalse(restored.Claim(0,Day));
                Assert.IsFalse(restored.Settle(5,20,2,true,100,7,2,3,Day));
            }
            finally{foreach(string ext in new[]{"",".tmp",".bak"}) File.Delete(p+ext);}
        }
        [Test] public void UpgradeV2()
        {
            string p=Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString());
            try
            {
                File.WriteAllText(p,"{\"version\":2,\"record\":811,\"mute\":true,\"unlocked\":5,\"medals\":[1,2,3,1,3]}");
                var s=new BayStore(p).Load();
                Assert.AreEqual((811,true,3,60,6),(s.record,s.mute,s.medals[4],s.medals.Length,s.unlocked));
            }
            finally {File.Delete(p);}
        }
        [Test] public void LeftHandSensitivityAndPause()
        {
            var i=new RideInput{LeftHand=true,Sensitivity=.7f};
            i.Begin(1,new Vector2(700,250),new Rect(0,0,1000,500));
            i.Begin(2,new Vector2(100,250),new Rect(0,0,1000,500));
            i.Move(1,new Vector2(740,250),500);
            var low=i.Consume(); Assert.IsTrue(low.Boost);
            i.Sensitivity=1.3f;i.Move(1,new Vector2(740,250),500);
            Assert.Greater(i.Consume().Stick.x,low.Stick.x);
            i.Clear();var c=i.Consume();
            Assert.IsFalse(c.Boost);Assert.AreEqual(Vector2.zero,c.Stick);
        }
    }
}

namespace OceanRush.Tests
{
    public class ExploreTests
    {
        [TestCase(39,false)][TestCase(40,true)][TestCase(65,true)][TestCase(98,true)][TestCase(99,false)]
        public void BarrelEdges(int z,bool hit)
        {
            Assert.AreEqual(hit,SurfMotion.HitsWall(z,7,0));
            Assert.IsFalse(SurfMotion.HitsWall(z,SurfMotion.Center(z),0));
            Assert.AreEqual(hit,SurfMotion.HitsWall(z,0,8));
        }
        [Test] public void TubeTransit()
        {
            var m=new SurfMotion{Barrels=true};
            for(int j=0;j<250 && m.Distance<110 && !m.Landing.Fallen;j++)
                m.Step(.1f,new RideCommand(Vector2.down,false));
            Assert.AreEqual(1,m.Cleared);
            Assert.IsFalse(m.Landing.Fallen);
            m.Reset();m.Barrels=true;
            for(int j=0;j<80;j++)m.Step(.1f,new RideCommand(new Vector2(1,-1),false));
            Assert.IsTrue(m.Landing.Fallen);
        }
        [Test] public void ShieldIsSingleUse()
        {
            var m=new SurfMotion{Shield=true};
            bool spent=false;
            for(int j=0;j<1200 && !m.Landing.Fallen;j++)
            {
                m.Step(.05f,new RideCommand(m.Flying?Vector2.up:Vector2.zero,true));
                if(!m.Shield && !m.Landing.Fallen)spent=true;
            }
            Assert.IsTrue(spent && m.Landing.Fallen);
        }
        [Test] public void MagnetOnlyExtendsGold()
        {
            var route=new BayRoute{Width=1};
            float x=route.X(1,false)-2.8f;
            Assert.IsFalse(route.Collect(18,x));
            Assert.IsTrue(route.Collect(18,x,true));
            Assert.AreEqual(0,route.Risk);
            Assert.IsFalse(route.Collect(18,x,true));
        }
        [Test] public void ReplayRoundTrip()
        {
            var trace=new GhostRun{seed=88,stage=5,version="4"};
            for(int i=0;i<=1200;i++)trace.frames.Add(new GhostRun.Frame{t=i*.05f,p=Vector3.forward*i*.5f,q=Quaternion.identity});
            var replay=JsonUtility.FromJson<GhostRun>(JsonUtility.ToJson(trace));
            Assert.IsTrue(replay.Compatible(5,88,"4"));
            Assert.IsFalse(replay.Compatible(4,88,"4"));
            Assert.IsFalse(replay.Compatible(5,89,"4"));
            Assert.IsFalse(replay.Compatible(5,88,"3"));
            int cursor=0;
            for(int i=0;i<=3600;i++)Assert.AreEqual(i/6f,replay.At(i/60f,ref cursor).position.z,.001f);
        }
        [Test] public void JournalSurvivesReload()
        {
            string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid().ToString());
            try
            {
                var store=new BayStore(file);
                var s=BaySave.Fresh();s.discoveries=7;s.exploreBest=991;
                store.Save(s);
                var copy=store.Load();
                Assert.AreEqual((7,991,0),(copy.discoveries,copy.exploreBest,copy.record));
            }
            finally {File.Delete(file);File.Delete(file+".bak");}
        }
    }
}
