# Home Screen Specification

## 1. Overview

Selecting the Title Start button transitions into the `Home` scene (`Assets/Addressables/Scenes/Home.unity`), displaying the same top-right Menu button as `Title` over a transparent UI Toolkit overlay (`Assets/UI/Home/HomeScreen.uxml`, `HomeScreen.uss`) in Mobile Portrait (`9:16`) layout.

---

## 2. Behavior & Controls

| Element | Rule |
| :--- | :--- |
| **Root Viewport** | Full-viewport transparent `VisualElement` (`home-root`) with `picking-mode="Ignore"` so the camera background and future scene content remain visible and interactive. |
| **Safe Area Container** | `SafeAreaContainer` (`safe-area`, `picking-mode="Ignore"`) constrains the Menu button within `Screen.safeArea`. |
| **Menu Button** (Korean: "메뉴 버튼") | Top-right `ui:Button` (`menu-button`) instantiated from the shared `MenuButton` template (`Assets/UI/Menu/MenuButton.uxml`, `MenuButton.uss`) inside `SafeAreaContainer`, visually and positionally identical to `Title`. |
| **Menu Button Action** | Dispatches `IHomeView.MenuButtonClicked` to `HomePresenter` to open `MenuWindow` through `IMenuWindowOpener` (`WindowStack`), with the Language row hidden and the `Button_02_Dark`-styled Go-to-Title button displayed instead (navigating back to `Title` via `ITitleSceneNavigator` / `TitleSceneNavigator`), playing default click SFX via Home-scene-scoped `UiSfxHandler` and `SfxPlayer` (respecting persisted `GameSettings.IsSfxEnabled`). |

---

## 3. Settled Decisions & Deferred Scope

* **Shared Menu Button Template & Atlas**: Both `Title` and `Home` instantiate `Assets/UI/Menu/MenuButton.uxml` backed by `Assets/UI/Menu/Sprites/` and `MenuUISpriteAtlas` so button appearance, Safe-Area placement, and sprite assets stay defined in one place without duplicating sprites or atlases ([resources.md](../resources.md)).
* **Home-Scene-Scoped `WindowStack`, Navigation & SFX (No `LanguageWindow`)**: `WindowStack`, `SfxAudioSource`, and button click SFX live in `Home.unity` (owned and disposed by `HomeSceneLoader`) rather than `DontDestroyOnLoad` (`Starter`), keeping scene resources isolated and unloading them completely on exit ([architecture.md](../architecture.md)). Because `LanguageWindow` is exclusive to `Title` ([language-window.md](./language-window.md)), `HomeSceneLoader` omits `LanguageWindowOpener`, wires `TitleSceneNavigator` (`ITitleSceneNavigator`) with a serialized `Title` `AssetReferenceScene`, and opens `MenuWindow` with the Go-to-Title button instead of the Language row ([menu-window.md](./menu-window.md)).
* **Deferred Content**: `Home` BGM and gameplay UI are deferred; `Home.unity` omits `BgmAudioSource` and `BgmPlayer` until Home BGM is introduced.
