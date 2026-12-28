using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public sealed class EmulatorFixTests
    {
        [Test]
        public void LobbyAndResultFitLongestBoardBesidePanel()
        {
            foreach(float aspect in new[]{4f/3,16f/9,20f/9})
            for(int i=0;i<80;i++)
            {
                float t=i*.25f;
                var pose=Swell.Board(Vector3.zero,0,t);
                var eye=SurfRide.LobbyBaseEye(pose.position,aspect,0);
                var rot=SurfRide.LobbyBaseRot(eye,SurfRide.LobbyAim(pose.position),aspect);
                var offset=SurfRide.LobbyEye(eye,rot,t);
                foreach(var v in new[]{Vector3.forward*1.47f,Vector3.back*1.47f,Vector3.up*1.9f})
                {
                    var p=Quaternion.Inverse(rot)*(pose.position+pose.rotation*v-offset);
                    float height=2*p.z*Mathf.Tan(21*Mathf.Deg2Rad);
                    Assert.Greater(p.z,2.4f);
                    Assert.That(.5f+p.x/(height*aspect),Is.InRange(.01f,.397f),$"{aspect} at {t}, {v}");
                    Assert.That(.5f+p.y/height,Is.InRange(.03f,.97f));
                }
            }
        }

        [Test]
        public void PassageCameraKeepsBothTipsAbovePause()
        {
            var deck=new Vector3(0,-1,159);
            var eye=deck+new Vector3(0,2.2f,-5);
            var aim=Quaternion.LookRotation(deck+new Vector3(0,1.3f,4)-eye);
            foreach(float pitch in new[]{-32f,0,32f})
            foreach(float fov in new[]{47f,49f,62f})
            {
                var tip=Quaternion.Euler(pitch,15,0)*Vector3.forward*1.47f;
                var look=SurfRide.FrameRideBoard(eye,aim,deck,tip,fov);
                foreach(var end in new[]{deck+tip,deck-tip})
                {
                    var p=Quaternion.Inverse(look)*(end-eye);
                    Assert.Greater(.5f+p.y/(2*p.z*Mathf.Tan(fov*.5f*Mathf.Deg2Rad)),.245f);
                }
                Assert.AreEqual(aim.eulerAngles.y,look.eulerAngles.y,.01f);
            }
        }

        [Test]
        public void ExploreOpeningClearsBothBreaksWithoutSteering()
        {
            foreach(var line in new[]{RideLine.OpenLeft,RideLine.OpenRight})
            foreach(var style in new[]{WaveStyle.Rolling,WaveStyle.Steep,WaveStyle.Twin})
            {
                var m=new SurfMotion{Course=true,ExploreStart=true,Profile=new BreakProfile(style,137,false,0,line)};
                for(int i=0;i<200 && m.Distance<155 && !m.Landing.Fallen;i++)m.Step(.1f,default,LaunchMode.Release);
                Assert.GreaterOrEqual(m.Distance,155,$"{style} {line}");
                Assert.IsFalse(m.SplitIslandAt(108));
                Assert.IsTrue(m.SplitIslandAt(108+Reef.Period));
                Assert.IsFalse(m.Turned);
            }
        }

        [Test]
        public void CareerTurnCountsShortWaterDragAndSurvivesRecentering()
        {
            var stage=BayCatalog.Read()[0];
            var route=new BayRoute();
            var m=new SurfMotion{Profile=new BreakProfile(stage.style,stage.seed)};
            var input=new RideInput();
            input.Begin(1,new Vector2(260,380),new Rect(0,0,2400,1080));
            input.Move(1,new Vector2(263,380),1080);
            m.Step(.1f,input.Consume());
            Assert.AreEqual(0,route.Count("turn",m));
            input.Move(1,new Vector2(400,380),1080);
            m.Step(.1f,input.Consume());
            Assert.Less(m.Lateral,1.2f);
            Assert.AreEqual(1,route.Count("turn",m));
            input.Move(1,new Vector2(120,380),1080);
            m.Step(.1f,input.Consume());
            Assert.AreEqual(0,m.Lateral,.01f);
            input.End(1);
            while(m.Time<stage.seconds && !m.Landing.Fallen)m.Step(.1f,input.Consume());
            Assert.IsFalse(m.Landing.Fallen);
            Assert.AreEqual(stage.goals[0].count,route.Count(stage.goals[0].kind,m));
            m.Reset();
            Assert.AreEqual(0,route.Count("turn",m));
        }

        [Test]
        public void AirSteeringDoesNotCompleteWaterTurn()
        {
            var m=new SurfMotion();
            for(int i=0;i<500 && !m.Flying;i++)m.Step(.02f,default);
            Assert.IsTrue(m.Flying);
            m.Step(.26f,new RideCommand(Vector2.right));
            Assert.Greater(m.Lateral,1.2f);
            Assert.IsFalse(m.Turned);
        }

        [Test]
        public void CleanAndFlipGoalsUseEntireLandedChain()
        {
            var l=new Landing();
            for(int i=0;i<3;i++){l.TakeOff();l.Resolve(10);}
            l.TakeOff(); l.Credit(Trick.Back); l.Credit(Trick.Spin); l.Resolve(20);
            Assert.AreEqual(1,l.Flips);
            Assert.AreEqual(3,l.Clean);
            Assert.AreEqual(2,l.Tricks);
            l.TakeOff(); l.Credit(Trick.Front); l.Resolve(43);
            Assert.AreEqual(1,l.Flips);
            Assert.AreEqual(3,l.Clean);
        }

        [Test]
        public void ResultPreservesLastAngleAcrossFlightAndObstacle()
        {
            var l=new Landing();
            Assert.AreEqual("Son iniş —",RideHud.LastLanding(l,false));
            l.TakeOff(); l.Resolve(12.8f); l.TakeOff();
            Assert.AreEqual("Son iniş 13°",RideHud.LastLanding(l,false));
            l.Crash(FallCause.Rock);
            Assert.AreEqual("Last landing 13°",RideHud.LastLanding(l,true));
            Assert.AreEqual("Kayaya çarptın",RideHud.FallReason(l.Cause,false));
            l=new Landing();
            l.Crash(FallCause.Tube);
            Assert.AreEqual("Tube wall impact",RideHud.FallReason(l.Cause,true));
            Assert.IsNull(l.LastAngle);
            l=new Landing();
            l.TakeOff();l.Resolve(46.27f);
            Assert.AreEqual(FallCause.Angle,l.Cause);
            Assert.AreEqual("46°",RideHud.Angle(l.LastAngle));
            Assert.AreEqual(46.27f,l.Error);
        }

        [Test]
        public void TouchRetryOmitsKeyboardHintInBothLanguages()
        {
            Assert.AreEqual("TEKRAR • DOKUN",RideHud.RetryPrompt(false,true));
            Assert.AreEqual("RETRY • TAP",RideHud.RetryPrompt(true,true));
            StringAssert.EndsWith(" / R",RideHud.RetryPrompt(false,false));
        }
    }
}
