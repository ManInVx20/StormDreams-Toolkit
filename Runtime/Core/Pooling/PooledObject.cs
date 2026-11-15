using UnityEngine;

namespace StormDreams.Toolkit.Core
{
    /// <summary>
    /// Added automatically to every pooled instance. Remembers the owning pool so an instance can be
    /// despawned without a lookup.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PooledObject : MonoBehaviour
    {
        public PrefabPool Pool { get; internal set; }

        /// <summary>Returns this instance to its pool, or destroys it if it was never pooled.</summary>
        public void Despawn()
        {
            if (Pool == null)
            {
                Destroy(gameObject);

                return;
            }

            Pool.Release(gameObject);
        }
    }
}
