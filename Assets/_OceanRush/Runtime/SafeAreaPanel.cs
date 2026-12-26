using UnityEngine;

namespace OceanRush
{
    [DisallowMultipleComponent, RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaPanel : MonoBehaviour
    {
        private RectTransform panel;
        private Rect lastArea;
        private int lastWidth, lastHeight;

        private void OnEnable()
        {
            panel = (RectTransform)transform;
            lastWidth = 0;
            LateUpdate();
        }

        private void LateUpdate()
        {
            Apply(Screen.width, Screen.height, Screen.safeArea);
        }

        public void Apply(int width, int height, Rect area)
        {
            if (panel == null) panel = (RectTransform)transform;
            if (lastWidth == width && lastHeight == height && lastArea == area) return;
            if (!SafeBounds.TryNormalize(width, height, area.xMin, area.yMin,
                    area.xMax, area.yMax, out var bounds)) return;

            panel.anchorMin = new Vector2(bounds.Left, bounds.Bottom);
            panel.anchorMax = new Vector2(bounds.Right, bounds.Top);
            panel.offsetMin = panel.offsetMax = Vector2.zero;
            lastWidth = width;
            lastHeight = height;
            lastArea = area;
        }
    }
}
