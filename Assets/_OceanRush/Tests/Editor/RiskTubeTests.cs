using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public sealed class RiskTubeTests
    {
        const float Tick=1f/120f;

        static SurfMotion RideReef(float lane,float until=127f)
        {
            var m=new SurfMotion{Course=true,Profile=new BreakProfile(WaveStyle.Rolling,137,false,0,RideLine.OpenRight)};
            m.Reset();
            m.Course=true;
            for(int i=0;i<3600 && !m.Landing.Fallen && m.Distance<until;i++)
            {
                float target=m.Distance<53?0:m.Distance<140?lane:0;
                float steer=Mathf.Clamp((target-m.Lateral)*1.4f-m.CrossSpeed*.14f,-1,1);
                m.Step(Tick,new RideCommand(new Vector2(steer,0)),LaunchMode.Release);
            }
            return m;
        }

        static float OffLine(float z)=>SurfMotion.Center(z)+1.8f;

        [Test]
        public void DocumentedRiskAndTubeScoresStayFixed()
        {
            Assert.AreEqual(75,SurfMotion.ReefNearScore);
            Assert.AreEqual(.73f,SurfMotion.ReefScrapeKeep);
            Assert.AreEqual(250,WaterSkills.TubeBase);
            Assert.AreEqual(350,WaterSkills.TubeLineBonus);
            Assert.AreEqual(600,WaterSkills.TubeMax);
            Assert.AreEqual(250,TrickBook.Base(SurfaceMove.TubeExit));
            Assert.AreEqual(250,WaterSkills.TubeAward(0,1));
            Assert.AreEqual(425,WaterSkills.TubeAward(.5f,1));
            Assert.AreEqual(600,WaterSkills.TubeAward(1,1));
            Assert.AreEqual(0,WaterSkills.TubeAward(1,0));
        }

        [Test]
        public void CleanNearPassPaysOnce()
        {
            var near=RideReef(3.56f);
            Assert.IsFalse(near.Landing.Fallen);
            Assert.AreEqual(1,near.ReefEvent);
            Assert.AreEqual(SurfMotion.ReefNearScore,near.ReefBonus);
            float held=near.Distance;
            for(int i=0;i<30 && !near.Landing.Fallen;i++)
                near.Step(Tick,default,LaunchMode.Release);
            Assert.AreEqual(SurfMotion.ReefNearScore,near.ReefBonus);
            Assert.Greater(near.Distance,held);
        }

        [Test]
        public void ScrapeDropsSpeedAndPaysNothing()
        {
            var scrape=RideReef(3.07f);
            var clear=RideReef(-5f);
            Assert.IsFalse(scrape.Landing.Fallen);
            Assert.AreEqual(2,scrape.ReefEvent);
            Assert.AreEqual(0,scrape.ReefBonus);
            Assert.Less(scrape.Speed,clear.Speed);
        }

        [Test]
        public void DirectHitFallsWithoutNearScore()
        {
            var hit=RideReef(0,140f);
            Assert.IsTrue(hit.Landing.Fallen);
            Assert.AreEqual(4,hit.ReefEvent);
            Assert.AreEqual(0,hit.ReefBonus);
        }

        [Test]
        public void FarPassPaysNoRiskScore()
        {
            var far=RideReef(-5f);
            Assert.IsFalse(far.Landing.Fallen);
            Assert.AreEqual(0,far.ReefBonus);
            Assert.AreNotEqual(1,far.ReefEvent);
        }

        [Test]
        public void CleanTubeExitPaysBasePlusLineShare()
        {
            var edge=new WaterSkills();
            edge.Tube(.1f,39,40,OffLine(40),false,false);
            edge.Tube(.2f,40,70,OffLine(70),false,false);
            edge.Tube(.1f,98,99,OffLine(99),false,false);
            Assert.AreEqual(1,edge.Cleared);
            Assert.AreEqual(250,edge.ExitBonus);
            Assert.AreEqual(0,edge.IdealSeconds);

            var half=new WaterSkills();
            half.Tube(.1f,39,40,SurfMotion.Center(40),false,false);
            half.Tube(.1f,40,60,SurfMotion.Center(60),false,false);
            half.Tube(.1f,60,80,OffLine(80),false,false);
            half.Tube(.1f,98,99,OffLine(99),false,false);
            Assert.AreEqual(1,half.Cleared);
            Assert.AreEqual(WaterSkills.TubeAward(half.IdealSeconds,half.TubeSeconds),half.ExitBonus);
            Assert.Greater(half.ExitBonus,250);
            Assert.Less(half.ExitBonus,600);

            var full=new WaterSkills();
            full.Tube(.1f,39,40,SurfMotion.Center(40),false,false);
            full.Tube(.1f,97,98,SurfMotion.Center(98),false,false);
            full.Tube(.1f,98,99,0,false,false);
            Assert.AreEqual(600,full.ExitBonus);
            Assert.AreEqual(full.IdealSeconds,full.TubeSeconds);
        }

        [Test]
        public void WallHitAndSecondExitPayNothing()
        {
            var crash=new WaterSkills();
            crash.Tube(.1f,39,40,0,false,false);
            crash.Tube(.1f,40,60,6,false,true);
            crash.Tube(.1f,98,99,0,false,false);
            Assert.AreEqual(0,crash.Cleared);
            Assert.AreEqual(0,crash.ExitBonus);
            Assert.AreEqual(0,crash.Bonus);

            var again=new WaterSkills();
            again.Tube(.1f,39,40,0,false,false);
            again.Tube(.1f,97,98,SurfMotion.Center(98),false,false);
            again.Tube(.1f,98,99,0,false,false);
            Assert.AreEqual(600,again.ExitBonus);
            again.Tube(.1f,97,98,SurfMotion.Center(98),false,false);
            again.Tube(.1f,98,99,0,false,false);
            Assert.AreEqual(1,again.Cleared);
            Assert.AreEqual(600,again.ExitBonus);
        }

        [Test]
        public void RiskAndTubeLeaveLandingFlowChainAndBalanceAlone()
        {
            Assert.AreEqual(Grade.Perfect,Landing.Evaluate(0));
            Assert.AreEqual(40f,Landing.FallLimit);
            Assert.AreEqual(49f,SurfMotion.BalanceWindow);
            Assert.AreEqual(11.27f,SurfMotion.StreakTrialSpeed(0),.02f);
            var landing=new Landing();
            landing.TakeOff();
            landing.Credit(Trick.Spin);
            landing.Credit(Trick.Spin540);
            Assert.AreEqual(1,landing.Chain);
            for(int i=0;i<3;i++){landing.TakeOff();landing.Resolve(6);}
            landing.TakeOff();
            landing.Credit(Trick.Spin);
            landing.Credit(Trick.Spin540);
            Assert.AreEqual(2,landing.Chain);
            Assert.AreEqual(690,landing.Pending);
        }
    }
}
