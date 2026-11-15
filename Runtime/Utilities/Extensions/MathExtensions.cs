using UnityEngine;

namespace StormDreams.Toolkit.Utilities
{
    public static class MathExtensions
    {
        /// <summary>Remaps a value from one range to another without clamping.</summary>
        public static float Remap(this float value, float fromMin, float fromMax, float toMin, float toMax)
        {
            float t = Mathf.InverseLerp(fromMin, fromMax, value);
            return Mathf.LerpUnclamped(toMin, toMax, t);
        }

        /// <summary>Returns the value clamped between 0 and 1.</summary>
        public static float Clamp01(this float value) => Mathf.Clamp01(value);

        /// <summary>Returns true when the value is within the inclusive range.</summary>
        public static bool IsBetween(this float value, float min, float max) => value >= min && value <= max;

        /// <summary>Returns true when the two values differ by no more than the tolerance.</summary>
        public static bool IsNear(this float value, float other, float tolerance = 0.0001f) => Mathf.Abs(value - other) <= tolerance;

        /// <summary>Returns true when the layer is part of the mask.</summary>
        public static bool Contains(this LayerMask mask, int layer) => (mask.value & (1 << layer)) != 0;

        /// <summary>Returns the color with a different alpha.</summary>
        public static Color WithAlpha(this Color color, float alpha) => new(color.r, color.g, color.b, alpha);
    }
}
