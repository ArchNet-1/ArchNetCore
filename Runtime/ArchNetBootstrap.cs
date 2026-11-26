// ArchNet · Core — bootstrap
// One object that holds your game services and lives for the whole game. If a prefab named
// "ArchNetBootstrap" sits in a Resources folder (ArchNet Hub creates it), it is spawned
// before the first scene loads, whatever scene you press Play in.
// Docs: https://archnet-plateform.fr/#ArchNetCore

using UnityEngine;

namespace ArchNet.Core
{
    [DefaultExecutionOrder(-10000)]
    [DisallowMultipleComponent]
    public sealed class ArchNetBootstrap : MonoBehaviour
    {
        public const string ResourceName = "ArchNetBootstrap";

        public static ArchNetBootstrap Instance { get; private set; }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                // Deactivated first so the services under this copy never start.
                gameObject.SetActive(false);
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (transform.parent != null) transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void SpawnFromResources()
        {
            if (Instance != null) return;
            var prefab = Resources.Load<ArchNetBootstrap>(ResourceName);
            if (prefab != null) Instantiate(prefab).name = prefab.name;
        }

        // Not named Reset: Unity sends a Reset() message to components added in the Editor.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ClearStatics() => Instance = null;
    }
}
