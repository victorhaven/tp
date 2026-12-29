# 홈 화면 사양

## 1. 개요

타이틀의 시작하기 버튼을 선택하면 `Home` 씬(`Assets/Addressables/Scenes/Home.unity`)으로 전환되며, 모바일 세로(`9:16`) 레이아웃의 투명 UI Toolkit 오버레이(`Assets/UI/Home/HomeScreen.uxml`, `HomeScreen.uss`) 위에 `Title`과 동일한 우상단 메뉴 버튼이 표시된다.

---

## 2. 동작 및 컨트롤

| 요소 | 규칙 |
| :--- | :--- |
| **루트 뷰포트** | 카메라 배경과 향후 씬 콘텐츠가 보이고 상호작용할 수 있도록 `picking-mode="Ignore"`가 설정된 전체 뷰포트 투명 `VisualElement`(`home-root`). |
| **Safe Area 컨테이너** | `SafeAreaContainer`(`safe-area`, `picking-mode="Ignore"`)가 메뉴 버튼을 `Screen.safeArea` 내로 제한한다. |
| **메뉴 버튼** (Korean: "메뉴 버튼") | `SafeAreaContainer` 내부의 공용 `MenuButton` 템플릿(`Assets/UI/Menu/MenuButton.uxml`, `MenuButton.uss`)에서 인스턴스화된 우상단 `ui:Button`(`menu-button`)으로, 시각 및 위치가 `Title`과 동일하다. |
| **메뉴 버튼 동작** | `IHomeView.MenuButtonClicked`를 `HomePresenter`로 전달해 `IMenuWindowOpener`(`WindowStack`)로 `MenuWindow`를 열며, 언어 행을 숨기고 대신 `Button_02_Dark` 스타일의 타이틀로 이동 버튼을 표시한다(`ITitleSceneNavigator` / `TitleSceneNavigator`로 `Title` 복귀). 이때 `Home` 씬 스코프 `UiSfxHandler`와 `SfxPlayer`를 통해 기본 클릭 효과음을 재생한다(영속 저장된 `GameSettings.IsSfxEnabled` 반영). |

---

## 3. 확정 결정 및 보류 범위

* **공용 메뉴 버튼 템플릿 및 아틀라스**: `Title`과 `Home` 모두 `Assets/UI/Menu/Sprites/`와 `MenuUISpriteAtlas`를 사용하는 `Assets/UI/Menu/MenuButton.uxml`을 인스턴스화하여 스프라이트나 아틀라스를 중복하지 않고 버튼 외관, Safe Area 배치 및 스프라이트 에셋을 한곳에 정의한다([resources.md](../resources.md)).
* **`Home` 씬 스코프 `WindowStack`, 내비게이션 및 SFX (`LanguageWindow` 미포함)**: `WindowStack`, `SfxAudioSource` 및 버튼 클릭 효과음은 `DontDestroyOnLoad`(`Starter`)가 아닌 `Home.unity`에 배치(`HomeSceneLoader`가 소유·해제)하여 씬 리소스를 격리하고 퇴장 시 완전히 언로드한다([architecture.md](../architecture.md)). `LanguageWindow`는 `Title` 전용이므로([language-window.md](./language-window.md)) `HomeSceneLoader`는 `LanguageWindowOpener`를 제외하고 직렬화된 `Title` `AssetReferenceScene`과 함께 `TitleSceneNavigator`(`ITitleSceneNavigator`)를 연결하며, 언어 행 대신 타이틀로 이동 버튼이 포함된 `MenuWindow`를 연다([menu-window.md](./menu-window.md)).
* **보류 콘텐츠**: `Home` BGM과 게임플레이 UI는 보류되며, Home BGM이 도입될 때까지 `Home.unity`는 `BgmAudioSource`와 `BgmPlayer`를 제외한다.
