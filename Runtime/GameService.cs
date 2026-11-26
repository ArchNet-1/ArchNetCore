// ArchNet · Core — game service base
// Derive your service from GameService: it registers itself when it starts, so the rest of
// the game reaches it with Services.Get<YourService>(), and unregisters when destroyed.
// Docs: https://archnet-plateform.fr/#ArchNetCore

using UnityEngine;

namespace ArchNet.Core
{
    public abstract class GameService : MonoBehaviour
    {
        protected virtual void Awake()
        {
            if (!Services.Register(this)) Destroy(this);
        }

        protected virtual void OnDestroy() => Services.Unregister(this);
    }
}
