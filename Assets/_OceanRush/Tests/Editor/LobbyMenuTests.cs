using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public sealed class LobbyMenuTests
    {
        [Test]
        public void MainMenuKeepsTheEightLobbyActions()
        {
            Assert.AreEqual(8,SurfRide.LobbyActionCount);
            Assert.AreEqual("Kariyer",SurfRide.LobbyAction(0,false));
            Assert.AreEqual("Sonsuz",SurfRide.LobbyAction(1,false));
            Assert.AreEqual("60 sn yarış",SurfRide.LobbyAction(2,false));
            Assert.AreEqual("Serbest",SurfRide.LobbyAction(3,false));
            Assert.AreEqual("Keşif",SurfRide.LobbyAction(4,false));
            Assert.AreEqual("Mağaza",SurfRide.LobbyAction(5,false));
            Assert.AreEqual("Görevler",SurfRide.LobbyAction(6,false));
            Assert.AreEqual("Ayarlar",SurfRide.LobbyAction(7,false));
            Assert.AreEqual("Career",SurfRide.LobbyAction(0,true));
            Assert.AreEqual("Endless",SurfRide.LobbyAction(1,true));
            Assert.AreEqual("60s sprint",SurfRide.LobbyAction(2,true));
            Assert.AreEqual("Practice",SurfRide.LobbyAction(3,true));
            Assert.AreEqual("Explore",SurfRide.LobbyAction(4,true));
            Assert.AreEqual("Shop",SurfRide.LobbyAction(5,true));
            Assert.AreEqual("Quests",SurfRide.LobbyAction(6,true));
            Assert.AreEqual("Settings",SurfRide.LobbyAction(7,true));
        }

        [Test]
        public void LobbyWaterAndRiderMoveWhileRideStaysClosed()
        {
            Assert.IsTrue(SurfRide.LobbySceneMoves(true));
            Assert.IsFalse(SurfRide.LobbySceneMoves(false));
            Assert.IsTrue(SurfRide.LobbyKeepsRideClosed);
            Assert.IsFalse(SurfRide.RideControlOpen(true,false,false,false));
            Assert.IsTrue(SurfRide.RideControlOpen(false,false,false,false));
            float t0=0,t1=SurfRide.LobbyClock(t0,.5f);
            Assert.Greater(t1,t0);
            Assert.AreEqual(t1,SurfRide.LobbyClock(t1,0));
            float h0=Swell.Surface(0,8,t0);
            float h1=Swell.Surface(0,8,t1);
            Assert.AreNotEqual(h0,h1);
            var board0=Swell.Board(new Vector3(0,0,8),0,t0);
            var board1=Swell.Board(new Vector3(0,0,8),0,t1);
            Assert.AreNotEqual(board0.position.y,board1.position.y);
            Assert.AreNotEqual(SurfRide.LobbySway(t0),SurfRide.LobbySway(t1));
        }

        [Test]
        public void LobbyCameraStaysNearBaseAfterManyIdleSteps()
        {
            var deck=new Vector3(.2f,1.1f,8f);
            const float aspect=16f/9f;
            var aim=SurfRide.LobbyAim(deck);
            var baseEye=SurfRide.LobbyBaseEye(deck,aspect,0);
            var baseRot=SurfRide.LobbyBaseRot(baseEye,aim,aspect);
            float t=0;
            var eye=baseEye;
            var drifted=baseEye;
            for(int i=0;i<600;i++)
            {
                t=SurfRide.LobbyClock(t,1f/60f);
                eye=SurfRide.LobbyEye(baseEye,baseRot,t);
                var sway=SurfRide.LobbySway(t);
                drifted+=baseRot*Vector3.right*sway.x+baseRot*Vector3.up*sway.y;
                Assert.LessOrEqual(Vector3.Distance(eye,baseEye),SurfRide.LobbySwayLimit);
            }
            Assert.Greater(t,9f);
            Assert.LessOrEqual(Vector3.Distance(eye,baseEye),SurfRide.LobbySwayLimit);
            Assert.Greater(Vector3.Distance(drifted,baseEye),1f);
            var later=SurfRide.LobbyEye(baseEye,baseRot,t+.8f);
            Assert.AreNotEqual(eye,later);
            Assert.LessOrEqual(Vector3.Distance(later,baseEye),SurfRide.LobbySwayLimit);
        }

        [Test]
        public void LobbySubpageCameraStaysNearBaseAfterManyIdleSteps()
        {
            var deck=new Vector3(.2f,1.1f,8f);
            var board=deck+new Vector3(0,2.15f,0);
            const float aspect=16f/9f;
            foreach(bool preview in new[]{false,true})
            {
                var aim=SurfRide.LobbyPageAim(preview,deck,board);
                var baseEye=SurfRide.LobbyPageBaseEye(preview,deck,board,aspect,0);
                var baseRot=SurfRide.LobbyBaseRot(baseEye,aim,aspect);
                float t=0;
                var eye=baseEye;
                var live=baseEye;
                for(int i=0;i<600;i++)
                {
                    t=SurfRide.LobbyClock(t,1f/60f);
                    eye=SurfRide.LobbyPageEye(preview,deck,board,aspect,0,t);
                    live=SurfRide.LobbyEye(live,baseRot,t);
                    Assert.LessOrEqual(Vector3.Distance(eye,baseEye),SurfRide.LobbySwayLimit);
                }
                Assert.Greater(t,9f);
                Assert.LessOrEqual(Vector3.Distance(eye,baseEye),SurfRide.LobbySwayLimit);
                Assert.Greater(Vector3.Distance(live,baseEye),1f);
                var later=SurfRide.LobbyPageEye(preview,deck,board,aspect,0,t+.8f);
                Assert.AreNotEqual(eye,later);
                Assert.LessOrEqual(Vector3.Distance(later,baseEye),SurfRide.LobbySwayLimit);
            }
        }

        [Test]
        public void RideStartAndHomeKeepTheirOwnGates()
        {
            Assert.IsFalse(SurfRide.RideControlOpen(true,false,false,false));
            Assert.IsTrue(SurfRide.RideControlOpen(false,false,false,false));
            Assert.IsFalse(SurfRide.FinishCameraActive(true,true,true,false));
            Assert.IsTrue(SurfRide.FinishCameraActive(true,false,true,false));
            Assert.IsFalse(SurfRide.LobbySceneMoves(false));
        }

        [Test]
        public void LeftHandLanguageAndSettingsStaySeparate()
        {
            Assert.IsTrue(TrickBook.LeftHandSwapsPads(true));
            Assert.IsFalse(TrickBook.LeftHandSwapsPads(false));
            Assert.AreEqual(.75f,TrickBook.SteerSide(true));
            Assert.AreEqual(.25f,TrickBook.SkillSide(true));
            Assert.AreEqual(.25f,TrickBook.SteerSide(false));
            Assert.AreEqual(.75f,TrickBook.SkillSide(false));
            var save=BaySave.Fresh();
            Assert.IsFalse(save.english);
            Assert.IsFalse(save.leftHand);
            save.english=true;
            save.leftHand=true;
            save.perfectLandingSlow=true;
            save.reducedMotion=true;
            Assert.AreEqual("Career",SurfRide.LobbyAction(0,save.english));
            Assert.AreEqual("Ayarlar",SurfRide.LobbyAction(7,false));
            Assert.IsTrue(save.leftHand);
            Assert.IsTrue(save.perfectLandingSlow);
            Assert.IsTrue(save.reducedMotion);
        }

        [Test]
        public void LobbyMenuLeavesLandingFlowChainBalanceRiskRepeatRecordAndComboAlone()
        {
            Assert.AreEqual(Grade.Perfect,Landing.Evaluate(0));
            Assert.AreEqual(40f,Landing.FallLimit);
            Assert.AreEqual(49f,SurfMotion.BalanceWindow);
            Assert.AreEqual(11.27f,SurfMotion.StreakTrialSpeed(0),.02f);
            Assert.AreEqual(75,SurfMotion.ReefNearScore);
            Assert.AreEqual(250,WaterSkills.TubeBase);
            Assert.AreEqual(4,Landing.RepeatCap);
            Assert.IsTrue(SurfRide.RecordBreakKeepsRide);
            Assert.AreEqual(3,SurfRide.DolphinComboFirst);
            Assert.AreEqual(10,SurfRide.DolphinComboSecond);
            Assert.AreEqual(15,SurfRide.DolphinComboThird);
            Assert.AreEqual(180f,SurfRide.WhaleMeetStart);
            Assert.IsTrue(SurfRide.DolphinCalled(3,0));
            Assert.IsFalse(SurfRide.DolphinCalled(2,0));
            Assert.IsTrue(SurfRide.MeetOpen(180f,0));
            Assert.IsFalse(SurfRide.MeetOpen(179f,0));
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
