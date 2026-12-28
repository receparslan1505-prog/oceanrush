using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public sealed class ComboMeetTests
    {
        const float Tick=1f/120f;

        static Landing ComboRide(int landings)
        {
            var l=new Landing();
            for(int i=0;i<landings;i++)
            {
                l.TakeOff();
                l.Resolve(6);
            }
            return l;
        }

        static SurfMotion LiveRide(int want)
        {
            var m=new SurfMotion();
            m.Reset();
            var held=new RideCommand(Vector2.zero,true);
            for(int i=0;i<24000 && !m.Landing.Fallen && m.Landing.Combo<want;i++)
                m.Step(Tick,held);
            return m;
        }

        [Test]
        public void DocumentedComboAndWhaleGatesStayFixed()
        {
            Assert.AreEqual(3,SurfRide.DolphinComboFirst);
            Assert.AreEqual(10,SurfRide.DolphinComboSecond);
            Assert.AreEqual(15,SurfRide.DolphinComboThird);
            Assert.AreEqual(180f,SurfRide.WhaleMeetStart);
            Assert.AreEqual(62f,SurfRide.WhaleMeetSpan);
            Assert.AreEqual(485f,SurfRide.OrcaMeetStart);
            Assert.AreEqual(760f,SurfRide.EncounterPeriod);
            Assert.AreEqual(3,SurfRide.DolphinNeed(0));
            Assert.AreEqual(10,SurfRide.DolphinNeed(1));
            Assert.AreEqual(15,SurfRide.DolphinNeed(2));
        }

        [Test]
        public void DolphinsOpenBelowAtAndAboveEachComboGate()
        {
            for(int i=0;i<3;i++)
            {
                int need=SurfRide.DolphinNeed(i);
                Assert.IsFalse(SurfRide.DolphinCalled(need-1,i));
                Assert.IsTrue(SurfRide.DolphinCalled(need,i));
                Assert.IsTrue(SurfRide.DolphinCalled(need+1,i));
            }
            Assert.IsFalse(SurfRide.DolphinCalled(2,0));
            Assert.IsTrue(SurfRide.DolphinCalled(3,0));
            Assert.IsFalse(SurfRide.DolphinCalled(9,1));
            Assert.IsTrue(SurfRide.DolphinCalled(10,1));
            Assert.IsFalse(SurfRide.DolphinCalled(14,2));
            Assert.IsTrue(SurfRide.DolphinCalled(15,2));
        }

        [Test]
        public void LandingComboCrossesTheDocumentedGates()
        {
            Assert.AreEqual(2,ComboRide(2).Combo);
            Assert.IsFalse(SurfRide.DolphinCalled(ComboRide(2).Combo,0));
            Assert.AreEqual(3,ComboRide(3).Combo);
            Assert.IsTrue(SurfRide.DolphinCalled(ComboRide(3).Combo,0));
            Assert.IsFalse(SurfRide.DolphinCalled(ComboRide(9).Combo,1));
            Assert.IsTrue(SurfRide.DolphinCalled(ComboRide(10).Combo,1));
            Assert.IsFalse(SurfRide.DolphinCalled(ComboRide(14).Combo,2));
            Assert.IsTrue(SurfRide.DolphinCalled(ComboRide(15).Combo,2));
            var fall=ComboRide(15);
            fall.TakeOff();
            fall.Resolve(41);
            Assert.AreEqual(0,fall.Combo);
            Assert.IsFalse(SurfRide.DolphinCalled(fall.Combo,0));
        }

        [Test]
        public void LiveRideReachesDolphinComboGates()
        {
            var first=LiveRide(3);
            Assert.IsFalse(first.Landing.Fallen);
            Assert.GreaterOrEqual(first.Landing.Combo,3);
            Assert.IsTrue(SurfRide.DolphinCalled(first.Landing.Combo,0));
            var extra=LiveRide(15);
            Assert.IsFalse(extra.Landing.Fallen);
            Assert.GreaterOrEqual(extra.Landing.Combo,15);
            Assert.IsTrue(SurfRide.DolphinCalled(extra.Landing.Combo,1));
            Assert.IsTrue(SurfRide.DolphinCalled(extra.Landing.Combo,2));
        }

        [Test]
        public void WhaleMeetUsesDistanceBelowAtAndAbove()
        {
            Assert.IsFalse(SurfRide.MeetOpen(179f,0));
            Assert.IsTrue(SurfRide.MeetOpen(180f,0));
            Assert.IsTrue(SurfRide.MeetOpen(241.9f,0));
            Assert.IsFalse(SurfRide.MeetOpen(242f,0));
            Assert.IsFalse(SurfRide.MeetOpen(484f,1));
            Assert.IsTrue(SurfRide.MeetOpen(485f,1));
            Assert.IsTrue(SurfRide.MeetOpen(546.9f,1));
            Assert.IsFalse(SurfRide.MeetOpen(547f,1));
            Assert.IsTrue(SurfRide.MeetOpen(180f+760f,0));
            Assert.IsFalse(SurfRide.DolphinCalled(0,0));
        }

        [Test]
        public void DolphinsStayOffTheLandingLane()
        {
            for(int i=0;i<3;i++)
            {
                Assert.IsTrue(SurfRide.DolphinClearsLane(i));
                Assert.Greater(Mathf.Abs(SurfRide.DolphinSide(i))-SurfRide.DolphinSway,
                    SurfRide.DolphinRadius+SurfRide.LanePad);
            }
        }

        [Test]
        public void ComboMeetLeavesLandingFlowChainBalanceRiskRepeatAndRecordAlone()
        {
            Assert.AreEqual(Grade.Perfect,Landing.Evaluate(0));
            Assert.AreEqual(40f,Landing.FallLimit);
            Assert.AreEqual(49f,SurfMotion.BalanceWindow);
            Assert.AreEqual(11.27f,SurfMotion.StreakTrialSpeed(0),.02f);
            Assert.AreEqual(75,SurfMotion.ReefNearScore);
            Assert.AreEqual(250,WaterSkills.TubeBase);
            Assert.AreEqual(4,Landing.RepeatCap);
            Assert.IsTrue(SurfRide.RecordBreakKeepsRide);
            Assert.IsTrue(SurfRide.RideControlOpen(false,false,false,false));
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
