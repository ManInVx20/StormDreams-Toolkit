using UnityEngine;

namespace StormDreams.Toolkit.Utilities
{
    public static class VectorExtensions
    {
        /// <summary>Returns a copy with any of the given components replaced.</summary>
        public static Vector3 With(this Vector3 vector, float? x = null, float? y = null, float? z = null)
            => new Vector3(x ?? vector.x, y ?? vector.y, z ?? vector.z);

        /// <summary>Returns a copy with any of the given components replaced.</summary>
        public static Vector2 With(this Vector2 vector, float? x = null, float? y = null) => new Vector2(x ?? vector.x, y ?? vector.y);

        /// <summary>Returns a copy with each given component added to the current value.</summary>
        public static Vector3 Add(this Vector3 vector, float x = 0f, float y = 0f, float z = 0f)
            => new Vector3(vector.x + x, vector.y + y, vector.z + z);

        /// <summary>Maps (x, y) to (x, 0, y). Useful for top-down movement on the ground plane.</summary>
        public static Vector3 ToXZ(this Vector2 vector, float y = 0f) => new Vector3(vector.x, y, vector.y);

        /// <summary>Drops the Y component: (x, y, z) becomes (x, z).</summary>
        public static Vector2 ToXZ(this Vector3 vector) => new Vector2(vector.x, vector.z);

        /// <summary>Returns the distance ignoring the Y axis.</summary>
        public static float FlatDistanceTo(this Vector3 from, Vector3 to)
        {
            float deltaX = to.x - from.x;
            float deltaZ = to.z - from.z;

            return Mathf.Sqrt(deltaX * deltaX + deltaZ * deltaZ);
        }

        /// <summary>Returns the normalized direction from this point to the target.</summary>
        public static Vector3 DirectionTo(this Vector3 from, Vector3 to) => (to - from).normalized;

        /// <summary>Rotates the vector around the origin by the given angle in degrees.</summary>
        public static Vector2 Rotate(this Vector2 vector, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float sin = Mathf.Sin(radians);
            float cos = Mathf.Cos(radians);

            return new Vector2(cos * vector.x - sin * vector.y, sin * vector.x + cos * vector.y);
        }

        /// <summary>Returns true when the two vectors are within the given distance of each other.</summary>
        public static bool IsNear(this Vector3 vector, Vector3 other, float tolerance = 0.01f)
            => (vector - other).sqrMagnitude <= tolerance * tolerance;
    }
}
