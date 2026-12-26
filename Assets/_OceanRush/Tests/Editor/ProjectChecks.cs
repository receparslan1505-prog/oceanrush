using System.IO;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace OceanRush.Tests
{
    internal sealed class ProjectChecks : ICallbacks
    {
        private const string Request = "Library/OceanRush.runchecks";

        [InitializeOnLoadMethod]
        private static void OnReload()
        {
            if (File.Exists(Request) && !Application.isBatchMode)
                EditorApplication.delayCall += Run;
        }

        [MenuItem("Ocean Rush/Run project checks")]
        private static void Run()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += Run;
                return;
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (File.Exists(Request)) File.Delete(Request);
            Debug.Log($"Ocean Rush checks: {Application.unityVersion}, target {EditorUserBuildSettings.activeBuildTarget}");
            var runner = ScriptableObject.CreateInstance<TestRunnerApi>();
            var reporter = new ProjectChecks();
            runner.RegisterCallbacks(reporter);
            try
            {
                var filter = new Filter { testMode = TestMode.EditMode, assemblyNames = new[] {"OceanRush.Tests"} };
                runner.Execute(new ExecutionSettings(filter) { runSynchronously = true });
            }
            finally
            {
                runner.UnregisterCallbacks(reporter);
                Object.DestroyImmediate(runner);
            }
        }

        public void RunFinished(ITestResultAdaptor result)
        {
            TestRunnerApi.SaveResultToFile(result, Path.GetFullPath("Logs/OceanRush-EditMode.xml"));
            Debug.Log($"Ocean Rush tests: {result.PassCount} passed, {result.FailCount} failed");
        }

        public void RunStarted(ITestAdaptor tests) { }
        public void TestStarted(ITestAdaptor test) { }
        public void TestFinished(ITestResultAdaptor test) { }
    }
}
