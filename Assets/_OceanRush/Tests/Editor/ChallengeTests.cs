using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class ChallengeTests
    {
        static readonly DateTime Day=new DateTime(2026,12,28,10,0,0,DateTimeKind.Utc);

        static BaySave Enabled(bool extras=false)
        {
            var s=BaySave.Fresh();
            s.EnableChallenges(Day,extras);
            return s;
        }

        static void Force(BaySave s,int id,ChallengeKind kind)
        {
            var def=Challenges.Find(id,kind);
            var slot=new ChallengeSlot{period=id==0?s.day:s.week,kind=(int)kind,target=def.Targets[0],prize=Challenges.PrizeFor(id,def,0)};
            if(id==0) s.dailyChallenge=slot; else s.weeklyChallenge=slot;
        }

        static string Temp()=>Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString());
        static void Drop(string p){ foreach(string ext in new[]{"",".tmp",".bak"}) File.Delete(p+ext); }

        [Test] public void DisabledChallengesKeepFixedGoals()
        {
            var s=BaySave.Fresh();
            s.xp=50000;
            s.Settle(1,0,3,true,600,5,20,10,Day);
            Assert.IsFalse(s.challengesOn);
            for(int i=0;i<3;i++)
            {
                Assert.AreEqual(BaySave.Target(i),s.GoalTarget(i));
                Assert.AreEqual(BaySave.Prize(i),s.GoalPrize(i));
                Assert.IsTrue(s.Challenge(i).Legacy);
            }
            int before=s.coins;
            Assert.IsTrue(s.Claim(0,Day));
            Assert.AreEqual(before+40,s.coins);
        }

        [Test] public void ChallengeTablesGrowWithProgress()
        {
            foreach(int id in new[]{0,1})
            {
                var kinds=new HashSet<ChallengeKind>();
                foreach(var d in Challenges.Pool(id))
                {
                    Assert.IsTrue(kinds.Add(d.Kind));
                    Assert.AreEqual(Challenges.Tiers,d.Targets.Length);
                    Assert.IsNotEmpty(d.Title(false));Assert.IsNotEmpty(d.Title(true));
                    for(int t=0;t<Challenges.Tiers;t++)
                    {
                        Assert.Greater(d.Targets[t],0);
                        int prize=Challenges.PrizeFor(id,d,t);
                        Assert.AreEqual(0,prize%5);
                        Assert.That(prize,id==0?Is.InRange(35,80):Is.InRange(140,270));
                        if(t>0)
                        {
                            Assert.GreaterOrEqual(d.Targets[t],d.Targets[t-1]);
                            Assert.Greater(prize,Challenges.PrizeFor(id,d,t-1));
                        }
                    }
                }
            }
            Assert.AreEqual(BaySave.Target(0),Challenges.Find(0,ChallengeKind.Stars).Targets[0]);
            Assert.AreEqual(BaySave.Target(1),Challenges.Find(1,ChallengeKind.Tricks).Targets[0]);
            Assert.LessOrEqual(Challenges.Find(1,ChallengeKind.ActiveDays).Targets[3],7);
        }

        [Test] public void TierFollowsStagesAndXp()
        {
            var s=BaySave.Fresh();
            Assert.AreEqual(0,Challenges.Tier(s));
            for(int i=0;i<5;i++) s.medals[i]=1;
            Assert.AreEqual(1,Challenges.Tier(s));
            for(int i=0;i<15;i++) s.medals[i]=1;
            Assert.AreEqual(2,Challenges.Tier(s));
            s.xp=8000;
            Assert.AreEqual(3,Challenges.Tier(s));
        }

        [Test] public void RotationNeverRepeatsBackToBack()
        {
            foreach(bool extras in new[]{false,true})
            foreach(int id in new[]{0,1})
            {
                int n=Array.FindAll(Challenges.Pool(id),d=>extras || !d.Extra).Length;
                var seen=new HashSet<ChallengeKind>();
                ChallengeDef last=null;
                for(int p=0;p<n*40;p++)
                {
                    var d=Challenges.Pick(id,p,extras);
                    Assert.AreSame(d,Challenges.Pick(id,p,extras));
                    Assert.IsTrue(extras || !d.Extra);
                    Assert.AreNotSame(last,d);
                    last=d;
                    seen.Add(d.Kind);
                    if(p%n==n-1){ Assert.AreEqual(n,seen.Count); seen.Clear(); }
                }
            }
        }

        [Test] public void GoalIsFrozenForThePeriod()
        {
            var s=Enabled();
            var first=s.Challenge(0);
            s.xp=9000;
            s.Calendar(Day.AddHours(5));
            var again=s.Challenge(0);
            Assert.AreEqual((first.Kind,first.Target,first.Prize,0),(again.Kind,again.Target,again.Prize,again.Tier));
            s.Calendar(Day.AddDays(1));
            Assert.AreEqual(3,s.Challenge(0).Tier);
            Assert.AreEqual(0,s.Challenge(1).Tier);
            s.Calendar(Day.AddDays(7));
            Assert.AreEqual(3,s.Challenge(1).Tier);
        }

        [Test] public void SettleFeedsEachChallengeKind()
        {
            var cases=new (ChallengeKind kind,int expected)[]
            {
                (ChallengeKind.Stars,4),(ChallengeKind.Tricks,3),(ChallengeKind.Combo,2),
                (ChallengeKind.BestScore,500),(ChallengeKind.Runs,1),(ChallengeKind.Clears,1)
            };
            foreach(var c in cases)
            {
                var s=Enabled();
                Force(s,0,c.kind);
                s.Settle(1,0,1,true,500,4,3,2,Day);
                Assert.AreEqual(c.expected,s.Progress(0),c.kind.ToString());
                s.Settle(1,0,1,true,500,4,3,2,Day);
                Assert.AreEqual(c.expected,s.Progress(0),"duplicate run");
            }
            var w=Enabled();
            Force(w,1,ChallengeKind.TotalScore);
            w.Settle(1,-1,0,false,400,0,0,0,Day);
            w.Settle(2,-1,0,false,300,0,0,0,Day);
            Assert.AreEqual(700,w.Progress(1));
        }

        [Test] public void EmptyRunsAndFailedStagesDoNotCount()
        {
            var s=Enabled();
            Force(s,0,ChallengeKind.Runs);
            Force(s,1,ChallengeKind.Clears);
            s.Settle(1,-1,0,false,0,0,0,0,Day);
            Assert.AreEqual(0,s.Progress(0));
            s.Settle(2,0,0,false,100,1,0,0,Day);
            s.Settle(3,-1,0,true,100,1,0,0,Day);
            Assert.AreEqual(0,s.Progress(1));
        }

        [Test] public void ActiveDaysCountOncePerDay()
        {
            var s=Enabled();
            Force(s,1,ChallengeKind.ActiveDays);
            s.Settle(1,-1,0,false,100,1,0,0,Day);
            s.Settle(2,-1,0,false,100,1,0,0,Day.AddHours(2));
            s.Settle(3,-1,0,false,100,1,0,0,Day.AddDays(1));
            Assert.AreEqual(2,s.Progress(1));
            s.Settle(4,-1,0,false,100,1,0,0,Day.AddDays(2));
            int before=s.coins;
            Assert.IsTrue(s.Challenge(1).Ready);
            Assert.IsTrue(s.Claim(1,Day.AddDays(2)));
            Assert.AreEqual(before+s.GoalPrize(1),s.coins);
            Assert.IsFalse(s.Claim(1,Day.AddDays(2)));
            s.Calendar(Day.AddDays(7));
            Assert.AreEqual(0,s.Progress(1));
            Assert.IsFalse(s.Challenge(1).Claimed);
        }

        [Test] public void ClaimUsesScaledTargetAndPrize()
        {
            var s=BaySave.Fresh();
            s.xp=8000;
            s.EnableChallenges(Day);
            var c=s.Challenge(0);
            Assert.AreEqual(3,c.Tier);
            s.dailyChallenge.progress=c.Target-1;
            Assert.IsFalse(s.Claim(0,Day));
            s.dailyChallenge.progress=c.Target;
            Assert.IsTrue(s.Claim(0,Day));
            Assert.AreEqual(c.Prize,s.coins);
            s.bestChain=10;
            Assert.IsTrue(s.Claim(2,Day));
            Assert.AreEqual(c.Prize+BaySave.Prize(2),s.coins);
        }

        [Test] public void ExtrasAreOptionalAndCountedOnce()
        {
            var s=Enabled(true);
            Force(s,0,ChallengeKind.Distance);
            Force(s,1,ChallengeKind.CleanLandings);
            s.Settle(1,-1,0,false,100,1,0,0,Day);
            Assert.IsTrue(s.TrackChallengeExtras(1,250,4));
            Assert.IsFalse(s.TrackChallengeExtras(1,250,4));
            Assert.IsFalse(s.TrackChallengeExtras(9,250,4));
            Assert.AreEqual((250,4),(s.Progress(0),s.Progress(1)));
            s.EnableChallenges(Day,false);
            Assert.IsTrue(s.challengeExtras);
        }

        [Test] public void OldSaveKeepsItsRunningGoals()
        {
            string p=Temp();
            try
            {
                int d=SharedRoute.DayIndex(Day),w=(d+3)/7;
                var medals=string.Join(",",new int[60]);
                File.WriteAllText(p,$"{{\"version\":3,\"record\":900,\"unlocked\":1,\"medals\":[{medals}],\"access\":[1,1,1],\"coins\":70,\"xp\":3000,\"day\":{d},\"week\":{w},\"todayStars\":5,\"weekTricks\":12,\"claimed\":0}}");
                var store=new BayStore(p);
                var s=store.Load();
                Assert.AreEqual((900,70,5,12,false),(s.record,s.coins,s.todayStars,s.weekTricks,s.challengesOn));
                s.EnableChallenges(Day);
                Assert.IsTrue(s.Challenge(0).Legacy);
                Assert.AreEqual((5,40),(s.GoalTarget(0),s.GoalPrize(0)));
                Assert.AreEqual((12,20),(s.Progress(1),s.GoalTarget(1)));
                Assert.IsTrue(s.Claim(0,Day));
                store.Save(s);
                s=store.Load();
                Assert.IsTrue(s.challengesOn);
                Assert.IsTrue(s.Challenge(0).Claimed);
                s.Calendar(Day.AddDays(1));
                Assert.IsFalse(s.Challenge(0).Legacy);
                Assert.AreEqual(2,s.Challenge(0).Tier);
                Assert.IsTrue(s.Challenge(1).Legacy);
            }
            finally { Drop(p); }
        }

        [Test] public void ChallengeProgressSurvivesReloadAndRepairsBadData()
        {
            string p=Temp();
            try
            {
                var store=new BayStore(p);
                var s=Enabled();
                Force(s,0,ChallengeKind.Stars);
                s.Settle(1,-1,0,false,100,3,0,0,Day);
                store.Save(s);
                s=store.Load();
                Assert.AreEqual((ChallengeKind.Stars,3),(s.Challenge(0).Kind,s.Progress(0)));
                s.dailyChallenge.kind=99;
                s.weeklyChallenge=null;
                Assert.Greater(s.GoalTarget(0),0);
                Assert.Greater(s.GoalPrize(1),0);
                Assert.IsTrue(s.ChallengeRoute(0).Valid);
                Assert.AreEqual(SharedRoute.Daily(Day,0),s.ChallengeRoute(0));
                Assert.AreEqual(SharedRoute.Weekly(Day,0),s.ChallengeRoute(1));
            }
            finally { Drop(p); }
        }
    }
}
