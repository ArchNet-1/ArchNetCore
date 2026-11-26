// ArchNet · Core — event bus
// Lets services talk without knowing each other: one publishes a message (any class or
// struct), the others subscribed to that type receive it. A handler that throws is logged
// and does not stop the others.
// Docs: https://archnet-plateform.fr/#ArchNetCore

using System;
using System.Collections.Generic;
using UnityEngine;

namespace ArchNet.Core
{
    public static class EventBus
    {
        static readonly Dictionary<Type, Delegate> _handlers = new Dictionary<Type, Delegate>();

        public static void Subscribe<T>(Action<T> handler)
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            _handlers.TryGetValue(typeof(T), out Delegate existing);
            _handlers[typeof(T)] = Delegate.Combine(existing, handler);
        }

        public static void Unsubscribe<T>(Action<T> handler)
        {
            if (handler == null || !_handlers.TryGetValue(typeof(T), out Delegate existing)) return;
            Delegate remaining = Delegate.Remove(existing, handler);
            if (remaining == null) _handlers.Remove(typeof(T));
            else _handlers[typeof(T)] = remaining;
        }

        public static void Publish<T>(T message)
        {
            if (!_handlers.TryGetValue(typeof(T), out Delegate handlers)) return;
            foreach (Delegate handler in handlers.GetInvocationList())
            {
                try { ((Action<T>)handler)(message); }
                catch (Exception exception) { Debug.LogException(exception); }
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void Reset() => _handlers.Clear();
    }
}
