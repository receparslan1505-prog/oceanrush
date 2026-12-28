using System;
using NUnit.Framework;

namespace OceanRush.Tests
{
    public class WorldWaveTests
    {
        [Test]
        public void WorldsZeroToTwoKeepExistingCast()
        {
            Assert.AreEqual(WaveStyle.Rolling,WorldWave.Of(0));
            Assert.AreEqual(WaveStyle.Steep,WorldWave.Of(1));
            Assert.AreEqual(WaveStyle.Twin,WorldWave.Of(2));
            Assert.AreEqual((WaveStyle)0,WorldWave.Of(0));
            Assert.AreEqual((WaveStyle)1,WorldWave.Of(1));
            Assert.AreEqual((WaveStyle)2,WorldWave.Of(2));
        }

        [Test]
        public void WorldsThreeAndFourAreDefinedStyles()
        {
            Assert.IsTrue(Enum.IsDefined(typeof(WaveStyle),WorldWave.Of(3)));
            Assert.IsTrue(Enum.IsDefined(typeof(WaveStyle),WorldWave.Of(4)));
            Assert.AreEqual(WaveStyle.Steep,WorldWave.Of(3));
            Assert.AreEqual(WaveStyle.Rolling,WorldWave.Of(4));
            Assert.IsFalse(Enum.IsDefined(typeof(WaveStyle),(WaveStyle)3));
            Assert.IsFalse(Enum.IsDefined(typeof(WaveStyle),(WaveStyle)4));
            for(int w=0;w<=4;w++)
                Assert.IsTrue(Enum.IsDefined(typeof(WaveStyle),WorldWave.Of(w)));
        }
    }
}
