# Implementation Guidelines

## 1. Core Principle

* **SOLID Principles**: Design and implement all classes, interfaces, and modules in compliance with SOLID principles when realizing [architecture.md](./architecture.md).

---

## 2. Manual Dependency Injection (DI)

* **Manual Wiring**: Wire dependencies manually in Composition Roots and factories without external DI containers, service locators, or global singletons.
* **Pure C# by Default**: Implement `UnityWorld` classes as pure C# classes with Constructor Injection unless `MonoBehaviour` is required for Inspector-serialized references or Unity lifecycle callbacks.
* **Explicit Constructor Preconditions**: Guard required constructor collaborators with `?? throw new ArgumentNullException(nameof(...))` and prohibit optional `= null` parameters that hide fallback collaborator creation.
* **Required Property Preconditions**: Inject required `MonoBehaviour` collaborators via `{ private get; set; }` auto-properties before use and treat them as non-null preconditions without null-conditional (`?.`) masking.
* **Fail-Fast Serialized & UXML References**: Access required `[SerializeField]` references and required UXML elements directly (failing fast if missing) without silent `if (_field != null)` guards.
* **No Speculative Interfaces**: Define interfaces only for `Core`-to-`UnityWorld` dependency inversion or genuine multiple implementations, omitting single-implementation wrappers inside `UnityWorld`.
* **Self-Contained Helpers**: Permit direct `new` instantiation for data objects and internal helpers that neither construct nor propagate collaborator/service dependencies.

---

## 3. Identifiers (`Id` Value Type)

* **Cached-Hash String Identifier**: Represent domain keys, logical keys, asset keys, and runtime entity UIDs (`NewUnique()`) with a `readonly struct Id : IEquatable<Id>` that stores a precomputed deterministic 32-bit hash alongside the original `string` value.
* **Equality & Readability**: Return the cached hash in `GetHashCode()`, fast-fail inequality on hash mismatch before comparing the underlying string with `StringComparison.Ordinal`, and keep raw strings at serialization boundaries (save files, external tables, Inspector) for readability and live diagnostics.
* **No Redundant Collision Rejection Guard**: Do not add manual hash-collision rejection boilerplate to tables or catalogs, because `Id.Equals` verifies exact string equality.

---

## 4. Coding & Self-Documentation Principles

* **Official Standards & Analyzer Enforcement**: Follow official Microsoft C# coding conventions, .NET Framework Design Guidelines, and `VictorHaven.TP.Client/.editorconfig`.
* **Self-Documenting Code**: Express intent, domain vocabulary, and full observable behavior through clear names, small single-responsibility methods, explicit types, and named arguments without hidden side effects.
* **Consistent Domain Vocabulary**: Use one consistent term per domain concept across the codebase without mid-context abbreviations, and match every top-level type name 1:1 with its file name.
* **Unified C# Assembly Layout (.NET Standard)**: Treat `Assets/Scripts/` as the single C# assembly root (`<AssemblyName>/` matching each `.asmdef` name and `rootNamespace`) and mirror each assembly's namespace hierarchy 1:1 with internal subfolders across production, editor, and test assemblies; apply Unity conventions only where engine constraints require them.
* **Expected Failure vs. Upstream Invariants**: Return `bool` (`Try*`) or dedicated result types for expected lookup or validation failures without throwing exceptions, and do not re-validate invariants already guaranteed by a validated upstream store.
* **Data Model Separation**: Keep persisted and external data records free of UI sorting or presentation policies.

### 4.1 Last-Resort Comment Policy

* **Last-Resort & Language Rule**: Omit comments by default; allow concise **English** comments only when refactoring cannot express a non-obvious constraint (design rationale `Why`, warning of non-obvious pitfalls or execution-order constraints, obscure external/Unity API clarification, regex/format explanation, or legal notice).
* **Prohibited Comments**: Never write `What`/`How` restatements, commented-out code, `TODO` placeholders, or boilerplate `///` XML doc comments on internal types.

---

## 5. UI Toolkit, Audio & Mobile Portrait UX

* **Standard Controls & Root-Level UI SFX**: Author interactive UXML buttons, toggles, and tap areas with standard UI Toolkit controls (`ui:Button`, `ui:Toggle`) instead of per-control SFX subclasses; when UI SFX is introduced, handle `PointerCaptureEvent` trickle-down at `UIDocument.rootVisualElement` to track captured buttons and play default sound on their committed `PointerUpEvent` (in trickle-down before `Button.clicked` runs), handle `NavigationSubmitEvent` directly at `UIDocument.rootVisualElement` trickle-down, and handle bubble-up `ChangeEvent<bool>` for `Toggle` controls (so toggle handlers update `GameSettings` before UI click SFX evaluates `SfxPlayer`) with USS class or sound-key overrides rather than binding `AudioClip`s directly in UXML, because captured `PointerUpEvent` targets the button directly and buttons that close or detach their window suppress a later `ClickEvent`.
* **Silent Programmatic Sync**: Update stateful UI controls programmatically via `SetValueWithoutNotify` so initialization and state synchronization do not trigger user callbacks or SFX.
* **Mobile Portrait Safe Area**: Constrain interactive HUD and critical content within `Screen.safeArea` so notches, rounded corners, and home indicators never clip or block controls.
* **Mobile Touch Targets & Back Navigation**: Size interactive touch regions comfortably for one-handed portrait play and route Android Back input consistently through the active `WindowStack` or scene handler.
* **Native Declarative UI Animations**: Prefer Unity 6 UI Toolkit declarative animations (`UIAnimationClip` + USS animation properties, which run on unscaled panel time by default) over custom C# frame-stepping timers or `Update()` loops.
* **Root-State View Isolation**: Drive decorative or state-dependent child UI visibility and animation states via root USS state classes (e.g., `--hidden`, `--error`) and descendant selectors instead of querying or toggling decorative child elements in View C# code.

---

## 6. Asynchronous, Performance & Logging

* **Async Return Types**: Use `System.Threading.Tasks.Task` for `Core` async contracts and Unity 6 `Awaitable` for `UnityWorld`-only async methods; prohibit Unity coroutines and `Task.Run`.
* **Cancellation & Cleanup**: Propagate `CancellationToken` (`Application.exitCancellationToken`, `MonoBehaviour.destroyCancellationToken`, or scope-owned `CancellationTokenSource`) across async calls and unsubscribe cross-lifetime event handlers on teardown.
* **Top-Level `async void` Boundary**: Restrict `async void` strictly to synchronous lifecycle or event entry points, ignoring `OperationCanceledException` and routing unhandled exceptions to `ILogger.LogFatal`.
* **Allocation-Free Hot Paths**: Avoid per-frame or per-tick heap allocations (LINQ, closures, boxing, repeated string allocations), reuse preallocated buffers, and pool repeatedly spawned `GameObject`, `VisualElement`, or VFX instances.
* **Logging (`ILogger`)**: Inject `Core.Logging.ILogger` instead of calling `UnityEngine.Debug` in `Core`; use `LogWarning` for recoverable fallbacks and `LogFatal` for unrecoverable failures paired with safe user-facing recovery or error notice.
* **Minimal Package Hygiene**: Install optional or third-party Unity packages only when actively required by a live feature.
