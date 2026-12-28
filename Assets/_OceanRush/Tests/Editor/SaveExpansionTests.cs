using System;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class SaveExpansionTests
    {
        static BaySave Grown()
        {
            var s=BaySave.Fresh();
            s.medals[19]=2;
            s.medals[59]=3;
            s.access=new[]{20,20,20};
            s.ownedWorlds=7;
            s.world=2;
            s.coins=400;
            s.xp=90;
            s.paidRun=11;
            s.unlocked=20;
            s.record=700;
            return s;
        }

        [Test]
        public void ConvertsV3WithoutMutatingSource()
        {
            var source=Grown();
            var medals=source.medals;
            string before=JsonUtility.ToJson(source);
            var exp=SaveExpansion.FromV3(source);
            Assert.AreEqual(before,JsonUtility.ToJson(source));
            Assert.AreSame(medals,source.medals);
            Assert.AreEqual(60,source.medals.Length);
            Assert.AreEqual(3,source.access.Length);
            Assert.AreEqual(3,source.version);
            Assert.AreNotSame(source,exp.Kept);
            Assert.AreEqual(3,exp.Kept.version);
            Assert.AreEqual(60,exp.Kept.medals.Length);
            Assert.AreEqual(SaveExpansion.Version,exp.Draft.version);
            Assert.AreEqual(100,exp.Draft.medals.Length);
            Assert.AreEqual(5,exp.Draft.access.Length);
            Assert.AreEqual(2,exp.Draft.medals[19]);
            Assert.AreEqual(3,exp.Draft.medals[59]);
            Assert.AreEqual(0,exp.Draft.medals[60]);
            Assert.AreEqual(0,exp.Draft.medals[99]);
            Assert.AreEqual(new[]{20,20,20,1,1},exp.Draft.access);
            Assert.AreEqual(7,exp.Draft.ownedWorlds);
            Assert.AreEqual(20,exp.Draft.unlocked);
            Assert.AreEqual((400,90,11L,700,2),(exp.Draft.coins,exp.Draft.xp,exp.Draft.paidRun,exp.Draft.record,exp.Draft.world));
            Assert.IsTrue(SaveExpansion.IsV4(exp.Draft));
            exp.Draft.medals[0]=3;
            Assert.AreEqual(0,source.medals[0]);
            Assert.AreEqual(0,exp.Kept.medals[0]);
            var back=exp.Revert();
            Assert.AreEqual(3,back.version);
            Assert.AreEqual(60,back.medals.Length);
            Assert.AreEqual(before,JsonUtility.ToJson(source));
        }

        [Test]
        public void StageBoundariesFollowOwnershipAndAccess()
        {
            var draft=SaveExpansion.FromV3(Grown()).Draft;
            Assert.IsTrue(SaveExpansion.CanPlay(draft,19));
            Assert.IsTrue(SaveExpansion.CanPlay(draft,20));
            Assert.IsTrue(SaveExpansion.CanPlay(draft,59));
            Assert.IsFalse(SaveExpansion.CanPlay(draft,60));
            Assert.IsFalse(SaveExpansion.CanPlay(draft,79));
            Assert.IsFalse(SaveExpansion.CanPlay(draft,80));
            Assert.IsFalse(SaveExpansion.CanPlay(draft,99));
            Assert.IsFalse(SaveExpansion.CanPlay(draft,100));
            Assert.IsFalse(SaveExpansion.CanPlay(draft,-1));
            Assert.IsTrue(SaveExpansion.SpecialMode(-1));
            Assert.IsTrue(SaveExpansion.CareerIndex(99));
            Assert.IsFalse(SaveExpansion.CareerIndex(100));
            draft.ownedWorlds=31;
            draft.access=new[]{20,20,20,20,20};
            Assert.IsTrue(SaveExpansion.IsV4(draft));
            Assert.IsTrue(SaveExpansion.CanPlay(draft,60));
            Assert.IsTrue(SaveExpansion.CanPlay(draft,79));
            Assert.IsTrue(SaveExpansion.CanPlay(draft,80));
            Assert.IsTrue(SaveExpansion.CanPlay(draft,99));
            Assert.IsFalse(SaveExpansion.CanPlay(draft,100));
            draft.access[3]=1;
            draft.access[4]=1;
            Assert.IsTrue(SaveExpansion.CanPlay(draft,60));
            Assert.IsFalse(SaveExpansion.CanPlay(draft,61));
            Assert.IsTrue(SaveExpansion.CanPlay(draft,80));
            Assert.IsFalse(SaveExpansion.CanPlay(draft,81));
        }

        [Test]
        public void RejectsCorruptInputAndSecondConversion()
        {
            Assert.IsFalse(SaveExpansion.TryFromV3(null,out _));
            Assert.IsFalse(SaveExpansion.TryFromV3(new BaySave{version=2,medals=new int[5],access=new[]{1,1,1}},out _));
            var broken=BaySave.Fresh();
            broken.medals=new int[59];
            Assert.IsFalse(SaveExpansion.TryFromV3(broken,out _));
            broken=BaySave.Fresh();
            broken.access=new[]{1,1};
            Assert.IsFalse(SaveExpansion.TryFromV3(broken,out _));
            broken=BaySave.Fresh();
            broken.world=3;
            Assert.IsFalse(SaveExpansion.TryFromV3(broken,out _));
            var exp=SaveExpansion.FromV3(Grown());
            Assert.IsFalse(SaveExpansion.TryFromV3(exp.Draft,out _));
            var loaded=JsonUtility.FromJson<BaySave>(JsonUtility.ToJson(exp.Draft));
            Assert.IsTrue(SaveExpansion.IsV4(loaded));
            Assert.IsFalse(SaveExpansion.TryFromV3(loaded,out _));
            Assert.IsTrue(SaveExpansion.IsV4(SaveExpansion.PreviewFresh()));
            Assert.AreEqual(100,SaveExpansion.PreviewFresh().medals.Length);
            Assert.AreEqual(5,SaveExpansion.PreviewFresh().access.Length);
            Assert.AreEqual(1,SaveExpansion.PreviewFresh().ownedWorlds);
        }

        [Test]
        public void MasksNewWorldBitsAndKeepsLowerThree()
        {
            var s=BaySave.Fresh();
            s.ownedWorlds=1|2|8|16;
            s.world=1;
            s.access=new[]{6,1,1};
            var draft=SaveExpansion.FromV3(s).Draft;
            Assert.AreEqual(3,draft.ownedWorlds);
            Assert.AreEqual(1,draft.world);
            Assert.AreEqual(1,draft.access[3]);
            Assert.AreEqual(1,draft.access[4]);
            Assert.IsFalse(SaveExpansion.CanPlay(draft,60));
            Assert.IsFalse(SaveExpansion.CanPlay(draft,80));
        }
    }
}
