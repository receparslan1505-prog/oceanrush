using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class CollectibleTests
    {
        [Test]
        public void GoldAndRiskUseDifferentShapes()
        {
            var gold=CollectibleMark.BuildGold();
            var risk=CollectibleMark.BuildRisk();
            try
            {
                Assert.AreEqual("Gold star",gold.name);
                Assert.AreEqual("Coral coin",risk.name);
                Assert.AreNotEqual(gold.vertexCount,risk.vertexCount);
                Assert.Greater(gold.bounds.size.y,gold.bounds.size.z*2f);
                Assert.Greater(risk.bounds.size.x,risk.bounds.size.z*2f);
                Assert.Greater(gold.bounds.size.y,risk.bounds.size.y);
            }
            finally
            {
                Object.DestroyImmediate(gold);
                Object.DestroyImmediate(risk);
            }
        }

        [Test]
        public void DistantMarksGrowAndKeepGoldLarger()
        {
            Assert.Greater(CollectibleMark.Scale(true,48),CollectibleMark.Scale(true,4));
            Assert.Greater(CollectibleMark.Scale(false,48),CollectibleMark.Scale(false,4));
            Assert.Greater(CollectibleMark.Scale(true,40),CollectibleMark.Scale(false,40));
            Assert.AreEqual(1f,CollectibleMark.Scale(true,0),.01f);
            Assert.Less(CollectibleMark.Scale(false,0),1f);
        }

        [Test]
        public void DistantScaleStaysWithinLimit()
        {
            foreach(float distance in new[]{48f,80f,500f})
            {
                Assert.LessOrEqual(CollectibleMark.Scale(true,distance),1.8f+1e-4f);
                Assert.LessOrEqual(CollectibleMark.Scale(false,distance)/CollectibleMark.Scale(false,0),1.8f+1e-4f);
            }
            Assert.IsFalse(CollectibleMark.Far(25.9f));
            Assert.IsTrue(CollectibleMark.Far(26f));
        }

        [Test]
        public void MarkFacesAndNormalsPointOutward()
        {
            foreach(var mesh in new[]{CollectibleMark.BuildGold(),CollectibleMark.BuildRisk()})
            {
                try
                {
                    var v=mesh.vertices;var n=mesh.normals;var t=mesh.triangles;
                    Assert.AreEqual(v.Length,n.Length);
                    float volume=0;
                    for(int i=0;i<t.Length;i+=3)
                    {
                        Vector3 a=v[t[i]],b=v[t[i+1]],c=v[t[i+2]];
                        var face=Vector3.Cross(b-a,c-a);
                        Assert.Greater(face.sqrMagnitude,1e-10f,mesh.name);
                        var centre=(a+b+c)/3-mesh.bounds.center;
                        Assert.Greater(Vector3.Dot(face,centre),0,$"{mesh.name} face {i/3}");
                        for(int k=0;k<3;k++)
                            Assert.Greater(Vector3.Dot(n[t[i+k]],face.normalized),.99f,$"{mesh.name} normal {i/3}");
                        volume+=Vector3.Dot(a,Vector3.Cross(b,c))/6;
                    }
                    Assert.Greater(volume,0,mesh.name);
                }
                finally { Object.DestroyImmediate(mesh); }
            }
        }

        [Test]
        public void DistantTintsRaiseHueGapBetweenGoldAndRisk()
        {
            Assert.AreEqual(CollectibleMark.GoldNear,CollectibleMark.Hex(true,0));
            Assert.AreEqual(CollectibleMark.RiskNear,CollectibleMark.Hex(false,0));
            Assert.AreEqual(CollectibleMark.GoldFar,CollectibleMark.Hex(true,80));
            Assert.AreEqual(CollectibleMark.RiskFar,CollectibleMark.Hex(false,80));
            Assert.AreNotEqual(CollectibleMark.Hex(true,80),CollectibleMark.Hex(false,80));
            Assert.GreaterOrEqual(CollectibleMark.HueGap(80),CollectibleMark.HueGap(0));
            Assert.Greater(CollectibleMark.HueGap(80),.15f);
        }

        [Test]
        public void SlotParityMatchesPickupKind()
        {
            Assert.IsTrue(CollectibleMark.Gold(0));
            Assert.IsFalse(CollectibleMark.Gold(1));
            Assert.IsTrue(CollectibleMark.Gold(10));
        }
    }
}
