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
