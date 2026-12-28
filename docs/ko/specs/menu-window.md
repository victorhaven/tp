# 메뉴 창 명세

## 1. 개요

`MenuWindow` (`Assets/UI/Menu/MenuWindow.uxml` 및 `MenuWindow.uss`)는 Layer Lab의 다크 테마 `Settings.prefab` (`Theme_Dark/Prefabs/Prefabs~DemoScenes/Settings.prefab`)을 모델로 한 UI Toolkit 모달 레이아웃과 MVP 런타임 배선(`IMenuWindowView`, `MenuWindowPresenter`, `IMenuWindowOpener`, `MenuWindowView`, `MenuWindowOpener`)을 제공합니다. 창 패널, 타이틀 배너, BGM 토글, SFX 토글, 언어 버튼, 닫기 버튼만 유지하며, 런타임 동작은 타이틀 메뉴 버튼으로 열리고 닫기 버튼으로 닫히는 기능으로만 엄격히 제한됩니다. 딤/터치 차단 배경은 `MenuWindow`에서 의도적으로 제외되며 `Title` 씬 범위 `WindowStack` (`Assets/UI/WindowStack/`, `sortingOrder = 50`)이 소유합니다([architecture.md](../architecture.md)).

---

## 2. 레이아웃 및 시각 규칙

| 요소 | 규칙 |
| :--- | :--- |
| **루트 오버레이** | `1080 x 1920` (`ScaleWithScreenSize`, `match = 0.5`)으로 스케일되는 전체 뷰포트 `VisualElement` (`name="menu-window-root"`, `picking-mode="Ignore"`)로, 패널/타이틀 배너/닫기 버튼 바깥의 터치가 `WindowStack`의 공용 배경으로 전달됩니다. |
| **Safe Area 컨테이너** | `SafeAreaContainer` (`name="safe-area"`, `picking-mode="Ignore"`)가 `Screen.safeArea` 내부에서 모달 컨테이너를 수직/수평 중앙 정렬합니다. |
| **창 패널** | 3중 9-slice 스프라이트(`Popup_Box_01_White_Border.png` `#000000`, `Popup_Box_01_White_Bg.png` `#343434`, `Popup_Box_01_White_InnerBorder.png` `#2C2C2C`)로 구성된 중앙 정렬 `865 x 548` px 컨테이너 (`name="menu-window-panel"`, `picking-mode="Position"`). |
| **타이틀 배너** | 상단에 걸친 `554 x 98` px 배너 (`name="menu-window-title"`, `top: -45px`, `Title_Tapered_01.png`)로 `Label` (`name="menu-window-title-label"`, `text="Menu"`, `50px` 볼드 `#D7D3D6`)을 표시합니다. |
| **BGM 토글 행** | `64 x 64` 아이콘 (`Icon_Music.png`, `#D6D4D3`), `Label` (`"BGM"`, `40px` 볼드 `#D6D4D3`), 그리고 순수 USS로 스타일링된 표준 `ui:Toggle` (`name="bgm-toggle"`, `210 x 85` px, 기본값 `value="true"`, `Switch_01_Bg_On.png` / `Switch_01_Bg_Off.png`, `Switch_01_Handle.png`, `picking-mode="Ignore"`인 `ON`/`OFF` 라벨). |
| **SFX 토글 행** | `64 x 64` 아이콘 (`Icon_Sound.png`, `#D6D4D3`), `Label` (`"SFX"`, `40px` 볼드 `#D6D4D3`), 그리고 BGM과 동일한 순수 USS 스위치 스타일을 사용하는 표준 `ui:Toggle` (`name="sfx-toggle"`, `210 x 85` px, 기본값 `value="true"`). |
| **언어 행** | `64 x 64` 아이콘 (`Icon_Globe.png`, `#D6D4D3`), `Label` (`"Language"`, `40px` 볼드 `#D6D4D3`), 그리고 `Tab_03_White_Border.png` (`#000000`), `Tab_03_White_Bg.png` (`#242424`), `Tab_03_White_InnerBorder.png` (`#4A4139`), `Label` (`name="language-button-label"`, `text="English"`, `41px` 볼드 `#D7D3D6`, `picking-mode="Ignore"`)을 겹친 표준 `ui:Button` (`name="language-button"`, `321 x 94` px, 빈 `text`). |
| **닫기 버튼** | `Button_02_White_Bg.png` (`#5A2B2C`), `Button_01_White_InnerBorder2.png` (`#6E292A`), `Icon_Close.png` (`60 x 61` px, `#BDA389`, `picking-mode="Ignore"`)을 사용하는 중앙 정렬 `103 x 106` px `ui:Button` (`name="close-button"`, 패널 하단 `39px`, 빈 `text`). |
| **아틀라스 패킹** | `Assets/UI/Menu/Sprites/` 아래 내재화 스프라이트 16개 전체가 UI Toolkit 안전 9-slice 경계(`left + right < width`, `top + bottom < height`)를 갖춘 `Assets/UI/Menu/MenuUISpriteAtlas.spriteatlasv2` (`SpriteAtlasV2`, `enableRotation = false`, `enableTightPacking = false`)에 패킹됩니다. |

