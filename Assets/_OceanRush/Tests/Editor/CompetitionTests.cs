using System;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public sealed class CompetitionTests
    {
        [Test] public void EnglishStreakUsesSingularForOneDay()
        {
            Assert.AreEqual("0 days",SurfRide.StreakDays(0));
            Assert.AreEqual("1 day",SurfRide.StreakDays(1));
            Assert.AreEqual("2 days",SurfRide.StreakDays(2));
        }

        [Test] public void CreditsAcceptMixedLineEndingsAndIncludeKai()
        {
            string text=Resources.Load<TextAsset>("ReefCredits").text.Replace("\r","");
            var entries=SurfRide.CreditEntries(text.Replace("\n\n","\r\n\r\n").Replace(")\n",")\r"));
            Assert.AreEqual(11,entries.Length);
            foreach(var entry in entries)
            {
                Assert.AreEqual(3,entry.Split('\n').Length);
                StringAssert.DoesNotContain("\r",entry);
            }
            StringAssert.Contains("Kai",entries[10]);
            StringAssert.Contains("https://www.meshy.ai/",entries[10]);
            StringAssert.Contains("https://creativecommons.org/licenses/by/4.0/",entries[10]);
            string notices=Resources.Load<TextAsset>("UnityNotices").text;
            StringAssert.Contains("Angus Johnson",notices);
            StringAssert.Contains("NVIDIA CORPORATION",notices);
        }

        [Test] public void WhaleSightLineRejectsWaterAndReef()
        {
            var m=new SurfMotion{Profile=new BreakProfile(WaveStyle.Rolling,0,false,0,RideLine.OpenRight)};
            var eye=new Vector3(0,4,28);
            Assert.IsTrue(SurfRide.WhaleInSight(eye,new Vector3(0,4,45),m));
            Assert.IsFalse(SurfRide.WhaleInSight(eye,new Vector3(0,-6,45),m));
            Assert.IsFalse(SurfRide.WhaleInSight(new Vector3(-10,4,28),new Vector3(-10,4,45),m));
        }

        // Exercise BankRun with isolated files, without booting the scene or changing the player's data.
        [Test] public void BankRunCreditsExtrasAndStreakOnceAndResumesCup()
        {
            string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString("N"));
            var store=new BayStore(path);
            var cups=new ChampionshipStore(path+".cup");
            var root=new GameObject("Competition test");
            root.SetActive(false);
            try
            {
                var ride=root.AddComponent<SurfRide>();
                const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
                void Set(string name,object value)=>typeof(SurfRide).GetField(name,flags).SetValue(ride,value);
                void Bank()=>typeof(SurfRide).GetMethod("BankRun",flags).Invoke(ride,null);
                var save=BaySave.Fresh();
                save.EnableChallenges(DateTime.UtcNow,true);
                save.dailyChallenge.kind=(int)ChallengeKind.Distance;
                save.weeklyChallenge.kind=(int)ChallengeKind.CleanLandings;
                var cup=Championship.Create(45,10,ChampionshipLeague.Bronze,0,3);
                cups.Save(cup);
                Set("store",store);Set("cupStore",cups);Set("profile",save);Set("cup",cup);
                Set("mode",SessionMode.Sprint);Set("selected",-2);Set("cupRoute",cup.Route(0));
                typeof(SurfRide).GetProperty("route").SetValue(ride,new BayRoute{Stars=2});
                var motion=new SurfMotion();
                motion.Reset();
                motion.Step(.5f,default);
                var landing=motion.Landing;
                landing.TakeOff();landing.Resolve(8);
                object boxed=motion;
                typeof(SurfMotion).GetField("landing",flags).SetValue(boxed,landing);
                Set("motion",boxed);
                Set("runId",1L);
                Bank();Bank();
                var persisted=store.Load();
                Assert.Greater(motion.Distance,1);
                Assert.AreEqual((int)motion.Distance,persisted.Progress(0));
                Assert.AreEqual(1,persisted.Progress(1));
                Assert.AreEqual(10,persisted.streak.pending);
                Assert.AreEqual(0,cups.Load().Current,"Leaving mid-stage must allow a retry");
                Set("finished",true);
                for(int i=0;i<cup.Stages;i++)
                {
                    Set("runId",2L+i);Set("cupRoute",cup.Route(i));
                    Assert.AreEqual(cup.Route(i).World,typeof(SurfRide).GetProperty("RideWorld",flags).GetValue(ride));
                    Bank();Bank();
                    Assert.AreEqual(i+1,cups.Load().Current);
                    Assert.AreEqual(ride.Points,cup.Score(i,0));
                }
                persisted=store.Load();
                Assert.AreEqual(0,persisted.world);
                Assert.AreEqual(10,persisted.streak.pending);
                Assert.AreEqual(cup.State.id,persisted.championshipPaid);
                Assert.IsTrue(cups.Load().State.paid);
                Assert.AreEqual((cup.Stages+1)*(4+Math.Min(30,ride.Points/200))+cup.Prize,persisted.coins);
                Assert.AreEqual(0,cups.Load().ClaimPrize(persisted));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
                cups.Clear();
                foreach(string ext in new[]{"",".tmp",".bak"})File.Delete(path+ext);
            }
        }
    }
}
