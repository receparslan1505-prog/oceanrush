using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class StoreDurabilityTests
    {
        string path;
        [SetUp] public void Open()=>path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid().ToString());
        [TearDown] public void Close()
        {
            foreach(var ext in new[]{"",".tmp",".bak",".lock"})
                if(File.Exists(path+ext)) File.Delete(path+ext);
        }

        [Test]
        public void VersionOneAndTwoUpgradeToThree()
        {
            File.WriteAllText(path,"{\"version\":1,\"record\":70,\"unlocked\":4}");
            var a=new BayStore(path).Load();
            Assert.AreEqual((3,70,4,60),(a.version,a.record,a.unlocked,a.medals.Length));
            File.WriteAllText(path,"{\"version\":2,\"record\":211,\"unlocked\":5,\"medals\":[1,2,3,1,3]}");
            var b=new BayStore(path).Load();
            Assert.AreEqual((3,211,6,60),(b.version,b.record,b.unlocked,b.medals.Length));
            Assert.AreEqual(new[]{6,1,1},b.access);
        }

        [Test]
        public void ProcessDeathKeepsTmpThenBak()
        {
            var store=new BayStore(path);
            var s=BaySave.Fresh();s.record=40;s.mute=true;store.Save(s);
            s.record=88;store.Save(s);
            File.Copy(path,path+".tmp",true);
            File.Delete(path);
            Assert.AreEqual(88,store.Load().record);
            File.WriteAllText(path+".tmp","{");
            File.WriteAllText(path,"broken");
            var recovered=store.Load();
            Assert.AreEqual(40,recovered.record);
            Assert.IsTrue(recovered.mute);
        }

        [Test]
        public void TruncatedAndLockedWritesDoNotDropTheBackup()
        {
            var store=new BayStore(path);
            var s=BaySave.Fresh();s.record=321;store.Save(s);
            File.WriteAllText(path+".tmp","{\"version\":3,\"record\":1");
            Assert.AreEqual(321,store.Load().record);
            using(var hold=new FileStream(path+".lock",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None))
            {
                s.record=400;
                Assert.Throws<IOException>(()=>store.Save(s));
            }
            Assert.AreEqual(321,store.Load().record);
        }

        [Test]
        public void SaveRejectsInvalidProfileAndLeavesThePreviousFile()
        {
            var store=new BayStore(path);
            var s=BaySave.Fresh();s.record=15;store.Save(s);
            s.record=-2;
            Assert.Throws<InvalidDataException>(()=>store.Save(s));
            Assert.AreEqual(15,store.Load().record);
            Assert.IsTrue(File.Exists(path+".bak"));
        }

        [Test]
        public void SavingOverABrokenProfileKeepsTheGoodBackup()
        {
            var store=new BayStore(path);
            var s=BaySave.Fresh();s.record=70;store.Save(s);
            s.record=90;store.Save(s);
            string backup=File.ReadAllText(path+".bak");
            File.WriteAllText(path,"broken");
            var recovered=store.Load();
            Assert.AreEqual(70,recovered.record);
            recovered.record=120;store.Save(recovered);
            Assert.AreEqual(120,store.Load().record);
            Assert.AreEqual(backup,File.ReadAllText(path+".bak"));
            Assert.IsFalse(File.Exists(path+".tmp"));
            File.WriteAllText(path,"{\"version\":3,\"record\":-1}");
            recovered.record=130;store.Save(recovered);
            Assert.AreEqual(backup,File.ReadAllText(path+".bak"));
            recovered.record=140;store.Save(recovered);
            File.WriteAllText(path,"broken");
            Assert.AreEqual(130,store.Load().record);
        }

        [Test]
        public void MissingFilesYieldAFreshProfile()
        {
            var s=new BayStore(path).Load();
            Assert.AreEqual(3,s.version);
            Assert.AreEqual(1,s.unlocked);
            Assert.AreEqual(60,s.medals.Length);
        }
    }
}
