# Language Window Specification

## 1. Overview

`LanguageWindow` (`Assets/UI/Language/LanguageWindow.uxml`, `LanguageWindow.uss`) provides the dark-theme language selection modal modeled after Layer Lab's `Settings_Language.prefab` with MVP runtime wiring (`ILanguageWindowView`, `LanguageWindowPresenter`, `ILanguageWindowOpener`, `LanguageWindowView`, `LanguageWindowOpener`) implementing only the `close-button` action for now. The dim/touch-blocking backdrop is intentionally omitted from `LanguageWindow` and owned by `WindowStack` ([architecture.md](../architecture.md)).

---

## 2. Layout & Control Contract

| Element | Rule |
| :--- | :--- |
| **Root Overlay** | Full-viewport `VisualElement` (`language-window-root`) with `picking-mode="Ignore"` so taps outside the header, language options, and close button reach `WindowStack`'s shared backdrop. |
| **Safe Area Container** | `SafeAreaContainer` (`safe-area`, `picking-mode="Ignore"`) centers the modal within `Screen.safeArea`. |
| **Title Header** | Centered `"Language"` title header (`language-window-title`, blocks picking) flanked by decorative side ornaments. |
| **Language Option Grid** | Two-column container (`language-option-grid`, `picking-mode="Ignore"`) holding standard `ui:Button` options (`language-english-button`, `language-korean-button`) displaying image-text labels (`English`, `한국어`). |
| **Selection Visual State** | USS state class (`language-option-button--selected`) highlights the active option and reveals its right-aligned check indicator without runtime C# style overrides. |
| **Close Button** | Centered `ui:Button` (`close-button`) below the option grid displaying the close icon. |

---

## 3. Settled Decisions & Deferred Scope

* **Window Open/Close Runtime Scope**: Pressing `MenuWindow`'s `language-button` opens a single `LanguageWindow` instance on top in `WindowStack` (duplicate opens are ignored while open); `WindowStack` places its single shared solid-color dim backdrop immediately behind `LanguageWindow` and blurs prior focus so controls on `MenuWindow` behind it cannot be touched; tapping the dim backdrop blocks underlying input without closing `LanguageWindow`; `language-english-button` and `language-korean-button` have no runtime action yet; pressing `close-button` plays click SFX via `WindowStack`'s `UiSfxHandler` (when SFX is enabled), closes `LanguageWindow`, and returns the dim backdrop behind `MenuWindow`; disposing `TitleSceneLoader` disposes `LanguageWindowOpener` and calls `WindowStack.CloseAll()` before unloading the scene.
* **Two Initial Languages Only**: Only `English` and `한국어` are placed for now; the other 8 languages present in `Settings_Language.prefab` are omitted/hidden until multi-language support expands.
* **Shared Solid-Color Dim Backdrop**: `LanguageWindow` owns no dim backdrop; `WindowStack` manages the single shared solid-color touch-blocking backdrop behind the top open window ([architecture.md](../architecture.md)).
* **Standard Controls & USS State Styling**: Uses standard `ui:Button` controls ([implementation.md](../implementation.md)) with `.language-option-button--selected` descendant selectors rather than custom C# button subclasses.
* **Internalized Vendor Sprites**: Used sprites are copied with fresh `.meta`/GUIDs into `Assets/UI/Language/Sprites/` and packed into `LanguageUISpriteAtlas` with UI-Toolkit-safe 9-slice borders (`left + right < width`, `top + bottom < height`) ([resources.md](../resources.md)).
* **Deferred Runtime Wiring**: Handling `language-english-button` and `language-korean-button` selection, persisting language selection in `GameSettings`, live `com.unity.localization` / localized font wiring ([localization.md](../localization.md)), and Android Back-key handling are deferred.
