using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class ControlTests
    {
        private static readonly Rect ScreenArea = new Rect(60,10,1800,1000);

        [TestCase(true)]
        [TestCase(false)]
        public void RolesPersistAcrossCrossing(bool rightFirst)
        {
            var input = new RideInput();
            void Left() => input.Begin(42,new Vector2(400,400),ScreenArea);
            void Right() => input.Begin(7,new Vector2(1400,500),ScreenArea);
            if (rightFirst) { Right(); Left(); } else { Left(); Right(); }
            input.Begin(17,new Vector2(300,600),ScreenArea);
            input.Move(42,new Vector2(1330,850),1000);
            input.Move(7,new Vector2(200,300),1000);
            var both=input.Consume();
            Assert.IsTrue(both.Boost);
            Assert.Greater(both.Stick.x,.5f);
            Assert.Greater(both.Stick.y,.2f);
            input.End(42);
            Assert.AreEqual(Vector2.zero,input.Consume().Stick);
            Assert.IsTrue(input.Consume().Boost);
            input.End(7);
            Assert.IsTrue(input.Consume().Release);
            Assert.IsFalse(input.Consume().Release);
        }

        [Test]
        public void DeadZoneAndCancel()
        {
            var input = new RideInput();
            input.Begin(1,new Vector2(200,400),ScreenArea);
            input.Move(1,new Vector2(201,402),1000);
            Assert.AreEqual(Vector2.zero,input.Consume().Stick);
            input.Move(1,new Vector2(200,330),1000);
            Assert.That(input.Consume().Stick.y,Is.InRange(-.6f,-.3f));
            input.Begin(2,new Vector2(1200,400),ScreenArea);
            input.End(2,true);
            Assert.IsFalse(input.Consume().Release);
            input.Clear();
            Assert.AreEqual(Vector2.zero,input.Consume().Stick);
        }

        [Test]
        public void ReleasingLeftStopsDrift()
        {
            var m=new SurfMotion();
            m.Step(.5f,new RideCommand(Vector2.right));
            var x=m.Lateral;
            m.Step(1,default);
            Assert.AreEqual(x,m.Lateral);
            Assert.AreEqual(0,m.Steering);
        }

        [Test]
        public void DownhillGainsSpeedAndBoostRequiresRecharge()
        {
            Assert.Greater(SurfMotion.Acceleration(9,-.2f,0,false),0);
            Assert.Less(SurfMotion.Acceleration(9,.2f,0,false),0);
            var m=new SurfMotion();
            var boost=new RideCommand(Vector2.zero,true);
            m.Step(.4f,boost,LaunchMode.Release);
            Assert.IsTrue(m.Boosting);
            Assert.Greater(m.Speed,9);
            m.Step(3,boost,LaunchMode.Release);
            Assert.AreEqual(0,m.Energy);
            Assert.IsFalse(m.Boosting);
            m.Step(1,default,LaunchMode.Release);
            Assert.Greater(m.Energy,.2f);
            m.Step(.1f,boost,LaunchMode.Release);
            Assert.IsTrue(m.Boosting);
        }

        [Test]
        public void BothModesUseSameCrestAndReturnToWater()
        {
            const float dt=1f/120;
            var held=new RideCommand(Vector2.zero,true);
            var released=new RideCommand(Vector2.zero,false,true);
            var natural=new SurfMotion();
            int tick=0;
            while(tick<1200 && !natural.Flying) { natural.Step(dt,held); tick++; }
            Assert.IsTrue(natural.Flying);
            var manual=new SurfMotion();
            for(int i=1;i<tick;i++) manual.Step(dt,held,LaunchMode.Release);
            manual.Step(dt,released,LaunchMode.Release);
            Assert.IsTrue(manual.Flying);
            Assert.AreEqual(natural.Distance,manual.Distance,.01f);
            Debug.Log($"Takeoff comparison at {tick} ticks: natural {natural.Distance:F3} m, release {manual.Distance:F3} m");
            var missed=new SurfMotion();
            for(int i=0;i<tick+30;i++) missed.Step(dt,held,LaunchMode.Release);
            missed.Step(dt,released,LaunchMode.Release);
            Assert.IsFalse(missed.Flying);
            for(int i=0;i<300 && manual.Flying;i++) manual.Step(dt,default,LaunchMode.Release);
            Assert.IsFalse(manual.Flying);
            Assert.AreEqual(1,manual.Jumps);
        }
    }
}
