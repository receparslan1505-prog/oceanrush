using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public sealed class AchievementTests
    {
        static readonly DateTime Day=new DateTime(2026,12,28,12,0,0,DateTimeKind.Utc);
        static AchievementRun Run(long id,int score=500,SessionMode mode=SessionMode.Endless)=>
            new AchievementRun{RunId=id,Mode=mode,World=0,Stage=mode==SessionMode.Career?3:-1,Score=score,Stars=5,Tricks=2,BestCombo=3,Distance=200};

        [Test]
        public void CatalogIdsAreUniqueAndBilingual()
        {
            var ids=new HashSet<string>();
            foreach(var d in AchievementCatalog.All)
            {
                Assert.IsTrue(ids.Add(d.Id),d.Id);
                Assert.Greater(d.Target,0);
                Assert.IsNotEmpty(d.Title(false));Assert.IsNotEmpty(d.Title(true));
                Assert.IsNotEmpty(d.Description(false));Assert.IsNotEmpty(d.Description(true));
                Assert.AreSame(d,AchievementCatalog.Find(d.Id));
            }
            Assert.IsNull(AchievementCatalog.Find("missing"));
        }

        [Test]
        public void FirstRideUnlocksOnce()
        {
            var s=new AchievementService();
            var fresh=s.Record(Run(1),Day);
            Assert.AreEqual(1,fresh.Count);
            Assert.AreEqual("first_ride",fresh[0].Id);
            Assert.IsEmpty(s.Record(Run(1),Day));
            Assert.AreEqual(1,s.Value(AchievementStat.Runs));
            Assert.IsEmpty(s.Record(Run(2),Day));
            Assert.AreEqual(10,s.Value(AchievementStat.Stars));
            Assert.AreEqual(3,s.NextRunId);
        }

        [Test]
        public void PracticeDoesNotCount()
        {
            var s=new AchievementService();
            Assert.IsEmpty(s.Record(Run(1,50000,SessionMode.Practice),Day));
            Assert.AreEqual(0,s.Value(AchievementStat.Runs));
            Assert.IsEmpty(s.BoardKeys());
        }

        [Test]
        public void ExploreStaysOutOfCareerStats()
        {
            var s=new AchievementService();
            var r=Run(1,9000,SessionMode.Explore);r.Distance=600;r.Tubes=1;
            s.Record(r,Day);
            Assert.AreEqual(0,s.Value(AchievementStat.BestScore));
            Assert.AreEqual(0,s.Value(AchievementStat.Stars));
            Assert.IsTrue(s.Status("explore_500").Unlocked);
            Assert.IsTrue(s.Status("tube_1").Unlocked);
            Assert.AreEqual(9000,s.PersonalBest("explore:0"));
        }

        [Test]
        public void ProgressAndSeenFlags()
        {
            var s=new AchievementService();
            var r=Run(1);r.BestCombo=6;
            s.Record(r,Day);
            var st=s.Status("combo_15");
            Assert.IsFalse(st.Unlocked);
            Assert.AreEqual(6,st.Progress);
            Assert.AreEqual(.4f,st.Fraction,.001f);
            Assert.AreEqual(2,s.Unseen().Count);
            Assert.IsTrue(s.MarkSeen("combo_5"));
            Assert.IsFalse(s.MarkSeen("combo_5"));
            Assert.IsTrue(s.Status("combo_5").Seen);
            Assert.Greater(s.Status("combo_5").UnlockedAt,0);
            Assert.AreEqual(AchievementCatalog.All.Length,s.All().Count);
        }

        [Test]
        public void SyncReadsCareerSaveWithoutChangingIt()
        {
            var save=BaySave.Fresh();
            for(int i=0;i<10;i++) save.medals[i]=3;
            save.record=2500;save.bestChain=16;save.ownedWorlds=3;save.discoveries=7;
            string before=JsonUtility.ToJson(save);
            var s=new AchievementService();
            var fresh=s.Sync(save,Day);
            Assert.AreEqual(before,JsonUtility.ToJson(save));
            foreach(var id in new[]{"first_stage","ten_stages","medals_30","worlds_2","combo_15","score_2000","wildlife_3"})
                Assert.IsTrue(s.Status(id).Unlocked,id);
            Assert.IsFalse(s.Status("twenty_stages").Unlocked);
            Assert.Greater(fresh.Count,0);
            Assert.IsEmpty(s.Sync(save,Day));
        }

        [Test]
        public void BoardKeepsTopPersonalRuns()
        {
            var s=new AchievementService();
            int[] scores={100,900,300,700,500,800,50};
            for(int i=0;i<scores.Length;i++) s.Record(Run(i+1,scores[i]),Day.AddMinutes(i));
            var h=s.History("endless:0");
            Assert.AreEqual(OfflineLadder.Keep,h.Count);
            Assert.AreEqual(900,s.PersonalBest("endless:0"));
            for(int i=1;i<h.Count;i++) Assert.GreaterOrEqual(h[i-1].score,h[i].score);
            Assert.AreEqual(0,s.Submit("endless:0",10,99,Day));
            Assert.AreEqual(0,s.PersonalBest("sprint:0"));
        }

        [Test]
        public void RankingMixesOwnRunsWithLabelledTargets()
        {
            var s=new AchievementService();
            s.Record(Run(1,6000),Day);
            var rows=s.Ranking("endless:0");
            Assert.AreEqual(5,rows.Count);
            for(int i=0;i<rows.Count;i++)
            {
                Assert.AreEqual(i+1,rows[i].Rank);
                Assert.AreNotEqual(rows[i].Personal,rows[i].Target);
                if(i>0) Assert.GreaterOrEqual(rows[i-1].Score,rows[i].Score);
            }
            Assert.IsTrue(rows[2].Personal);
            Assert.AreEqual(2,OfflineLadder.Tier("endless:0",6000));
            Assert.AreEqual(0,OfflineLadder.Tier("endless:0",10));
            Assert.AreEqual(4,s.Ranking("sprint:1").Count);
        }

        [Test]
        public void BoardKeysRoundTrip()
        {
            Assert.AreEqual("stage:3",OfflineLadder.Key(SessionMode.Career,0,3));
            Assert.IsTrue(OfflineLadder.TryKey("stage:25",out var m,out int w));
            Assert.AreEqual((SessionMode.Career,1),(m,w));
            Assert.IsTrue(OfflineLadder.TryKey(OfflineLadder.Key(SessionMode.Sprint,2,-2),out m,out w));
            Assert.AreEqual((SessionMode.Sprint,2),(m,w));
            Assert.IsFalse(OfflineLadder.TryKey("practice:0",out _,out _));
            Assert.IsFalse(OfflineLadder.TryKey("junk",out _,out _));
            Assert.Greater(OfflineLadder.Targets(SessionMode.Endless,2)[0],OfflineLadder.Targets(SessionMode.Endless,0)[0]);
        }

        [Test]
        public void StoreRoundTripsAndRecoversFromCorruption()
        {
            string p=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
            try
            {
                var store=new AchievementStore(p);
                var s=store.Load();
                Assert.AreEqual(0,s.UnlockedCount);
                s.Record(Run(1,2500),Day);
                s.MarkSeen("first_ride");
                store.Save(s);
                s.Record(Run(2,3000),Day);
                store.Save(s);
                var back=store.Load();
                Assert.AreEqual(2,back.Value(AchievementStat.Runs));
                Assert.IsTrue(back.Status("first_ride").Seen);
                Assert.AreEqual(3000,back.PersonalBest("endless:0"));
                Assert.IsEmpty(back.Record(Run(2),Day));
                File.WriteAllText(p,"{broken");
                Assert.AreEqual(1,store.Load().Value(AchievementStat.Runs));
            }
            finally{ foreach(var e in new[]{"",".tmp",".bak"}) File.Delete(p+e); }
        }

        [Test]
        public void SanitizeDropsUnknownAndDuplicateData()
        {
            var st=new AchievementState{stats=new[]{-4,7},lastRun=-1};
            st.unlocks.Add(new AchievementUnlock{id="first_ride"});
            st.unlocks.Add(new AchievementUnlock{id="first_ride"});
            st.unlocks.Add(new AchievementUnlock{id="removed"});
            st.boards.Add(new BoardRecord{key="nope"});
            var s=new AchievementService(st);
            Assert.AreEqual(0,s.Value(AchievementStat.Runs));
            Assert.AreEqual(7,s.Value(AchievementStat.Stars));
            Assert.AreEqual(1,s.UnlockedCount);
            Assert.AreEqual(0,s.State.lastRun);
            Assert.IsEmpty(s.State.boards);
        }

        static GhostRun Ghost(int score,int frames=20)
        {
            var g=new GhostRun{seed=88,stage=5,version="4",score=score};
            for(int i=0;i<frames;i++) g.frames.Add(new GhostRun.Frame{t=i*.05f,p=Vector3.forward*i*.5f,q=Quaternion.identity});
            return g;
        }

        [Test]
        public void GhostCursorRecoversFromRewindAndBadIndex()
        {
            var g=Ghost(100);
            int c=0;
            g.At(.8f,ref c);
            Assert.AreEqual(2.5f,g.At(.25f,ref c).position.z,.001f);
            c=500;
            Assert.AreEqual(2.5f,g.At(.25f,ref c).position.z,.001f);
            c=-2;
            Assert.AreEqual(0,g.At(0,ref c).position.z,.001f);
            Assert.AreEqual(.95f,g.Duration,.001f);
            Assert.AreEqual(1.5f,g.Lead(.25f,4f),.001f);
        }

        [Test]
        public void OnlyValidBetterGhostsAreSaved()
        {
            var best=Ghost(100);
            Assert.IsTrue(GhostRun.WorthSaving(Ghost(150),best,5,88,"4"));
            Assert.IsTrue(GhostRun.WorthSaving(Ghost(10),null,5,88,"4"));
            Assert.IsFalse(GhostRun.WorthSaving(Ghost(100),best,5,88,"4"));
            Assert.IsFalse(GhostRun.WorthSaving(Ghost(200,1),best,5,88,"4"));
            var late=Ghost(200);late.frames.RemoveAt(0);
            Assert.IsFalse(GhostRun.WorthSaving(late,best,5,88,"4"));
            Assert.IsFalse(GhostRun.WorthSaving(null,best,5,88,"4"));
        }

        [Test]
        public void SharedRoutesAreStableAndShareable()
        {
            var a=SharedRoute.Daily(Day,1);
            Assert.IsTrue(a.Valid);
            Assert.AreEqual(a,SharedRoute.Daily(Day.AddHours(5),1));
            Assert.AreNotEqual(a.Code,SharedRoute.Daily(Day.AddDays(1),1).Code);
            Assert.AreEqual(SharedRoute.Weekly(Day,0),SharedRoute.Weekly(Day.AddDays(2),0));
            Assert.IsTrue(SharedRoute.TryParse(a.Code.ToLowerInvariant(),out var b));
            Assert.AreEqual(a,b);
            foreach(var bad in new[]{null,"","OR1-9-1-0-0-60","OR1-0-1-7-0-60","OR1-0-1-0-0-5","OR2-0-1-0-0-60","OR1-0--1-0-0-60"})
                Assert.IsFalse(SharedRoute.TryParse(bad,out _),bad);
        }
    }
}
