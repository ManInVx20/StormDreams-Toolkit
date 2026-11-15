using System;

namespace StormDreams.Toolkit.Utilities
{
    /// <summary>
    /// Plain-C# countdown driven by the caller via <see cref="Tick"/>. No MonoBehaviour or coroutine required,
    /// and no allocations after construction.
    /// </summary>
    public class CountdownTimer
    {
        private float _durationInSeconds;

        public float RemainingInSeconds { get; private set; }
        public bool IsRunning { get; private set; }
        public bool IsFinished => RemainingInSeconds <= 0f;
        public float Progress => _durationInSeconds <= 0f ? 1f : 1f - RemainingInSeconds / _durationInSeconds;

        public event Action Started;
        public event Action Finished;

        public CountdownTimer(float durationInSeconds)
        {
            _durationInSeconds = durationInSeconds;
            RemainingInSeconds = durationInSeconds;
        }

        /// <summary>Starts from the full duration.</summary>
        public void Start()
        {
            RemainingInSeconds = _durationInSeconds;
            IsRunning = true;
            OnStarted();
        }

        /// <summary>Starts from the full duration, replacing the duration used for future restarts.</summary>
        public void Start(float durationInSeconds)
        {
            _durationInSeconds = durationInSeconds;
            Start();
        }

        public void Pause() => IsRunning = false;

        public void Resume()
        {
            if (IsFinished)
            {
                return;
            }

            IsRunning = true;
        }

        /// <summary>Stops and rewinds to the full duration without raising <see cref="Finished"/>.</summary>
        public void Reset()
        {
            IsRunning = false;
            RemainingInSeconds = _durationInSeconds;
        }

        /// <summary>Advances the timer. Call from Update with Time.deltaTime (or unscaledDeltaTime).</summary>
        public void Tick(float deltaTimeInSeconds)
        {
            if (!IsRunning)
            {
                return;
            }

            RemainingInSeconds -= deltaTimeInSeconds;

            if (RemainingInSeconds > 0f)
            {
                return;
            }

            RemainingInSeconds = 0f;
            IsRunning = false;
            OnFinished();
        }

        protected virtual void OnStarted() => Started?.Invoke();

        protected virtual void OnFinished() => Finished?.Invoke();
    }
}
