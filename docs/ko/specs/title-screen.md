# 타이틀 화면 명세

## 1. 개요

`tp`를 실행하면 `Boot` 씬(`Assets/Scenes/Boot.unity`)이 불투명 전환 커버 아래에서 Addressables를 초기화한 뒤 `Title` 씬(`Assets/Addressables/Scenes/Title.unity`)을 로드하여 모바일 세로(`9:16`) 레이아웃으로 타이틀 화면을 표시한다.

---

## 2. 레이아웃 및 동작 규칙

| 요소 | 규칙 |
| :--- | :--- |
| **루트 뷰포트** | `1080 x 1920`(`ScaleWithScreenSize`, `match = 0.5`) 기준 UI Toolkit(`Assets/UI/Title/TitleScreen.uxml`, `TitleScreen.uss`)으로 구성한 어두운 단색 배경(`#12161F`). |
| **시작하기 버튼** | 기본·hover·active·focus 모든 상태에서 배경·테두리·텍스트가 없는 화면 전체 완전 투명 `ui:Button`(`name="start-button"`). |
| **시작하기 버튼 동작** | 클릭 시 `ITitleView.StartButtonClicked`가 `TitlePresenter`로 전달되며, 다음 화면 도입 전까지 의도적으로 아무 동작도 수행하지 않음. |
| **메뉴 버튼** | `SafeAreaContainer` 내부 우상단 `ui:Button`(`name="menu-button"`, `86 x 87` px, 상/우 여백 `32px`). Layer Lab `Button_Menu` 스타일을 참조하여 `Assets/UI/Title/TitleUISpriteAtlas.spriteatlasv2`에 패킹된 내재화 스프라이트 `Button_02_White_Bg.png`(9-slice, `#2C2521` 틴트)와 중앙 정렬 `Icon_Menu.png`(`48 x 46` px, `#D3CFCE` 틴트)를 사용. |
| **메뉴 버튼 동작** | 클릭 시 `ITitleView.MenuButtonClicked`가 `TitlePresenter`로 전달(메뉴 기능 도입 전까지 의도적으로 아무 동작도 수행하지 않음)되고, 루트 레벨 `UiSfxHandler`(`UIDocument.rootVisualElement`)와 세션 범위 `SfxPlayer`(`Starter/SfxAudioSource`)를 통해 `Assets/Audio/Sfx/button_click.wav`(`DecompressOnLoad`, `PCM`, 스테레오, 샘플레이트 유지, `preloadAudioData`)를 재생함. |
| **앱 버전 라벨** | `SafeAreaContainer`(`Screen.safeArea`) 내부 우하단 `Label`(`name="version-label"`)에 `v<Application.version>`(현재 `v0.1.0`) 형식으로 표시. |
| **포인터 통과** | `menu-button` 내부 탭은 메뉴 버튼으로, 그 외 화면 어디를 탭해도 시작하기 버튼으로 전달되도록 `SafeAreaContainer`, `menu-button-icon`, `version-label`에 `picking-mode="Ignore"` 적용. |
| **배경음 (BGM)** | 타이틀 화면 진입 시 세션 범위 `BgmPlayer`(`Starter/BgmAudioSource`)로 `Assets/Audio/Bgm/bgm_title.ogg`(`Streaming`, `Vorbis`, 스테레오, 샘플레이트 유지)를 반복 재생하며, `TitlePresenter.Enter()`(`ITitleView.PlayBgm()`)에서 시작하고 `TitlePresenter.Dispose()`(`ITitleView.StopBgm()`)에서 정지한다. |
| **버전 포맷팅** | 공백을 제거하고 소문자 `v` 접두사 하나를 정규화(입력이 비어 있거나 `v`만 있으면 빈 문자열 반환). |

---

## 3. 확정 결정 및 보류 범위

* **화면 전체 투명 히트 영역**: 보이는 텍스트 버튼이나 하단 중앙 영역 대신 화면 전체를 시작하기 버튼으로 사용하도록 확정했다.
* **`v` 접두사 버전 표기**: `Application.version` 원문(`0.1.0`) 대신 `v0.1.0` 형식으로 표기하도록 확정했다.
* **표준 `ui:Button` 및 루트 레벨 UI SFX**: 커스텀 `SfxButton` 상속이나 UXML `AudioClip` 바인딩 대신 Unity 표준 `ui:Button`을 사용하도록 확정했다. `UIDocument.rootVisualElement`의 루트 레벨 `UiSfxHandler`가 trickle-down 단계에서 `ClickEvent`(주 버튼)와 `NavigationSubmitEvent`를 처리해 `ui-sfx-none` USS 제외 클래스가 없는 활성 버튼에 대해 세션 범위 `SfxPlayer`로 `Assets/Audio/Sfx/button_click.wav`를 재생한다(`start-button`은 투명 전체 화면 히트 영역 무음 유지를 위해 제외)([implementation.md](../implementation.md)).
* **타이틀 BGM 직접 번들링**: Addressable `Title` 씬 번들에 함께 패킹되어 씬 진입 시 동기적으로 재생되도록(`Assets/UI/Title/` 방식과 동일) `Assets/Addressables/Scenes/Title.unity`의 `TitleView`에서 `Assets/Audio/Bgm/bgm_title.ogg`를 직접 참조하고, 활성화된 `AudioListener`는 `Title.unity`의 `Main Camera`에만 단일로 두며 `Boot.unity`의 `BootFallbackCamera`에는 두지 않는다.
* **보류된 전환 및 메뉴**: 클릭 후 화면 전환, 메뉴 UI/동작, 타이틀 아트, 현지화 문구는 보류하며 최소 패키지 위생 원칙([implementation.md](../implementation.md))에 따라 `com.unity.localization`은 아직 설치하지 않는다.
* **내재화된 `Button_Menu` 비주얼**: 벤더 패키지 불변성을 유지하기 위해 `Assets/Layer Lab/`을 직접 참조하지 않고 `Button_02_White_Bg.png`와 `Icon_Menu.png`를 `Assets/UI/Title/Sprites/`로 복사하여 `TitleUISpriteAtlas.spriteatlasv2`에 패킹했다([resources.md](../resources.md)).
