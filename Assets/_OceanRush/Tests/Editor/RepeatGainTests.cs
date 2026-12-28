using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public sealed class RepeatGainTests
    {
        static Landing Land(Landing l,Trick kind,float degrees=0)
        {
            l.TakeOff();
            l.Credit(kind);
            l.Resolve(degrees);
            return l;
        }

        static int ScoreLine(params Trick[] line)
        {
            var l=new Landing();
            foreach(var kind in line) l=Land(l,kind);
            return l.Score;
        }

        [Test]
        public void DocumentedRepeatSharesStayFixed()
        {
            Assert.AreEqual(4,Landing.RepeatCap);
            Assert.AreEqual(1,Landing.RepeatShare(Trick.None,Trick.Front,0));
            Assert.AreEqual(2,Landing.RepeatShare(Trick.Front,Trick.Front,1));
            Assert.AreEqual(3,Landing.RepeatShare(Trick.Front,Trick.Front,2));
            Assert.AreEqual(4,Landing.RepeatShare(Trick.Front,Trick.Front,3));
            Assert.AreEqual(4,Landing.RepeatShare(Trick.Front,Trick.Front,4));
            Assert.AreEqual(1,Landing.RepeatShare(Trick.Front,Trick.Back,3));
            Assert.AreEqual(300,Landing.RepeatAward(Trick.None,Trick.Front,0));
            Assert.AreEqual(150,Landing.RepeatAward(Trick.Front,Trick.Front,1));
            Assert.AreEqual(100,Landing.RepeatAward(Trick.Front,Trick.Front,2));
            Assert.AreEqual(75,Landing.RepeatAward(Trick.Front,Trick.Front,3));
            Assert.AreEqual(75,Landing.RepeatAward(Trick.Front,Trick.Front,4));
        }

        [Test]
        public void FirstRepeatAndVarietyStaySeparate()
        {
            var l=new Landing();
            l.TakeOff();
            l.Credit(Trick.Front);
            Assert.AreEqual(400,l.Pending);
            l.Resolve(0);
            Assert.AreEqual(1,l.Repeats);
            Assert.AreEqual(Trick.Front,l.Last);

            l.TakeOff();
            l.Credit(Trick.Front);
            Assert.AreEqual(250,l.Pending);
            l.Resolve(0);
            Assert.AreEqual(2,l.Repeats);

            l.TakeOff();
            l.Credit(Trick.Front);
            Assert.AreEqual(200,l.Pending);
            l.Resolve(0);
            Assert.AreEqual(3,l.Repeats);

            l.TakeOff();
            l.Credit(Trick.Front);
            Assert.AreEqual(175,l.Pending);
            l.Resolve(0);
            Assert.AreEqual(4,l.Repeats);

            l.TakeOff();
            l.Credit(Trick.Front);
            Assert.AreEqual(175,l.Pending);
            l.Resolve(0);

            l.TakeOff();
            l.Credit(Trick.Back);
            Assert.AreEqual(400,l.Pending);
            l.Resolve(0);
            Assert.AreEqual(1,l.Repeats);
            Assert.AreEqual(Trick.Back,l.Last);

            l.TakeOff();
            l.Credit(Trick.Front);
            Assert.AreEqual(400,l.Pending);
        }

        [Test]
        public void FallResetsTheRepeatCounter()
        {
            var l=new Landing();
            l=Land(l,Trick.Front);
            l=Land(l,Trick.Front);
            l=Land(l,Trick.Front);
            Assert.AreEqual(3,l.Repeats);
            int before=l.Score;
            l.TakeOff();
            l.Credit(Trick.Front);
            Assert.AreEqual(175,l.Pending);
            l.Resolve(41);
            Assert.IsTrue(l.Fallen);
            Assert.AreEqual(0,l.Combo);
            Assert.AreEqual(0,l.Repeats);
            Assert.AreEqual(Trick.None,l.Last);
            Assert.AreEqual(before,l.Score);

            var again=new Landing();
            again.TakeOff();
            again.Credit(Trick.Front);
            Assert.AreEqual(400,again.Pending);
        }

        [Test]
        public void SameJumpStillPaysTheSameTrickOnce()
        {
            var l=new Landing();
            l.TakeOff();
            l.Credit(Trick.Front);
            l.Credit(Trick.Front);
            Assert.AreEqual(1,l.Chain);
            Assert.AreEqual(400,l.Pending);
            l.Resolve(0);

            l.TakeOff();
            l.Credit(Trick.Front);
            l.Credit(Trick.Front);
            Assert.AreEqual(1,l.Chain);
            Assert.AreEqual(250,l.Pending);
        }

        [Test]
        public void VarietyPaysMoreThanRepeatingTheSameTrick()
        {
            int spam=ScoreLine(Trick.Front,Trick.Front,Trick.Front,Trick.Front);
            int mixed=ScoreLine(Trick.Front,Trick.Back,Trick.Spin,Trick.Grab);
            Assert.Greater(mixed,spam);
            Assert.AreEqual(400+250+200+175,100+Landing.RepeatAward(Trick.None,Trick.Front,0)
                +100+Landing.RepeatAward(Trick.Front,Trick.Front,1)
                +100+Landing.RepeatAward(Trick.Front,Trick.Front,2)
                +100+Landing.RepeatAward(Trick.Front,Trick.Front,3));
        }

        [Test]
        public void RepeatRuleLeavesLandingFlowChainBalanceAndRiskAlone()
        {
            Assert.AreEqual(Grade.Perfect,Landing.Evaluate(0));
            Assert.AreEqual(40f,Landing.FallLimit);
            Assert.AreEqual(49f,SurfMotion.BalanceWindow);
            Assert.AreEqual(11.27f,SurfMotion.StreakTrialSpeed(0),.02f);
            Assert.AreEqual(75,SurfMotion.ReefNearScore);
            Assert.AreEqual(250,WaterSkills.TubeBase);
            Assert.AreEqual(600,WaterSkills.TubeMax);
            var landing=new Landing();
            landing.TakeOff();
            landing.Credit(Trick.Spin);
            landing.Credit(Trick.Spin540);
            Assert.AreEqual(1,landing.Chain);
            for(int i=0;i<3;i++){landing.TakeOff();landing.Resolve(6);}
            landing.TakeOff();
            landing.Credit(Trick.Spin);
            landing.Credit(Trick.Spin540);
            Assert.AreEqual(2,landing.Chain);
            Assert.AreEqual(690,landing.Pending);
        }
    }
}
