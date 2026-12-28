using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class BadgeBoardTests
    {
        static readonly DateTime Day=new DateTime(2026,12,28,12,0,0,DateTimeKind.Utc);
        static AchievementRun Run(long id,int score=500,SessionMode mode=SessionMode.Endless)=>
            new AchievementRun{RunId=id,Mode=mode,World=0,Stage=mode==SessionMode.Career?3:-1,Score=score,Stars=5,Tricks=2,BestCombo=3,Distance=200};

        [Test]
        public void RowsSortFreshThenOpenThenLockedByProgressAndPaginate()
        {
            var s=new AchievementService();
            var first=Run(1);first.BestCombo=6;
            s.Record(first,Day);
            Assert.IsTrue(s.MarkSeen("first_ride"));
            var board=new BadgeBoard(s,false);
            Assert.AreEqual(s.UnlockedCount,board.UnlockedCount);
            Assert.AreEqual(AchievementCatalog.All.Length,board.All.Count);
            Assert.AreEqual(BadgeFlag.Fresh,board.All[0].Flag);
            Assert.AreEqual("combo_5",board.All[0].Id);
            Assert.AreEqual("Akış",board.All[0].Title);
            int firstLocked=-1;
            var seen=new HashSet<BadgeFlag>();
            BadgeFlag last=BadgeFlag.Fresh;
            for(int i=0;i<board.All.Count;i++)
            {
                var row=board.All[i];
                seen.Add(row.Flag);
                Assert.GreaterOrEqual(row.Flag,last);
                last=row.Flag;
                if(row.Flag==BadgeFlag.Locked && firstLocked<0) firstLocked=i;
                if(row.Flag==BadgeFlag.Open) Assert.AreEqual("first_ride",row.Id);
            }
            Assert.IsTrue(seen.Contains(BadgeFlag.Fresh) && seen.Contains(BadgeFlag.Open) && seen.Contains(BadgeFlag.Locked));
            for(int i=firstLocked+1;i<board.All.Count;i++)
                Assert.GreaterOrEqual(board.All[i-1].Fraction,board.All[i].Fraction);
            var en=new BadgeBoard(s,true);
            Assert.AreEqual("In the flow",en.All[0].Title);
            Assert.AreNotEqual(board.All[0].Detail,en.All[0].Detail);
            Assert.AreEqual(BadgeBoard.PageSize,board.Visible.Count);
            Assert.Greater(board.PageCount,1);
            Assert.IsTrue(board.NextPage());
            Assert.AreEqual(1,board.Page);
            while(board.NextPage()) {}
            Assert.IsFalse(board.NextPage());
            Assert.IsTrue(board.PrevPage());
        }

        [Test]
        public void FromRideUsesNextRunIdAndSurfMotionFields()
        {
            var s=new AchievementService();
            s.Record(Run(1,900),Day);
            var motion=new SurfMotion();
            var route=new BayRoute{Width=1.8f,Seed=0,World=0};
            route.Collect(BayRoute.Gap,route.X(1,false));
            var run=BadgeBoard.FromRide(s,motion,route,SessionMode.Career,0,4);
            Assert.AreEqual(s.NextRunId,run.RunId);
            Assert.AreEqual(2,run.RunId);
            Assert.AreEqual(SessionMode.Career,run.Mode);
            Assert.AreEqual(4,run.Stage);
            Assert.AreEqual(route.Points(motion),run.Score);
            Assert.AreEqual(route.Stars,run.Stars);
            Assert.AreEqual(motion.Landing.Tricks,run.Tricks);
            Assert.AreEqual(motion.Landing.BestCombo,run.BestCombo);
            Assert.AreEqual((int)motion.Distance,run.Distance);
            Assert.AreEqual(motion.Landing.Clean,run.CleanLandings);
            Assert.AreEqual(motion.Landing.Perfects,run.PerfectLandings);
            Assert.AreEqual(motion.Landing.Flips,run.Flips);
            Assert.AreEqual(motion.Cleared,run.Tubes);
            s.Record(run,Day);
            Assert.AreEqual(3,s.NextRunId);
            Assert.AreEqual(2,s.Value(AchievementStat.Runs));
        }

        [Test]
        public void RecordsListPersonalBestsFromOfflineLadder()
        {
            var s=new AchievementService();
            s.Record(Run(1,6000),Day);
            s.Record(Run(2,1200,SessionMode.Career),Day);
            var board=new BadgeBoard(s,false);
            Assert.GreaterOrEqual(board.Records.Count,2);
            bool endless=false,stage=false;
            foreach(var sheet in board.Records)
            {
                if(sheet.Key=="endless:0")
                {
                    endless=true;
                    Assert.AreEqual(6000,sheet.Best);
                    Assert.Greater(sheet.Rows.Count,0);
                }
                if(sheet.Key=="stage:3")
                {
                    stage=true;
                    Assert.AreEqual(1200,sheet.Best);
                }
            }
            Assert.IsTrue(endless && stage);
        }
    }
}
