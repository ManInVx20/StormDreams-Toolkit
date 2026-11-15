using UnityEngine;

namespace StormDreams.Toolkit.Utilities
{
    public static class GameObjectExtensions
    {
        /// <summary>Returns the component of type T, adding one if the GameObject does not have it.</summary>
        public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
        {
            if (!gameObject.TryGetComponent(out T component))
            {
                component = gameObject.AddComponent<T>();
            }

            return component;
        }

        /// <summary>Returns the component of type T, adding one if the component's GameObject does not have it.</summary>
        public static T GetOrAddComponent<T>(this Component component) where T : Component => component.gameObject.GetOrAddComponent<T>();

        /// <summary>Returns true if the GameObject has a component of type T.</summary>
        public static bool HasComponent<T>(this GameObject gameObject) where T : Component => gameObject.TryGetComponent<T>(out _);

        /// <summary>Sets the layer on this GameObject and all of its descendants.</summary>
        public static void SetLayerRecursively(this GameObject gameObject, int layer)
        {
            gameObject.layer = layer;

            foreach (Transform child in gameObject.transform)
            {
                child.gameObject.SetLayerRecursively(layer);
            }
        }

        /// <summary>Activates or deactivates the GameObject only if its state would actually change.</summary>
        public static void SetActiveIfChanged(this GameObject gameObject, bool isActive)
        {
            if (gameObject.activeSelf == isActive)
            {
                return;
            }

            gameObject.SetActive(isActive);
        }

        /// <summary>
        /// Returns true when the Unity object is null or has been destroyed. Goes through Unity's overloaded ==,
        /// so destroyed objects count as null.
        /// </summary>
        public static bool IsDestroyed(this Object unityObject) => unityObject == null;
    }
}
