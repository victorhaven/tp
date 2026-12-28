# Menu Window Specification

## 1. Overview

`MenuWindow` (`Assets/UI/Menu/MenuWindow.uxml` and `MenuWindow.uss`) provides the UI Toolkit modal layout modeled after Layer Lab's dark-theme `Settings.prefab` (`Theme_Dark/Prefabs/Prefabs~DemoScenes/Settings.prefab`) and MVP runtime wiring (`IMenuWindowView`, `MenuWindowPresenter`, `IMenuWindowOpener`, `MenuWindowView`, `MenuWindowOpener`). It keeps only the window panel, title banner, BGM toggle, SFX toggle, language button, and close button, with runtime behavior limited strictly to opening from the Title Menu button and closing via its close button. The dim/touch-blocking backdrop is intentionally omitted from `MenuWindow` and owned by Title-scene-scoped `WindowStack` (`Assets/UI/WindowStack/`, `sortingOrder = 50`) ([architecture.md](../architecture.md)).

---

## 2. Layout & Visual Rules

| Element | Rule |
| :--- | :--- |
| **Root Overlay** | Full-viewport `VisualElement` (`name="menu-window-root"`, `picking-mode="Ignore"`) scaled to `1080 x 1920` (`ScaleWithScreenSize`, `match = 0.5`) so touches outside the panel, title banner, and close button reach `WindowStack`'s shared backdrop. |
| **Safe Area Container** | `SafeAreaContainer` (`name="safe-area"`, `picking-mode="Ignore"`) centers the modal container vertically and horizontally within `Screen.safeArea`. |
| **Window Panel** | Centered `865 x 548` px container (`name="menu-window-panel"`, `picking-mode="Position"`) composed of three layered 9-sliced sprites (`Popup_Box_01_White_Border.png` `#000000`, `Popup_Box_01_White_Bg.png` `#343434`, `Popup_Box_01_White_InnerBorder.png` `#2C2C2C`). |
| **Title Banner** | Top-straddling `554 x 98` px banner (`name="menu-window-title"`, `top: -45px`, `Title_Tapered_01.png`) displaying `Label` (`name="menu-window-title-label"`, `text="Menu"`, `50px` bold `#D7D3D6`). |
| **BGM Toggle Row** | `64 x 64` icon (`Icon_Music.png`, `#D6D4D3`), `Label` (`"BGM"`, `40px` bold `#D6D4D3`), and standard `ui:Toggle` (`name="bgm-toggle"`, `210 x 85` px, default `value="true"`) styled purely with USS (`Switch_01_Bg_On.png` / `Switch_01_Bg_Off.png`, `Switch_01_Handle.png`, `ON` / `OFF` labels with `picking-mode="Ignore"`). |
| **SFX Toggle Row** | `64 x 64` icon (`Icon_Sound.png`, `#D6D4D3`), `Label` (`"SFX"`, `40px` bold `#D6D4D3`), and standard `ui:Toggle` (`name="sfx-toggle"`, `210 x 85` px, default `value="true"`) using the same pure-USS switch styling as BGM. |
| **Language Row** | `64 x 64` icon (`Icon_Globe.png`, `#D6D4D3`), `Label` (`"Language"`, `40px` bold `#D6D4D3`), and standard `ui:Button` (`name="language-button"`, `321 x 94` px, empty `text`) layered with `Tab_03_White_Border.png` (`#000000`), `Tab_03_White_Bg.png` (`#242424`), `Tab_03_White_InnerBorder.png` (`#4A4139`), and `Label` (`name="language-button-label"`, `text="English"`, `41px` bold `#D7D3D6`, `picking-mode="Ignore"`). |
| **Close Button** | Centered `103 x 106` px `ui:Button` (`name="close-button"`, `39px` below panel, empty `text`) using `Button_02_White_Bg.png` (`#5A2B2C`), `Button_01_White_InnerBorder2.png` (`#6E292A`), and `Icon_Close.png` (`60 x 61` px, `#BDA389`, `picking-mode="Ignore"`). |
| **Atlas Packaging** | All 16 internalized sprites under `Assets/UI/Menu/Sprites/` are packed into `Assets/UI/Menu/MenuUISpriteAtlas.spriteatlasv2` (`SpriteAtlasV2`, `enableRotation = false`, `enableTightPacking = false`) with UI-Toolkit-safe 9-slice borders (`left + right < width`, `top + bottom < height`). |

---

## 3. Settled Decisions & Deferred Scope

* **Shared Solid-Color Dim Backdrop**: `MenuWindow` does not own a dim or touch-blocking backdrop; Title-scene-scoped `WindowStack` (`Title.unity/WindowStack`, using `Assets/UI/WindowStack/WindowStack.uxml`, `WindowStack.uss`, and `WindowStackPanelSettings.asset` at `sortingOrder = 50`) owns a single shared solid-color dim/touch-blocking backdrop (`rgba(0, 0, 0, 0.7)`, no texture image) placed directly behind the top open window. It activates via `.window-stack--has-windows` when at least one window is open and deactivates (`display: none`) when no windows remain open ([architecture.md](../architecture.md)).
* **Close-Only Runtime Scope**: Pressing the Title `menu-button` opens a single `MenuWindow` instance (duplicate opens are ignored while already open), tapping the dim backdrop blocks underlying Title input without closing `MenuWindow`, pressing `close-button` plays click SFX via the `WindowStack` root `UiSfxHandler` and closes `MenuWindow` (deactivating the dim backdrop when no windows remain), and disposing `TitleSceneLoader` closes its opened `MenuWindow` instance and calls `WindowStack.CloseAll()` before unloading the scene.
* **Excluded `Settings.prefab` Items**: Haptic, Support, Rate, Sign In, Account Delete, UID, Version, Privacy, and Terms of Service elements are intentionally removed.
* **Standard Controls & Pure-USS Switch**: Uses standard `ui:Toggle` for BGM/SFX and standard `ui:Button` for Language and Close ([implementation.md](../implementation.md)), driving ON/OFF track sprites, handle alignment, and `ON`/`OFF` text visibility strictly through USS `:checked` selectors without custom C# controls or runtime C# checkmark overrides.
* **Internalized Vendor Sprites**: Copies only the `.png` files (with fresh project `.meta`/GUIDs) from `Assets/Layer Lab/` into `Assets/UI/Menu/Sprites/`, using clean filenames and UI-Toolkit-safe 9-slice borders (`Popup_Box_01_White_InnerBorder.png` uses `24` px borders instead of vendor borders whose sum exceeds the `60 x 60` texture).
* **Deferred Runtime Wiring**: Binding BGM/SFX toggles to audio preferences, Language button handling via `com.unity.localization` ([localization.md](../localization.md)), and Android Back-key handling are deferred.
