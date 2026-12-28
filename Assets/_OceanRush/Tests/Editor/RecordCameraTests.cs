using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public sealed class RecordCameraTests
    {
        static readonly Rect Area=new Rect(0,0,1000,500);

        [Test]
        public void RecordBreakLeavesRideControlOpen()
        {
            Assert.IsTrue(SurfRide.RecordBreakKeepsRide);
            Assert.IsTrue(SurfRide.RideControlOpen(false,false,false,false));
            Assert.IsTrue(SurfRide.RecordBreakUpdates(false,false,120,80,true,false));
            Assert.IsTrue(SurfRide.RecordBreakUpdates(false,false,120,80,false,true));
            Assert.IsFalse(SurfRide.FinishCameraActive(false,false,true,false));
            Assert.IsFalse(SurfRide.FinishCameraActive(false,false,true,true));
        }

        [Test]
        public void FinishPauseLobbyAndFallStillCloseControl()
        {
            Assert.IsFalse(SurfRide.RideControlOpen(true,false,false,false));
            Assert.IsFalse(SurfRide.RideControlOpen(false,true,false,false));
            Assert.IsFalse(SurfRide.RideControlOpen(false,false,true,false));
            Assert.IsFalse(SurfRide.RideControlOpen(false,false,false,true));
            Assert.IsTrue(SurfRide.FinishCameraActive(true,false,true,false));
            Assert.IsFalse(SurfRide.FinishCameraActive(true,true,true,false));
            Assert.IsFalse(SurfRide.FinishCameraActive(true,false,false,false));
            Assert.IsFalse(SurfRide.FinishCameraActive(true,false,true,true));
        }

        [Test]
        public void ExplorePracticeAndTiedScoreDoNotCountAsRecordBreak()
        {
            Assert.IsFalse(SurfRide.RecordBreakUpdates(true,false,200,10,true,true));
            Assert.IsFalse(SurfRide.RecordBreakUpdates(false,true,200,10,true,true));
            Assert.IsFalse(SurfRide.RecordBreakUpdates(false,false,80,80,true,false));
            Assert.IsFalse(SurfRide.RecordBreakUpdates(false,false,120,80,false,false));
        }

        [Test]
        public void SteerBoostAndTrickStayLiveAfterARecordBeat()
        {
            Assert.IsTrue(SurfRide.RecordBreakUpdates(false,false,90,40,true,false));
            Assert.IsTrue(SurfRide.RideControlOpen(false,false,false,false));

            var input=new RideInput();
            input.Begin(1,new Vector2(200,250),Area);
            input.Move(1,new Vector2(320,250),Area.height);
            input.Begin(2,new Vector2(800,250),Area);
            var held=input.Consume();
            Assert.Greater(held.Stick.x,.4f);
            Assert.IsTrue(held.Boost);

            input.Move(2,new Vector2(920,250),Area.height);
            var spin=input.Consume();
            Assert.IsTrue(spin.Spin);

            var ride=new SurfMotion();
            ride.Reset();
            float x=ride.Lateral;
            for(int i=0;i<24;i++) ride.Step(1f/120f,new RideCommand(new Vector2(held.Stick.x,0),held.Boost),LaunchMode.Release);
            Assert.Greater(ride.Lateral,x);
            Assert.Greater(ride.Speed,9);
            Assert.IsFalse(ride.Landing.Fallen);
        }

        [Test]
        public void GhostPaceAndRecordSaveStaySeparate()
        {
            Assert.IsTrue(SurfRide.PaceRiderVisible(true,false));
            Assert.IsFalse(SurfRide.PaceRiderVisible(true,true));
            Assert.IsFalse(SurfRide.PaceRiderVisible(false,false));

            var trace=new GhostRun{seed=88,stage=5,version="4"};
            for(int i=0;i<=20;i++)
                trace.frames.Add(new GhostRun.Frame{t=i*.05f,p=Vector3.forward*i*.5f,q=Quaternion.identity});
            Assert.IsTrue(trace.Compatible(5,88,"4"));
            int cursor=0;
            Assert.AreEqual(2.5f,trace.At(.25f,ref cursor).position.z,.001f);

            var save=BaySave.Fresh();
            save.record=40;
            Assert.IsTrue(SurfRide.RecordBreakUpdates(false,false,90,save.record,true,false));
            save.record=90;
            Assert.AreEqual(90,save.record);
            Assert.IsFalse(save.Finish(-1,0,false,70));
            Assert.AreEqual(90,save.record);
        }

        [Test]
        public void RecordCameraLeavesLandingFlowChainBalanceRiskAndRepeatAlone()
        {
            Assert.AreEqual(Grade.Perfect,Landing.Evaluate(0));
            Assert.AreEqual(40f,Landing.FallLimit);
            Assert.AreEqual(49f,SurfMotion.BalanceWindow);
            Assert.AreEqual(11.27f,SurfMotion.StreakTrialSpeed(0),.02f);
            Assert.AreEqual(75,SurfMotion.ReefNearScore);
            Assert.AreEqual(250,WaterSkills.TubeBase);
            Assert.AreEqual(4,Landing.RepeatCap);
            Assert.AreEqual(150,Landing.RepeatAward(Trick.Front,Trick.Front,1));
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
