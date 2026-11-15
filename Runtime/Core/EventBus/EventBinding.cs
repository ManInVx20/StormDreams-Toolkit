using System;

namespace StormDreams.Toolkit.Core
{
    public class EventBinding<T> : IEventBinding<T> where T : IEvent
    {
        public Action<T> OnEvent { get; set; } = _ => { };
        public Action OnEventNoArgs { get; set; } = () => { };

        public EventBinding(Action<T> onEvent) => OnEvent = onEvent;
        public EventBinding(Action onEventNoArgs) => OnEventNoArgs = onEventNoArgs;

        public void Add(Action<T> onEvent) => OnEvent += onEvent;
        public void Remove(Action<T> onEvent) => OnEvent -= onEvent;

        public void Add(Action onEventNoArgs) => OnEventNoArgs += onEventNoArgs;
        public void Remove(Action onEventNoArgs) => OnEventNoArgs -= onEventNoArgs;
    }
}
