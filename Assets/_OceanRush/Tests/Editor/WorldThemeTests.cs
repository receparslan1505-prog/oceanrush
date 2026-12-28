using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class WorldThemeTests
    {
        [Test]
        public void PalettesMatchCollectionViewAndWorldRoutes()
        {
            var paradise=WorldThemes.For(0);
            Assert.AreEqual("Paradise Bay",paradise.Name);
            Assert.AreEqual("006F88",paradise.WaterHex);
            Assert.AreEqual("FFD399",paradise.Sand);
            Assert.AreEqual("52B94A",paradise.Frond);
            Assert.AreEqual(1f,paradise.Light);
            Assert.AreEqual("FFD399",WorldThemes.SandOf(0));
            Assert.AreEqual("D2745B",WorldThemes.SandOf(1));
            Assert.AreEqual("FF8B91",WorldThemes.SandOf(2));
            Assert.AreEqual("824964",WorldThemes.FrondOf(1));
            Assert.AreEqual("46E2CE",WorldThemes.FrondOf(2));
            var data=WorldRoutes.Read();
            for(int i=0;i<data.worlds.Length;i++)
            {
                var set=data.worlds[i];
                var theme=WorldThemes.For(set.id);
                Assert.AreEqual(set.name,theme.Name);
                Assert.That(theme.WaterHex,Is.EqualTo(set.water.TrimStart('#')).IgnoreCase);
                Assert.That(theme.SkyHex,Is.EqualTo(set.sky.TrimStart('#')).IgnoreCase);
                Assert.That(theme.SunHex,Is.EqualTo(set.sun.TrimStart('#')).IgnoreCase);
                Assert.AreEqual(set.light,theme.Light,.0001f);
            }
            Assert.AreEqual("Paradise Bay",WorldThemes.For(-1).Name);
            Assert.AreEqual(WorldThemes.For(4).Name,WorldThemes.For(99).Name);
        }

        [Test]
        public void EachWorldKeepsDistinctSkyWaterLightAndFog()
        {
            var sky=new HashSet<string>();
            var water=new HashSet<string>();
            var sun=new HashSet<string>();
            var fog=new HashSet<string>();
            var sand=new HashSet<string>();
            var names=new[]{"Paradise Bay","Sunset Coast","Coral Kingdom","Storm Break","Midnight Abyss"};
            for(int w=0;w<WorldThemes.Count;w++)
            {
                var t=WorldThemes.For(w);
                Assert.AreEqual(w,t.Id);
                Assert.AreEqual(names[w],t.Name);
                Assert.IsTrue(sky.Add(t.SkyHex) && water.Add(t.WaterHex) && sun.Add(t.SunHex) && fog.Add(t.FogHex));
                Assert.IsTrue(sand.Add(t.Sand));
                Assert.AreNotEqual(t.Sky,t.Water);
                Assert.AreNotEqual(t.Fog,t.Sun);
                Assert.That(t.Light,Is.InRange(.1f,2f));
                Assert.Greater(t.Sky.maxColorComponent,0);
                Assert.Greater(t.Water.maxColorComponent,0);
            }
            Assert.Greater(WorldThemes.For(1).Sun.maxColorComponent,WorldThemes.For(4).Light);
            Assert.Less(WorldThemes.For(4).Light,WorldThemes.For(2).Light);
        }
    }
}
