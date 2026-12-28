# Localization Principles

> **Status**: Unity 6.7 built-in `Unity.Localization` (`com.unity.modules.localizationruntime`, `com.unity.modules.smartstrings`) paired with `com.unity.localization` (`2.0.0`) Addressables content source is active. Active settings: `Assets/Settings/LocalizationSettings.asset` (`ProjectLocale`: `en`, `AvailableLocales`: `en` [English] and `ko` [Korean, fallback `en`], `StartupSelectors`: `SystemLocaleSelector` → `SpecificLocaleSelector("en")`, `PreferredLoading`: `Asynchronous`, `PreloadBehavior`: `PreloadSelectedLocale` preloading `UI_Assets` and `UI_Strings`). Active collections under `Assets/Addressables/Localization/`: `UI_Strings` and `UI_Assets` (`PrimaryFont`: `en` → `NotoSans-Regular SDF`, `ko` → `NotoSansKR-Regular SDF`, bound via `UnityWorld.UI.LocalizedFontAsset` on `BlindCover.uxml`, `TitleScreen.uxml`, and `WindowStack.uxml`; `Boot` falls back to Unity's built-in font if fatal error occurs before initialization). UI text binding and `LanguageWindow` runtime switching remain deferred.

## 1. Official Unity 6 Localization Standard

* **Package Standard**: Use Unity 6's official **`com.unity.localization`** package integrated with Addressables and UI Toolkit native data binding.
* **Prohibited Custom Workarounds**: Do not build custom `Text.csv` loaders, custom USS-class localizer scripts, manual Dynamic `FontAsset` bundle swappers, or full-session soft reboots (`Reboot()`) for language switching ([architecture.md](./architecture.md)).

---

## 2. Runtime & Authoring Rules

* **Live Language Switching**: Switch active locales immediately at runtime without restarting the game session.
* **No Hardcoded Display Text**: Bind all player-facing UI Toolkit labels, placeholders, and messages to Localization string table entries, using Smart Strings for variable interpolation and pluralization.
* **Localized Fonts & Assets**: Manage locale-specific fonts and localized visual assets through official Localization asset tables so only active-locale resources are loaded.
