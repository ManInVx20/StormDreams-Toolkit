using StormDreams.Toolkit.Utilities;
using UnityEngine;

namespace StormDreams.Toolkit.Core
{
    public abstract class PersistentMonoSingleton<T> : MonoBehaviour where T : Component
    {
        private static T _instance;
        private static readonly object _lock = new();

        public static T Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = FindFirstObjectByType<T>();

                        if (_instance == null)
                        {
                            var go = new GameObject($"{typeof(T).Name} (Singleton)");
                            _instance = go.AddComponent<T>();
                        }
                    }

                    return _instance;
                }
            }
        }

        /// <summary>
        /// Make sure to call base.Awake() in override if you need awake.
        /// </summary>
        protected virtual void Awake()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (_instance == null)
            {
                _instance = this as T;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                SDLogger.Warning(
                    $"[Singleton] Duplicate instance of {typeof(T)} found on '{gameObject.name}'. Destroying duplicate.");
                Destroy(gameObject);
            }
        }
    }
}
