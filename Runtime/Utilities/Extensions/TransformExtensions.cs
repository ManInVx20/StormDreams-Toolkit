using System.Collections.Generic;
using UnityEngine;

namespace StormDreams.Toolkit.Utilities
{
    public static class TransformExtensions
    {
        /// <summary>Resets local position, rotation and scale.</summary>
        public static void ResetLocal(this Transform transform)
        {
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
        }

        /// <summary>Sets any of the given world position components, leaving the others unchanged.</summary>
        public static void SetPosition(this Transform transform, float? x = null, float? y = null, float? z = null) =>
            transform.position = transform.position.With(x, y, z);

        /// <summary>Sets any of the given local position components, leaving the others unchanged.</summary>
        public static void SetLocalPosition(this Transform transform, float? x = null, float? y = null, float? z = null) =>
            transform.localPosition = transform.localPosition.With(x, y, z);

        /// <summary>Rotates to face the target while keeping the transform upright (ignores height difference).</summary>
        public static void LookAtFlat(this Transform transform, Vector3 target)
        {
            Vector3 flatTarget = target.With(y: transform.position.y);

            transform.LookAt(flatTarget);
        }

        /// <summary>Fills <paramref name="results"/> with the direct children. Clears the list first.</summary>
        public static void GetChildren(this Transform transform, List<Transform> results)
        {
            results.Clear();

            for (int i = 0; i < transform.childCount; i++)
            {
                results.Add(transform.GetChild(i));
            }
        }

        /// <summary>Destroys every direct child. Uses DestroyImmediate outside play mode.</summary>
        public static void DestroyChildren(this Transform transform)
        {
            // Iterate backwards because destroying a child changes the child indices.
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                GameObject child = transform.GetChild(i).gameObject;

                if (Application.isPlaying)
                {
                    Object.Destroy(child);
                }
                else
                {
                    Object.DestroyImmediate(child);
                }
            }
        }

        /// <summary>Returns true when the target is within range and inside the view cone of the transform.</summary>
        public static bool CanSee(this Transform transform, Vector3 target, float range, float viewAngleInDegrees)
        {
            Vector3 toTarget = target - transform.position;

            if (toTarget.sqrMagnitude > range * range)
            {
                return false;
            }

            return Vector3.Angle(transform.forward, toTarget) <= viewAngleInDegrees * 0.5f;
        }
    }
}
