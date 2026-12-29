# Localization Principles

> **Status**: `com.unity.localization` (`2.0.0`) classic `UnityEngine.Localization` workflow with Addressables is active (instead of Unity 6.7's new built-in `Unity.Localization` module, which hits Editor `UUM-168829` and runtime `AddressablesAssetEntry.Deliver` invalid-handle bugs). Active settings: `Assets/Settings/LocalizationSettings.asset` (`ProjectLocale`: `en`, `Locales` under `Assets/Addressables/Localization/Locales/`: `English (en)` and `Korean (ko)` with `FallbackLocale` → `en`, `StartupLocaleSelectors`: `SystemLocaleSelector` → `SpecificLocaleSelector("en")`, `InitializeSynchronously`: `false`, `PreloadBehavior`: `NoPreloading` with active-locale `UI_Strings` warmed during `LocalizationLanguageSwitcher.InitializeAsync` and `UI_Assets` using `PreloadAssetTableMetadata.NoPreload` + on-demand Addressables loading so rapid locale switching never triggers `InitializationOperation` preload races). Startup precedence in `Bootstrapper` via `LocalizationLanguageSwitcher`: persisted `GameSettings.LanguageCode` → `SystemLocaleSelector` → `SpecificLocaleSelector("en")`. Active collections under `Assets/Addressables/Localization/`: `UI_Strings` (`StringTableCollection`; all player-facing labels bound via `UnityEngine.Localization.LocalizedString` in `TitleScreen.uxml`, `MenuWindow.uxml`, and `LanguageWindow.uxml`, plus `Boot.FatalError` resolved in `Bootstrapper.HandleFatalError` with an English fallback before initialization) and `UI_Assets` (`AssetTableCollection`; `PrimaryFont`: `en` → `NotoSans-Regular SDF`, `ko` → `NotoSansKR-Regular SDF`, bound via built-in `UnityEngine.Localization.LocalizedTextCoreFontAsset` on `BlindCover.uxml`, `TitleScreen.uxml`, and `WindowStack.uxml`; `Boot` falls back to Unity's built-in font if fatal error occurs before initialization). `LanguageWindow` live switching, checkmark sync, and persistence (`GameSettings` `schemaVersion = 2`) are active. Once Unity stabilizes the built-in `Unity.Localization` pipeline, `com.unity.localization` provides an official Upgrade Wizard migration path.

## 1. Official Unity 6 Localization Standard

* **Package Standard**: Use Unity 6's official **`com.unity.localization`** package integrated with Addressables and UI Toolkit native data binding.
* **Prohibited Custom Workarounds**: Do not build custom `Text.csv` loaders, custom USS-class localizer scripts, manual Dynamic `FontAsset` bundle swappers, or full-session soft reboots (`Reboot()`) for language switching ([architecture.md](./architecture.md)).

---

## 2. Runtime & Authoring Rules

* **Live Language Switching**: Switch active locales immediately at runtime without restarting the game session.
* **No Hardcoded Display Text**: Bind all player-facing UI Toolkit labels, placeholders, and messages to Localization string table entries, using Smart Strings for variable interpolation and pluralization.
* **Localized Fonts & Assets**: Manage locale-specific fonts and localized visual assets through official Localization asset tables so only active-locale resources are loaded.
