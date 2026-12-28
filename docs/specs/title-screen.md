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
| **App Version Label** | Bottom-right `Label` (`name="version-label"`) constrained within `SafeAreaContainer` (`Screen.safeArea`), displaying `v<Application.version>` (currently `v0.1.0`). |
| **Pointer Pass-Through** | `SafeAreaContainer` and `version-label` use `picking-mode="Ignore"` so taps anywhere on screen reach the Start button. |
| **Version Formatting** | Trims whitespace and normalizes a single lowercase `v` prefix (returns empty text when the input is blank or only `v`). |

---

## 3. Settled Decisions & Deferred Scope

* **Full-Screen Invisible Hit Area**: Confirmed over a visible labeled button or lower-center hit zone so the entire screen acts as the Start button.
* **`v` Prefix Version Display**: Confirmed (`v0.1.0`) over raw `Application.version` (`0.1.0`).
* **Standard `ui:Button` & Deferred UI SFX**: Settled on Unity standard `ui:Button` over custom `SfxButton` subclassing or UXML `AudioClip` binding; UI SFX playback (`SfxPlayer` and root-level event handling) is deferred until audio assets are introduced ([implementation.md](../implementation.md)).
* **Deferred Navigation**: Post-click scene transition, title artwork, and localized copy are deferred; `com.unity.localization` is intentionally not installed yet per minimal package hygiene ([implementation.md](../implementation.md)).
