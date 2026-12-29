# Menu Window Specification

## 1. Overview

`MenuWindow` (`Assets/UI/Menu/MenuWindow.uxml`, `MenuWindow.uss`) provides the dark-theme modal layout modeled after Layer Lab's `Settings.prefab` with MVP runtime wiring (`IMenuWindowView`, `MenuWindowPresenter`, `IMenuWindowOpener`, `MenuWindowView`, `MenuWindowOpener`) for BGM/SFX audio toggles (persisted on device), a scene-contextual third row (`Title`: Language selection button opening `LanguageWindow`; `Home`: `Button_02_Dark`-styled Go-to-Title button transitioning back to `Title` via `ITitleSceneNavigator`), and closing the window. The dim/touch-blocking backdrop is intentionally omitted from `MenuWindow` and owned by scene-scoped `WindowStack` ([architecture.md](../architecture.md)).

---

## 2. Layout & Control Contract

| Element | Rule |
| :--- | :--- |
| **Root Overlay** | Full-viewport `VisualElement` (`menu-window-root`) with `picking-mode="Ignore"` so taps outside the panel, title banner, and close button reach `WindowStack`'s shared backdrop. |
| **Safe Area Container** | `SafeAreaContainer` (`safe-area`, `picking-mode="Ignore"`) centers the modal within `Screen.safeArea`. |
| **Window Panel & Banner** | Centered dark modal panel (`menu-window-panel`, blocks picking) with top-straddling title banner (`menu-window-title-label`) bound via `UnityEngine.Localization.LocalizedString` to `UI_Strings` / `Menu.Title` (`Menu` / `메뉴`). |
| **BGM / SFX Toggle Rows** | Music/sound icons, localized row labels (`Menu.Bgm`, `Menu.Sfx`), and standard `ui:Toggle` controls (`bgm-toggle`, `sfx-toggle`, persisted default `true`) synchronized silently with `GameSettings`, with `ON`/`OFF` labels bound to `Common.On` / `Common.Off` and styled purely with USS `:checked` selectors. |
| **Language Row (`Title` Only)** | Globe icon, localized `"Language"` row label (`Menu.Language`), and standard `ui:Button` (`language-button`) whose `language-button-label` binds via `UnityEngine.Localization.LocalizedString` to `UI_Strings` / `Language.CurrentName` (`English` or `한국어`). Hidden in `Home` via root state class. |
| **Go-to-Title Row (`Home` Only)** | Centered standard `ui:Button` (`go-to-title-button`) styled after Layer Lab `Button_02_Dark` whose label (`go-to-title-button-label`) binds via `UnityEngine.Localization.LocalizedString` to `UI_Strings` / `Menu.GoToTitle` (`Go to Title` / `타이틀로 이동`). Hidden in `Title` via root state class. Tapping plays default click SFX via `WindowStack`'s `UiSfxHandler` and triggers a single-shot transition to the `Title` scene (`Assets/Addressables/Scenes/Title.unity`) via `ITitleSceneNavigator` and `SceneTransitioner` (ignoring duplicate Go-to-Title and Close clicks while transitioning), unloading `Home` and its resources before revealing `Title`. |
| **Close Button** | Centered `ui:Button` (`close-button`) below the panel displaying the close icon. |

---

## 3. Settled Decisions & Deferred Scope

* **Shared Solid-Color Dim Backdrop**: `MenuWindow` owns no dim backdrop; scene-scoped `WindowStack` (`Assets/UI/WindowStack/`, hosted per scene in `Title` and `Home`) renders a single shared solid-color touch-blocking backdrop immediately behind the top open window whenever at least one window is open, hiding it when none remain ([architecture.md](../architecture.md)).
* **Device Settings Persistence (`GameSettings`)**: Opening `MenuWindow` synchronizes `bgm-toggle` and `sfx-toggle` silently from `GameSettings` (the unified device settings store loaded during `Bootstrapper` startup from `game-settings.json` with `schemaVersion = 2` via atomic writes, forward-migrating `schemaVersion = 1` payloads cleanly with unset language, and defaulting to `true/true/null` when absent or invalid). Toggling BGM stops or resumes active BGM immediately without losing the queued clip; toggling SFX stops active SFX and suppresses future playback immediately so turning SFX off stays silent while turning SFX on plays click SFX. Audio and language changes persist immediately without overwriting each other and survive app restarts.
* **Title-Only Language Selection**: `LanguageWindow` and the `MenuWindow` Language row are exclusive to `Title`. In `Home`, `MenuWindow` hides the Language row and shows the `Button_02_Dark`-styled Go-to-Title button instead.
* **Window Open/Close Runtime Scope**: Pressing the scene `menu-button` (`Title` or `Home`) opens a single `MenuWindow` instance (duplicate opens are ignored while open); in `Title`, pressing `language-button` opens a single `LanguageWindow` instance above `MenuWindow` via `ILanguageWindowOpener` while `WindowStack` moves its shared dim backdrop immediately behind `LanguageWindow` and clears stale focus so underlying controls cannot be touched ([language-window.md](./language-window.md)); tapping the dim backdrop blocks underlying input without closing the top window; pressing `close-button` plays click SFX via `WindowStack`'s `UiSfxHandler` (when SFX is enabled) and closes `MenuWindow`; disposing the owning `*SceneLoader` closes its opened windows and calls `WindowStack.CloseAll()` before unloading the scene.
* **Excluded `Settings.prefab` Items**: Haptic, Support, Rate, Sign In, Account Delete, UID, Version, Privacy, and Terms of Service elements are intentionally removed.
* **Standard Controls & Pure-USS Switch**: Uses standard `ui:Toggle` and `ui:Button` ([implementation.md](../implementation.md)), driving toggle visuals strictly via USS `:checked` selectors without custom C# controls or runtime checkmark overrides.
* **Internalized Vendor Sprites**: Used sprites are copied with fresh `.meta`/GUIDs into `Assets/UI/Menu/Sprites/` and packed into `MenuUISpriteAtlas` with UI-Toolkit-safe 9-slice borders (`left + right < width`, `top + bottom < height`) ([resources.md](../resources.md)).
* **Deferred Scope**: Android Back-key handling is deferred.
