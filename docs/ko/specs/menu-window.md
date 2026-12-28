# 메뉴 창 사양

## 1. 개요

`MenuWindow`(`Assets/UI/Menu/MenuWindow.uxml`, `MenuWindow.uss`)는 Layer Lab 다크 테마 `Settings.prefab`(`Theme_Dark/Prefabs/Prefabs~DemoScenes/Settings.prefab`)을 참고해 구성한 시각 전용 UI Toolkit 모달 레이아웃이다. 창 패널, 타이틀 배너, BGM 토글, SFX 토글, 언어 버튼, 닫기 버튼만 남겼으며 런타임 동작은 의도적으로 유보했다. 딤·터치 차단 배경은 `MenuWindow`에 두지 않고 `WindowStack`이 소유한다([architecture.md](../architecture.md)).

---

## 2. 레이아웃 및 시각 규칙

| 요소 | 규칙 |
| :--- | :--- |
| **루트 오버레이** | 패널·타이틀 배너·닫기 버튼 바깥 터치가 `WindowStack` 공용 배경에 도달하도록 `picking-mode="Ignore"`를 적용하고 `1080 x 1920`(`ScaleWithScreenSize`, `match = 0.5`) 기준으로 스케일되는 전체 화면 `VisualElement`(`name="menu-window-root"`). |
| **Safe Area 컨테이너** | `Screen.safeArea` 내부에서 모달 컨테이너를 수평·수직 중앙 정렬하는 `SafeAreaContainer`(`name="safe-area"`, `picking-mode="Ignore"`). |
| **창 패널** | 3중 9-슬라이스 스프라이트(`Popup_Box_01_White_Border.png` `#000000`, `Popup_Box_01_White_Bg.png` `#343434`, `Popup_Box_01_White_InnerBorder.png` `#2C2C2C`)로 구성된 중앙 `865 x 548` px 컨테이너(`name="menu-window-panel"`, `picking-mode="Position"`). |
| **타이틀 배너** | 상단 경계에 걸친 `554 x 98` px 배너(`name="menu-window-title"`, `top: -45px`, `Title_Tapered_01.png`)와 내부 `Label`(`name="menu-window-title-label"`, `text="Menu"`, `50px` 굵게 `#D7D3D6`). |
| **BGM 토글 행** | `64 x 64` 아이콘(`Icon_Music.png`, `#D6D4D3`), `Label`(`"BGM"`, `40px` 굵게 `#D6D4D3`), 순수 USS로 스타일링한 표준 `ui:Toggle`(`name="bgm-toggle"`, `210 x 85` px, 기본 `value="true"`, `Switch_01_Bg_On.png` / `Switch_01_Bg_Off.png`, `Switch_01_Handle.png`, `picking-mode="Ignore"`인 `ON` / `OFF` 라벨). |
| **SFX 토글 행** | `64 x 64` 아이콘(`Icon_Sound.png`, `#D6D4D3`), `Label`(`"SFX"`, `40px` 굵게 `#D6D4D3`), BGM과 동일한 순수 USS 스위치 스타일의 표준 `ui:Toggle`(`name="sfx-toggle"`, `210 x 85` px, 기본 `value="true"`). |
| **언어 행** | `64 x 64` 아이콘(`Icon_Globe.png`, `#D6D4D3`), `Label`(`"Language"`, `40px` 굵게 `#D6D4D3`), `Tab_03_White_Border.png`(`#000000`)·`Tab_03_White_Bg.png`(`#242424`)·`Tab_03_White_InnerBorder.png`(`#4A4139`) 3중 레이어와 `Label`(`name="language-button-label"`, `text="English"`, `41px` 굵게 `#D7D3D6`, `picking-mode="Ignore"`)을 가진 표준 `ui:Button`(`name="language-button"`, `321 x 94` px, 빈 `text`). |
| **닫기 버튼** | 패널 하단 `39px` 간격으로 중앙 정렬된 `103 x 106` px `ui:Button`(`name="close-button"`, 빈 `text`)으로, `Button_02_White_Bg.png`(`#5A2B2C`), `Button_01_White_InnerBorder2.png`(`#6E292A`), `Icon_Close.png`(`60 x 61` px, `#BDA389`, `picking-mode="Ignore"`)로 구성. |
| **아틀라스 패키징** | `Assets/UI/Menu/Sprites/`의 내재화된 스프라이트 16종을 모두 `Assets/UI/Menu/MenuUISpriteAtlas.spriteatlasv2`(`SpriteAtlasV2`, `enableRotation = false`, `enableTightPacking = false`)에 패킹하고 UI Toolkit에 안전한 9-슬라이스 경계(`left + right < width`, `top + bottom < height`)를 적용. |

---

## 3. 확정 결정 및 유보 범위

* **개별 창 딤 배경 미소유**: `MenuWindow`는 딤·터치 차단 배경을 소유하지 않으며, `WindowStack`이 열린 창이 하나 이상일 때 활성화되고 없으면 비활성화되는 단일 공용 단색 딤·터치 차단 배경(텍스처 이미지 미사용)을 소유한다([architecture.md](../architecture.md)).
* **시각 전용 범위**: 이번 작업에는 런타임 C# View, Presenter, `WindowStack`, `Title.unity` 연결을 포함하지 않으며 시각적 UXML, USS, 내재화 스프라이트, 아틀라스 에셋만 구성한다.
* **제외된 `Settings.prefab` 항목**: Haptic, Support, Rate, Sign In, Account Delete, UID, Version, Privacy, Terms of Service 요소는 의도적으로 제거했다.
* **표준 컨트롤 및 순수 USS 스위치**: BGM/SFX에는 표준 `ui:Toggle`, 언어와 닫기에는 표준 `ui:Button`을 사용하며([implementation.md](../implementation.md)), 커스텀 C# 컨트롤이나 런타임 C# 체크마크 재정의 없이 USS `:checked` 선택자만으로 ON/OFF 트랙 스프라이트, 핸들 정렬, `ON`/`OFF` 텍스트 표시를 전환한다.
* **벤더 스프라이트 내재화**: `Assets/Layer Lab/`에서 `.png` 파일만(새 프로젝트 `.meta`/GUID 생성) `Assets/UI/Menu/Sprites/`로 복제하고 깔끔한 파일명과 UI Toolkit 안전 9-슬라이스 경계(`Popup_Box_01_White_InnerBorder.png`는 경계 합이 `60 x 60` 텍스처 크기를 초과하던 벤더 경계 대신 `24` px 적용)를 사용한다.
* **유보된 런타임 연결**: `WindowStack`을 통한 `MenuWindow` 열기·닫기([architecture.md](../architecture.md)), 오디오 설정과의 BGM/SFX 토글 연동, `com.unity.localization`을 통한 임시 영어 문구 치환([localization.md](../localization.md))은 추후 작업으로 유보한다.
