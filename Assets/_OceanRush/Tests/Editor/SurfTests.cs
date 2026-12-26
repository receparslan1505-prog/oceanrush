using NUnit.Framework;
using UnityEngine;
using UnityEditor;

namespace OceanRush.Tests
{
    public class SurfTests
    {
        [Test]
        public void EveryCellHasTwoConnectedTriangles()
        {
            var tris=Swell.Indices();
            int k=0;
            for(int z=0;z<Swell.Side-1;z++)
            for(int x=0;x<Swell.Side-1;x++)
            {
                int a=z*Swell.Side+x;
                if(tris[k++]!=a || tris[k++]!=a+Swell.Side || tris[k++]!=a+1 ||
                   tris[k++]!=a+1 || tris[k++]!=a+Swell.Side || tris[k++]!=a+Swell.Side+1)
                    Assert.Fail($"Invalid topology at {x},{z}");
            }
            Assert.AreEqual(tris.Length,k);
        }

        [TestCase(-11.82f,0.12f,0f)]
        [TestCase(2.4f,269.9f,30f)]
        [TestCase(11.8f,3412.58f,379f)]
        public void SampleMatchesMeshAcrossRecentering(float x,float z,float t)
        {
            var v=new Vector3[Swell.Side*Swell.Side];
            Swell.Fill(v,x,z,t);
            Assert.Less(v[0].z,z-300);
            Assert.Greater(v[v.Length-1].z,z+300);
            int center=Swell.Radius*(Swell.Side+1);
            for(int offset=-6;offset<=6;offset++)
            {
                int i=center+offset*Swell.Side-offset;
                var a=v[i]; var b=v[i+1]; var c=v[i+Swell.Side]; var d=v[i+Swell.Side+1];
                foreach(var p in new[]{(a+b+c)/3,(b+c+d)/3})
                    Assert.AreEqual(p.y,Swell.Surface(p.x,p.z,t),.0003f);
            }
        }

        [Test]
        public void FlatWaterIsLevelAndStable()
        {
            var pose=Swell.Board(Vector3.zero,0,0,0);
            Assert.AreEqual(.055f,pose.position.y,.0001f);
            Assert.Less(Quaternion.Angle(Quaternion.identity,pose.rotation),.001f);
        }

        [TestCase(LaunchMode.Release)]
        [TestCase(LaunchMode.Natural)]
        public void TravelIsFrameRateIndependent(LaunchMode mode)
        {
            SurfMotion Drive(int fps)
            {
                var m=new SurfMotion();
                for(int frame=0;frame<fps*30;frame++)
                    m.Step(1f/fps,new RideCommand(new Vector2(frame<fps?1:frame<fps*2?-1:0,0)),mode);
                return m;
            }
            var a=Drive(30); var b=Drive(60);
            Debug.Log($"Ocean Rush 30s: {a.Distance:F4} m @30 / {b.Distance:F4} m @60");
            if(mode==LaunchMode.Release)
                Assert.That(a.Distance,Is.InRange(150f,570f));
            else
            {
                // Sustained bank on the first natural jump must end both runs on the same landing.
                Assert.IsTrue(a.Landing.Fallen && b.Landing.Fallen);
                Assert.AreEqual(1,a.Jumps);
                Assert.AreEqual(a.Landing.Error,b.Landing.Error,.01f);
            }
            Assert.Less(Mathf.Abs(a.Distance-b.Distance)/a.Distance,.02f);
            Assert.AreEqual(a.Lateral,b.Lateral,.001f);
        }

        [Test]
        public void SteeringStaysInCorridorAndReverses()
        {
            var m=new SurfMotion();
            // Test surface steering in isolation, without launching into a roll.
            m.Step(5,new RideCommand(Vector2.right),LaunchMode.Release);
            Assert.AreEqual(SurfMotion.Limit,m.Lateral);
            m.Step(5,new RideCommand(Vector2.left),LaunchMode.Release);
            Assert.AreEqual(-SurfMotion.Limit,m.Lateral);
        }

        [Test]
        public void CoastShaderCompiles()
        {
            var shader=Resources.Load<Shader>("OceanRushCoast");
            Assert.IsNotNull(shader);
            Assert.IsFalse(ShaderUtil.ShaderHasError(shader));
        }
    }
}
