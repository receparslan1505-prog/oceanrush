using System;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class TeachingTests
    {
        static Pose Sample(float z,float yaw=0) => new Pose(Vector3.forward*z,Quaternion.Euler(0,yaw,0));

        [Test]
        public void ReplayBlocksLiveStepsAndSettlementEvenOnTheLastFrame()
        {
            var root=new GameObject("Replay guard");
            root.SetActive(false);
            try
            {
                var ride=root.AddComponent<SurfRide>();
                const System.Reflection.BindingFlags flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
                var profile=BaySave.Fresh();
                typeof(SurfRide).GetField("profile",flags).SetValue(ride,profile);
                var copy=new GameObject("Replay board").transform;
                copy.SetParent(root.transform,false);
                typeof(SurfRide).GetField("replayDeck",flags).SetValue(ride,copy);
                var before=JsonUtility.ToJson(profile);
                ride.Advance(.2f,default);
                typeof(SurfRide).GetMethod("BankRun",flags).Invoke(ride,null);
                Assert.AreEqual(0,ride.Motion.Time);
                Assert.AreEqual(before,JsonUtility.ToJson(profile));
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }

        [Test]
        public void ReplayRetainsTheFlipAndTouchdownFromSurfMotion()
        {
            var buffer=new ReplayBuffer();
            var m=new SurfMotion();
            double invertedTime=0;
            Pose inverted=default,pose=default;
            for(int frame=0;frame<200 && m.Landing.Landings==0;frame++)
            {
                m.Step(.1f,BayReview.Pilot(m,2));
                var center=new Vector3(m.Lateral,m.FlightY,m.Distance);
                pose=m.Flying?new Pose(center,m.AirRotation):
                    Swell.Board(center,m.Steering,(float)m.Time,1,m.Profile);
                Assert.IsTrue(buffer.Record(m.Time,pose));
                if(m.Flying && Vector3.Dot(pose.rotation*Vector3.up,Vector3.up)<-.9f)
                {
                    invertedTime=m.Time;
                    inverted=pose;
                }
            }
            Assert.AreEqual(Trick.Front,m.Landing.LandedTrick);
            double start=m.Time-buffer.Duration;
            Assert.Greater(invertedTime,start);
            Assert.IsTrue(buffer.Begin(out _));
            Assert.IsTrue(buffer.Advance(invertedTime-start,out var flip));
            Assert.Less(Vector3.Distance(inverted.position,flip.position),.001f);
            Assert.Less(Quaternion.Angle(inverted.rotation,flip.rotation),.1f);
            Assert.IsTrue(buffer.Advance(buffer.Duration,out var landing));
            Assert.AreEqual(pose,landing);
            Assert.IsFalse(buffer.Playing);
        }

        [Test]
        public void ReplayWrapsAndInterpolatesAcrossTheSeam()
        {
            var buffer=new ReplayBuffer(10,3);
            for(int i=0;i<7;i++) Assert.IsTrue(buffer.Record(i,Sample(i,i==6?10:350)));
            Assert.AreEqual(3,buffer.Count);
            Assert.AreEqual(2,buffer.Duration);
            Assert.IsTrue(buffer.Begin(out var first));
            Assert.AreEqual(4,first.position.z);
            Assert.IsFalse(buffer.Record(7,Sample(7)));
            Assert.IsTrue(buffer.Advance(1.5,out var halfway));
            Assert.AreEqual(5.5f,halfway.position.z);
            Assert.Less(Quaternion.Angle(Quaternion.identity,halfway.rotation),.1f);
            Assert.IsTrue(buffer.Advance(10,out var end));
            Assert.AreEqual(6,end.position.z);
            Assert.IsFalse(buffer.Playing);
            Assert.IsFalse(buffer.Advance(.1,out _));
            Assert.IsTrue(buffer.Begin(out var again));
            Assert.AreEqual(first.position,again.position);
            buffer.Stop();
            Assert.IsTrue(buffer.Record(7,Sample(7)));
        }

        [Test]
        public void ReplayExpiresByTimeAndClearsBetweenRides()
        {
            var buffer=new ReplayBuffer();
            Assert.IsFalse(buffer.Begin(out _));
            buffer.Record(1,Sample(0));
            Assert.IsFalse(buffer.Begin(out _));
            buffer.Record(2,Sample(1));
            buffer.Record(2.25,Sample(3));
            buffer.Record(6,Sample(9));
            Assert.AreEqual(3,buffer.Count);
            Assert.AreEqual(4,buffer.Duration);
            Assert.IsTrue(buffer.Begin(out var start));
            Assert.AreEqual(1,start.position.z);
            Assert.IsTrue(buffer.Advance(.125,out var between));
            Assert.AreEqual(2,between.position.z);
            buffer.Clear();
            Assert.IsFalse(buffer.Playing);
            Assert.Zero(buffer.Count);
            Assert.Zero(buffer.Duration);
            Assert.IsTrue(buffer.Record(0,Sample(1)));
            buffer.Record(5,Sample(2));
            Assert.AreEqual(1,buffer.Count);
            Assert.IsFalse(buffer.Begin(out _));
        }

        [Test]
        public void ReplayRejectsInvalidSamplesWithoutMovingTheClock()
        {
            Assert.Throws<ArgumentOutOfRangeException>(()=>new ReplayBuffer(double.NaN));
            Assert.Throws<ArgumentOutOfRangeException>(()=>new ReplayBuffer(1,1));
            var buffer=new ReplayBuffer();
            buffer.Record(1,Sample(1));
            foreach(double time in new[]{double.NaN,double.PositiveInfinity,-1,.5,1})
                Assert.IsFalse(buffer.Record(time,Sample(1)));
            Assert.IsFalse(buffer.Record(2,default));
            Assert.IsFalse(buffer.Record(2,Sample(float.NaN)));
            Assert.IsFalse(buffer.Record(2,new Pose(Vector3.zero,new Quaternion(1,2,3,4))));
            Assert.IsTrue(buffer.Record(2,Sample(2)));
            Assert.AreEqual(2,buffer.Count);
            Assert.IsTrue(buffer.Begin(out _));
            Assert.IsFalse(buffer.Advance(double.NaN,out _));
            Assert.IsFalse(buffer.Advance(-1,out _));
            Assert.IsTrue(buffer.Advance(.25,out var pose));
            Assert.AreEqual(1.25f,pose.position.z);
        }

        static SurfMotion TrainingRide(RideLine line) => new SurfMotion
        {
            Profile=new BreakProfile(WaveStyle.Rolling,137,false,0,line),Course=true
        };

        static void Ride(TutorialFlow flow,ref SurfMotion m,RideCommand command)
        {
            var before=m;
            m.Step(1f/60,command,LaunchMode.Release);
            flow.Observe(before,m);
        }

        static void CheckPrompt(TutorialFlow flow,SurfMotion m)
        {
            string tr=flow.Prompt(false,m),en=flow.Prompt(true,m);
            Assert.IsNotEmpty(tr);
            Assert.IsNotEmpty(en);
            Assert.AreNotEqual(tr,en);
        }

        [TestCase(RideLine.OpenRight)]
        [TestCase(RideLine.OpenLeft)]
        public void TeachBothBreaksWithActualRideCommands(RideLine line)
        {
            var flow=new TutorialFlow();
            var m=TrainingRide(line);
            float side=m.Profile.Side;
            CheckPrompt(flow,m);
            for(int i=0;i<144;i++)
                Ride(flow,ref m,new RideCommand(Vector2.right*side*(i<72?1:-1)));
            Assert.AreEqual(TutorialStep.CatchWave,flow.Step);
            CheckPrompt(flow,m);
            for(int i=0;i<450 && m.Catches==0;i++) Ride(flow,ref m,default);
            Assert.AreEqual(TutorialStep.Turn,flow.Step,$"z={m.Distance}, x={m.Lateral}");
            CheckPrompt(flow,m);
            for(int i=0;i<180 && flow.Step==TutorialStep.Turn;i++)
            {
                float steer=m.Lateral*side>3?-1:1;
                Ride(flow,ref m,new RideCommand(new Vector2(steer*side,-.3f)));
            }
            Assert.AreEqual(TutorialStep.Nitro,flow.Step,$"z={m.Distance}, x={m.Lateral}");
            CheckPrompt(flow,m);
            Assert.Zero(m.Reserve);
            Ride(flow,ref m,new RideCommand(Vector2.zero,nitro:true));
            Assert.Zero(m.Activations);
            Assert.AreEqual(TutorialStep.Nitro,flow.Step);
            StringAssert.Contains("kapsül",flow.Prompt(false,m));
            StringAssert.Contains("capsule",flow.Prompt(true,m));
            for(int i=0;i<360 && m.Reserve==0;i++)
            {
                int pickup=Mathf.Max(0,Mathf.CeilToInt((m.Distance-16.2f)/SurfMotion.Interval));
                float steer=(m.PickupX(pickup)-m.Lateral)*1.4f-m.CrossSpeed*.14f;
                Ride(flow,ref m,new RideCommand(new Vector2(steer,0)));
            }
            Assert.Greater(m.Reserve,0,$"z={m.Distance}, x={m.Lateral}");
            Assert.AreEqual(TutorialStep.Nitro,flow.Step);
            CheckPrompt(flow,m);
            StringAssert.Contains("NITRO",flow.Prompt(false,m));
            Ride(flow,ref m,new RideCommand(Vector2.zero,nitro:true));
            Assert.IsFalse(m.Landing.Fallen);
            Assert.AreEqual(1,m.Activations);
            Assert.Less(m.Time,60);
            Assert.AreEqual(TutorialStep.Completed,flow.Step);
            Debug.Log($"Tutorial {line}: {m.Time:F2}s, catches={m.Catches}, capsules={m.Capsules}");
            flow.Skip();
            Assert.AreEqual(TutorialStep.Completed,flow.Step);
            Assert.IsEmpty(flow.Prompt(true,m));
        }

        [Test]
        public void IdleBoostAndEarlyNitroCannotSkipLessons()
        {
            var flow=new TutorialFlow();
            var m=TrainingRide(RideLine.OpenRight);
            m.Charge();
            Ride(flow,ref m,new RideCommand(Vector2.zero,boost:true,nitro:true));
            Assert.AreEqual(1,m.Activations);
            for(int i=0;i<30;i++) Ride(flow,ref m,default);
            Assert.AreEqual(TutorialStep.LeaveWave,flow.Step);
            Ride(flow,ref m,new RideCommand(Vector2.right));
            Assert.AreEqual(TutorialStep.CatchWave,flow.Step);
            flow.Observe(m,m);
            Assert.AreEqual(TutorialStep.CatchWave,flow.Step);
            flow.Skip();
            Assert.IsFalse(flow.Active);
            for(int i=0;i<60;i++) Ride(flow,ref m,default);
            Assert.AreEqual(TutorialStep.Skipped,flow.Step);
            Assert.IsEmpty(flow.Prompt(false,m));
            Assert.AreEqual("Atla",TutorialFlow.SkipLabel(false));
            Assert.AreEqual("Skip",TutorialFlow.SkipLabel(true));
        }

        [Test]
        public void FirstMinuteExpiresWithoutGrantingSuccess()
        {
            var flow=new TutorialFlow();
            var m=TrainingRide(RideLine.OpenLeft);
            // Isolate the clock from reef impacts.
            m.Course=false;
            var start=m;
            m.Step(59.9f,default,LaunchMode.Release);
            flow.Observe(start,m);
            Assert.IsTrue(flow.Active);
            var before=m;
            m.Step(.2f,default,LaunchMode.Release);
            flow.Observe(before,m);
            Assert.AreEqual(TutorialStep.Expired,flow.Step);
            Assert.IsFalse(flow.Active);
            Assert.IsEmpty(flow.Prompt(true,m));
            flow.Skip();
            Assert.AreEqual(TutorialStep.Expired,flow.Step);
        }
    }
}
