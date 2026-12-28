using NUnit.Framework;

namespace OceanRush.Tests
{
    public class QualityTierTests
    {
        [Test]
        public void UserEcoWinsOverHighHardware()
        {
            var hint=new DeviceHint(8192,"Adreno (TM) 730",12);
            var band=QualityTier.Recommend(hint);
            Assert.AreEqual(QualityBand.High,band);
            Assert.AreEqual(0,QualityTier.WaterQuality(true,band));
            Assert.AreEqual(30,QualityTier.TargetFps(true));
            Assert.AreEqual(2,QualityTier.WaterQuality(false,band));
            Assert.AreEqual(60,QualityTier.TargetFps(false));
        }

        [Test]
        public void WeakGpuAndLowMemorySelectEco()
        {
            Assert.AreEqual(QualityBand.Eco,QualityTier.Recommend(new DeviceHint(2800,"Mali-G52",18)));
            Assert.AreEqual(QualityBand.Eco,QualityTier.Recommend(new DeviceHint(8000,"Adreno 610",14)));
            Assert.AreEqual(0,QualityTier.WaterQuality(false,QualityBand.Eco));
        }

        [Test]
        public void MidRangeAndSlowFramesStayBalanced()
        {
            Assert.AreEqual(QualityBand.Balanced,QualityTier.Recommend(new DeviceHint(4096,"Adreno (TM) 640",16)));
            Assert.AreEqual(QualityBand.Balanced,QualityTier.Recommend(new DeviceHint(8192,"Adreno (TM) 730",24)));
            Assert.AreEqual(1,QualityTier.WaterQuality(false,QualityBand.Balanced));
        }

        [Test]
        public void MeasuredFrameTimeCanDropAHighGpu()
        {
            var gpu=new DeviceHint(8192,"Adreno (TM) 730",null);
            Assert.AreEqual(QualityBand.High,QualityTier.Recommend(gpu));
            Assert.AreEqual(QualityBand.Eco,QualityTier.Recommend(new DeviceHint(8192,"Adreno (TM) 730",34)));
            Assert.AreEqual(QualityBand.High,QualityTier.FromFrame(null));
        }

        [Test]
        public void RememberKeepsUserEcoAsLastBand()
        {
            QualityTier.Remember(true,QualityBand.High);
            Assert.IsTrue(QualityTier.LastUserEco);
            Assert.AreEqual(QualityBand.Eco,QualityTier.Last);
            QualityTier.Remember(false,QualityBand.Balanced);
            Assert.IsFalse(QualityTier.LastUserEco);
            Assert.AreEqual(QualityBand.Balanced,QualityTier.Last);
        }
    }
}