---

## 3. 확정 결정 및 보류 범위

* **공용 단색 딤 배경**: `MenuWindow`는 딤 또는 터치 차단 배경을 소유하지 않습니다. `Title` 씬 범위 `WindowStack` (`Title.unity/WindowStack`, `Assets/UI/WindowStack/WindowStack.uxml`, `WindowStack.uss`, `sortingOrder = 50`의 `WindowStackPanelSettings.asset`)이 최상단 열린 창 바로 뒤에 배치되는 단일 공용 단색 딤/터치 차단 배경(`rgba(0, 0, 0, 0.7)`, 텍스처 이미지 없음)을 소유합니다. 열린 창이 하나 이상일 때 `.window-stack--has-windows`로 활성화되고, 열린 창이 남아 있지 않을 때 비활성화(`display: none`)됩니다([architecture.md](../architecture.md)).
* **닫기 전용 런타임 범위**: 타이틀 `menu-button`을 누르면 단일 `MenuWindow` 인스턴스가 열리고(이미 열려 있는 동안 중복 열기는 무시됨), 딤 배경을 탭하면 `MenuWindow`를 닫지 않고 하단 타이틀 입력을 차단하며, `close-button`을 누르면 `WindowStack` 루트 `UiSfxHandler`를 통해 클릭 SFX를 재생하고 `MenuWindow`를 닫습니다(남은 창이 없으면 딤 배경 비활성화). 또한 `TitleSceneLoader`가 파괴되면 자신이 연 `MenuWindow` 인스턴스를 닫고 씬 언로드 전에 `WindowStack.CloseAll()`을 호출합니다.
* **제외된 `Settings.prefab` 항목**: Haptic, Support, Rate, Sign In, Account Delete, UID, Version, Privacy, Terms of Service 요소는 의도적으로 제거했습니다.
* **표준 컨트롤 및 순수 USS 스위치**: BGM/SFX에는 표준 `ui:Toggle`, 언어와 닫기에는 표준 `ui:Button`을 사용하며([implementation.md](../implementation.md)), 커스텀 C# 컨트롤이나 런타임 C# 체크마크 오버라이드 없이 USS `:checked` 선택자만으로 ON/OFF 트랙 스프라이트, 핸들 정렬, `ON`/`OFF` 텍스트 표시를 제어합니다.
* **내재화된 벤더 스프라이트**: `Assets/Layer Lab/`에서 `.png` 파일만(새 프로젝트 `.meta`/GUID 부여) `Assets/UI/Menu/Sprites/`로 복사하며, 깔끔한 파일명과 UI Toolkit 안전 9-slice 경계를 사용합니다(`Popup_Box_01_White_InnerBorder.png`는 경계 합이 `60 x 60` 텍스처를 초과하는 벤더 값 대신 `24` px 경계를 사용).
* **보류된 런타임 배선**: BGM/SFX 토글의 오디오 환경설정 바인딩, `com.unity.localization` ([localization.md](../localization.md))을 통한 언어 버튼 처리, Android Back 키 처리는 보류되어 있습니다.
