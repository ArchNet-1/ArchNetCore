// ArchNet · Core — service registry
// Services.Get<T>() reaches a running game service from anywhere. A service registers under
// its own class and every parent class up to GameService, so Get<CreditService>() also finds
// a GameCredits that derives from it.
// Docs: https://archnet-plateform.fr/#ArchNetCore

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[assembly: InternalsVisibleTo("ArchNet.Core.Tests")]

namespace ArchNet.Core
{
    public static class Services
    {
        static readonly Dictionary<Type, object> _services = new Dictionary<Type, object>();

        /// <summary>
        /// Registers a service. The first one registered for a class wins: a second copy is
        /// refused (returns false) so the running one keeps its state.
        /// </summary>
        public static bool Register(object service)
        {
            if (service == null) throw new ArgumentNullException(nameof(service));
            Type type = service.GetType();
            if (_services.TryGetValue(type, out object existing) && !IsDestroyed(existing) && !ReferenceEquals(existing, service))
            {
                Debug.LogWarning($"[ArchNet] A {type.Name} is already running; this copy is ignored. Keep a single one under the ArchNet Bootstrap.");
                return false;
            }
            for (Type t = type.BaseType; t != null && t != typeof(GameService) && t != typeof(MonoBehaviour) && t != typeof(object); t = t.BaseType)
            {
                // Two services sharing a parent class: the parent class keeps pointing at the first one.
                if (_services.TryGetValue(t, out object other) && !IsDestroyed(other) && !ReferenceEquals(other, service))
                {
                    Debug.LogWarning($"[ArchNet] {type.Name} and {other.GetType().Name} are both a {t.Name}; Services.Get<{t.Name}>() keeps returning the {other.GetType().Name}.");
                    continue;
                }
                _services[t] = service;
            }
            _services[type] = service;
            return true;
        }

        /// <summary>Removes the service from every class it was registered under.</summary>
        public static void Unregister(object service)
        {
            if (service == null) return;
            var keys = new List<Type>();
            foreach (KeyValuePair<Type, object> pair in _services)
                if (ReferenceEquals(pair.Value, service)) keys.Add(pair.Key);
            foreach (Type key in keys) _services.Remove(key);
        }

        public static bool TryGet<T>(out T service) where T : class
        {
            if (_services.TryGetValue(typeof(T), out object found) && !IsDestroyed(found))
            {
                service = (T)found;
                return true;
            }
            service = null;
            return false;
        }

        public static T Get<T>() where T : class => TryGet(out T service)
            ? service
            : throw new InvalidOperationException($"No {typeof(T).Name} is running. Add it with ArchNet > Hub > Services, or put its component under the ArchNet Bootstrap prefab.");

        // A destroyed MonoBehaviour is not null for C# but is for Unity.
        static bool IsDestroyed(object service) => service is UnityEngine.Object unityObject && unityObject == null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void Reset() => _services.Clear();
    }
}
