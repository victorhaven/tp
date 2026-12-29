# Language Window Specification

## 1. Overview

`LanguageWindow` (`Assets/UI/Language/LanguageWindow.uxml`, `LanguageWindow.uss`) provides the `Title`-scene-only dark-theme language selection modal using the same outer modal frame and top-straddling title banner as `MenuWindow` while keeping its language option cards modeled after Layer Lab's `Settings_Language.prefab`, with MVP runtime wiring (`ILanguageWindowView`, `LanguageWindowPresenter`, `ILanguageWindowOpener`, `LanguageWindowView`, `LanguageWindowOpener`, `ILanguageSwitcher`, and `LocalizationLanguageSwitcher`) supporting live `en`/`ko` locale switching, active checkmark synchronization, and persistent selection across restarts. The dim/touch-blocking backdrop is intentionally omitted from `LanguageWindow` and owned by `WindowStack` ([architecture.md](../architecture.md)).

---

## 2. Layout & Control Contract

| Element | Rule |
| :--- | :--- |
| **Root Overlay** | Full-viewport `VisualElement` (`language-window-root`) with `picking-mode="Ignore"` so taps outside the panel, title banner, and close button reach `WindowStack`'s shared backdrop. |
| **Safe Area Container** | `SafeAreaContainer` (`safe-area`, `picking-mode="Ignore"`) centers the modal within `Screen.safeArea`. |
| **Window Panel & Banner** | Centered dark modal panel (`language-window-panel`, blocks picking) matching `MenuWindow`'s outer frame, with top-straddling title banner (`language-window-title`, blocks picking; `language-window-title-label` bound via `UnityEngine.Localization.LocalizedString` to `UI_Strings` / `Language.Title` (`Language` / `언어`)). |
| **Language Option Grid** | Two-column container (`language-option-grid`, `picking-mode="Ignore"`) inside the panel holding standard `ui:Button` options (`language-english-button`, `language-korean-button`) displaying image-text labels (`English`, `한국어`). |
| **Selection Visual State** | USS state class (`language-option-button--selected`) highlights the active option and reveals its right-aligned check indicator without runtime C# style overrides or static selection defaults in UXML. |
| **Close Button** | Centered `ui:Button` (`close-button`) below the panel displaying the close icon. |

---

## 3. Settled Decisions & Deferred Scope

* **Window Open, Switch & Close Runtime Behavior**: Exclusive to `Title` (`Home` hides the Language row in `MenuWindow` and does not host `LanguageWindowOpener`); pressing `Title`'s `MenuWindow` `language-button` opens a single `LanguageWindow` instance on top in `WindowStack` (duplicate opens are ignored while open); `WindowStack` places its single shared solid-color dim backdrop immediately behind `LanguageWindow` and blurs prior focus so controls on `MenuWindow` behind it cannot be touched; tapping the dim backdrop blocks underlying input without closing `LanguageWindow`; opening `LanguageWindow` synchronizes `language-option-button--selected` (highlight and check indicator) to the active locale; pressing `language-english-button` or `language-korean-button` switches `LocalizationSettings.SelectedLocale` immediately, moves the check indicator to the clicked option, persists the selected language code in `GameSettings`, updates localized bindings (including `MenuWindow`'s `language-button` label and active font) live, and keeps `LanguageWindow` open; pressing `close-button` plays click SFX via `WindowStack`'s `UiSfxHandler` (when SFX is enabled), closes `LanguageWindow`, and returns the dim backdrop behind `MenuWindow`; disposing `TitleSceneLoader` disposes `LanguageWindowOpener` and calls `WindowStack.CloseAll()` before unloading the scene.
* **First-Launch & Persisted Startup Precedence**: On first launch (when `GameSettings.LanguageCode` is unset), startup follows the device language via `SystemLocaleSelector` and falls back to English (`en`) when the device language is unsupported. Once the player selects a language (including confirming the initial active language), subsequent launches restore that saved language directly during bootstrap before preloading localization tables; if a saved code is no longer available, bootstrap logs a warning and falls back to the startup selector chain.
* **Shared Outer Modal Frame**: Adopts `MenuWindow`'s outer modal panel frame and top-straddling title banner instead of the frameless `Settings_Language.prefab` composition so `LanguageWindow` stays visually cohesive and grounded above `MenuWindow` and the dim backdrop.
* **Two Initial Languages Only**: Only `English` and `한국어` are placed for now; the other 8 languages present in `Settings_Language.prefab` are omitted/hidden until multi-language support expands.
* **Shared Solid-Color Dim Backdrop**: `LanguageWindow` owns no dim backdrop; `WindowStack` manages the single shared solid-color touch-blocking backdrop behind the top open window ([architecture.md](../architecture.md)).
* **Standard Controls & USS State Styling**: Uses standard `ui:Button` controls ([implementation.md](../implementation.md)) with `.language-option-button--selected` descendant selectors rather than custom C# button subclasses.
* **Internalized Vendor Sprites**: Used sprites are copied with fresh `.meta`/GUIDs into `Assets/UI/Language/Sprites/` and packed into `LanguageUISpriteAtlas` with UI-Toolkit-safe 9-slice borders (`left + right < width`, `top + bottom < height`) ([resources.md](../resources.md)).
* **Deferred Scope**: Android Back-key handling is deferred.
