using System;

namespace OceanRush
{
    public readonly struct SafeBounds
    {
        public readonly float Left, Bottom, Right, Top;

        private SafeBounds(float left, float bottom, float right, float top)
        {
            Left = left;
            Bottom = bottom;
            Right = right;
            Top = top;
        }

        // Rotation can briefly report an empty viewport. Keep the last valid layout.
        public static bool TryNormalize(int width, int height, float left, float bottom,
            float right, float top, out SafeBounds result)
        {
            result = default;
            if (width <= 0 || height <= 0) return false;
            left = Math.Max(0, left);
            bottom = Math.Max(0, bottom);
            right = Math.Min(width, right);
            top = Math.Min(height, top);
            if (!(left < right && bottom < top)) return false;
            result = new SafeBounds(left / width, bottom / height, right / width, top / height);
            return true;
        }

        public float NotchLeft => Left;
        public float NotchRight => 1f - Right;
        public float NotchBottom => Bottom;
        public float NotchTop => 1f - Top;

        // Rounded-corner devices keep a circular bite that Screen.safeArea omits.
        public static bool TryWithCorner(in SafeBounds area, int width, int height, float cornerPx, out SafeBounds result)
        {
            result = default;
            if (width <= 0 || height <= 0) return false;
            float cx = Math.Max(0, cornerPx) / width;
            float cy = Math.Max(0, cornerPx) / height;
            float left = Math.Max(area.Left, cx);
            float bottom = Math.Max(area.Bottom, cy);
            float right = Math.Min(area.Right, 1f - cx);
            float top = Math.Min(area.Top, 1f - cy);
            if (!(left < right && bottom < top)) return false;
            result = new SafeBounds(left, bottom, right, top);
            return true;
        }
    }
}
