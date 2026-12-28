using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public sealed class LandingTests
    {
        const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        static readonly MethodInfo ImpactMethod=typeof(SurfMotion).GetMethod("Impact",Private);
        static readonly FieldInfo LandingField=typeof(SurfMotion).GetField("landing",Private);
        static readonly FieldInfo PerfectSlowField=typeof(SurfMotion).GetField("perfectSlowLeft",Private);
        static SurfMotion Impact(SurfMotion m,float error)
        {
            object boxed=m;
            ImpactMethod.Invoke(boxed,new object[]{error});
            return (SurfMotion)boxed;
        }
        static SurfMotion PrimeLanding(SurfMotion m)
        {
            object boxed=m;
            var l=(Landing)LandingField.GetValue(boxed);
            l.TakeOff();
            LandingField.SetValue(boxed,l);
            return (SurfMotion)boxed;
        }
        [TestCase(0,Grade.Perfect)]
        [TestCase(3,Grade.Excellent)]
        [TestCase(10,Grade.Great)]
        [TestCase(20,Grade.Good)]
        [TestCase(30,Grade.Rough)]
        [TestCase(40,Grade.Rough)]
        [TestCase(40.01f,Grade.Wipeout)]
        [TestCase(180,Grade.Wipeout)]
        public void Boundaries(float error,Grade expected)
        {
            var l=new Landing();
            l.TakeOff(); l.CreditFlip();
            Assert.AreEqual(400,l.Pending);
            Assert.IsTrue(l.Resolve(error));
            Assert.AreEqual(expected,l.Result);
            Assert.IsFalse(l.Resolve(80));
            Assert.AreEqual(0,l.Pending);
            Assert.AreEqual(error>40,l.Fallen);
            Assert.AreEqual(error>40,l.Score==0);
        }

        const float Tick=1f/120;
        static SurfMotion Jump()
        {
            var m=new SurfMotion();
            for(int i=0;i<1200 && !m.Flying;i++) m.Step(Tick,default);
            Assert.IsTrue(m.Flying);
            return m;
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void CompleteFlipThenCorrect(int sign)
        {
            var m=Jump();
            m.Step(.61f,new RideCommand(Vector2.zero,false,false,sign));
            Assert.AreEqual(400,m.Landing.Pending);
            var before=m.AirRotation;
            m.Step(.05f,new RideCommand(Vector2.down));
            Assert.Greater(Quaternion.Angle(before,m.AirRotation),4);
            for(int i=0;i<300 && m.Flying;i++) m.Step(Tick,default);
            Assert.IsFalse(m.Flying);
            Assert.IsFalse(m.Landing.Fallen);
            Assert.Greater(m.Landing.Score,0);
        }

        [Test]
        public void TwentyRestarts()
        {
            var input=new RideInput();
            var m=new SurfMotion();
            for(int n=0;n<20;n++)
            {
                input.Begin(1,new Vector2(70,30),new Rect(0,0,100,100));
                for(int i=0;i<1200 && !m.Flying;i++) m.Step(Tick,default);
                m.Step(.7f,new RideCommand(Vector2.up));
                for(int i=0;i<300 && m.Flying;i++) m.Step(Tick,default);
                Assert.IsTrue(m.Landing.Fallen);
                float at=m.Distance;
                m.Step(1,default);
                Assert.AreEqual(at,m.Distance);
                m.Reset(); input.Clear();
                Assert.IsFalse(input.Consume().Boost);
                Assert.AreEqual(0,m.Landing.Pending+m.Landing.Score+m.Jumps);
                Assert.AreEqual(0,m.Distance);
                Assert.AreEqual(9,m.Speed);
                Assert.AreEqual(1,m.Energy);
                Assert.IsFalse(m.Landing.Fallen);
            }
        }

        [Test]
        public void SwipeTriggersOnce()
        {
            var input=new RideInput();
            input.Begin(8,new Vector2(700,200),new Rect(0,0,1000,500));
            input.Move(8,new Vector2(750,300),500);
            Assert.AreEqual(-1,input.Consume().Flip);
            input.Move(8,new Vector2(750,430),500);
            Assert.AreEqual(0,input.Consume().Flip);
        }

        [Test]
        public void PerfectLandingSlowIsOptional()
        {
            var on=Impact(PrimeLanding(new SurfMotion{PerfectLandingSlow=true}),1.5f);
            Assert.AreEqual(Grade.Perfect,on.Landing.Result);
            Assert.Greater(on.PerfectSlowLeft,0);
            var off=Impact(PrimeLanding(new SurfMotion{PerfectLandingSlow=false}),1.5f);
            Assert.AreEqual(0,off.PerfectSlowLeft);
            off=Impact(PrimeLanding(off),8f);
            Assert.AreEqual(Grade.Excellent,off.Landing.Result);
            Assert.AreEqual(0,off.PerfectSlowLeft);
        }

        [Test]
        public void PerfectLandingSlowShortensSimTime()
        {
            object boxed=new SurfMotion{PerfectLandingSlow=true};
            PerfectSlowField.SetValue(boxed,.5f);
            double before=((SurfMotion)boxed).Time;
            typeof(SurfMotion).GetMethod("Step",new[]{typeof(float),typeof(RideCommand),typeof(LaunchMode)})
                .Invoke(boxed,new object[]{.1f,default,LaunchMode.Natural});
            var m=(SurfMotion)boxed;
            Assert.Less(m.Time-before,.1);
            Assert.Greater(m.PerfectSlowLeft,0);
        }

        [TestCase(WaveStyle.Rolling)]
        [TestCase(WaveStyle.Steep)]
        [TestCase(WaveStyle.Twin)]
        public void RepeatableSurface(WaveStyle style)
        {
            var p=new BreakProfile(style,317);
            var v=new Vector3[Swell.Side*Swell.Side];
            Swell.Fill(v,0,0,1,p);
            int i=Swell.Side*Swell.Radius+Swell.Radius;
            Assert.AreEqual(v[i].y,Swell.Surface(0,0,1,new BreakProfile(style,317)));
            Assert.AreNotEqual(v[i].y,Swell.Surface(0,0,1,new BreakProfile(style,501)));
            var normal=Vector3.Cross(v[i+Swell.Side]-v[i],v[i+1]-v[i]).normalized;
            Assert.Less(Vector3.Distance(normal,Swell.Normal(.1f,.1f,1,p)),.00001f);
        }
    }
}
