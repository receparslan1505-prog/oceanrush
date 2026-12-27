using NUnit.Framework;
using UnityEngine;
namespace OceanRush.Tests
{
    public class CourseTests
    {
        [Test] public void TimedPumpBeatsNeutral()
        {
            var rider=new SurfMotion();
            var reference=rider;
            for(int i=0;i<2000 && rider.Skills.Pumps==0;i++)
            {
                float z=rider.Distance,t=(float)rider.Time;
                float slope=(Swell.Surface(0,z+1,t,rider.Profile)-Swell.Surface(0,z-1,t,rider.Profile))*.5f;
                var trim=rider.Skills.Loaded && slope>.025f?Vector2.up:
                    slope<-.055f || rider.Skills.Loaded?Vector2.down:Vector2.zero;
                rider.Step(.01f,new RideCommand(trim),LaunchMode.Release);
                reference.Step(.01f,default,LaunchMode.Release);
            }
            Debug.Log($"Pump trial: {rider.Speed:F2} vs neutral {reference.Speed:F2} m/s at {rider.Time:F2}s");
            Assert.AreEqual(1,rider.Skills.Pumps);
            Assert.Greater(rider.Speed,reference.Speed);
            Assert.LessOrEqual(rider.Speed,19);
        }
        [Test] public void RapidTapsNeverLoad()
        {
            var s=new WaterSkills();
            for(int i=0;i<400;i++)
            {
                float y=i%2==0?1:-1;
                Assert.Zero(s.Stroke(.02f,y*.2f,0,0,y,10,false));
            }
        }
        [Test] public void BottomAndCrestRequireDistinctEdges()
        {
            var s=new WaterSkills();
            for(int i=0;i<25;i++)s.Stroke(.01f,0,-1,1,0,10,false);
            Assert.AreEqual(SurfaceMove.BottomTurn,s.Last);
            Assert.AreEqual(100,s.Bonus);
            for(int i=0;i<145;i++)s.Stroke(.01f,0,1,1,0,10,false);
            s.Stroke(.01f,0,1,-1,0,10,false);
            Assert.AreEqual(SurfaceMove.Cutback,s.Last);
            Assert.AreEqual(275,s.Bonus);
            Assert.AreEqual(-1,s.Carve);
        }
        [TestCase(true)][TestCase(false)]
        public void RailRelease(bool heel)
        {
            var m=new SurfMotion();
            for(int j=0;j<1000&&!m.Flying;j++)m.Step(.01f,default);
            Assert.IsTrue(m.Flying);
            var hold=new RideCommand(Vector2.zero,grab:true,heel:heel);
            m.Step(.12f,hold);
            Assert.IsTrue(m.Grabbing);
            var early=m;
            early.Step(.28f,default);
            Assert.AreEqual(0,early.Landing.Chain);
            Assert.IsFalse(early.Grabbing);
            m.Step(.28f,hold);
            Assert.AreEqual(heel?Trick.Heel:Trick.Grab,m.Landing.PendingTrick);
        }
        [Test] public void OnlyOneCleanExitPays()
        {
            var s=new WaterSkills();
            s.Tube(.1f,39,40,0,false,false);
            var crash=s;
            crash.Tube(.1f,40,60,6,false,true);
            crash.Tube(.1f,98,99,0,false,false);
            Assert.Zero(crash.Bonus);
            for(int i=0;i<2;i++)
            {
                s.Tube(.1f,97,98,SurfMotion.Center(98),false,false);
                s.Tube(.1f,98,99,0,false,false);
            }
            Assert.AreEqual(1,s.Cleared);
            Assert.AreEqual(600,s.ExitBonus);
            Assert.AreEqual(s.IdealSeconds,s.TubeSeconds);
        }
        [Test] public void TunnelAndImpactTransitions()
        {
            Assert.AreEqual(0,SurfRide.TubeBlend(23));
            Assert.That(SurfRide.TubeBlend(31),Is.InRange(.2f,.8f));
            Assert.AreEqual(1,SurfRide.TubeBlend(60));
            Assert.AreEqual(0,SurfRide.TubeBlend(120));
            Assert.Less(SurfRide.PulseLength(3),SurfRide.PulseLength(38));
            Assert.Less(SurfRide.PulseLength(38),SurfRide.PulseLength(43));
        }
        [Test] public void AdvancedSetsAndTraining()
        {
            var surf=new BreakProfile(WaveStyle.Steep,137,true);
            var basic=new BreakProfile(WaveStyle.Rolling,137);
            float max=-99,min=99,calm=0;
            for(int i=0;i<8000;i++)
            {
                float z=800+i*.2f;
                float y=Swell.Surface(0,z,0,surf);
                max=Mathf.Max(max,y);min=Mathf.Min(min,y);
                calm=Mathf.Max(calm,Mathf.Abs(Swell.Surface(0,z,0,basic)));
            }
            Debug.Log($"Sets: range {min:F2} to {max:F2} m, training peak {calm:F2}");
            Assert.Greater(max-min,8);
            Assert.Less(calm,2);
        }
        [TestCase(0,1)][TestCase(3,2)][TestCase(6,3)]
        public void LandingStreaks(int count,int capacity)
        {
            var l=new Landing();
            for(int i=0;i<count;i++){l.TakeOff();l.Resolve(6);}
            Assert.AreEqual(capacity,l.Capacity);
            float speed=9;
            for(int i=0;i<120;i++)
                speed=Mathf.Min(19+l.Flow,speed+(SurfMotion.Acceleration(speed,-.28f,0,false)+SurfMotion.FlowDrive(l.Flow,-.28f))/120);
            float air=2*SurfMotion.Lift(speed,l.Flow,0)/10.8f;
            Debug.Log($"Streak: {count} clean, {speed:F2} m/s, flat airtime {air:F2} s, {capacity} tricks");
            Assert.Greater(speed,11+count*.55f);
            l.TakeOff();l.Credit(Trick.Front);l.Credit(Trick.Front);l.Credit(Trick.Spin);l.Credit(Trick.Grab);
            Assert.AreEqual(capacity,l.Chain);
            l.Resolve(8);Assert.AreEqual(capacity,l.Tricks);
            l.TakeOff();l.Resolve(40.01f);
            Assert.IsTrue(l.Fallen);Assert.AreEqual(0,l.Flow+l.Combo);
        }
        [Test] public void PlayAllStages([NUnit.Framework.Range(0,59)] int index)
        {
            var stage=BayCatalog.Read()[index];
            var m=new SurfMotion{Profile=new BreakProfile(stage.style,stage.seed,false,index/20)};
            var r=new BayRoute{Seed=stage.seed,Width=stage.width,World=index/20};
            for(int i=0;i<650 && (m.Time<stage.seconds || m.Flying);i++)
            {
                bool air=m.Flying;
                m.Step(.1f,BayReview.Pilot(m,index));
                if(m.Landing.Fallen) Assert.Fail($"Fall at {m.Time}, angle {m.Landing.Error}");
                r.Collect(m.Distance,m.Lateral);
                r.Turned|=Mathf.Abs(m.Lateral)>1.2f;
                if(air && !m.Flying)
                {
                    if(m.Landing.Error<20) r.Clean++;
                    if(m.Landing.LandedTrick==Trick.Front) r.Flips++;
                }
            }
            Assert.GreaterOrEqual(m.Time,stage.seconds);
            Assert.GreaterOrEqual(r.Count(stage.goals[0].kind,m),stage.goals[0].count);
        }
    }
}
