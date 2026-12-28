using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class BadgeLedgerTests
    {
        static readonly DateTime Day=new DateTime(2026,12,28,12,0,0,DateTimeKind.Utc);
        string path;

        [SetUp]
        public void Open()
        {
            path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
            Assert.IsFalse(path.StartsWith(Application.persistentDataPath,StringComparison.OrdinalIgnoreCase));
        }

        [TearDown]
        public void Close()
        {
            foreach(var ext in new[]{"",".tmp",".bak"})
                if(File.Exists(path+ext)) File.Delete(path+ext);
        }

        static SurfMotion Ridden(float metres=40)
        {
            var m=new SurfMotion{Profile=new BreakProfile(WaveStyle.Rolling,137)};
            for(int i=0;i<2400 && m.Distance<metres && !m.Landing.Fallen;i++)
                m.Step(.05f,new RideCommand(Vector2.zero,true));
            return m;
        }

        [Test]
        public void RecordsARideOnceUntilRestart()
        {
            var ledger=new BadgeLedger(path);
            var first=ledger.Service;
            var motion=Ridden();
            Assert.GreaterOrEqual(motion.Distance,BadgeLedger.MinDistance);
            var route=new BayRoute{Width=1.8f,Seed=0,World=0};
            var a=ledger.CloseRide(motion,route,SessionMode.Career,0,4,false,Day);
            Assert.Greater(a.Count,0);
            Assert.AreEqual(1,ledger.Service.Value(AchievementStat.Runs));
            Assert.AreSame(first,ledger.Service);
            Assert.AreEqual(2,ledger.Service.NextRunId);
            Assert.AreEqual(0,ledger.CloseRide(motion,route,SessionMode.Career,0,4,false,Day).Count);
            Assert.AreEqual(1,ledger.Service.Value(AchievementStat.Runs));
            Assert.AreEqual(2,ledger.Service.NextRunId);
            ledger.BeginRide();
            ledger.CloseRide(motion,route,SessionMode.Endless,0,-1,false,Day);
            Assert.AreEqual(2,ledger.Service.Value(AchievementStat.Runs));
            Assert.AreEqual(3,ledger.Service.NextRunId);
            Assert.AreSame(first,ledger.Service);
            var reloaded=new AchievementStore(path).Load();
            Assert.AreEqual(2,reloaded.Value(AchievementStat.Runs));
        }

        [Test]
        public void SkipsPracticeLobbyAndEmptyRuns()
        {
            var ledger=new BadgeLedger(path);
            var motion=Ridden();
            var route=new BayRoute{Width=1.8f,Seed=0,World=0};
            Assert.AreEqual(0,ledger.CloseRide(motion,route,SessionMode.Practice,0,-3,false,Day).Count);
            Assert.AreEqual(0,ledger.CloseRide(motion,route,SessionMode.Career,0,0,true,Day).Count);
            Assert.AreEqual(0,ledger.CloseRide(new SurfMotion(),null,SessionMode.Endless,0,-1,false,Day).Count);
            Assert.AreEqual(0,ledger.Service.Value(AchievementStat.Runs));
            Assert.IsFalse(File.Exists(path));
        }

        [Test]
        public void CareerResetClearsJsonTmpAndBak()
        {
            var ledger=new BadgeLedger(path);
            var motion=Ridden();
            ledger.CloseRide(motion,null,SessionMode.Endless,0,-1,false,Day);
            File.Copy(path,path+".tmp",true);
            File.Copy(path,path+".bak",true);
            Assert.IsTrue(File.Exists(path) && File.Exists(path+".tmp") && File.Exists(path+".bak"));
            var held=ledger.Service;
            ledger.ResetCareer();
            Assert.IsFalse(File.Exists(path));
            Assert.IsFalse(File.Exists(path+".tmp"));
            Assert.IsFalse(File.Exists(path+".bak"));
            Assert.AreEqual(0,ledger.Service.Value(AchievementStat.Runs));
            Assert.AreNotSame(held,ledger.Service);
            Assert.AreEqual(0,new AchievementStore(path).Load().Value(AchievementStat.Runs));
        }
    }
}
