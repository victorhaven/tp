# Project Architecture

> **Status Note**: Assembly definitions (`Core`, `Core.Tests`, `UnityWorld`, `UnityWorld.Editor`, `UnityWorld.Tests`, `UnityWorld.PlayModeTests`), unidirectional bootstrap (`Starter`, `Bootstrapper`, `TitleSceneLoader`), unified device settings persistence (`Core.Settings` `GameSettings` and `IGameSettingsRepository`, `UnityWorld.Settings` `JsonGameSettingsRepository`), and scene-scoped audio and modal services (`BgmPlayer` and `SfxPlayer` under `UnityWorld.Audio`, `UiSfxHandler` and `WindowStack` under `UnityWorld.UI`, `Assets/UI/WindowStack/`, owned per `*SceneLoader`) are active under `VictorHaven.TP.Client/Assets/Scripts/`. Gameplay save-data persistence and migrations remain an **Adopted Principle (Apply Upon Introduction)**.

## 1. Overview

`tp` uses the **MVP (Model-View-Presenter) architecture** separated into two isolated assemblies: **`Core`** and **`UnityWorld`**.

* **`Core`**: Pure C# assembly (`UnityEngine` references prohibited) owning domain data, game rules, and server-portable logic.
* **`UnityWorld`**: UnityEngine assembly referencing `Core`, owning engine adapters, Views, UI Toolkit bindings, audio, persistence I/O, and composition.

---

## 2. MVP & Area Mapping

| MVP Component | Area | Environment | Role & Access Rule |
| :--- | :--- | :--- | :--- |
| **Model** | `Core` | Pure C# (`UnityEngine` prohibited) | Owns domain state, calculations, and progression rules |
| **Presenter** | `Core` | Pure C# (`UnityEngine` prohibited) | Orchestrates domain use cases and accesses View exclusively through a View interface |
| **View Interface** | `Core` | Pure C# (`UnityEngine` prohibited) | Defines the engine-agnostic contract between `Core` and `UnityWorld` |
| **View** | `UnityWorld` | `UnityEngine` | Implements the View interface and executes Unity rendering, UI, input, and audio |

---

## 3. Layer Boundary Rules

* **Server-Portable Domain Core**: Keep game progression, enhancement math, costs, and validation rules strictly inside `Core` without Unity dependencies so logic remains testable and portable to a future live server.
* **Engine-Agnostic Domain Identifiers**: Restrict `Core` and external game data to abstract domain and visual identifiers, resolving concrete Unity assets (`Prefab`, `Sprite`, `AudioClip`) exclusively inside `UnityWorld`.
* **Domain-Agnostic View Contracts**: Expose generic UI primitives and visual values on View interfaces (passing opaque `Id` tokens only for event round-tripping) without leaking domain models or implicit collection-index assumptions.
* **Fact-Reporting View Events**: Name View events after concrete UI interactions or lifecycle facts (e.g., `EnhanceButtonClicked`, `Destroyed`) rather than presupposing `Core` business intent.
* **Incremental View Mutations**: Expose granular item or property update methods on View interfaces rather than rebuilding entire lists or re-instantiating elements on incremental state changes.
* **View-Owned Audio Playback**: Bind `AudioClip` assets and trigger `SfxPlayer` or `BgmPlayer` playback strictly within `UnityWorld` Views and root-level UI handlers while `Core` manages only user settings (`GameSettings`).
* **Single Window Stack & Modal Isolation**: Manage modal stacking and a single shared solid-color dim/touch-blocking backdrop (without a texture image) exclusively inside `WindowStack`, activating it when at least one window is open and deactivating it when none remain; individual windows must not own dim backdrops, direct peer-window references, or domain callbacks, and must open peer or child windows via dedicated window openers.

---

## 4. Unidirectional Bootstrap & Composition

* **Staged Composition Roots**: Restrict `Starter` to hosting only transition-essential persistent components (`TransitionCover`, `BootFallbackCamera`) and launching `Bootstrapper`, wire minimal session-level state and `SceneTransitioner` in `Bootstrapper`, and assemble and dispose all scene-scoped services (`WindowStack`, audio players, UI SFX handlers, `Core` Presenters, and `View` graphs) inside each `*SceneLoader` (`SceneLoader` implements `IDisposable` so `SceneTransitioner` synchronously disposes the outgoing composition root—with `OnDestroy` as an idempotent fallback—before unloading the scene and flushing unused assets).
* **Minimal `DontDestroyOnLoad` & Complete Scene Resource Isolation**: Keep `DontDestroyOnLoad` strictly limited to objects required to survive across transitions (`TransitionCover`, `BootFallbackCamera`, and bootstrap/transition orchestration); never place scene-level UI stacks, `AudioSource`s, `AudioClip`s, or feature assets there, so every outgoing scene's resources unload completely from memory on scene transition and the next scene loads only what it needs.
* **Loader vs. Scene Presentation**: Keep scene presentation behaviors (entering a scene, starting scene BGM) inside the scene Presenter and View rather than inside `*SceneLoader`.
* **No Soft Reboot**: Keep session bootstrap strictly unidirectional without a full-session `Reboot()` cycle; runtime language changes apply live via official Unity Localization ([localization.md](./localization.md)).

---

## 5. Long-Term Live-Service Persistence

* **Repository Abstraction**: Access player save data in `Core` exclusively through a repository interface so local storage can extend to cloud or server synchronization without changing domain logic.
* **Schema Versioning & Migration**: Include an explicit `schemaVersion` field in every persisted user-data root and provide deterministic forward migration steps whenever the save schema evolves across live updates.
* **Atomic Save Writes**: Persist local save files by writing to a temporary file and atomically replacing the target file so mid-write crashes or power loss never corrupt existing player progress.
