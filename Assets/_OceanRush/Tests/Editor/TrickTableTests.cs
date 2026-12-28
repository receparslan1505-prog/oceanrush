using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public sealed class TrickTableTests
    {
        const float Tick=1f/120f;
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static readonly Rect Area=new Rect(0,0,1000,500);
        static readonly FieldInfo LandingField=typeof(SurfMotion).GetField("landing",Private);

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

        static void FinishSpin(ref SurfMotion m,int sign)
        {
            m.Step(.52f,new RideCommand(Vector2.zero,spin:true,spinSign:sign));
        }

        [Test]
        public void TableHasFifteenNamedRows()
        {
            Assert.AreEqual(15,TrickBook.Count);
            Assert.AreEqual(15,TrickBook.All.Length);
            var ids=new System.Collections.Generic.HashSet<string>();
            int air=0,water=0;
            foreach(var row in TrickBook.All)
            {
                Assert.IsFalse(string.IsNullOrEmpty(row.Id+row.Name+row.Input+row.Condition),row.Id);
                Assert.GreaterOrEqual(row.Base,0,row.Id);
                Assert.IsTrue(ids.Add(row.Id),row.Id);
                if(row.Air)
                {
                    air++;
                    Assert.AreNotEqual(Trick.None,row.Kind,row.Id);
                    Assert.AreEqual(row.Base,TrickBook.Base(row.Kind),row.Id);
                }
                else
                {
                    water++;
                    Assert.AreNotEqual(SurfaceMove.None,row.Surface,row.Id);
                    Assert.AreEqual(row.Base,TrickBook.Base(row.Surface),row.Id);
                }
            }
            Assert.AreEqual(7,air);
            Assert.AreEqual(8,water);
            Assert.AreEqual(300,TrickBook.Base(Trick.Front));
            Assert.AreEqual(300,TrickBook.Base(Trick.Back));
            Assert.AreEqual(250,TrickBook.Base(Trick.Spin));
            Assert.AreEqual(180,TrickBook.Base(Trick.Grab));
            Assert.AreEqual(220,TrickBook.Base(Trick.Heel));
            Assert.AreEqual(100,TrickBook.Base(SurfaceMove.BottomTurn));
            Assert.AreEqual(175,TrickBook.Base(SurfaceMove.Cutback));
            Assert.AreEqual(250,TrickBook.Base(SurfaceMove.TubeExit));
        }

        [Test]
        public void ExistingAirScoresStayOnTheTable()
        {
            var landing=new Landing();
            landing.TakeOff(); landing.Credit(Trick.Front);
            Assert.AreEqual(400,landing.Pending);
            landing.TakeOff(); landing.Credit(Trick.Spin);
            Assert.AreEqual(350,landing.Pending);
            landing.TakeOff(); landing.Credit(Trick.Grab);
            Assert.AreEqual(280,landing.Pending);
            landing.TakeOff(); landing.Credit(Trick.Heel);
            Assert.AreEqual(320,landing.Pending);
            landing.TakeOff(); landing.Credit(Trick.Reverse);
            Assert.AreEqual(380,landing.Pending);
            landing.TakeOff(); landing.Credit(Trick.Spin540);
            Assert.AreEqual(0,landing.Chain);
            Assert.AreEqual(100,landing.Pending);
            landing=new Landing();
            for(int i=0;i<3;i++){landing.TakeOff();landing.Resolve(6);}
            landing.TakeOff(); landing.Credit(Trick.Spin); landing.Credit(Trick.Spin540);
            Assert.AreEqual(690,landing.Pending);
        }

        [Test]
        public void SameJumpDoesNotPayTheSameTrickTwice()
        {
            var landing=new Landing();
            landing.TakeOff();
            landing.Credit(Trick.Front);
            landing.Credit(Trick.Front);
            Assert.AreEqual(1,landing.Chain);
            Assert.AreEqual(400,landing.Pending);
            landing=new Landing();
            for(int i=0;i<6;i++){landing.TakeOff();landing.Resolve(6);}
            landing.TakeOff();
            landing.Credit(Trick.Front);
            landing.Credit(Trick.Front);
            landing.Credit(Trick.Spin);
            landing.Credit(Trick.Spin);
            Assert.AreEqual(2,landing.Chain);
            landing.Credit(Trick.Reverse);
            landing.Credit(Trick.Spin540);
            landing.Credit(Trick.Spin540);
            Assert.AreEqual(3,landing.Chain);
            Assert.AreEqual(100+300+250+280,landing.Pending);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void SkillSwipeKeepsTwoThumbAndLeftHandSides(bool leftHand)
        {
            var input=new RideInput{LeftHand=leftHand};
            float steerX=leftHand?760:240;
            float skillX=leftHand?240:760;
            input.Begin(1,new Vector2(steerX,220),Area);
            input.Begin(2,new Vector2(skillX,220),Area);
            input.Move(1,new Vector2(steerX+80,220),500);
            input.Move(2,new Vector2(skillX+90,220),500);
            var right=input.Consume();
            Assert.Greater(right.Stick.x,.4f);
            Assert.IsTrue(right.Spin);
            Assert.AreEqual(1,right.SpinSign);
            Assert.IsTrue(right.Boost);
            input.End(2);
            input.Consume();
            input.Begin(3,new Vector2(skillX,220),Area);
            input.Move(3,new Vector2(skillX-90,220),500);
            var left=input.Consume();
            Assert.IsTrue(left.Spin);
            Assert.AreEqual(-1,left.SpinSign);
            Assert.Greater(left.Stick.x,.4f);
        }

        [Test]
        public void ReverseAndFiveFortyCreditOncePerJump()
        {
            var m=Jump(6);
            FinishSpin(ref m,1);
            Assert.AreEqual(Trick.Spin,m.Landing.PendingTrick);
            Assert.AreEqual(350,m.Landing.Pending);
            Assert.AreEqual(0,m.Yaw,.01f);
            FinishSpin(ref m,1);
            Assert.AreEqual(Trick.Spin540,m.Landing.PendingTrick);
            Assert.AreEqual(2,m.Landing.Chain);
            FinishSpin(ref m,1);
            Assert.AreEqual(2,m.Landing.Chain);

            var reverse=Jump(6);
            reverse.Step(.52f,new RideCommand(Vector2.zero,spin:true,spinSign:-1));
            Assert.AreEqual(Trick.Reverse,reverse.Landing.PendingTrick);
            Assert.AreEqual(380,reverse.Landing.Pending);
            reverse.Step(.52f,new RideCommand(Vector2.zero,spin:true,spinSign:-1));
            Assert.AreEqual(Trick.Spin540,reverse.Landing.PendingTrick);
            reverse.Step(.52f,new RideCommand(Vector2.zero,spin:true,spinSign:-1));
            Assert.AreEqual(2,reverse.Landing.Chain);
        }

        [Test]
        public void ReverseYawTurnsOppositeSpin()
        {
            var spin=Jump();
            spin.Step(.2f,new RideCommand(Vector2.zero,spin:true,spinSign:1));
            Assert.Greater(spin.Yaw,20);
            var reverse=Jump();
            reverse.Step(.2f,new RideCommand(Vector2.zero,spin:true,spinSign:-1));
            Assert.Less(reverse.Yaw,-20);
        }

        [Test]
        public void AddedSurfaceMovesNeedTheirOwnEdges()
        {
            var snap=new WaterSkills();
            snap.Stroke(.02f,0,1,1,-.3f,10,false);
            Assert.AreEqual(SurfaceMove.Snap,snap.Last);
            Assert.AreEqual(140,snap.Bonus);

            var floater=new WaterSkills();
            for(int i=0;i<16;i++) floater.Stroke(.02f,0,1,0,.4f,10,false);
            Assert.AreEqual(SurfaceMove.Floater,floater.Last);
            Assert.AreEqual(160,floater.Bonus);

            var reentry=new WaterSkills();
            reentry.Stroke(.02f,0,.7f,0,0,10,false);
            reentry.Stroke(.02f,-.12f,.3f,.7f,0,10,false);
            Assert.AreEqual(SurfaceMove.Reentry,reentry.Last);
            Assert.AreEqual(190,reentry.Bonus);

            var carve=new WaterSkills();
            for(int i=0;i<18;i++) carve.Stroke(.02f,0,0,.7f,0,10,false);
            Assert.AreEqual(SurfaceMove.Carve,carve.Last);
            Assert.AreEqual(120,carve.Bonus);

            var keep=new WaterSkills();
            for(int i=0;i<25;i++) keep.Stroke(.01f,0,-1,1,0,10,false);
            Assert.AreEqual(SurfaceMove.BottomTurn,keep.Last);
            Assert.AreEqual(100,keep.Bonus);
            for(int i=0;i<145;i++) keep.Stroke(.01f,0,1,1,0,10,false);
            keep.Stroke(.01f,0,1,-1,0,10,false);
            Assert.AreEqual(SurfaceMove.Cutback,keep.Last);
            Assert.AreEqual(275,keep.Bonus);
        }

        [Test]
        public void TubeBaseAndPumpStayOnTheTable()
        {
            Assert.AreEqual(0,TrickBook.Find("pump").Base);
            Assert.AreEqual(250,TrickBook.Find("tube").Base);
            var tube=new WaterSkills();
            tube.Tube(.1f,39,40,0,false,false);
            tube.Tube(.1f,97,98,SurfMotion.Center(98),false,false);
            tube.Tube(.1f,98,99,0,false,false);
            Assert.AreEqual(1,tube.Cleared);
            Assert.GreaterOrEqual(tube.ExitBonus,250);
            Assert.LessOrEqual(tube.ExitBonus,600);
        }
    }
}
