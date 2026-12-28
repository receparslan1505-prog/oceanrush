using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    // OR-093: rides the 20 Paradise Bay stages on the new break lines.
    public class StageAuditTests
    {
        const float Dt=.05f;
        BayLevel[] levels;

        [OneTimeSetUp]
        public void ReadLevels()=>levels=BayCatalog.Read();

        [Test]
        public void ParadiseBayHasTwentyStagesWithThreeGoals()
        {
            Assert.GreaterOrEqual(levels.Length,20);
            for(int i=0;i<20;i++)
            {
                var l=levels[i];
                Assert.Greater(l.seconds,0,l.titleEn);
                Assert.AreEqual(3,l.goals.Length,l.titleEn);
                Assert.AreEqual(3,l.goals.Select(g=>g.kind).Distinct().Count(),l.titleEn);
                foreach(var g in l.goals) Assert.Greater(g.count,0,$"{l.titleEn} {g.kind}");
            }
        }

        [Test]
        public void TraverseTurnNeedsADeliberateWaterTurn()
        {
            foreach(var line in new[]{RideLine.OpenRight,RideLine.OpenLeft})
            {
                var l=levels[0];
                var route=new BayRoute{Seed=l.seed,Width=l.width,Line=line};
                var idle=new SurfMotion{Course=true,Profile=new BreakProfile(l.style,l.seed,false,0,line)};
                for(int i=0;i<40;i++) idle.Step(Dt,default,LaunchMode.Release);
                Assert.AreEqual(0,route.Count("turn",idle),line.ToString());
            }
        }

        [Test]
        public void ClassicLineReachesEveryGoal([NUnit.Framework.Range(0,19)] int index)
        {
            var l=levels[index];
            var route=new BayRoute{Seed=l.seed,Width=l.width};
            var m=new SurfMotion{Profile=new BreakProfile(l.style,l.seed)};
            for(int frame=0;frame<(l.seconds+5)*10 && (m.Time<l.seconds || m.Flying);frame++)
            {
                var command=BayReview.Pilot(m,index);
                if(!m.Flying && (index!=0 || m.Turned))
                {
                    int row=1+Mathf.FloorToInt(m.Distance/BayRoute.Gap);
                    command=new RideCommand(Vector2.right*Mathf.Clamp((route.X(row,false)-m.Lateral)/.6f,-1,1),command.Boost);
                }
                m.Step(.1f,command);
                if(m.Landing.Fallen) Assert.Fail($"{l.titleEn}: fall at {m.Time:F1}s");
                route.Collect(m.Distance,m.Lateral);
            }
            AssertGoals(l,route,m,"Classic");
        }

        [Test]
        public void OpenRightReachesEveryGoal([NUnit.Framework.Range(0,19)] int index)=>RideLineAudit(index,RideLine.OpenRight);

        [Test]
        public void OpenLeftReachesEveryGoal([NUnit.Framework.Range(0,19)] int index)=>RideLineAudit(index,RideLine.OpenLeft);

        void RideLineAudit(int index,RideLine line)
        {
            var l=levels[index];
            var route=new BayRoute{Seed=l.seed,Width=l.width,Line=line};
            var m=new SurfMotion{Course=true,Profile=new BreakProfile(l.style,l.seed,false,0,line)};
            bool wantsTurn=l.goals.Any(g=>g.kind=="turn");
            bool wantsAir=l.goals.Any(g=>g.kind is "jump" or "land" or "trick" or "combo" or "flip" or "clean" or "score");
            bool wantsTrick=l.goals.Any(g=>g.kind is "trick" or "flip" or "score");
            var pilot=new Pilot{Air=wantsAir,Trick=wantsTrick,Flip=l.goals.Any(g=>g.kind=="flip")};
            int limit=Mathf.CeilToInt((l.seconds+6)/Dt);
            for(int frame=0;frame<limit && (m.Time<l.seconds || m.Flying);frame++)
            {
                RideCommand command;
                if(wantsTurn && route.Count("turn",m)==0 && !m.Flying && m.Time<6)
                    command=new RideCommand(new Vector2((m.Time%1.2<.6?.8f:-.8f)*m.Profile.Side,-.3f),true);
                else command=pilot.Drive(m,l);
                m.Step(Dt,command,LaunchMode.Release);
                if(m.Landing.Fallen)
                    Assert.Fail($"{l.titleEn} {line}: fall {m.Landing.Cause} at {m.Time:F1}s z={m.Distance:F1} x={m.Lateral:F1} error={m.Landing.Error:F1}");
                route.Collect(m.Distance,m.Lateral,m.Magnet);
            }
            AssertGoals(l,route,m,line.ToString());
        }

        static void AssertGoals(BayLevel l,BayRoute route,SurfMotion m,string line)
        {
            Assert.GreaterOrEqual(m.Time,l.seconds,$"{l.titleEn} {line}");
            Assert.IsFalse(m.Flying,$"{l.titleEn} {line}");
            var missing=l.goals.Where(g=>route.Count(g.kind,m)<g.count)
                .Select(g=>$"{g.kind} {route.Count(g.kind,m)}/{g.count}").ToArray();
            Debug.Log($"StageAudit {line} {l.titleEn}: "+string.Join(", ",l.goals.Select(g=>$"{g.kind} {route.Count(g.kind,m)}/{g.count}")));
            Assert.IsEmpty(missing,$"{l.titleEn} {line}: {string.Join(", ",missing)}");
        }

        sealed class Pilot
        {
            public bool Air,Trick,Flip;
            double landedAt=-1;
            bool wasAir;

            public RideCommand Drive(SurfMotion m,BayLevel l)
            {
                if(wasAir && !m.Flying) landedAt=m.Time;
                wasAir=m.Flying;
                return m.Flying?InAir(m):OnWater(m,l);
            }

            static float Lane(SurfMotion m,float z)=>m.Profile.Side*Reef.Lane(Mathf.Max(0,z),false);

            static float Steer(SurfMotion m,float target)=>
                Mathf.Clamp((target-m.Lateral)*1.4f-m.CrossSpeed*.14f,-1,1);

            RideCommand OnWater(SurfMotion m,BayLevel l)
            {
                float look=m.Distance+m.Speed*.25f;
                float target=Lane(m,look);
                bool boost=m.Energy>.25f && m.Time%3<1.8;
                float steer=Steer(m,target);
                bool canJump=Air && m.Time>1 && m.Time<l.seconds-.2 && m.Time-landedAt>.6 && m.Speed>=7;
                if(canJump && Safe(m))
                {
                    if(m.Attached && m.FaceOffset<=2.2f)
                    {
                        if(Mathf.Abs(m.CrossSpeed)<1.2f && Mathf.Abs(m.Lateral-target)<1.6f)
                        {
                            var launch=new RideCommand(new Vector2(0,.8f),false,true);
                            if(LandsCleanly(m,launch)) return launch;
                        }
                        // Settle the board before leaving the water.
                        return new RideCommand(new Vector2(Mathf.Clamp(steer,-.5f,.5f),.4f),boost);
                    }
                    if(!m.Attached && m.FaceOffset>.4f && m.FaceOffset<3.7f && Mathf.Abs(m.Lateral-target)<1.2f)
                        return new RideCommand(new Vector2(Mathf.Clamp(steer,-.4f,.4f),.3f),boost);
                }
                return new RideCommand(new Vector2(steer,0),boost);
            }

            static bool Safe(SurfMotion m)
            {
                float reach=m.Speed*1.9f+8;
                float side=m.Profile.Side;
                var a=new Vector2(m.Lateral*side,m.Distance);
                var b=new Vector2((m.Lateral+m.CrossSpeed*1.6f)*side,m.Distance+reach);
                foreach(var r in Reef.Layout)
                {
                    float center=r.At(m.Distance+reach*.5f);
                    if(center<0) continue;
                    if(center+r.Depth+2<m.Distance || center-r.Depth-2>m.Distance+reach) continue;
                    if(r.Roof) return false;
                    if(r.Clearance(a,b,center)<1.2f) return false;
                }
                return true;
            }

            bool LandsCleanly(SurfMotion m,RideCommand launch)
            {
                var probe=m;
                probe.Step(Dt,launch,LaunchMode.Release);
                if(!probe.Flying) return false;
                for(int i=0;i<80 && probe.Flying;i++) probe.Step(Dt,InAir(probe),LaunchMode.Release);
                return !probe.Flying && !probe.Landing.Fallen && probe.Landing.Error<20;
            }

            RideCommand InAir(SurfMotion m)
            {
                var probe=m;
                int ticks=0;
                while(probe.Flying && ticks<360){ probe.Step(1f/120,default,LaunchMode.Release); ticks++; }
                float yaw=m.BoardYaw;
                var contact=Swell.Board(new Vector3(probe.Lateral,0,probe.Distance),yaw/32,(float)probe.Time,1,m.Profile);
                var up=Quaternion.Inverse(Quaternion.Euler(0,yaw,0))*(contact.rotation*Vector3.up);
                float wantPitch=Mathf.Atan2(up.z,up.y)*Mathf.Rad2Deg;
                float wantBank=Mathf.Atan2(-up.x,up.y)*Mathf.Rad2Deg;
                bool busy=m.Flip!=0 || m.Yaw!=0;
                Vector2 stick=Vector2.zero;
                if(!busy)
                {
                    var now=Quaternion.Inverse(Quaternion.Euler(0,yaw,0))*(m.AirRotation*Vector3.up);
                    float pitch=Mathf.Atan2(now.z,now.y)*Mathf.Rad2Deg;
                    float bank=Mathf.Atan2(-now.x,now.y)*Mathf.Rad2Deg;
                    stick=new Vector2(Mathf.Clamp((bank-wantBank)/4.5f,-1,1),Mathf.Clamp((pitch-wantPitch)/5.5f,-1,1));
                }
                int flip=0; bool spin=false;
                if(Trick && !busy && m.Landing.Chain==0 && ticks>96)
                {
                    if(Flip) flip=m.Jumps%2==1?1:-1;
                    else if(m.Jumps%2==1) flip=1; else spin=true;
                }
                return new RideCommand(stick,false,false,flip,spin);
            }
        }
    }
}
