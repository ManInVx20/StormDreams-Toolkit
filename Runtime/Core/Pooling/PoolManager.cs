using System.Collections.Generic;

using UnityEngine;

using StormDreams.Toolkit.Utilities;

namespace StormDreams.Toolkit.Core
{
    /// <summary>
    /// Central entry point for pooling. Creates one <see cref="PrefabPool"/> per prefab on first use, so call
    /// sites just <see cref="Spawn(GameObject, Vector3, Quaternion, Transform)"/> and <see cref="Despawn"/>.
    /// </summary>
    public class PoolManager : PersistentMonoSingleton<PoolManager>
    {
        [Header("Defaults for pools created on demand")]
        [Tooltip("Initial capacity of each pool's internal stack.")]
        [SerializeField]
        private int _defaultCapacity = 10;
        [Tooltip("Inactive instances beyond this count are destroyed when released.")]
        [SerializeField]
        private int _maxSize = 100;

        private readonly Dictionary<GameObject, PrefabPool> _pools = new();

        protected virtual void OnDestroy()
        {
            foreach (PrefabPool pool in _pools.Values)
            {
                pool.Dispose();
            }

            _pools.Clear();
        }

        /// <summary>Spawns an instance of the prefab from its pool, creating the pool if needed.</summary>
        public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            if (prefab == null)
            {
                SDLogger.Error("Cannot spawn a null prefab.");

                return null;
            }

            return GetOrCreatePool(prefab).Get(position, rotation, parent);
        }

        /// <summary>Spawns the prefab and returns the requested component on the instance.</summary>
        public T Spawn<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component
        {
            if (prefab == null)
            {
                SDLogger.Error($"Cannot spawn a null {typeof(T).Name} prefab.");

                return null;
            }

            GameObject instance = Spawn(prefab.gameObject, position, rotation, parent);

            return instance.GetComponent<T>();
        }

        /// <summary>Returns a spawned instance to its pool. Instances that were never pooled are destroyed.</summary>
        public void Despawn(GameObject instance)
        {
            if (instance == null)
            {
                return;
            }

            if (!instance.TryGetComponent(out PooledObject pooledObject))
            {
                SDLogger.Warning($"'{instance.name}' was not spawned from a pool. Destroying it.");
                Destroy(instance);

                return;
            }

            pooledObject.Despawn();
        }

        /// <summary>Creates inactive instances ahead of time to avoid hitches on first use.</summary>
        public void Prewarm(GameObject prefab, int count)
        {
            if (prefab == null)
            {
                SDLogger.Error("Cannot prewarm a null prefab.");

                return;
            }

            GetOrCreatePool(prefab).Prewarm(count);
        }

        private PrefabPool GetOrCreatePool(GameObject prefab)
        {
            if (_pools.TryGetValue(prefab, out PrefabPool pool))
            {
                return pool;
            }

            var root = new GameObject($"{prefab.name} Pool");
            root.transform.SetParent(transform, false);

            pool = new PrefabPool(prefab, root.transform, _defaultCapacity, _maxSize);
            _pools.Add(prefab, pool);

            return pool;
        }
    }
}
