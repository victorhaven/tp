# 타이틀 화면 사양

## 1. 개요

`tp`를 실행하면 `Boot`(`Assets/Scenes/Boot.unity`)가 불투명 전환 커버 아래에서 Addressables를 초기화하고 `Title` 씬(`Assets/Addressables/Scenes/Title.unity`)을 로드한 뒤 모바일 세로(`9:16`) 레이아웃의 타이틀 화면을 표시한다.

---

## 2. 동작 및 컨트롤

| 요소 | 규칙 |
| :--- | :--- |
| **루트 뷰포트** | 모바일 세로 `9:16` 비율에 맞춰 스케일되는 어두운 단색 UI Toolkit 뷰포트(`Assets/UI/Title/TitleScreen.uxml`, `TitleScreen.uss`). |
| **시작하기 버튼** (Korean: "시작하기 버튼") | 모든 상호작용 상태에서 배경·테두리·텍스트가 보이지 않고 클릭 효과음에서 제외(`ui-sfx-none`)된 화면 전체 완전 투명 `ui:Button`(`start-button`). |
| **시작하기 버튼 동작** | `ITitleView.StartButtonClicked`를 `TitlePresenter`로 전달해 `IHomeSceneNavigator` 및 `SceneTransitioner`로 `Home` 씬(`Assets/Addressables/Scenes/Home.unity`)으로 단발 전환을 트리거하며(전환 중 중복 시작하기·메뉴 클릭 무시), `Home`을 노출하기 전에 `Title`과 해당 리소스를 언로드한다. |
| **메뉴 버튼** (Korean: "메뉴 버튼") | `SafeAreaContainer` 내부 우상단 `ui:Button`(`menu-button`)으로, 내재화된 `Assets/UI/Menu/Sprites/` 비주얼을 사용해 Layer Lab `Button_Menu` 스타일을 따르는 공용 `MenuButton` 템플릿(`Assets/UI/Menu/MenuButton.uxml`, `MenuButton.uss`)에서 인스턴스화된다. |
| **메뉴 버튼 동작** | `ITitleView.MenuButtonClicked`를 `TitlePresenter`로 전달해 `IMenuWindowOpener`(`WindowStack`)로 `MenuWindow`를 열며, `Title` 씬 스코프 `UiSfxHandler`와 `SfxPlayer`를 통해 기본 클릭 효과음을 재생한다. |
| **시작 안내 문구 레이블** | `SafeAreaContainer` 내부 하단 중앙(`version-label` 위)에 배치된 `Label`(`start-prompt-label`)로, `UI_Strings`(`Title.TouchToStart`)에 바인딩되고 선언형 `UIAnimationClip`(`Assets/UI/Title/StartPromptBlink.asset`) 및 USS 애니메이션 속성으로 계속 깜빡인다. |
| **앱 버전 레이블** | `SafeAreaContainer` 내부 우하단에 배치된 `Label`(`version-label`)로, 정규화된 `v<Application.version>`(예: `v0.1.0`; 공백이거나 `v` 단독이면 빈 문자열)을 표시한다. |
| **포인터 투과** | `SafeAreaContainer`, 하단 레이아웃 컨테이너, `start-prompt-label`, 장식용 메뉴 아이콘 및 `version-label`은 포인터 피킹을 무시해 `menu-button` 내부 탭은 메뉴 버튼으로, 그 외 영역의 탭은 `start-button`으로 전달된다. |
| **배경음악 (BGM)** | `Title` 씬 스코프 `BgmPlayer`를 통해 `TitlePresenter.Enter()` 시 타이틀 BGM을 반복 재생하고(영속 저장된 `GameSettings.IsBgmEnabled` 반영) `TitlePresenter.Dispose()` 시 중지한다. |

---

## 3. 확정 결정 및 보류 범위

* **화면 전체 투명 히트 영역**: 화면 전체가 시작하기 버튼으로 동작하도록 가시적 텍스트 버튼이나 하단 중앙 히트 존 대신 화면 전체 투명 버튼을 확정했다.
* **`v` 접두사 버전 표시**: 원본 `Application.version`(`0.1.0`) 대신 `v` 접두사(`v0.1.0`) 형식을 확정했다.
* **표준 `ui:Button` 및 루트 레벨 UI SFX**: 커스텀 `SfxButton` 서브클래스나 UXML `AudioClip` 바인딩 대신 `TitleView`와 `WindowStack` 양쪽에 표준 `ui:Button`과 루트 레벨 `UiSfxHandler`를 사용한다([implementation.md](../implementation.md)). `start-button`은 화면 전체 탭 영역이 무음이 되도록 SFX에서 제외한다.
* **`Title` 씬 스코프 오디오 및 `WindowStack`**: `WindowStack`, 오디오 소스 및 타이틀 오디오 클립은 `DontDestroyOnLoad`(`Starter`)가 아닌 `Title.unity`에 배치(`TitleSceneLoader`가 소유·해제)하여 씬 전환 시 타이틀 리소스가 완전히 언로드되게 하고, `Boot.unity`에는 두지 않은 채 `Title.unity`의 `Main Camera`에 단일 활성 `AudioListener`만 유지한다([architecture.md](../architecture.md)).
* **내재화된 벤더 비주얼**: 벤더 불변성을 유지하기 위해 `Assets/Layer Lab/`을 직접 참조하지 않고 `Button_Menu` 아트를 `Assets/UI/Menu/Sprites/`로 복제해 `MenuUISpriteAtlas`에 패킹하며(`Assets/UI/Menu/MenuButton.uxml`을 통해 `Title`과 `Home`에서 공유) 사용한다([resources.md](../resources.md)).
* **보류 콘텐츠**: 타이틀 아트워크는 보류되며, `Home`은 현재 공용 메뉴 버튼만 제공한다([home-screen.md](./home-screen.md)).
