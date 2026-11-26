<p align="center">
  <a href="https://archnet-plateform.fr"><img src="https://archnet-plateform.fr/ArchNetLogoWithBck.png" alt="ArchNet" width="240"></a>
</p>

# ArchNet · Core

The small base every ArchNet service plugs into.

- Unity **6000.0** or newer · No dependency
- Part of [ArchNet](https://archnet-plateform.fr), free and open-source Unity packages

## Install

With the [ArchNet Hub](https://github.com/ArchNet-1/ArchNetHub): *Services > ArchNet Bootstrap > Add to game*. Or *Window > Package Manager > + > Install package from git URL…*

```
https://github.com/ArchNet-1/ArchNetCore.git
```

## What's inside

| Piece | Use |
|---|---|
| `ArchNetBootstrap` | Holds your services and lives for the whole game. The Hub creates `Assets/ArchNet/Bootstrap/Resources/ArchNetBootstrap.prefab`; being in Resources, it is spawned before the first scene, whatever scene you press Play in. |
| `GameService` | Base class of a service: it registers itself on `Awake`, unregisters on destroy. Put it under the bootstrap prefab. |
| `Services.Get<T>()` | Reach a running service from anywhere. `Get<CreditService>()` also finds a `GameCredits : CreditService`. `TryGet` when it may be missing. |
| `EventBus` | `Subscribe<T>`, `Unsubscribe<T>`, `Publish(message)`: services talk without knowing each other. A failing handler is logged and does not stop the others. |
| `JsonStorage` | `Save("settings.json", data)`, `TryLoad`, `Load(path, fallback)`, `Delete`. Files under `Application.persistentDataPath`; writes go through a temporary file and keep the previous version as `.bak`, used when the file is broken. Paths cannot leave that folder. |
| `UIPanel` | On a screen of your Canvas: `Show()`, `Hide()`, `Toggle()` with a fade (unscaled time, works while paused). `UIPanel.CloseTop()` closes the last one opened, for a Back button. |

```csharp
public class GameCredits : GameService
{
    public void Open() => GetComponent<UIPanel>().Show();
}

// anywhere
Services.Get<GameCredits>().Open();
EventBus.Publish(new GameSaved { slot = 1 });
JsonStorage.Save("options.json", options);
```

## License

MIT, see [LICENSE.md](LICENSE.md).
