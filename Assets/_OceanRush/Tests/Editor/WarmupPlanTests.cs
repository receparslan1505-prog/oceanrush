using System.Collections.Generic;
using NUnit.Framework;

namespace OceanRush.Tests
{
    public class WarmupPlanTests
    {
        [Test]
        public void PumpSplitsNamedJobsAcrossFrames()
        {
            var ran=new List<string>();
            var plan=WarmupPlan.Named(ran.Add);
            Assert.AreEqual(WarmupPlan.Labels.Length,plan.Remaining);
            Assert.AreEqual(0,plan.Completed);
            Assert.AreEqual(2,plan.Pump(2));
            Assert.AreEqual(2,plan.Completed);
            Assert.AreEqual(WarmupPlan.Labels.Length-2,plan.Remaining);
            Assert.AreEqual(WarmupPlan.Labels[0],ran[0]);
            Assert.AreEqual(0,plan.Pump(0));
            while(!plan.Finished) plan.Pump(3);
            Assert.AreEqual(0,plan.Remaining);
            Assert.AreEqual(WarmupPlan.Labels.Length,plan.Completed);
            CollectionAssert.AreEqual(WarmupPlan.Labels,ran);
            Assert.AreEqual(0,plan.Pump(4));
        }
    }
}
