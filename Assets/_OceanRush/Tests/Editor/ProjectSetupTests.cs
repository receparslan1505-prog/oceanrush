using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace OceanRush.Tests
{
    public class ProjectSetupTests
    {
        [TestCase(1920, 1080, 60)]
        [TestCase(2400, 1080, 90)]
        [TestCase(2048, 1536, 32)]
        public void LayoutFollowsNotchOnBothSides(int width, int height, int notch)
        {
            var root = new GameObject("Screen", typeof(RectTransform));
            try
            {
                var screen = (RectTransform)root.transform;
                screen.sizeDelta = new Vector2(width, height);
                var panel = new GameObject("HUD", typeof(RectTransform), typeof(SafeAreaPanel));
                var rect = (RectTransform)panel.transform;
                rect.SetParent(screen, false);
                var corners = new Vector3[4];
                foreach (int left in new[] {notch, 0})
                {
                    var area = new Rect(left, 24, width - notch, height - 32);
                    panel.GetComponent<SafeAreaPanel>().Apply(width, height, area);
                    Assert.AreEqual(Vector2.zero, rect.anchoredPosition);
                    rect.GetWorldCorners(corners);
                    Assert.AreEqual(area.xMin, corners[0].x - screen.rect.xMin, 0.01f);
                    Assert.AreEqual(area.yMin, corners[0].y - screen.rect.yMin, 0.01f);
                    Assert.AreEqual(area.xMax, corners[2].x - screen.rect.xMin, 0.01f);
                    Assert.AreEqual(area.yMax, corners[2].y - screen.rect.yMin, 0.01f);
                }
            }
            finally { Object.DestroyImmediate(root); }
        }

        [Test]
        public void BothLandscapeOrientationsOnly()
        {
            Assert.AreEqual(UIOrientation.AutoRotation, PlayerSettings.defaultInterfaceOrientation);
            Assert.IsTrue(PlayerSettings.allowedAutorotateToLandscapeLeft);
            Assert.IsTrue(PlayerSettings.allowedAutorotateToLandscapeRight);
            Assert.IsFalse(PlayerSettings.allowedAutorotateToPortrait);
            Assert.IsFalse(PlayerSettings.allowedAutorotateToPortraitUpsideDown);
        }

        [Test]
        public void LaunchSceneHasCameraAndSafePanel()
        {
            Assert.IsNotNull(GraphicsSettings.defaultRenderPipeline);
            var path = EditorBuildSettings.scenes.First(s => s.enabled).path;
            var scene = EditorSceneManager.OpenPreviewScene(path);
            try
            {
                var roots = scene.GetRootGameObjects();
                Assert.IsTrue(roots.Any(go => go.GetComponentInChildren<Camera>() != null));
                var panel = roots.SelectMany(go => go.GetComponentsInChildren<SafeAreaPanel>()).Single();
                var canvas = panel.transform.parent.GetComponent<Canvas>();
                Assert.IsNotNull(canvas);
                Assert.AreEqual(RenderMode.ScreenSpaceOverlay, canvas.renderMode);
                Assert.IsTrue(canvas.isRootCanvas);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
