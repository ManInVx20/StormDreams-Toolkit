using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Pool;

using Object = UnityEngine.Object;

namespace StormDreams.Toolkit.Core
{
    /// <summary>
    /// Pool of instances of one prefab, built on <see cref="ObjectPool{T}"/>. Handles instantiation, activation,
    /// parenting and <see cref="IPoolable"/> callbacks. Most code should go through <see cref="PoolManager"/>.
    /// </summary>
    public sealed class PrefabPool : IDisposable
    {
        // Shared scratch list so notifying callbacks never allocates. Safe because Unity calls are single-threaded.
        private static readonly List<IPoolable> _poolableBuffer = new();

        private readonly GameObject _prefab;
        private readonly Transform _root;
        private readonly ObjectPool<GameObject> _pool;

        private bool _isPrewarming;

        public int CountInactive => _pool.CountInactive;
        public int CountActive => _pool.CountActive;

        /// <param name="prefab">Prefab to instantiate.</param>
        /// <param name="root">Parent for inactive instances.</param>
        /// <param name="defaultCapacity">Initial capacity of the internal stack.</param>
        /// <param name="maxSize">Inactive instances beyond this count are destroyed on release.</param>
        public PrefabPool(GameObject prefab, Transform root, int defaultCapacity = 10, int maxSize = 100)
        {
            _prefab = prefab != null ? prefab : throw new ArgumentNullException(nameof(prefab));
            _root = root;

            // collectionCheck is on so releasing the same instance twice throws in the Editor.
            _pool = new ObjectPool<GameObject>(
                CreateInstance,
                actionOnGet: null,
                actionOnRelease: HandleReleased,
                actionOnDestroy: HandleDestroyed,
                collectionCheck: true,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize);
        }

        /// <summary>Takes an instance from the pool (creating one if empty), places it and activates it.</summary>
        public GameObject Get(Vector3 position, Quaternion rotation, Transform parent = null)
        {
            GameObject instance;

            // An instance can be destroyed behind the pool's back (e.g. its scene unloaded). Skip those.
            do
            {
                instance = _pool.Get();
            }
            while (instance == null);

            Transform instanceTransform = instance.transform;

            instanceTransform.SetParent(parent, false);
            instanceTransform.SetPositionAndRotation(position, rotation);

            // Activate after positioning so OnEnable already sees the final transform.
            instance.SetActive(true);
            NotifySpawned(instance);

            return instance;
        }

        /// <summary>Returns an instance to the pool. It must have come from this pool.</summary>
        public void Release(GameObject instance) => _pool.Release(instance);

        /// <summary>Creates <paramref name="count"/> inactive instances ahead of time.</summary>
        public void Prewarm(int count)
        {
            _isPrewarming = true;

            for (int i = 0; i < count; i++)
            {
                _pool.Release(CreateInstance());
            }

            _isPrewarming = false;
        }

        /// <summary>Destroys all inactive instances. Active ones are left alone.</summary>
        public void Clear() => _pool.Clear();

        public void Dispose() => _pool.Dispose();

        private GameObject CreateInstance()
        {
            GameObject instance = Object.Instantiate(_prefab, _root);

            if (!instance.TryGetComponent(out PooledObject pooledObject))
            {
                pooledObject = instance.AddComponent<PooledObject>();
            }

            pooledObject.Pool = this;
            instance.SetActive(false);

            return instance;
        }

        private void HandleReleased(GameObject instance)
        {
            if (!_isPrewarming)
            {
                NotifyDespawned(instance);
            }

            instance.SetActive(false);
            instance.transform.SetParent(_root, false);
        }

        private void HandleDestroyed(GameObject instance)
        {
            if (instance != null)
            {
                Object.Destroy(instance);
            }
        }

        private static void NotifySpawned(GameObject instance)
        {
            instance.GetComponentsInChildren(true, _poolableBuffer);

            foreach (IPoolable poolable in _poolableBuffer)
            {
                poolable.OnSpawned();
            }

            _poolableBuffer.Clear();
        }

        private static void NotifyDespawned(GameObject instance)
        {
            instance.GetComponentsInChildren(true, _poolableBuffer);

            foreach (IPoolable poolable in _poolableBuffer)
            {
                poolable.OnDespawned();
            }

            _poolableBuffer.Clear();
        }
    }
}
