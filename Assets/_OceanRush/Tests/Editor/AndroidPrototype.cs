using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace OceanRush.Tests
{
    internal static class AndroidPrototype
    {
        internal const string Version = "0.12.0";
        internal const int VersionCode = 14;
        internal const string SplashPath="Assets/_OceanRush/Runtime/Resources/"+SurfRide.LoadingArt+".png";

        static void ApplySplash()
        {
            var importer=AssetImporter.GetAtPath(SplashPath) as TextureImporter;
            if(importer!=null && (importer.mipmapEnabled || importer.npotScale!=TextureImporterNPOTScale.None))
            {
                importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;
                importer.wrapMode=TextureWrapMode.Clamp;importer.SaveAndReimport();
            }
            var art=AssetDatabase.LoadAssetAtPath<Texture2D>(SplashPath);
            PlayerSettings.SplashScreen.show=false;
            PlayerSettings.SplashScreen.backgroundColor=SurfRide.LoadingTint;
            var settings=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            var splash=settings.FindProperty("androidSplashScreen");
            if(splash!=null && art){splash.objectReferenceValue=art;settings.FindProperty("AndroidSplashScreenScale").intValue=2;settings.ApplyModifiedPropertiesWithoutUndo();}
        }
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

        public static void BuildFromBatch()
        {
            if(!Application.isBatchMode)return;
            var args=System.Environment.GetCommandLineArgs();
            int i=System.Array.IndexOf(args,"-oceanrushApk");
            string name=i>=0 && i+1<args.Length?args[i+1]:"";
            if(!System.Text.RegularExpressions.Regex.IsMatch(name,@"\AOceanRush-[a-zA-Z0-9_.-]+\.apk\z"))
                throw new BuildFailedException("Expected -oceanrushApk OceanRush-<name>.apk");
            BuildApk(Path.Combine("Builds",name),true);
        }

        static void BuildApk(string location,bool batch)
        {
            if(batch && File.Exists(location))throw new BuildFailedException("APK already exists: "+location);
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
            PlayerSettings.Android.bundleVersionCode = VersionCode;
            ApplySplash();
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
