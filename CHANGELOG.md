# Changelog

## [2.1.0] - 2026-11-25

### Added
- `UISupport.EnsureEventSystem()` (assembly `ArchNet.Core.UI`): adds an EventSystem with the right input module (Input System or Input Manager) when a service screen opens in a scene without one.
- For recipes: `UIBuilder` (canvas scaled for phone / tablet / desktop, panels, TextMeshPro texts, buttons, input fields, sliders, toggles, dropdowns, option rows, columns; imports the TextMesh Pro essentials when missing), `RecipeTools` (find the generated class, wire private fields and arrays, persistent button listeners, create a scene and list it in the build, add a camera) and `BootstrapRecipe.AddUnderBootstrap(prefab)`.

### Changed
- Depends on `com.unity.ugui` 2.0.0.
- `UIPanel` no longer starts a fade outside Play Mode; Show before Awake is kept; a disabled panel leaves the Back stack.
- Screens built by `UIBuilder.ScreenCanvas` use the Canvas Scaler's *Expand* mode: the whole design stays visible on any screen shape.

## [2.0.0] - 2026-11-25

First version, numbered like the other ArchNet 2.0 packages.

### Added
- `ArchNetBootstrap`: spawned from `Resources/ArchNetBootstrap` before the first scene, kept between scenes, one copy only.
- `GameService` and `Services.Get<T>()` / `TryGet<T>()`: a service registry by class and parent classes; the first copy registered wins.
- `EventBus`: typed messages between services.
- `JsonStorage`: safe JSON files under `persistentDataPath` (temporary file, `.bak` fallback, no path outside the folder).
- `UIPanel`: show / hide with a fade and a stack for the Back action.
- Bootstrap recipe for the ArchNet Hub (*Services > ArchNet Bootstrap*).
- Edit Mode tests.
