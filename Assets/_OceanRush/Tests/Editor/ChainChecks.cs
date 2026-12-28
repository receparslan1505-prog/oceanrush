using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public sealed class ChainChecks
    {
        const float Tick=1f/120f;
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static readonly FieldInfo LandingField=typeof(SurfMotion).GetField("landing",Private);
        static readonly Rect Area=new Rect(0,0,1000,500);

        static SurfMotion Jump(int clean=0)
        {
            var m=new SurfMotion();
            if(clean>0)
            {
                object boxed=m;
                var landing=(Landing)LandingField.GetValue(boxed);
                for(int i=0;i<clean;i++){landing.TakeOff();landing.Resolve(6);}
                LandingField.SetValue(boxed,landing);
                m=(SurfMotion)boxed;
            }
            for(int i=0;i<1200 && !m.Flying;i++) m.Step(Tick,default);
            Assert.IsTrue(m.Flying);
            return m;
        }

        static void Spin(ref SurfMotion m,int sign)=>
            m.Step(.52f,new RideCommand(Vector2.zero,spin:true,spinSign:sign));

        static void Flip(ref SurfMotion m,int sign)=>
            m.Step(.61f,new RideCommand(Vector2.zero,flip:sign));

        static void Grab(ref SurfMotion m,bool heel)=>
            m.Step(.40f,new RideCommand(Vector2.zero,grab:true,heel:heel));

        [Test]
        public void AirChainCreditsSpinFlipAndGrabOnce()
        {
            var spin=Jump(6);
            Assert.AreEqual(3,spin.Landing.Capacity);
            Spin(ref spin,1);
            Assert.IsTrue(spin.Flying);
            Assert.AreEqual(Trick.Spin,spin.Landing.PendingTrick);
            Assert.AreEqual(350,spin.Landing.Pending);
            Spin(ref spin,1);
            Assert.IsTrue(spin.Flying);
            Assert.AreEqual(Trick.Spin540,spin.Landing.PendingTrick);
            Assert.AreEqual(690,spin.Landing.Pending);
            Grab(ref spin,false);
            Assert.IsTrue(spin.Flying);
            Assert.AreEqual(Trick.Grab,spin.Landing.PendingTrick);
            Assert.AreEqual(3,spin.Landing.Chain);
            Assert.AreEqual(870,spin.Landing.Pending);
            Grab(ref spin,false);
            Assert.AreEqual(3,spin.Landing.Chain);

            var reverse=Jump(6);
            Spin(ref reverse,-1);
            Assert.AreEqual(Trick.Reverse,reverse.Landing.PendingTrick);
            Assert.AreEqual(380,reverse.Landing.Pending);
            Spin(ref reverse,-1);
            Assert.AreEqual(Trick.Spin540,reverse.Landing.PendingTrick);
            Grab(ref reverse,true);
            Assert.AreEqual(Trick.Heel,reverse.Landing.PendingTrick);
            Assert.AreEqual(3,reverse.Landing.Chain);
            Assert.AreEqual(940,reverse.Landing.Pending);

            var flips=Jump(6);
            Flip(ref flips,1);
            Assert.IsTrue(flips.Flying);
            Assert.AreEqual(Trick.Front,flips.Landing.PendingTrick);
            Flip(ref flips,-1);
            Assert.IsTrue(flips.Flying);
            Assert.AreEqual(Trick.Back,flips.Landing.PendingTrick);
            Assert.AreEqual(2,flips.Landing.Chain);
            Assert.AreEqual(700,flips.Landing.Pending);
            Flip(ref flips,1);
            Assert.AreEqual(2,flips.Landing.Chain);

            var afterFlip=Jump(6);
            Flip(ref afterFlip,1);
            Grab(ref afterFlip,false);
            Assert.IsTrue(afterFlip.Flying);
            Assert.AreEqual(Trick.Grab,afterFlip.Landing.PendingTrick);
            Assert.AreEqual(2,afterFlip.Landing.Chain);

            var scored=new Landing();
            for(int i=0;i<6;i++){scored.TakeOff();scored.Resolve(6);}
            scored.TakeOff();
            scored.Credit(Trick.Front);
            scored.Credit(Trick.Back);
            scored.Credit(Trick.Spin);
            scored.Credit(Trick.Grab);
            Assert.AreEqual(3,scored.Chain);
            Assert.AreEqual(950,scored.Pending);
        }

        [Test]
        public void FiveFortyNeedsACompletedSpin()
        {
            var landing=new Landing();
            landing.TakeOff();
            landing.Credit(Trick.Spin540);
            Assert.AreEqual(0,landing.Chain);
            Assert.IsFalse(landing.Scored(Trick.Spin540));
            landing.Credit(Trick.Front);
            landing.Credit(Trick.Spin540);
            Assert.AreEqual(1,landing.Chain);

            var first=Jump(6);
            Spin(ref first,1);
            Assert.AreEqual(Trick.Spin,first.Landing.PendingTrick);
            Assert.AreNotEqual(Trick.Spin540,first.Landing.PendingTrick);

            var reverseFirst=Jump(6);
            Spin(ref reverseFirst,-1);
            Assert.AreEqual(Trick.Reverse,reverseFirst.Landing.PendingTrick);

            var after=Jump(6);
            Spin(ref after,1);
            Spin(ref after,1);
            Assert.AreEqual(Trick.Spin540,after.Landing.PendingTrick);
            Assert.AreEqual(2,after.Landing.Chain);

            var opposite=Jump(6);
            Spin(ref opposite,1);
            Spin(ref opposite,-1);
            Assert.AreEqual(Trick.Reverse,opposite.Landing.PendingTrick);
            Assert.AreEqual(2,opposite.Landing.Chain);
            if(opposite.Flying)
            {
                Spin(ref opposite,1);
                if(opposite.Landing.Chain==3) Assert.AreEqual(Trick.Spin540,opposite.Landing.PendingTrick);
            }
        }

        [Test]
        public void GrabWaitsForFlipAndSpinThenReleaseRestoresSteer()
        {
            var flip=Jump(6);
            flip.Step(.20f,new RideCommand(Vector2.zero,flip:1));
            Assert.Greater(Mathf.Abs(flip.Flip),20);
            flip.Step(.20f,new RideCommand(Vector2.zero,grab:true));
            Assert.IsFalse(flip.Grabbing);
            Assert.AreEqual(0,flip.Landing.Chain);
            flip.Step(.30f,new RideCommand(Vector2.zero,grab:true));
            Assert.AreEqual(Trick.Front,flip.Landing.PendingTrick);
            Grab(ref flip,false);
            Assert.AreEqual(Trick.Grab,flip.Landing.PendingTrick);
            Assert.AreEqual(2,flip.Landing.Chain);

            var spin=Jump(6);
            spin.Step(.20f,new RideCommand(Vector2.zero,spin:true,spinSign:1));
            Assert.Greater(spin.Yaw,20);
            spin.Step(.20f,new RideCommand(Vector2.zero,grab:true,heel:true));
            Assert.IsFalse(spin.Grabbing);
            Assert.AreEqual(0,spin.Landing.Chain);
            spin.Step(.20f,new RideCommand(Vector2.zero,grab:true,heel:true));
            Assert.AreEqual(Trick.Spin,spin.Landing.PendingTrick);
            Grab(ref spin,true);
            Assert.AreEqual(Trick.Heel,spin.Landing.PendingTrick);

            var free=Jump();
            var held=free;
            held.Step(.12f,new RideCommand(Vector2.zero,grab:true));
            Assert.IsTrue(held.Grabbing);
            var freeBefore=free.AirRotation;
            var heldBefore=held.AirRotation;
            free.Step(.08f,new RideCommand(Vector2.down));
            held.Step(.08f,new RideCommand(Vector2.down,grab:true));
            float freeDelta=Quaternion.Angle(freeBefore,free.AirRotation);
            float heldDelta=Quaternion.Angle(heldBefore,held.AirRotation);
            Assert.Greater(freeDelta,4);
            Assert.Less(heldDelta,freeDelta*.5f);
            held.Step(.05f,default);
            Assert.IsFalse(held.Grabbing);
            var releasedBefore=held.AirRotation;
            held.Step(.08f,new RideCommand(Vector2.down));
            Assert.Greater(Quaternion.Angle(releasedBefore,held.AirRotation),heldDelta);
        }

        [TestCase(0,1)]
        [TestCase(3,2)]
        [TestCase(6,3)]
        public void FullChainRejectsTheNextTrick(int clean,int capacity)
        {
            var landing=new Landing();
            for(int i=0;i<clean;i++){landing.TakeOff();landing.Resolve(6);}
            Assert.AreEqual(capacity,landing.Capacity);
            landing.TakeOff();
            landing.Credit(Trick.Front);
            landing.Credit(Trick.Back);
            landing.Credit(Trick.Spin);
            landing.Credit(Trick.Grab);
            Assert.AreEqual(capacity,landing.Chain);
            int pending=landing.Pending;
            landing.Credit(Trick.Heel);
            landing.Credit(Trick.Reverse);
            landing.Credit(Trick.Spin540);
            Assert.AreEqual(capacity,landing.Chain);
            Assert.AreEqual(pending,landing.Pending);

            var live=Jump(clean);
            Grab(ref live,false);
            Assert.IsTrue(live.Flying);
            Assert.AreEqual(1,live.Landing.Chain);
            if(capacity>1) Spin(ref live,1);
            if(capacity>2) Spin(ref live,1);
            Assert.IsTrue(live.Flying);
            Assert.AreEqual(capacity,live.Landing.Chain);
            int livePending=live.Landing.Pending;
            Grab(ref live,true);
            Spin(ref live,-1);
            Flip(ref live,-1);
            Assert.AreEqual(capacity,live.Landing.Chain);
            if(live.Flying) Assert.AreEqual(livePending,live.Landing.Pending);
        }

        [Test]
        public void SameJumpKeepsOneScorePerTrick()
        {
            var landing=new Landing();
            for(int i=0;i<6;i++){landing.TakeOff();landing.Resolve(6);}
            landing.TakeOff();
            landing.Credit(Trick.Spin);
            landing.Credit(Trick.Spin);
            landing.Credit(Trick.Spin540);
            landing.Credit(Trick.Spin540);
            landing.Credit(Trick.Grab);
            landing.Credit(Trick.Grab);
            Assert.AreEqual(3,landing.Chain);
            Assert.AreEqual(100+250+340+180,landing.Pending);

            var live=Jump(6);
            Spin(ref live,1);
            Spin(ref live,1);
            Assert.IsTrue(live.Flying);
            Assert.AreEqual(2,live.Landing.Chain);
            Spin(ref live,1);
            Assert.AreEqual(2,live.Landing.Chain);
            if(live.Flying)
            {
                Grab(ref live,false);
                Grab(ref live,false);
                Assert.AreEqual(3,live.Landing.Chain);
                Assert.AreEqual(870,live.Landing.Pending);
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void LeftHandKeepsGrabHalvesAndSkillSide(bool leftHand)
        {
            Assert.AreEqual(leftHand,TrickBook.LeftHandSwapsPads(leftHand));
            Assert.AreEqual(leftHand?.25f:.75f,TrickBook.SkillSide(leftHand));
            Assert.AreEqual(leftHand?.75f:.25f,TrickBook.SteerSide(leftHand));

            float skillX=leftHand?240:760;
            float steerX=leftHand?760:240;
            var toe=new RideInput{LeftHand=leftHand};
            toe.Begin(1,new Vector2(steerX,220),Area);
            toe.Begin(2,new Vector2(skillX,120),Area);
            var low=toe.Consume();
            Assert.IsTrue(low.Grab);
            Assert.IsFalse(low.Heel);
            Assert.IsTrue(low.Boost);

            var heel=new RideInput{LeftHand=leftHand};
            heel.Begin(3,new Vector2(steerX,220),Area);
            heel.Begin(4,new Vector2(skillX,380),Area);
            var high=heel.Consume();
            Assert.IsTrue(high.Grab);
            Assert.IsTrue(high.Heel);

            var swipe=new RideInput{LeftHand=leftHand};
            swipe.Begin(5,new Vector2(steerX,220),Area);
            swipe.Begin(6,new Vector2(skillX,220),Area);
            swipe.Move(5,new Vector2(steerX+80,220),500);
            swipe.Move(6,new Vector2(skillX-90,220),500);
            var reverse=swipe.Consume();
            Assert.Greater(reverse.Stick.x,.4f);
            Assert.IsTrue(reverse.Spin);
            Assert.AreEqual(-1,reverse.SpinSign);
        }
    }
}
