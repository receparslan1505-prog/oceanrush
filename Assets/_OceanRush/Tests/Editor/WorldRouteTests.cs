using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class WorldRouteTests
    {
        WorldRoutes data;
        BayLevel[] preview;

        [OneTimeSetUp]
        public void ReadPreview()
        {
            data=WorldRoutes.Read();
            preview=data.Preview(BayCatalog.Read());
        }

        [Test]
        public void PreviewPreservesParadiseAndLeavesLiveCatalogAlone()
        {
            var live=BayCatalog.Read();
            Assert.AreEqual(60,live.Length);
            string original=JsonUtility.ToJson(new BayCatalog {levels=live});
            var candidate=data.Preview(live);
            Assert.AreEqual(100,candidate.Length);
            for(int i=0;i<candidate.Length;i++)
                Assert.AreSame(i<20?live[i]:data.worlds[i/20-1].levels[i%20],candidate[i]);
            Assert.AreEqual(original,JsonUtility.ToJson(new BayCatalog {levels=live}));
            Assert.Throws<ArgumentException>(()=>data.Preview(new BayLevel[19]));
            var save=BaySave.Fresh();
            Assert.AreEqual(3,save.version);
            Assert.AreEqual(60,save.medals.Length);
            Assert.AreEqual(3,save.access.Length);
        }

        [Test]
        public void DistinctWorldsHaveBilingualGoalsAndRisingDifficulty()
        {
            var names=new[]{"Sunset Coast","Coral Kingdom","Storm Break","Midnight Abyss"};
            var seeds=new HashSet<int>();
            var titles=new HashSet<string>();
            var english=new HashSet<string>();
            var patterns=new HashSet<string>();
            var targets=new HashSet<string>();
            var palettes=new HashSet<string>();
            var gaps=new HashSet<int>();
            foreach(var set in data.worlds)
            {
                Assert.AreEqual(names[set.id-1],set.name);
                Assert.Throws<ArgumentOutOfRangeException>(()=>set.Gap(-1));
                Assert.Throws<ArgumentOutOfRangeException>(()=>set.Gap(20));
                Assert.IsTrue(gaps.Add(set.firstGap));
                Assert.IsTrue(palettes.Add(set.water+set.sky+set.sun));
                foreach(var color in new[]{set.water,set.sky,set.sun})
                    Assert.IsTrue(ColorUtility.TryParseHtmlString(color,out _),color);
                Assert.That(set.light,Is.InRange(.1f,2f));
                Assert.IsTrue(patterns.Add(string.Join(",",set.levels.Select(l=>l.style))));
                Assert.IsTrue(targets.Add(string.Join(",",set.levels.Select(l=>l.goals[0].kind))));
                var last=new Dictionary<string,int>();
                for(int i=0;i<20;i++)
                {
                    var l=set.levels[i];
                    foreach(string s in new[]{l.title,l.titleEn,l.hint,l.hintEn})
                        Assert.IsFalse(string.IsNullOrWhiteSpace(s));
                    Assert.AreNotEqual(l.hint,l.hintEn);
                    Assert.IsTrue(titles.Add(l.title) && english.Add(l.titleEn));
                    Assert.IsTrue(seeds.Add(l.seed) && l.seed>=0 && l.seed<SharedRoute.SeedRange);
                    Assert.IsTrue(Enum.IsDefined(typeof(WaveStyle),l.style));
                    Assert.AreEqual(3,l.goals.Length);
                    Assert.AreEqual(3,l.goals.Select(g=>g.kind).Distinct().Count());
                    foreach(var g in l.goals)
                    {
                        Assert.Greater(g.count,0);
                        if(last.TryGetValue(g.kind,out int prior)) Assert.GreaterOrEqual(g.count,prior,g.kind);
                        last[g.kind]=g.count;
                    }
                    if(i==0) continue;
                    Assert.Greater(l.seconds,set.levels[i-1].seconds);
                    Assert.Greater(l.width,set.levels[i-1].width);
                    Assert.LessOrEqual(set.Gap(i),set.Gap(i-1));
                    if(i%5==0) Assert.Less(set.Gap(i),set.Gap(i-1));
                }
                Assert.GreaterOrEqual(last.Count,8);
            }
        }

        [Test]
        public void RocksInterceptCrossingsAndLeaveBothStarLinesOpen()
        {
            foreach(var set in data.worlds)
            for(int stage=0;stage<20;stage++)
            {
                var route=set.Route(stage);
                for(int i=1;i*set.Gap(stage)<2000;i++)
                {
                    var rock=set.Obstacle(route,stage,i);
                    var stride=Vector2.up*4;
                    Assert.Less(WorldRouteSet.Clearance(rock,rock-stride,rock+stride),0);
                    foreach(bool risk in new[]{true,false})
                    {
                        var star=new Vector2(route.X((int)rock.y/BayRoute.Gap,risk),rock.y);
                        Assert.Less(Mathf.Abs(star.x),SurfMotion.Limit);
                        Assert.Greater(WorldRouteSet.Clearance(rock,star-stride,star+stride),0);
                    }
                }
            }
        }

        [Test]
        public void RidePreviewToAllThreeGoals([NUnit.Framework.Range(0,99)] int index)
        {
            int world=index/20,stage=index%20;
            var set=world==0?null:data.worlds[world-1];
            var l=preview[index];
            var route=set?.Route(stage)??new BayRoute {Seed=l.seed,Width=l.width};
            var m=new SurfMotion {Profile=set?.Profile(stage)??new BreakProfile(l.style,l.seed)};
            int rockId=1;
            Vector2 rock=set?.Obstacle(route,stage,rockId)??default;
            for(int frame=0;frame<(l.seconds+5)*10 && (m.Time<l.seconds || m.Flying);frame++)
            {
                bool air=m.Flying;
                var before=new Vector2(m.Lateral,m.Distance);
                var command=BayReview.Pilot(m,index);
                if(!air && index!=0)
                {
                    int row=1+Mathf.FloorToInt(m.Distance/BayRoute.Gap);
                    float aim=route.X(row,false);
                    // Commit to the open side before takeoff. Midair steering also rolls the board.
                    if(set!=null)
                    {
                        // Allow two seconds at cruise speed and ten metres to turn on the water.
                        for(int n=rockId;n*set.Gap(stage)-m.Distance<2*SurfMotion.CruiseCap+10;n++)
                        {
                            var obstacle=set.Obstacle(route,stage,n);
                            bool openLeft=route.X((int)obstacle.y/BayRoute.Gap,false)<obstacle.x;
                            aim=openLeft?Mathf.Min(aim,obstacle.x-1.6f):Mathf.Max(aim,obstacle.x+1.6f);
                        }
                    }
                    command=new RideCommand(Vector2.right*Mathf.Clamp((aim-m.Lateral)/.6f,-1,1),command.Boost);
                }
                m.Step(.1f,command);
                if(m.Landing.Fallen) Assert.Fail($"{l.titleEn}: fall at {m.Time:F1}s, {m.Landing.Error:F1}°");
                if(set!=null)
                {
                    var now=new Vector2(m.Lateral,m.Distance);
                    if(WorldRouteSet.Clearance(rock,before,now)<.12f)
                        Assert.Fail($"{l.titleEn}: hit rock {rockId} at {now}, rock {rock}");
                    if(m.Distance>rock.y+3) rock=set.Obstacle(route,stage,++rockId);
                }
                route.Collect(m.Distance,m.Lateral);
                route.Turned|=Mathf.Abs(m.Lateral)>1.2f;
                if(air && !m.Flying)
                {
                    if(m.Landing.Error<20) route.Clean++;
                    if(m.Landing.LandedTrick==Trick.Front || m.Landing.LandedTrick==Trick.Back) route.Flips++;
                }
            }
            Assert.GreaterOrEqual(m.Time,l.seconds);
            Assert.IsFalse(m.Flying);
            if(set!=null) Assert.Greater(rockId,1);
            foreach(var g in l.goals)
                Assert.GreaterOrEqual(route.Count(g.kind,m),g.count,$"{l.titleEn} {g.kind}");
        }
    }
}
