using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public sealed class BalanceWindowTests
    {
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static readonly FieldInfo LandingField=typeof(SurfMotion).GetField("landing",Private);
        static readonly MethodInfo ImpactMethod=typeof(SurfMotion).GetMethod("Impact",Private);

        static SurfMotion Impact(SurfMotion m,float error)
        {
            object boxed=m;
            ImpactMethod.Invoke(boxed,new object[]{error});
            return (SurfMotion)boxed;
        }

        static SurfMotion Ready(bool shield=false,bool balance=false)
        {
            var m=new SurfMotion();
            m.Reset();
            if(balance)m.EquipPower(4);
            if(shield)m.Shield=true;
            object boxed=m;
            var landing=(Landing)LandingField.GetValue(boxed);
            landing.TakeOff();
            LandingField.SetValue(boxed,landing);
            return (SurfMotion)boxed;
        }

        [Test]
        public void WindowLimitsStayOnTheDocumentedRules()
        {
            Assert.AreEqual(40f,Landing.FallLimit);
            Assert.AreEqual(9f,SurfMotion.BalanceAssist);
            Assert.AreEqual(49f,SurfMotion.BalanceWindow);
            Assert.AreEqual(Grade.Rough,Landing.Evaluate(40f));
            Assert.AreEqual(Grade.Wipeout,Landing.Evaluate(40.01f));
            Assert.IsFalse(SurfMotion.InBalanceWindow(40f));
            Assert.IsTrue(SurfMotion.InBalanceWindow(40.01f));
            Assert.IsTrue(SurfMotion.InBalanceWindow(49f));
            Assert.IsFalse(SurfMotion.InBalanceWindow(49.01f));
            Assert.AreEqual(40f,SurfMotion.ApplyBalance(49f),.001f);
            Assert.AreEqual(40.01f,SurfMotion.ApplyBalance(49.01f),.001f);
        }

        [TestCase(40f,false,Grade.Rough)]
        [TestCase(40.01f,true,Grade.Wipeout)]
        [TestCase(45f,true,Grade.Wipeout)]
        [TestCase(49f,true,Grade.Wipeout)]
        [TestCase(49.01f,true,Grade.Wipeout)]
        public void BareLandingSeparatesTheFallEdge(float error,bool fallen,Grade grade)
        {
            var m=Impact(Ready(),error);
            Assert.AreEqual(fallen,m.Landing.Fallen);
            Assert.AreEqual(grade,m.Landing.Result);
            Assert.AreEqual(error,m.Landing.Error,.001f);
        }

        [TestCase(40.01f,31.01f,Grade.Rough)]
        [TestCase(45f,36f,Grade.Rough)]
        [TestCase(49f,40f,Grade.Rough)]
        public void BalanceSavesOnlyInsideTheWindow(float raw,float resolved,Grade grade)
        {
            Assert.IsTrue(SurfMotion.InBalanceWindow(raw));
            var m=Impact(Ready(balance:true),raw);
            Assert.IsFalse(m.Landing.Fallen);
            Assert.AreEqual(grade,m.Landing.Result);
            Assert.AreEqual(resolved,m.Landing.Error,.001f);
            Assert.IsFalse(m.Shield);
        }

        [TestCase(49.01f)]
        [TestCase(52f)]
        [TestCase(90f)]
        public void BalanceDoesNotSaveOutsideTheWindow(float raw)
        {
            Assert.IsFalse(SurfMotion.InBalanceWindow(raw));
            var m=Impact(Ready(balance:true),raw);
            Assert.IsTrue(m.Landing.Fallen);
            Assert.AreEqual(Grade.Wipeout,m.Landing.Result);
            Assert.AreEqual(raw-SurfMotion.BalanceAssist,m.Landing.Error,.001f);
        }

        [TestCase(40.01f)]
        [TestCase(49f)]
        [TestCase(52f)]
        [TestCase(90f)]
        public void ShieldClampsAnyOverLimitLandingOnce(float raw)
        {
            var m=Impact(Ready(shield:true),raw);
            Assert.IsFalse(m.Landing.Fallen);
            Assert.IsFalse(m.Shield);
            Assert.AreEqual(Landing.FallLimit,m.Landing.Error);
            Assert.AreEqual(Grade.Rough,m.Landing.Result);
        }

        [Test]
        public void ShieldAndBalanceDoNotReplaceEachOther()
        {
            var shieldOnly=Impact(Ready(shield:true),25f);
            Assert.AreEqual(25f,shieldOnly.Landing.Error,.001f);
            Assert.IsTrue(shieldOnly.Shield);
            Assert.AreEqual(Grade.Good,shieldOnly.Landing.Result);

            var balanceOnly=Impact(Ready(balance:true),25f);
            Assert.AreEqual(16f,balanceOnly.Landing.Error,.001f);
            Assert.AreEqual(Grade.Great,balanceOnly.Landing.Result);

            var balanceMiss=Impact(Ready(balance:true),52f);
            Assert.IsTrue(balanceMiss.Landing.Fallen);
            Assert.AreEqual(43f,balanceMiss.Landing.Error,.001f);

            var shieldSave=Impact(Ready(shield:true),52f);
            Assert.IsFalse(shieldSave.Landing.Fallen);
            Assert.AreEqual(40f,shieldSave.Landing.Error);
            Assert.IsFalse(shieldSave.Shield);

            var bothInside=Impact(Ready(shield:true,balance:true),45f);
            Assert.IsFalse(bothInside.Landing.Fallen);
            Assert.AreEqual(36f,bothInside.Landing.Error,.001f);
            Assert.IsTrue(bothInside.Shield);

            var bothOutside=Impact(Ready(shield:true,balance:true),52f);
            Assert.IsFalse(bothOutside.Landing.Fallen);
            Assert.AreEqual(40f,bothOutside.Landing.Error);
            Assert.IsFalse(bothOutside.Shield);
        }

        [Test]
        public void BalanceWindowKeepsScoreSlowFlowAndChainIntact()
        {
            Assert.AreEqual(Grade.Perfect,Landing.Evaluate(2.9f));
            Assert.AreEqual(Grade.Excellent,Landing.Evaluate(3f));
            Assert.AreEqual(Grade.Perfect,Landing.Evaluate(0));
            var landing=new Landing();
            landing.TakeOff();
            landing.Credit(Trick.Front);
            Assert.AreEqual(400,landing.Pending);
            landing.Resolve(8);
            Assert.AreEqual(1,landing.Flow);
            Assert.AreEqual(1,landing.Capacity);
            Assert.AreEqual(11.27f,SurfMotion.StreakTrialSpeed(0),.02f);
            Assert.AreEqual(1.02f,SurfMotion.StreakAirtime(SurfMotion.StreakTrialSpeed(0),0),.02f);

            var slow=Ready();
            slow.PerfectLandingSlow=true;
            slow=Impact(slow,1.5f);
            Assert.AreEqual(Grade.Perfect,slow.Landing.Result);
            Assert.Greater(slow.PerfectSlowLeft,0);

            var chain=new Landing();
            for(int i=0;i<6;i++){chain.TakeOff();chain.Resolve(6);}
            chain.TakeOff();
            chain.Credit(Trick.Spin);
            chain.Credit(Trick.Spin540);
            chain.Credit(Trick.Spin540);
            Assert.AreEqual(2,chain.Chain);
            Assert.IsTrue(chain.Scored(Trick.Spin));
            Assert.IsTrue(chain.Scored(Trick.Spin540));
        }
    }
}
