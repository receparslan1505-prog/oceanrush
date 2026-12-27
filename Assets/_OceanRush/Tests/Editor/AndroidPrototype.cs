using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace OceanRush.Tests
{
    internal static class AndroidPrototype
    {
        const string Version = "0.7.0";
        const string Request="Library/OceanRush.apk-request";
        [InitializeOnLoadMethod]
        static void OnReload()
        {
            if(File.Exists(Request) && !Application.isBatchMode)
                EditorApplication.delayCall+=Build;
        }

        [MenuItem("Ocean Rush/Build Android prototype")]
        static void Build()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer) return;
            if(EditorApplication.isCompiling || EditorApplication.isUpdating || File.Exists("Library/OceanRush.runchecks"))
            {
                EditorApplication.delayCall+=Build;
                return;
            }
            if(File.Exists(Request)) File.Delete(Request);
            if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)
            {
                Debug.LogError("Switch to Android first.");
                return;
            }
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
            PlayerSettings.bundleVersion=Version;
            PlayerSettings.Android.bundleVersionCode = 9;
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
            PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevel36;
            EditorUserBuildSettings.buildAppBundle=false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject=false;
            Directory.CreateDirectory("Builds");
            Debug.Log("Ocean Rush Android build started");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=new[]{"Assets/Scenes/SampleScene.unity"}, target=BuildTarget.Android,
                locationPathName=$"Builds/OceanRush-{Version}.apk", options=BuildOptions.None
            });
            Debug.Log($"Ocean Rush APK: {report.summary.result}, {report.summary.totalErrors} errors");
        }
    }
}
