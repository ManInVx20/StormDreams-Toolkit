using System;
using System.Buffers;
using System.Collections.Generic;
using StormDreams.Toolkit.Utilities;

namespace StormDreams.Toolkit.Core
{
    public static class EventBus<T> where T : IEvent
    {
        private static readonly HashSet<IEventBinding<T>> _bindings = new();

        public static void Register(EventBinding<T> binding) => _bindings.Add(binding);
        public static void Unregister(EventBinding<T> binding) => _bindings.Remove(binding);

        /// <summary>
        /// Invokes every registered binding. A handler that throws is logged and does not stop the others.
        /// Handlers may register or unregister during a raise: the call iterates a snapshot, and bindings
        /// removed mid-raise are skipped.
        /// </summary>
        public static void Raise(T @event)
        {
            int count = _bindings.Count;
            if (count == 0)
            {
                return;
            }

            // Pooled snapshot so handlers can change the set without breaking iteration, and nested raises stay safe.
            IEventBinding<T>[] snapshot = ArrayPool<IEventBinding<T>>.Shared.Rent(count);
            _bindings.CopyTo(snapshot);

            try
            {
                for (int i = 0; i < count; i++)
                {
                    IEventBinding<T> binding = snapshot[i];
                    if (!_bindings.Contains(binding))
                    {
                        continue;
                    }

                    InvokeSafely(binding, @event);
                }
            }
            finally
            {
                ArrayPool<IEventBinding<T>>.Shared.Return(snapshot, clearArray: true);
            }
        }

        private static void InvokeSafely(IEventBinding<T> binding, T @event)
        {
            try
            {
                binding.OnEvent.Invoke(@event);
            }
            catch (Exception ex)
            {
                SDLogger.Exception(ex);
            }

            try
            {
                binding.OnEventNoArgs.Invoke();
            }
            catch (Exception ex)
            {
                SDLogger.Exception(ex);
            }
        }

        private static void Clear()
        {
            SDLogger.Info($"Clearing {typeof(T).Name} bindings");
            _bindings.Clear();
        }
    }
}
