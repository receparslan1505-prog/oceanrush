using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace OceanRush.Tests
{
    internal static class AndroidPrototype
    {
        const string Version = "0.11.0";
        const string Request="Library/OceanRush.apk-request";
        [InitializeOnLoadMethod]
        static void OnReload()
        {
            if(File.Exists(Request) && !Application.isBatchMode)
                EditorApplication.delayCall+=Build;
        }

        [MenuItem("Ocean Rush/Build Android prototype")]
        static void Build()=>BuildApk($"Builds/OceanRush-{Version}.apk",false);

        public static void BuildOr083FromBatch()
        {
            if(Application.isBatchMode) BuildApk("Builds/OceanRush-or083.apk",true);
        }

        static void BuildApk(string location,bool batch)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer) return;
            if(EditorApplication.isCompiling || EditorApplication.isUpdating || File.Exists("Library/OceanRush.runchecks"))
            {
                if(batch) { Debug.LogError("Ocean Rush Android build blocked"); EditorApplication.Exit(1); return; }
                EditorApplication.delayCall+=Build;
                return;
            }
            if(File.Exists(Request)) File.Delete(Request);
            if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)
            {
                Debug.LogError("Switch to Android first.");
                if(batch) EditorApplication.Exit(1);
                return;
            }
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
            PlayerSettings.bundleVersion=Version;
            PlayerSettings.Android.bundleVersionCode = 13;
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
            PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevel36;
            EditorUserBuildSettings.buildAppBundle=false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject=false;
            Directory.CreateDirectory("Builds");
            Debug.Log("Ocean Rush Android build started");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=new[]{"Assets/Scenes/SampleScene.unity"}, target=BuildTarget.Android,
                locationPathName=location, options=BuildOptions.None
            });
            Debug.Log($"Ocean Rush APK: {report.summary.result}, {report.summary.totalErrors} errors");
            if(batch && report.summary.result!=BuildResult.Succeeded) EditorApplication.Exit(1);
        }
    }
}
