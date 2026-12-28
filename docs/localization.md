# Localization Principles

> **Status**: **Adopted Principles (Apply Upon Introduction)**. `com.unity.localization` is not yet installed in `VictorHaven.TP.Client`; update this document with active table names and locale settings once introduced.

## 1. Official Unity 6 Localization Standard

* **Package Standard**: Use Unity 6's official **`com.unity.localization`** package integrated with Addressables and UI Toolkit native data binding.
* **Prohibited Custom Workarounds**: Do not build custom `Text.csv` loaders, custom USS-class localizer scripts, manual Dynamic `FontAsset` bundle swappers, or full-session soft reboots (`Reboot()`) for language switching ([architecture.md](./architecture.md)).

---

## 2. Runtime & Authoring Rules

* **Live Language Switching**: Switch active locales immediately at runtime without restarting the game session.
* **No Hardcoded Display Text**: Bind all player-facing UI Toolkit labels, placeholders, and messages to Localization string table entries, using Smart Strings for variable interpolation and pluralization.
* **Localized Fonts & Assets**: Manage locale-specific fonts and localized visual assets through official Localization asset tables so only active-locale resources are loaded.
