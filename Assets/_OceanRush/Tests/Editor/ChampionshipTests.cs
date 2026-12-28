using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class ChampionshipTests
    {
        static Championship Cup(int seed=42,ChampionshipLeague league=ChampionshipLeague.Bronze)=>Championship.Create(7,seed,league,1,7);

        static GhostRun Ghost(Championship c,int stage,int score)
        {
            var g=new GhostRun{stage=Championship.GhostStage(stage),seed=c.Route(stage).Seed,version="t",score=score};
            for(int i=0;i<3;i++) g.frames.Add(new GhostRun.Frame{t=i,p=Vector3.forward*i,q=Quaternion.identity});
            return g;
        }

        static void PlayAll(Championship c,int score)
        {
            while(!c.Finished) Assert.IsTrue(c.Submit(c.Current,score));
        }

        [Test] public void CupHasDistinctStagesAndRivals()
        {
            var c=Cup();
            Assert.AreEqual(Championship.StageCount,c.Stages);
            var routes=Enumerable.Range(0,c.Stages).Select(c.Route).ToArray();
            Assert.IsTrue(routes.All(r=>r.Valid && r.Seconds==Championship.StageSeconds));
            Assert.AreEqual(routes.Length,routes.Distinct().Count());
            Assert.AreEqual(3,routes.Select(r=>r.World).Distinct().Count());
            var riders=Enumerable.Range(0,Championship.Entrants).Select(c.Rider).ToArray();
            Assert.AreEqual(1,riders[0]);
            Assert.AreEqual(riders.Length,riders.Distinct().Count());
            for(int i=0;i<c.Stages;i++)
            for(int e=1;e<Championship.Entrants;e++) Assert.Greater(c.Score(i,e),0);
        }

        [Test] public void SameSeedBuildsTheSameCup()
        {
            Assert.AreEqual(JsonUtility.ToJson(Cup().State),JsonUtility.ToJson(Cup().State));
            Assert.AreNotEqual(JsonUtility.ToJson(Cup(1).State),JsonUtility.ToJson(Cup(2).State));
        }

        [Test] public void CupUsesOwnedWorldsAndLeague()
        {
            var s=BaySave.Fresh();
            var when=new DateTime(2026,12,28,0,0,0,DateTimeKind.Utc);
            var c=Championship.For(s,when);
            Assert.AreEqual(ChampionshipLeague.Bronze,c.League);
            for(int i=0;i<c.Stages;i++) Assert.AreEqual(0,c.Route(i).World);
            s.xp=1000;Assert.AreEqual(ChampionshipLeague.Silver,Championship.LeagueFor(s));
            s.xp=9000;Assert.AreEqual(ChampionshipLeague.Gold,Championship.LeagueFor(s));
            Assert.Greater(Championship.RivalScore(5,ChampionshipLeague.Gold,0,1),Championship.RivalScore(5,ChampionshipLeague.Bronze,0,1));
            Assert.AreEqual(0,Championship.Create(1,1,ChampionshipLeague.Bronze,0,0).Route(2).World);
        }

        [Test] public void StagesArePlayedInOrderOnce()
        {
            var c=Cup();
            Assert.IsFalse(c.Submit(1,100));
            Assert.IsFalse(c.Submit(0,-1));
            Assert.AreEqual(0,c.StagePoints(0,1));
            Assert.IsTrue(c.Submit(0,100));
            Assert.IsFalse(c.Submit(0,9999));
            Assert.AreEqual(100,c.Score(0,0));
            PlayAll(c,100);
            Assert.IsFalse(c.Submit(c.Stages,100));
        }

        [Test] public void PointsAccumulateAcrossStages()
        {
            var c=Cup();
            for(int i=0;i<c.Stages;i++)
            {
                var sc=c.State.stages[i].scores;
                for(int e=1;e<Championship.Entrants;e++) sc[e]=1000*e;
                c.Submit(i,i%2==0?4500:3500);
            }
            var table=c.Standings();
            Assert.AreEqual(Championship.Entrants,table.Count);
            var me=table.Single(r=>r.Player);
            Assert.AreEqual((34,2,16000),(me.Points,me.Wins,me.Score));
            Assert.AreEqual(1,c.PlayerRank);
            c.State.stages[0].scores[0]=4100;
            table=c.Standings();
            Assert.AreEqual(4,table[0].Entrant);
            Assert.AreEqual(34,table[0].Points);
            Assert.AreEqual(2,c.PlayerRank);
            CollectionAssert.AreEqual(new[]{1,2,3,4,5},table.Select(r=>r.Rank));
        }

        [Test] public void TiedScoresShareAPlace()
        {
            var c=Cup();
            var sc=c.State.stages[0].scores;
            for(int e=1;e<Championship.Entrants;e++) sc[e]=100*e;
            c.Submit(0,400);
            Assert.AreEqual(1,c.Place(0,0));
            Assert.AreEqual(1,c.Place(0,4));
            Assert.AreEqual(3,c.Place(0,3));
            Assert.AreEqual(1,c.PlayerRank);
        }

        [Test] public void GhostCanStandInForARival()
        {
            var c=Cup();
            var g=Ghost(c,0,4321);
            Assert.IsTrue(c.AcceptsGhost(0,g,"t"));
            Assert.IsFalse(c.AcceptsGhost(0,g,"other"));
            Assert.IsFalse(c.AcceptsGhost(1,g,"t"));
            Assert.IsFalse(c.UseGhostRival(0,0,g,"t"));
            Assert.IsTrue(c.UseGhostRival(0,2,g,"t"));
            Assert.AreEqual(4321,c.Score(0,2));
            c.Submit(0,10);
            Assert.IsFalse(c.UseGhostRival(0,2,g,"t"));
            Assert.GreaterOrEqual(Championship.GhostStage(0),60);
        }

        [Test] public void PrizeIsPaidOnceAfterTheFinal()
        {
            var s=BaySave.Fresh();
            var c=Cup();
            Assert.AreEqual(0,c.ClaimPrize(s));
            PlayAll(c,1000000);
            Assert.AreEqual(1,c.PlayerRank);
            var stale=Championship.Restore(JsonUtility.FromJson<ChampionshipState>(JsonUtility.ToJson(c.State)));
            Assert.AreEqual(150,c.ClaimPrize(s));
            Assert.AreEqual(0,c.ClaimPrize(s));
            Assert.AreEqual(0,stale.ClaimPrize(s));
            Assert.AreEqual(150,s.coins);
            var last=Cup(3,ChampionshipLeague.Gold);
            PlayAll(last,0);
            Assert.AreEqual(Championship.Entrants,last.PlayerRank);
            Assert.AreEqual(30,last.Prize);
        }

        [Test] public void StoreRoundTripsAndRejectsBrokenCups()
        {
            string p=Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString());
            var store=new ChampionshipStore(p);
            try
            {
                Assert.IsNull(store.Load());
                var c=Cup();
                c.Submit(0,1234);
                store.Save(c);
                c.Submit(1,2345);
                store.Save(c);
                var back=store.Load();
                Assert.AreEqual(2,back.Current);
                Assert.AreEqual(2345,back.Score(1,0));
                File.WriteAllText(p,"{broken");
                Assert.AreEqual(1,store.Load().Current);
                store.Clear();
                Assert.IsNull(store.Load());
            }
            finally { store.Clear(); }
            var bad=Cup().State;
            bad.current=2;
            Assert.IsNull(Championship.Restore(bad));
            bad=Cup().State;
            bad.stages[0].route="nope";
            Assert.IsNull(Championship.Restore(bad));
            bad=Cup().State;
            bad.rivals[0]=bad.rider;
            Assert.IsNull(Championship.Restore(bad));
        }
    }
}
