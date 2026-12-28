using System;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace OceanRush.Tests
{
    public class ReleaseTests
    {
        static AndroidBundle.Request Valid()=>new AndroidBundle.Request
        {
            AppId="com.example.oceanrush",Version="1.0.0",VersionCode=20,
            Keystore=Path.Combine(Path.GetTempPath(),"oceanrush-keys","upload.jks"),
            KeystorePass="x",Alias="upload",AliasPass="y"
        };
        static string Root=>Path.Combine(Path.GetTempPath(),"oceanrush-project");

        [Test] public void CreditsSplitIntoOneEntryPerModel()
        {
            string text=Resources.Load<TextAsset>("ReefCredits").text;
            StringAssert.DoesNotContain("\r",text);
            var sources=text.Trim().Split(new[]{"\n\n"},StringSplitOptions.None);
            Assert.AreEqual(10,sources.Length);
            foreach(var s in sources)
            {
                var info=s.Split('\n');
                Assert.AreEqual(3,info.Length,s);
                StringAssert.Contains("https://sketchfab.com/",info[1]);
                StringAssert.StartsWith("CC-BY-4.0",info[2]);
            }
        }

        [Test] public void PlayerStaysOfflineAndKeyless()
        {
            Assert.IsFalse(PlayerSettings.Android.forceInternetPermission);
            Assert.IsFalse(PlayerSettings.Android.forceSDCardPermission);
            Assert.IsFalse(PlayerSettings.enableCrashReportAPI);
            Assert.IsFalse(PlayerSettings.Android.useCustomKeystore);
            Assert.IsTrue(string.IsNullOrEmpty(PlayerSettings.Android.keystoreName));
            Assert.IsFalse(string.IsNullOrEmpty(PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android)));
            string connect=File.ReadAllText("ProjectSettings/UnityConnectSettings.asset");
            StringAssert.DoesNotContain("m_Enabled: 1",connect);
            StringAssert.Contains("m_EnableCloudDiagnosticsReporting: 0",connect);
        }

        [Test] public void BuildOutputsAndKeysAreIgnored()
        {
            var ignore=File.ReadAllLines(".gitignore");
            foreach(string rule in new[]{"*.aab","*.apk","*.keystore","*.jks","*.p12"})
                CollectionAssert.Contains(ignore,rule);
        }

        [Test] public void BundleRequestNeedsSigningAndIdentity()
        {
            Assert.IsEmpty(AndroidBundle.Validate(Valid(),Root,_=>true));
            Assert.AreEqual(7,AndroidBundle.Validate(new AndroidBundle.Request(),Root,_=>true).Count);
            Assert.AreEqual("Builds/OceanRush-1.0.0-20.aab",AndroidBundle.OutputPath(Valid()));
            var r=Valid();r.AppId="com.oceanrush.prototype";
            Assert.AreEqual(1,AndroidBundle.Validate(r,Root,_=>true).Count);
            r.AllowPrototypeId=true;
            Assert.IsEmpty(AndroidBundle.Validate(r,Root,_=>true));
            r=Valid();r.Version="1.0";r.VersionCode=0;
            Assert.AreEqual(2,AndroidBundle.Validate(r,Root,_=>true).Count);
        }

        [Test] public void BundleKeystoreMustExistOutsideTheProject()
        {
            var r=Valid();
            Assert.AreEqual(1,AndroidBundle.Validate(r,Root,_=>false).Count);
            r.Keystore=Path.Combine(Root,"upload.jks");
            Assert.AreEqual(1,AndroidBundle.Validate(r,Root,_=>true).Count);
            r.Keystore="upload.jks";
            Assert.AreEqual(1,AndroidBundle.Validate(r,Root,_=>true).Count);
        }

        [Test] public void LocalErrorLogIsCappedAndDeduplicated()
        {
            string p=Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString());
            try
            {
                using var log=new LocalErrorLog(p,"1.0.0");
                var at=new DateTime(2026,12,28,0,0,0,DateTimeKind.Utc);
                Assert.IsFalse(log.Record("hello","",LogType.Log,at));
                Assert.IsFalse(log.Record("careful","",LogType.Warning,at));
                Assert.IsTrue(log.Record("boom","at X",LogType.Exception,at));
                Assert.IsFalse(log.Record("boom","at X",LogType.Exception,at));
                for(int i=0;i<50;i++) log.Record("e"+i+new string('a',3000),"",LogType.Error,at);
                Assert.AreEqual(LocalErrorLog.MaxEntries,log.Entries.Count);
                Assert.Less(log.Entries[1].Length,LocalErrorLog.MaxLength+100);
                StringAssert.Contains("2026-12-28 00:00:00Z] 1.0.0 Exception: boom",File.ReadAllText(p));
            }
            finally { File.Delete(p); }
        }
    }
}
