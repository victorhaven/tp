# Title Screen Specification

## 1. Overview

Launching `tp` runs `Boot` (`Assets/Scenes/Boot.unity`), initializes Addressables under an opaque transition cover, loads the `Title` scene (`Assets/Addressables/Scenes/Title.unity`), and reveals the Title screen in Mobile Portrait (`9:16`) layout.

---

## 2. Behavior & Controls

| Element | Rule |
| :--- | :--- |
| **Root Viewport** | Dark solid UI Toolkit viewport (`Assets/UI/Title/TitleScreen.uxml`, `TitleScreen.uss`) scaled for `9:16` Mobile Portrait. |
| **Start Button** (Korean: "시작하기 버튼") | Full-screen completely transparent `ui:Button` (`start-button`) with no visible background, border, or text across all interaction states, opted out of click SFX (`ui-sfx-none`). |
| **Start Button Action** | Dispatches `ITitleView.StartButtonClicked` to `TitlePresenter`, which triggers a single-shot transition to the `Home` scene (`Assets/Addressables/Scenes/Home.unity`) via `IHomeSceneNavigator` and `SceneTransitioner` (ignoring duplicate Start and Menu clicks while transitioning), unloading `Title` and its resources before revealing `Home`. |
| **Menu Button** (Korean: "메뉴 버튼") | Top-right `ui:Button` (`menu-button`) inside `SafeAreaContainer`, instantiated from the shared `MenuButton` template (`Assets/UI/Menu/MenuButton.uxml`, `MenuButton.uss`) styled after Layer Lab `Button_Menu` using internalized `Assets/UI/Menu/Sprites/` visuals. |
| **Menu Button Action** | Dispatches `ITitleView.MenuButtonClicked` to `TitlePresenter` to open `MenuWindow` through `IMenuWindowOpener` (`WindowStack`), playing default click SFX via Title-scene-scoped `UiSfxHandler` and `SfxPlayer`. |
| **Start Prompt Label** | Centered lower-area `Label` (`start-prompt-label`) inside `SafeAreaContainer` (above `version-label`), bound to `UI_Strings` (`Title.TouchToStart`) and continuously blinking via declarative `UIAnimationClip` (`Assets/UI/Title/StartPromptBlink.asset`) and USS animation properties. |
| **App Version Label** | Bottom-right `Label` (`version-label`) inside `SafeAreaContainer`, displaying normalized `v<Application.version>` (e.g., `v0.1.0`; blank or bare `v` becomes empty text). |
| **Pointer Pass-Through** | `SafeAreaContainer`, bottom layout container, `start-prompt-label`, decorative menu icon, and `version-label` ignore pointer picking so taps inside `menu-button` target the Menu button and taps elsewhere reach `start-button`. |
| **Background Music (BGM)** | Loops Title BGM via Title-scene-scoped `BgmPlayer` starting on `TitlePresenter.Enter()` (respecting persisted `GameSettings.IsBgmEnabled`) and stopping on `TitlePresenter.Dispose()`. |

---

## 3. Settled Decisions & Deferred Scope

* **Full-Screen Invisible Hit Area**: Confirmed over a visible labeled button or lower-center hit zone so the entire screen acts as the Start button.
* **`v` Prefix Version Display**: Confirmed (`v0.1.0`) over raw `Application.version` (`0.1.0`).
* **Standard `ui:Button` & Root-Level UI SFX**: Uses standard `ui:Button` with root-level `UiSfxHandler` on both `TitleView` and `WindowStack` instead of custom `SfxButton` subclasses or UXML `AudioClip` bindings ([implementation.md](../implementation.md)). `start-button` opts out so the full-screen tap zone stays silent.
* **Title-Scene-Scoped Audio & `WindowStack`**: `WindowStack`, audio sources, and Title audio clips live in `Title.unity` (owned and disposed by `TitleSceneLoader`) rather than `DontDestroyOnLoad` (`Starter`), so Title resources unload completely on scene transition while keeping a single enabled `AudioListener` on `Title.unity`'s `Main Camera` and none on `Boot.unity` ([architecture.md](../architecture.md)).
* **Internalized Vendor Visuals**: `Button_Menu` art is duplicated into `Assets/UI/Menu/Sprites/` and packed into `MenuUISpriteAtlas` (shared across `Title` and `Home` via `Assets/UI/Menu/MenuButton.uxml`) rather than referencing `Assets/Layer Lab/` directly, preserving vendor immutability ([resources.md](../resources.md)).
* **Deferred Content**: Title artwork is deferred; `Home` currently provides only the shared Menu button ([home-screen.md](./home-screen.md)).
