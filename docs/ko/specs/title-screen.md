# 타이틀 화면 명세

## 1. 개요

`tp`를 실행하면 `Boot` (`Assets/Scenes/Boot.unity`)가 실행되고, 불투명 전환 커버 아래에서 Addressables를 초기화한 뒤 `Title` 씬(`Assets/Addressables/Scenes/Title.unity`)을 로드하여 모바일 세로(`9:16`) 레이아웃의 타이틀 화면을 표시합니다.

---

## 2. 레이아웃 및 동작 규칙

| 요소 | 규칙 |
| :--- | :--- |
| **루트 뷰포트** | `1080 x 1920` (`ScaleWithScreenSize`, `match = 0.5`)으로 스케일되는 UI Toolkit (`Assets/UI/Title/TitleScreen.uxml` 및 `TitleScreen.uss`) 기반 어두운 단색 배경 (`#12161F`). |
| **시작하기 버튼** (한국어: "시작하기 버튼") | 일반, 호버, 활성, 포커스 상태 전체에서 배경, 테두리, 텍스트가 없는 전체 화면 완전 투명 `ui:Button` (`name="start-button"`). |
| **시작하기 버튼 동작** | 클릭 시 `ITitleView.StartButtonClicked`를 `TitlePresenter`에 전달하며, 다음 화면이 도입될 때까지 의도적으로 아무 동작도 수행하지 않습니다. |
| **메뉴 버튼** (한국어: "메뉴 버튼") | `SafeAreaContainer` 내부 우상단 `ui:Button` (`name="menu-button"`, `86 x 87` px, 상단/우측 여백 `32px`). `Assets/UI/Title/TitleUISpriteAtlas.spriteatlasv2`에 패킹된 내재화 `Button_02_White_Bg.png` (9-slice, `#2C2521` 틴트)와 중앙 `Icon_Menu.png` (`48 x 46` px, `#D3CFCE` 틴트)를 사용해 Layer Lab `Button_Menu` 스타일로 구성합니다. |
| **메뉴 버튼 동작** | 클릭 시 `ITitleView.MenuButtonClicked`를 `TitlePresenter`에 전달하여 `IMenuWindowOpener` (`Title` 씬 범위 `WindowStack`에 푸시하는 `MenuWindowOpener`)를 통해 `MenuWindow`를 열고, 루트 레벨 `UiSfxHandler` (`UIDocument.rootVisualElement`) 및 `Title` 씬 범위 `SfxPlayer` (`Title.unity/SfxAudioSource`)를 통해 `Assets/Audio/Sfx/button_click.wav` (`DecompressOnLoad`, `PCM`, stereo, 원본 샘플레이트 유지, `preloadAudioData`)를 재생합니다. |
| **앱 버전 라벨** | `SafeAreaContainer` (`Screen.safeArea`) 내부 우하단 `Label` (`name="version-label"`)로 `v<Application.version>` (현재 `v0.1.0`)을 표시합니다. |
| **포인터 통과** | `SafeAreaContainer`, `menu-button-icon`, `version-label`은 `picking-mode="Ignore"`를 사용하여 `menu-button` 영역 탭은 메뉴 버튼으로, 그 외 모든 화면 탭은 시작하기 버튼으로 전달됩니다. |
| **배경음악 (BGM)** | 타이틀 화면 진입 시 `TitlePresenter.Enter()` (`ITitleView.PlayBgm()`)에서 `Title` 씬 범위 `BgmPlayer` (`Title.unity/BgmAudioSource`)로 `Assets/Audio/Bgm/bgm_title.ogg` (`Streaming`, `Vorbis`, stereo, 원본 샘플레이트 유지)를 루프 재생하고, `TitlePresenter.Dispose()` (`ITitleView.StopBgm()`)에서 정지합니다. |
| **버전 포맷팅** | 공백을 제거하고 단일 소문자 `v` 접두사로 정규화합니다(입력이 비어 있거나 `v`만 있으면 빈 문자열 반환). |

---

## 3. 확정 결정 및 보류 범위

* **전체 화면 투명 히트 영역**: 보이는 라벨 버튼이나 하단 중앙 히트 영역 대신 전체 화면이 시작하기 버튼으로 동작하도록 확정했습니다.
* **`v` 접두사 버전 표시**: 원본 `Application.version` (`0.1.0`) 대신 `v0.1.0` 형식을 확정했습니다.
* **표준 `ui:Button` 및 루트 레벨 UI SFX**: 커스텀 `SfxButton` 서브클래싱이나 UXML `AudioClip` 바인딩 대신 Unity 표준 `ui:Button`을 사용하기로 확정했습니다. `TitleView`와 `Title` 씬 범위 `WindowStack`의 `UIDocument.rootVisualElement`에 등록된 루트 레벨 `UiSfxHandler`가 trickle-down 단계의 `PointerCaptureEvent`에서 캡처된 버튼을 추적하여 확정된 `PointerUpEvent`(trickle-down)를 처리하고 `NavigationSubmitEvent`는 루트 trickle-down에서 무상태로 직접 처리하여 `ui-sfx-none` USS 제외 클래스가 없는 활성 버튼 클릭 시 `Title` 씬 범위 `SfxPlayer`로 `Assets/Audio/Sfx/button_click.wav`를 재생합니다(`start-button`은 전체 화면 투명 히트 영역이 무음이 되도록 제외 클래스를 적용합니다). ([implementation.md](../implementation.md))
* **타이틀 씬 범위 오디오 및 WindowStack**: `WindowStack`, `BgmAudioSource`, `SfxAudioSource`, `button_click.wav`, `bgm_title.ogg`는 `DontDestroyOnLoad` (`Starter`)가 아니라 `Assets/Addressables/Scenes/Title.unity`에 배치(`TitleSceneLoader`가 소유 및 해제)하여 씬 전환 시 모든 타이틀 리소스가 메모리에서 완전히 해제되도록 하며, 활성화된 `AudioListener`는 `Title.unity`의 `Main Camera`에 하나만 유지하고 `Boot.unity`의 `BootFallbackCamera`에는 두지 않습니다. ([architecture.md](../architecture.md))
* **보류된 전환 및 콘텐츠**: 시작하기 클릭 후 씬 전환, 닫기 외 메뉴 제어(`BGM`/`SFX`/`Language`), 타이틀 아트워크, 로컬라이징 문구는 보류되어 있으며, 최소 패키지 위생 원칙([implementation.md](../implementation.md))에 따라 `com.unity.localization`은 아직 설치하지 않습니다.
* **내재화된 `Button_Menu` 비주얼**: 벤더 불변성([resources.md](../resources.md))을 유지하기 위해 `Assets/Layer Lab/`를 직접 참조하지 않고 `Button_02_White_Bg.png`와 `Icon_Menu.png`를 `Assets/UI/Title/Sprites/`로 복사한 뒤 `TitleUISpriteAtlas.spriteatlasv2`에 패킹했습니다.
