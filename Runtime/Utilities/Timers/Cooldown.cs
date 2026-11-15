using System;

namespace StormDreams.Toolkit.Utilities
{
    /// <summary>
    /// Plain-C# cooldown for abilities, attacks and other "use, then wait" actions. Call <see cref="TryUse"/>
    /// to gate the action and <see cref="Tick"/> every frame to let it recharge. No allocations after construction.
    /// </summary>
    public class Cooldown
    {
        private float _durationInSeconds;

        public float DurationInSeconds => _durationInSeconds;
        public float RemainingInSeconds { get; private set; }
        public bool IsReady => RemainingInSeconds <= 0f;

        /// <summary>0 right after use, 1 when ready. Handy for fill bars.</summary>
        public float Progress => _durationInSeconds <= 0f ? 1f : 1f - RemainingInSeconds / _durationInSeconds;

        public event Action Used;
        public event Action BecameReady;

        public Cooldown(float durationInSeconds, bool startsReady = true)
        {
            _durationInSeconds = Math.Max(0f, durationInSeconds);
            RemainingInSeconds = startsReady ? 0f : _durationInSeconds;
        }

        /// <summary>Changes the duration used from the next <see cref="TryUse"/> on. A running cooldown is unaffected.</summary>
        public void SetDuration(float durationInSeconds) => _durationInSeconds = Math.Max(0f, durationInSeconds);

        /// <summary>Starts the cooldown and returns true if it was ready. Returns false while recharging.</summary>
        public bool TryUse()
        {
            if (!IsReady)
            {
                return false;
            }

            RemainingInSeconds = _durationInSeconds;
            OnUsed();

            return true;
        }

        /// <summary>Makes the cooldown ready immediately without raising <see cref="BecameReady"/>.</summary>
        public void Reset() => RemainingInSeconds = 0f;

        /// <summary>Advances the cooldown. Call from Update with Time.deltaTime (or unscaledDeltaTime).</summary>
        public void Tick(float deltaTimeInSeconds)
        {
            if (IsReady)
            {
                return;
            }

            RemainingInSeconds -= deltaTimeInSeconds;

            if (RemainingInSeconds > 0f)
            {
                return;
            }

            RemainingInSeconds = 0f;
            OnBecameReady();
        }

        protected virtual void OnUsed() => Used?.Invoke();

        protected virtual void OnBecameReady() => BecameReady?.Invoke();
    }
}
