using System;

namespace StormDreams.Toolkit.Utilities
{
    /// <summary>
    /// Plain-C# stopwatch driven by the caller via <see cref="Tick"/>. Unlike System.Diagnostics.Stopwatch it
    /// follows whatever delta time you feed it, so it respects time scale, pausing and unscaled time.
    /// </summary>
    public class StopwatchTimer
    {
        public float ElapsedInSeconds { get; private set; }
        public bool IsRunning { get; private set; }

        public event Action Started;
        public event Action Paused;

        /// <summary>Starts from zero.</summary>
        public void Start()
        {
            ElapsedInSeconds = 0f;
            IsRunning = true;
            OnStarted();
        }

        /// <summary>Stops counting but keeps the elapsed time. Does nothing if not running.</summary>
        public void Pause()
        {
            if (!IsRunning)
            {
                return;
            }

            IsRunning = false;
            OnPaused();
        }

        /// <summary>Continues counting from the elapsed time.</summary>
        public void Resume() => IsRunning = true;

        /// <summary>Stops and rewinds to zero without raising <see cref="Paused"/>.</summary>
        public void Reset()
        {
            IsRunning = false;
            ElapsedInSeconds = 0f;
        }

        /// <summary>Advances the stopwatch. Call from Update with Time.deltaTime (or unscaledDeltaTime).</summary>
        public void Tick(float deltaTimeInSeconds)
        {
            if (!IsRunning)
            {
                return;
            }

            ElapsedInSeconds += deltaTimeInSeconds;
        }

        protected virtual void OnStarted() => Started?.Invoke();

        protected virtual void OnPaused() => Paused?.Invoke();
    }
}
