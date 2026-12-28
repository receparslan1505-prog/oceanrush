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
            Assert.AreEqual(1,QualityTier.WaterQuality(false,band));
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

        [Test]
        public void DeviceBandIsCachedAndSyncDoesNotAllocate()
        {
            var expected=QualityTier.Recommend(QualityTier.Probe());
            Assert.AreEqual(expected,QualityTier.Device);
            Assert.AreEqual(QualityBand.Eco,QualityTier.FromGpu("MALI-G52"));
            var hold=new QualityHold();
            hold.Update(QualityTier.Device,16,1);
            QualityTier.FromGpu("Adreno (TM) 730");
            long before=System.GC.GetAllocatedBytesForCurrentThread();
            for(int i=0;i<100;i++)
            {
                var band=hold.Update(QualityTier.Device,i%2==0?16:34,.75f);
                QualityTier.Remember(false,band);
                QualityTier.WaterQuality(false,band);
                QualityTier.FromGpu("Adreno (TM) 730");
            }
            Assert.AreEqual(0,System.GC.GetAllocatedBytesForCurrentThread()-before);
            Assert.IsNull(typeof(QualityTier).Assembly.GetType("OceanRush.QualityGate"));
        }

        [Test]
        public void HoldWaitsBeforeDroppingAndNeedsMarginToRise()
        {
            var hold=new QualityHold();
            Assert.AreEqual(QualityBand.High,hold.Update(QualityBand.High,0,0));
            Assert.AreEqual(QualityBand.High,hold.Update(QualityBand.High,24,QualityHold.DropDelay-1));
            Assert.AreEqual(QualityBand.High,hold.Update(QualityBand.High,16,1));
            Assert.AreEqual(QualityBand.High,hold.Update(QualityBand.High,24,QualityHold.DropDelay-1));
            Assert.AreEqual(QualityBand.Balanced,hold.Update(QualityBand.High,24,1));
            for(int i=0;i<60;i++)
                Assert.AreEqual(QualityBand.Balanced,hold.Update(QualityBand.High,QualityTier.BalancedMs-1,1));
            Assert.AreEqual(QualityBand.Balanced,hold.Update(QualityBand.High,0,100));
            int fast=QualityTier.BalancedMs-QualityHold.HysteresisMs-1;
            Assert.AreEqual(QualityBand.Balanced,hold.Update(QualityBand.High,fast,QualityHold.RiseDelay-1));
            Assert.AreEqual(QualityBand.High,hold.Update(QualityBand.High,fast,1));
            var weak=new QualityHold();
            Assert.AreEqual(QualityBand.Eco,weak.Update(QualityBand.Eco,0,0));
            Assert.AreEqual(QualityBand.Eco,weak.Update(QualityBand.Eco,10,100));
        }
    }
}
