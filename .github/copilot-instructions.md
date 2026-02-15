# Copilot instructions — CACTICE

Purpose
- Small Unity gameplay prototype (arena dodge) using Unity editor defined in [ProjectSettings/ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).

Quick architecture summary
- Unity project with scenes in `Assets/` (play: `Assets/Cactice_Arena.unity`, `Assets/Cactice_Arena-Snowball_Scene.unity`).
- Gameplay logic lives under [Assets/Scripts](Assets/Scripts): key scripts include [Assets/Scripts/GameManager.cs](Assets/Scripts/GameManager.cs) (singleton + run loop), [Assets/Scripts/PlayerMovement.cs](Assets/Scripts/PlayerMovement.cs) (physics-based movement), and [Assets/Scripts/SnowballDropSpawner.cs](Assets/Scripts/SnowballDropSpawner.cs) (phased spawn/coroutine-based waves).
- Many components are configured via Inspector public fields and rely on Prefabs in `Assets/Prefabs` (snowball, shadow, etc.).

Important patterns & conventions (codebase-specific)
- Singletons: `GameManager.Instance` is the global game state authority — prefer using it for round state and best-time logic.
- Inspector-first configuration: behaviors expose public fields and serialized lists (e.g., `SnowballDropSpawner.Phase`) — modify via the Inspector for tuning.
- Coroutines drive timed gameplay: spawn and warning flows use `IEnumerator` coroutines (see `SpawnLoop` and `GrowThenDrop`).
- Physics movement: `PlayerMovement` manipulates Rigidbody velocity/position (note: uses `rb.linearVelocity` and a position snap step). Be careful when refactoring physics code.
- Persistence: Best-time stored via `PlayerPrefs` with key prefix `CACTICE_BEST_TIME` (see [Assets/Scripts/GameManager.cs](Assets/Scripts/GameManager.cs)).
- Input system: project contains `Assets/InputSystem_Actions.inputactions` (Input System asset) but many scripts read `Keyboard.current` directly (see [Assets/Scripts/PlayerMovement.cs](Assets/Scripts/PlayerMovement.cs)). When adding input, decide whether to use the generated input-action wrappers or the direct `InputSystem` API — mixing both is possible but be explicit.

Build / run / debug notes
- Recommended: open the project in the Unity Editor matching [ProjectSettings/ProjectVersion.txt](ProjectSettings/ProjectVersion.txt) and press Play on `Cactice_Arena` scene.
- Packages declared in [Packages/manifest.json](Packages/manifest.json): Input System (`com.unity.inputsystem`), URP, Test Framework, Visual Scripting. Use the package manager to restore if missing.
- There is no automated CI/builder in the repo. Typical developer workflow: open `CACTICE.sln` in Rider/Visual Studio for code edits, switch back to Unity Editor to test.

Files and integration touchpoints to inspect when changing gameplay
- Spawning & tuning: `Assets/Scripts/SnowballDropSpawner.cs` and the inspector `phases` list.
- Prefab links: check `shadowPrefab` and `snowballPrefab` references on the Spawner GameObject in the scene.
- UI/results: `Assets/Scripts/ResultsUI.cs` and `Assets/Scripts/HUD.cs` for showing times and game-over flow.
- Audio: `Assets/Scripts/AudioDirector.cs` coordinates sound cues.

> Quick grep/search shortcuts for agents
- Find singletons: search for `Instance { get; private set; }`.
- Find PlayerPrefs keys: search for `PlayerPrefs.`.
- Find input usage: search for `Keyboard.current` or `.inputactions`.

What to watch out for
- Do not assume InputActions are wired everywhere — confirm how a script reads input before replacing it.
- Movement code uses an anti-jitter snap; removing it can change feel dramatically.
- Many tuning values live only in the Inspector; changes to defaults in code may be overridden by scene instances.

If something is missing
- Tell me which area you want automated (build script, CI, test harness, refactor plan) and I will scaffold focused changes.

Please review for accuracy and tell me any gaps or desired emphasis to iterate.
