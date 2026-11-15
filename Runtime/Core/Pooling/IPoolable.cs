namespace StormDreams.Toolkit.Core
{
    /// <summary>
    /// Implement on any component of a pooled prefab to reset itself when taken from or returned to the pool.
    /// Callbacks are discovered on the whole instance, so the pool never needs to know the concrete type.
    /// </summary>
    public interface IPoolable
    {
        /// <summary>Called after the instance is positioned and activated.</summary>
        void OnSpawned();

        /// <summary>Called right before the instance is deactivated and returned to the pool.</summary>
        void OnDespawned();
    }
}
