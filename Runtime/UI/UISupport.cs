// ArchNet · Core — UI support
// Buttons of a uGUI screen only answer when the scene has an EventSystem. A service screen
// calls EnsureEventSystem() before it shows: one is added to the active scene when missing,
// with the input module matching the project (Input System or the old Input Manager).
// Docs: https://archnet-plateform.fr/#ArchNetCore

using UnityEngine;
using UnityEngine.EventSystems;
#if ARCHNET_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace ArchNet.Core
{
    public static class UISupport
    {
        /// <summary>Adds an EventSystem to the active scene if there is none.</summary>
        public static void EnsureEventSystem()
        {
            if (!Application.isPlaying) return; // previews and tests in the Editor need no input
            if (EventSystem.current != null || Object.FindAnyObjectByType<EventSystem>() != null) return;
            // Created in the active scene, not kept between scenes: the next scene may bring its own.
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem));
#if ARCHNET_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
            eventSystem.AddComponent<InputSystemUIInputModule>();
#else
            eventSystem.AddComponent<StandaloneInputModule>();
#endif
        }
    }
}
