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
    }
}
