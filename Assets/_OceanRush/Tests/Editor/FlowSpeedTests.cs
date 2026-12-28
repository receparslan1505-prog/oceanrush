using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public sealed class FlowSpeedTests
    {
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static readonly FieldInfo LandingField=typeof(SurfMotion).GetField("landing",Private);
        static readonly MethodInfo ImpactMethod=typeof(SurfMotion).GetMethod("Impact",Private);
        static readonly RideCommand Hold=new RideCommand(new Vector2(0,-1),true);

        static Landing ReadLanding(SurfMotion m)=>(Landing)LandingField.GetValue(m);
        static void WriteLanding(ref SurfMotion m,Landing landing)=>LandingField.SetValueDirect(__makeref(m),landing);

        static SurfMotion Impact(SurfMotion m,float error)
        {
            object boxed=m;
            ImpactMethod.Invoke(boxed,new object[]{error});
            return (SurfMotion)boxed;
        }

        static SurfMotion Prime(SurfMotion m)
        {
            var landing=ReadLanding(m);
            landing.TakeOff();
            WriteLanding(ref m,landing);
            return m;
        }

        static SurfMotion WithFlow(int flow,RideLine line=RideLine.Classic)
        {
            var m=new SurfMotion{Profile=new BreakProfile(WaveStyle.Rolling,137,false,0,line)};
            m.Reset();
            var landing=ReadLanding(m);
            for(int i=0;i<flow;i++){landing.TakeOff();landing.Resolve(6);}
            WriteLanding(ref m,landing);
            return m;
        }

        static float Ride(ref SurfMotion m,float seconds)
        {
            const float tick=1f/120f;
            int steps=Mathf.RoundToInt(seconds/tick);
            for(int i=0;i<steps && !m.Landing.Fallen;i++) m.Step(tick,Hold,LaunchMode.Release);
            return m.Speed;
        }

        [TestCase(0f,1)]
        [TestCase(19.99f,1)]
        [TestCase(20f,-1)]
        [TestCase(40f,-1)]
        [TestCase(40.01f,0)]
        public void FlowFollowsLandingAngle(float degrees,int expected)
        {
            var landing=new Landing();
            landing.TakeOff();
            landing.Resolve(8);
            landing.TakeOff();
            landing.Resolve(8);
            landing.TakeOff();
            Assert.IsTrue(landing.Resolve(degrees));
            Assert.AreEqual(expected==0?0:2+expected,landing.Flow);
            Assert.AreEqual(Landing.NextFlow(2,degrees),landing.Flow);
        }

        [Test]
        public void CleanFlowCapsAtSix()
        {
            var landing=new Landing();
            for(int i=0;i<8;i++){landing.TakeOff();landing.Resolve(4);}
            Assert.AreEqual(6,landing.Flow);
            Assert.AreEqual(3,landing.Capacity);
        }

        [TestCase(0,11.27f,1.02f,1)]
        [TestCase(3,13.55f,1.26f,2)]
        [TestCase(6,15.83f,1.49f,3)]
        public void DocumentedStreakTrial(int flow,float speed,float air,int capacity)
        {
            var landing=new Landing();
            for(int i=0;i<flow;i++){landing.TakeOff();landing.Resolve(6);}
            float measured=SurfMotion.StreakTrialSpeed(landing.Flow);
            float hang=SurfMotion.StreakAirtime(measured,landing.Flow);
            Debug.Log($"OR-075 trial {flow}: {measured:F2} m/s, {hang:F2} s, {landing.Capacity} tricks");
            Assert.AreEqual(capacity,landing.Capacity);
            Assert.AreEqual(speed,measured,.02f);
            Assert.AreEqual(air,hang,.02f);
            Assert.AreEqual(19+flow,SurfMotion.FlowSpeedCap(flow));
        }

        [Test]
        public void StreakSpeedRisesThenFallsWithFlow()
        {
            float rest=SurfMotion.StreakTrialSpeed(0,240);
            float risen=SurfMotion.StreakTrialSpeed(3,240);
            float peak=SurfMotion.StreakTrialSpeed(6,240);
            float dropped=SurfMotion.StreakTrialSpeed(Landing.NextFlow(6,28),240);
            Debug.Log($"OR-075 window 2s: 0={rest:F2} 3={risen:F2} 6={peak:F2} after 28°={dropped:F2}");
            Assert.Greater(risen,rest);
            Assert.Greater(peak,risen);
            Assert.Less(dropped,peak);
            Assert.Greater(dropped,risen);
        }

        [Test]
        public void CruiseCapHoldsWithoutNitro()
        {
            Assert.AreEqual(25f,SurfMotion.CruiseCap);
            Assert.AreEqual(25f,SurfMotion.FlowSpeedCap(6));
            Assert.AreEqual(25f,SurfMotion.FlowSpeedCap(9));
            var slow=WithFlow(0);
            var fast=WithFlow(6);
            Ride(ref slow,4f);
            Ride(ref fast,4f);
            Assert.IsFalse(slow.Flying || fast.Flying);
            Assert.LessOrEqual(slow.Speed,SurfMotion.FlowSpeedCap(0));
            Assert.LessOrEqual(fast.Speed,SurfMotion.CruiseCap);
            Assert.Greater(fast.Speed,slow.Speed);
        }

        [Test]
        public void LiveRideKeepsStreakOrderAndCap()
        {
            float[] speeds=new float[3];
            int[] flows={0,3,6};
            for(int i=0;i<flows.Length;i++)
            {
                var m=WithFlow(flows[i]);
                speeds[i]=Ride(ref m,1f);
                Assert.IsFalse(m.Flying);
                Assert.LessOrEqual(m.Speed,SurfMotion.FlowSpeedCap(flows[i])+.001f);
                Assert.AreEqual(1+Mathf.Min(2,flows[i]/3),m.Landing.Capacity);
            }
            Debug.Log($"OR-075 live 1s boost: 0={speeds[0]:F2} 3={speeds[1]:F2} 6={speeds[2]:F2}");
            Assert.Greater(speeds[1],speeds[0]);
            Assert.Greater(speeds[2],speeds[1]);
        }

        [Test]
        public void TraverseStreakStillOrdersAndCaps()
        {
            float[] speeds=new float[3];
            int[] flows={0,3,6};
            for(int i=0;i<flows.Length;i++)
            {
                var m=WithFlow(flows[i],RideLine.OpenRight);
                speeds[i]=Ride(ref m,1f);
                Assert.LessOrEqual(m.Speed,SurfMotion.CruiseCap);
            }
            Debug.Log($"OR-075 traverse 1s: 0={speeds[0]:F2} 3={speeds[1]:F2} 6={speeds[2]:F2}");
            Assert.Greater(speeds[1],speeds[0]);
            Assert.Greater(speeds[2],speeds[1]);
        }

        [Test]
        public void ShieldAndBalanceKeepTheirOwnRules()
        {
            var shielded=WithFlow(3);
            shielded.Shield=true;
            shielded=Impact(Prime(shielded),52f);
            Assert.IsFalse(shielded.Landing.Fallen);
            Assert.IsFalse(shielded.Shield);
            Assert.AreEqual(40f,shielded.Landing.Error);
            Assert.AreEqual(2,shielded.Landing.Flow);
            Assert.AreEqual(Grade.Rough,shielded.Landing.Result);

            var balanced=WithFlow(2);
            balanced.EquipPower(4);
            balanced=Impact(Prime(balanced),25f);
            Assert.AreEqual(16f,balanced.Landing.Error,.001f);
            Assert.AreEqual(3,balanced.Landing.Flow);
            Assert.AreEqual(Grade.Great,balanced.Landing.Result);
        }

        [Test]
        public void PerfectSlowAndExploreAirStaySeparate()
        {
            var slow=Impact(Prime(new SurfMotion{PerfectLandingSlow=true}),1.5f);
            Assert.AreEqual(Grade.Perfect,slow.Landing.Result);
            Assert.AreEqual(1,slow.Landing.Flow);
            Assert.Greater(slow.PerfectSlowLeft,0);
            Assert.AreEqual(1f,SurfRide.ExploreAirScale(true,3,false));
            Assert.AreEqual(.65f,SurfRide.ExploreAirScale(true,3,true));
            Assert.AreEqual(1f,SurfRide.ExploreAirScale(false,3,true));
            Assert.AreEqual(1f,SurfRide.ExploreAirScale(true,4,true));

            var ground=WithFlow(3);
            var marked=WithFlow(3);
            marked.PerfectLandingSlow=true;
            Assert.AreEqual(Ride(ref ground,.2f),Ride(ref marked,.2f),.0001f);
        }

        [Test]
        public void SimulationStaysAtOneTwentyHertz()
        {
            var m=new SurfMotion();
            m.Reset();
            for(int i=0;i<120;i++) m.Step(1f/120f,default,LaunchMode.Release);
            Assert.AreEqual(1.0,m.Time,1e-9);
            m.Step(1f/60f,default,LaunchMode.Release);
            Assert.AreEqual(1.0+1.0/60.0,m.Time,1e-9);
        }
    }
}
