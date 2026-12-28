using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class DailyStreakTests
    {
        static readonly DateTime Day=new DateTime(2026,12,28,9,0,0,DateTimeKind.Utc);

        [Test] public void ConsecutiveDaysBuildTheStreak()
        {
            var s=BaySave.Fresh();
            Assert.AreEqual(StreakResult.Started,DailyStreak.CheckIn(s,Day));
            Assert.AreEqual(StreakResult.AlreadyToday,DailyStreak.CheckIn(s,Day.AddHours(3)));
            Assert.AreEqual(StreakResult.Continued,DailyStreak.CheckIn(s,Day.AddDays(1)));
            Assert.AreEqual(StreakResult.Continued,DailyStreak.CheckIn(s,Day.AddDays(2)));
            var st=DailyStreak.Status(s,Day.AddDays(2));
            Assert.AreEqual((3,3,true,3),(st.Count,st.Best,st.PlayedToday,st.CycleDay));
            Assert.AreEqual(10+15+20,st.Pending);
            Assert.AreEqual(25,st.NextReward);
        }

        [Test] public void RewardsGrowAndStayCapped()
        {
            for(int d=2;d<=7;d++) Assert.Greater(DailyStreak.Reward(d),DailyStreak.Reward(d-1));
            Assert.AreEqual(15,DailyStreak.Reward(8));
            Assert.AreEqual(DailyStreak.Reward(29),DailyStreak.Reward(701));
            Assert.AreEqual(0,DailyStreak.Reward(0));
            CollectionAssert.AreEqual(DailyStreak.Rewards,DailyStreak.Cycle(4));
            Assert.AreEqual(15,DailyStreak.Cycle(9)[0]);
        }

        [Test] public void ClaimPaysBankedRewardsOnce()
        {
            var s=BaySave.Fresh();
            Assert.AreEqual(0,DailyStreak.Claim(s,Day));
            DailyStreak.CheckIn(s,Day);
            DailyStreak.CheckIn(s,Day.AddDays(1));
            Assert.AreEqual(0,s.coins);
            Assert.AreEqual(25,DailyStreak.Claim(s,Day.AddDays(1)));
            Assert.AreEqual(0,DailyStreak.Claim(s,Day.AddDays(1)));
            Assert.AreEqual(25,s.coins);
        }

        [Test] public void OneMissedDayIsForgiven()
        {
            var s=BaySave.Fresh();
            DailyStreak.CheckIn(s,Day);
            DailyStreak.CheckIn(s,Day.AddDays(1));
            Assert.IsTrue(DailyStreak.Status(s,Day.AddDays(3)).Alive);
            Assert.AreEqual(StreakResult.GraceUsed,DailyStreak.CheckIn(s,Day.AddDays(3)));
            var st=DailyStreak.Status(s,Day.AddDays(3));
            Assert.AreEqual(3,st.Count);
            Assert.IsFalse(st.GraceReady);
            Assert.IsFalse(DailyStreak.Status(s,Day.AddDays(5)).Alive);
            Assert.AreEqual(StreakResult.Reset,DailyStreak.CheckIn(s,Day.AddDays(5)));
            st=DailyStreak.Status(s,Day.AddDays(5));
            Assert.AreEqual((1,3,true),(st.Count,st.Best,st.GraceReady));
        }

        [Test] public void GraceReturnsAfterSteadyPlay()
        {
            var s=BaySave.Fresh();
            DailyStreak.CheckIn(s,Day);
            DailyStreak.CheckIn(s,Day.AddDays(2));
            for(int i=1;i<DailyStreak.GraceRecharge;i++)
            {
                DailyStreak.CheckIn(s,Day.AddDays(2+i));
                Assert.IsFalse(DailyStreak.Status(s,Day.AddDays(2+i)).GraceReady);
            }
            var last=Day.AddDays(2+DailyStreak.GraceRecharge);
            DailyStreak.CheckIn(s,last);
            Assert.IsTrue(DailyStreak.Status(s,last).GraceReady);
            Assert.AreEqual(StreakResult.GraceUsed,DailyStreak.CheckIn(s,last.AddDays(2)));
        }

        [Test] public void LongerBreaksResetTheStreak()
        {
            var s=BaySave.Fresh();
            DailyStreak.CheckIn(s,Day);
            DailyStreak.CheckIn(s,Day.AddDays(1));
            var st=DailyStreak.Status(s,Day.AddDays(4));
            Assert.AreEqual((0,false,10),(st.Count,st.Alive,st.NextReward));
            Assert.AreEqual(StreakResult.Reset,DailyStreak.CheckIn(s,Day.AddDays(4)));
            Assert.AreEqual(35,s.streak.pending);
        }

        [Test] public void ClockRollbackPaysNothing()
        {
            var s=BaySave.Fresh();
            DailyStreak.CheckIn(s,Day);
            DailyStreak.CheckIn(s,Day.AddDays(1));
            Assert.AreEqual(StreakResult.ClockRollback,DailyStreak.CheckIn(s,Day));
            Assert.AreEqual(StreakResult.ClockRollback,DailyStreak.CheckIn(s,Day.AddDays(1).AddHours(-1)));
            Assert.AreEqual(0,DailyStreak.Claim(s,Day));
            Assert.IsTrue(DailyStreak.Status(s,Day).ClockRollback);
            Assert.AreEqual((2,25,0),(s.streak.count,s.streak.pending,s.coins));
            Assert.AreEqual(StreakResult.AlreadyToday,DailyStreak.CheckIn(s,Day.AddDays(1).AddMinutes(-2)));
            Assert.AreEqual(StreakResult.AlreadyToday,DailyStreak.CheckIn(s,Day.AddDays(1)));
            Assert.AreEqual(StreakResult.Continued,DailyStreak.CheckIn(s,Day.AddDays(2)));
        }

        [Test] public void StreakSurvivesReloadAndOldSaves()
        {
            string p=Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString());
            try
            {
                File.WriteAllText(p,"{\"version\":2,\"record\":811,\"unlocked\":5,\"medals\":[1,2,3,1,3]}");
                var store=new BayStore(p);
                var s=store.Load();
                Assert.AreEqual(811,s.record);
                Assert.AreEqual(0,DailyStreak.Status(s,Day).Count);
                DailyStreak.CheckIn(s,Day);
                store.Save(s);
                s=store.Load();
                Assert.AreEqual(StreakResult.ClockRollback,DailyStreak.CheckIn(s,Day.AddDays(-1)));
                Assert.AreEqual(StreakResult.Continued,DailyStreak.CheckIn(s,Day.AddDays(1)));
                s.streak.pending=-5;s.streak.count=-1;
                Assert.AreEqual(0,DailyStreak.Status(s,Day.AddDays(1)).Pending);
            }
            finally { foreach(string ext in new[]{"",".tmp",".bak"}) File.Delete(p+ext); }
        }
    }
}
