# Title Screen Specification

## 1. Overview

Launching `tp` runs `Boot` (`Assets/Scenes/Boot.unity`), initializes Addressables under an opaque transition cover, loads the `Title` scene (`Assets/Addressables/Scenes/Title.unity`), and reveals the Title screen in Mobile Portrait (`9:16`) layout.

---

## 2. Layout & Behavior Rules

| Element | Rule |
| :--- | :--- |
| **Root Viewport** | Dark solid background (`#12161F`) built with UI Toolkit (`Assets/UI/Title/TitleScreen.uxml` and `TitleScreen.uss`) scaled to `1080 x 1920` (`ScaleWithScreenSize`, `match = 0.5`). |
| **Start Button** (Korean: "시작하기 버튼") | Full-screen completely transparent `ui:Button` (`name="start-button"`) with no background, border, or text across normal, hover, active, and focus states. |
| **Start Button Action** | Clicking dispatches `ITitleView.StartButtonClicked` to `TitlePresenter`, which intentionally performs no action until the next screen is introduced. |
| **Menu Button** (Korean: "메뉴 버튼") | Top-right `ui:Button` (`name="menu-button"`, `86 x 87` px, `32px` top/right margin) inside `SafeAreaContainer`, styled after Layer Lab `Button_Menu` using internalized `Button_02_White_Bg.png` (9-sliced, `#2C2521` tint) and centered `Icon_Menu.png` (`48 x 46` px, `#D3CFCE` tint) packed into `Assets/UI/Title/TitleUISpriteAtlas.spriteatlasv2`. |
| **Menu Button Action** | Clicking dispatches `ITitleView.MenuButtonClicked` to `TitlePresenter`, which opens `MenuWindow` through `IMenuWindowOpener` (`MenuWindowOpener` pushing onto Title-scene-scoped `WindowStack`), and plays `Assets/Audio/Sfx/button_click.wav` (`DecompressOnLoad`, `PCM`, stereo, preserved sample rate, `preloadAudioData`) via root-level `UiSfxHandler` (`UIDocument.rootVisualElement`) and Title-scene-scoped `SfxPlayer` (`Title.unity/SfxAudioSource`). |
| **App Version Label** | Bottom-right `Label` (`name="version-label"`) constrained within `SafeAreaContainer` (`Screen.safeArea`), displaying `v<Application.version>` (currently `v0.1.0`). |
| **Pointer Pass-Through** | `SafeAreaContainer`, `menu-button-icon`, and `version-label` use `picking-mode="Ignore"` so taps inside `menu-button` target the Menu button and taps everywhere else on screen reach the Start button. |
| **Background Music (BGM)** | Entering the Title screen loops `Assets/Audio/Bgm/bgm_title.ogg` (`Streaming`, `Vorbis`, stereo, preserved sample rate) via Title-scene-scoped `BgmPlayer` (`Title.unity/BgmAudioSource`), started on `TitlePresenter.Enter()` (`ITitleView.PlayBgm()`) and stopped on `TitlePresenter.Dispose()` (`ITitleView.StopBgm()`). |
| **Version Formatting** | Trims whitespace and normalizes a single lowercase `v` prefix (returns empty text when the input is blank or only `v`). |

---

## 3. Settled Decisions & Deferred Scope

* **Full-Screen Invisible Hit Area**: Confirmed over a visible labeled button or lower-center hit zone so the entire screen acts as the Start button.
* **`v` Prefix Version Display**: Confirmed (`v0.1.0`) over raw `Application.version` (`0.1.0`).
* **Standard `ui:Button` & Root-Level UI SFX**: Settled on Unity standard `ui:Button` over custom `SfxButton` subclassing or UXML `AudioClip` binding; root-level `UiSfxHandler` on both `TitleView` and Title-scene-scoped `WindowStack` `UIDocument.rootVisualElement` tracks captured buttons from trickle-down `PointerCaptureEvent` to handle their committed `PointerUpEvent` in trickle-down (plus stateless root-level `NavigationSubmitEvent` trickle-down), playing `Assets/Audio/Sfx/button_click.wav` via Title-scene-scoped `SfxPlayer` for enabled buttons without the `ui-sfx-none` USS opt-out class (`start-button` opts out so the full-screen transparent hit area stays silent). ([implementation.md](../implementation.md))
* **Title-Scene-Scoped Audio & WindowStack**: `WindowStack`, `BgmAudioSource`, `SfxAudioSource`, `button_click.wav`, and `bgm_title.ogg` live in `Assets/Addressables/Scenes/Title.unity` (owned and disposed by `TitleSceneLoader`) rather than under `DontDestroyOnLoad` (`Starter`), so all Title resources unload completely on scene transition while keeping a single enabled `AudioListener` on `Title.unity`'s `Main Camera` and none on `Boot.unity`'s `BootFallbackCamera`. ([architecture.md](../architecture.md))
* **Deferred Navigation & Content**: Post-click Start scene transition, menu controls beyond closing (`BGM`/`SFX`/`Language`), title artwork, and localized copy are deferred; `com.unity.localization` is intentionally not installed yet per minimal package hygiene ([implementation.md](../implementation.md)).
* **Internalized `Button_Menu` Visuals**: Copied `Button_02_White_Bg.png` and `Icon_Menu.png` into `Assets/UI/Title/Sprites/` and packed them into `TitleUISpriteAtlas.spriteatlasv2` instead of referencing `Assets/Layer Lab/` directly, preserving vendor immutability ([resources.md](../resources.md)).
