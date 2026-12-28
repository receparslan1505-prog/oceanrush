using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace OceanRush.Tests
{
    // Builds a signed Android App Bundle. Upload stays a separate, manual approval.
    // Signing material is read from environment variables and is never written to the project.
    internal static class AndroidBundle
    {
        internal sealed class Request
        {
            public string AppId, Version, Keystore, KeystorePass, Alias, AliasPass;
            public int VersionCode;
            public bool AllowPrototypeId;

            public static Request FromEnvironment()=>new Request
            {
                AppId=Env("OCEANRUSH_APP_ID"),
                Version=Env("OCEANRUSH_VERSION"),
                VersionCode=int.TryParse(Env("OCEANRUSH_VERSION_CODE"),out int c)?c:0,
                Keystore=Env("OCEANRUSH_KEYSTORE"),
                KeystorePass=Env("OCEANRUSH_KEYSTORE_PASS"),
                Alias=Env("OCEANRUSH_KEY_ALIAS"),
                AliasPass=Env("OCEANRUSH_KEY_PASS"),
                AllowPrototypeId=Env("OCEANRUSH_ALLOW_PROTOTYPE_ID")=="1"
            };
            static string Env(string name)=>Environment.GetEnvironmentVariable(name)??"";
        }

        internal static List<string> Validate(Request r,string projectRoot,Func<string,bool> exists)
        {
            var problems=new List<string>();
            if(string.IsNullOrEmpty(r.AppId) || !Regex.IsMatch(r.AppId,@"^[a-zA-Z][a-zA-Z0-9_]*(\.[a-zA-Z][a-zA-Z0-9_]*)+$"))
                problems.Add("OCEANRUSH_APP_ID is missing or invalid");
            else if(!r.AllowPrototypeId && r.AppId.EndsWith(".prototype",StringComparison.OrdinalIgnoreCase))
                problems.Add("Prototype application id needs owner approval (OCEANRUSH_ALLOW_PROTOTYPE_ID=1)");
            if(string.IsNullOrEmpty(r.Version) || !Regex.IsMatch(r.Version,@"^\d+\.\d+\.\d+$"))
                problems.Add("OCEANRUSH_VERSION must look like 1.0.0");
            if(r.VersionCode<1 || r.VersionCode>2100000000) problems.Add("OCEANRUSH_VERSION_CODE is out of range");
            if(string.IsNullOrEmpty(r.Keystore)) problems.Add("OCEANRUSH_KEYSTORE is missing");
            else if(!Path.IsPathRooted(r.Keystore)) problems.Add("OCEANRUSH_KEYSTORE must be an absolute path");
            else
            {
                string key=Path.GetFullPath(r.Keystore);
                string root=Path.GetFullPath(projectRoot).TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar)+Path.DirectorySeparatorChar;
                if(key.StartsWith(root,StringComparison.OrdinalIgnoreCase)) problems.Add("Keystore must live outside the project");
                if(!exists(key)) problems.Add("Keystore file not found");
            }
            if(string.IsNullOrEmpty(r.KeystorePass)) problems.Add("OCEANRUSH_KEYSTORE_PASS is missing");
            if(string.IsNullOrEmpty(r.Alias)) problems.Add("OCEANRUSH_KEY_ALIAS is missing");
            if(string.IsNullOrEmpty(r.AliasPass)) problems.Add("OCEANRUSH_KEY_PASS is missing");
            return problems;
        }

        internal static string OutputPath(Request r)=>$"Builds/OceanRush-{r.Version}-{r.VersionCode}.aab";

        [MenuItem("Ocean Rush/Check Android bundle settings")]
        static void Check()
        {
            var problems=Validate(Request.FromEnvironment(),Directory.GetCurrentDirectory(),File.Exists);
            if(problems.Count==0) Debug.Log("Ocean Rush AAB settings are ready");
            else Debug.LogWarning("Ocean Rush AAB not ready:\n"+string.Join("\n",problems));
        }

        [MenuItem("Ocean Rush/Build Android bundle (AAB)")]
        static void BuildFromMenu()
        {
            if(EditorUtility.DisplayDialog("Ocean Rush AAB","Build a signed Android App Bundle? Nothing is uploaded.","Build","Cancel"))
                Build();
        }

        public static void BuildFromBatch()
        {
            if(!Application.isBatchMode) return;
            EditorApplication.Exit(Build()?0:1);
        }

        static bool Build()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer || EditorApplication.isCompiling || EditorApplication.isUpdating)
            { Debug.LogError("Ocean Rush AAB build blocked: editor busy"); return false; }
            if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)
            { Debug.LogError("Switch to Android first."); return false; }
            var r=Request.FromEnvironment();
            var problems=Validate(r,Directory.GetCurrentDirectory(),File.Exists);
            if(problems.Count>0) { Debug.LogError("Ocean Rush AAB not ready:\n"+string.Join("\n",problems)); return false; }
            string output=OutputPath(r);
            if(File.Exists(output)) { Debug.LogError("Output already exists: "+output); return false; }

            var android=NamedBuildTarget.Android;
            string oldId=PlayerSettings.GetApplicationIdentifier(android),oldVersion=PlayerSettings.bundleVersion;
            int oldCode=PlayerSettings.Android.bundleVersionCode;
            var oldBackend=PlayerSettings.GetScriptingBackend(android);
            var oldArch=PlayerSettings.Android.targetArchitectures;
            var oldSdk=PlayerSettings.Android.targetSdkVersion;
            bool oldCustom=PlayerSettings.Android.useCustomKeystore;
            string oldStore=PlayerSettings.Android.keystoreName,oldAlias=PlayerSettings.Android.keyaliasName;
            bool oldBundle=EditorUserBuildSettings.buildAppBundle,oldExport=EditorUserBuildSettings.exportAsGoogleAndroidProject,oldDev=EditorUserBuildSettings.development;
            try
            {
                PlayerSettings.SetApplicationIdentifier(android,r.AppId);
                PlayerSettings.bundleVersion=r.Version;
                PlayerSettings.Android.bundleVersionCode=r.VersionCode;
                PlayerSettings.SetScriptingBackend(android,ScriptingImplementation.IL2CPP);
                PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
                if((int)oldSdk<36) PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevel36;
                PlayerSettings.Android.useCustomKeystore=true;
                PlayerSettings.Android.keystoreName=Path.GetFullPath(r.Keystore);
                PlayerSettings.Android.keystorePass=r.KeystorePass;
                PlayerSettings.Android.keyaliasName=r.Alias;
                PlayerSettings.Android.keyaliasPass=r.AliasPass;
                EditorUserBuildSettings.buildAppBundle=true;
                EditorUserBuildSettings.exportAsGoogleAndroidProject=false;
                EditorUserBuildSettings.development=false;
                Directory.CreateDirectory("Builds");
                var scenes=new List<string>();
                foreach(var s in EditorBuildSettings.scenes) if(s.enabled) scenes.Add(s.path);
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes=scenes.ToArray(),target=BuildTarget.Android,locationPathName=output,options=BuildOptions.None
                });
                Debug.Log($"Ocean Rush AAB: {report.summary.result}, {report.summary.totalErrors} errors, {output}");
                return report.summary.result==BuildResult.Succeeded;
            }
            finally
            {
                PlayerSettings.Android.keystorePass="";
                PlayerSettings.Android.keyaliasPass="";
                PlayerSettings.Android.keystoreName=oldStore;
                PlayerSettings.Android.keyaliasName=oldAlias;
                PlayerSettings.Android.useCustomKeystore=oldCustom;
                PlayerSettings.SetApplicationIdentifier(android,oldId);
                PlayerSettings.bundleVersion=oldVersion;
                PlayerSettings.Android.bundleVersionCode=oldCode;
                PlayerSettings.SetScriptingBackend(android,oldBackend);
                PlayerSettings.Android.targetArchitectures=oldArch;
                PlayerSettings.Android.targetSdkVersion=oldSdk;
                EditorUserBuildSettings.buildAppBundle=oldBundle;
                EditorUserBuildSettings.exportAsGoogleAndroidProject=oldExport;
                EditorUserBuildSettings.development=oldDev;
                AssetDatabase.SaveAssets();
            }
        }
    }
}
