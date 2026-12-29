# 메뉴 창 사양

## 1. 개요

`MenuWindow`(`Assets/UI/Menu/MenuWindow.uxml`, `MenuWindow.uss`)는 Layer Lab의 `Settings.prefab`을 본뜬 다크 테마 모달 레이아웃과 MVP 런타임 배선(`IMenuWindowView`, `MenuWindowPresenter`, `IMenuWindowOpener`, `MenuWindowView`, `MenuWindowOpener`)을 제공해 BGM/SFX 오디오 토글(기기 영속 저장), 씬 맥락에 따른 세 번째 행(`Title`: `LanguageWindow`를 여는 언어 선택 버튼; `Home`: `ITitleSceneNavigator`로 `Title`에 복귀하는 `Button_02_Dark` 스타일 타이틀로 이동 버튼) 및 창 닫기를 지원한다. 딤/터치 차단 배경은 `MenuWindow`에서 의도적으로 제외되며 씬 스코프 `WindowStack`이 소유한다([architecture.md](../architecture.md)).

---

## 2. 레이아웃 및 컨트롤 계약

| 요소 | 규칙 |
| :--- | :--- |
| **루트 오버레이** | 패널, 타이틀 배너, 닫기 버튼 바깥의 탭이 `WindowStack`의 공용 배경에 도달하도록 `picking-mode="Ignore"`가 설정된 전체 뷰포트 `VisualElement`(`menu-window-root`). |
| **Safe Area 컨테이너** | `SafeAreaContainer`(`safe-area`, `picking-mode="Ignore"`)가 모달을 `Screen.safeArea` 중앙에 배치한다. |
| **창 패널 및 배너** | 중앙 다크 모달 패널(`menu-window-panel`, 피킹 차단)과 상단 걸침 타이틀 배너(`menu-window-title-label`은 `UnityEngine.Localization.LocalizedString`으로 `UI_Strings` / `Menu.Title`(`Menu` / `메뉴`)에 바인딩). |
| **BGM / SFX 토글 행** | 음악/사운드 아이콘, 다국어 행 레이블(`Menu.Bgm`, `Menu.Sfx`), `GameSettings`와 무음 동기화되는 표준 `ui:Toggle` 컨트롤(`bgm-toggle`, `sfx-toggle`, 영속 기본값 `true`)로 구성되며, `ON`/`OFF` 레이블은 `Common.On` / `Common.Off`에 바인딩되고 순수 USS `:checked` 선택자로만 스타일링된다. |
| **언어 행 (`Title` 전용)** | 지구본 아이콘, 다국어 `"Language"` 행 레이블(`Menu.Language`), `language-button-label`이 `UnityEngine.Localization.LocalizedString`으로 `UI_Strings` / `Language.CurrentName`(`English` 또는 `한국어`)에 바인딩되는 표준 `ui:Button`(`language-button`). `Home`에서는 루트 상태 클래스로 숨긴다. |
| **타이틀로 이동 행 (`Home` 전용)** | Layer Lab `Button_02_Dark` 스타일이 적용되고 레이블(`go-to-title-button-label`)이 `UnityEngine.Localization.LocalizedString`으로 `UI_Strings` / `Menu.GoToTitle`(`Go to Title` / `타이틀로 이동`)에 바인딩되는 중앙 표준 `ui:Button`(`go-to-title-button`). `Title`에서는 루트 상태 클래스로 숨긴다. 탭하면 `WindowStack`의 `UiSfxHandler`를 통해 기본 클릭 효과음을 재생하고 `ITitleSceneNavigator` 및 `SceneTransitioner`로 `Title` 씬(`Assets/Addressables/Scenes/Title.unity`)으로 단발 전환을 트리거하며(전환 중 중복 타이틀로 이동 및 닫기 클릭 무시), `Title`을 노출하기 전에 `Home`과 해당 리소스를 언로드한다. |
| **닫기 버튼** | 패널 하단 중앙에 닫기 아이콘을 표시하는 `ui:Button`(`close-button`). |

---

## 3. 확정 결정 및 보류 범위

* **공용 단색 딤 배경**: `MenuWindow`는 자체 딤 배경을 소유하지 않으며, 씬 스코프 `WindowStack`(`Assets/UI/WindowStack/`, `Title` 및 `Home` 각 씬에 배치)이 열린 창이 하나 이상일 때 최상단 열린 창 바로 뒤에 단일 공용 단색 터치 차단 배경을 렌더링하고 남은 창이 없으면 숨긴다([architecture.md](../architecture.md)).
* **기기 설정 영속성 (`GameSettings`)**: `MenuWindow`를 열면 `GameSettings`(`Bootstrapper` 시작 시 `game-settings.json`에서 원자적 쓰기와 `schemaVersion = 2`로 로드되는 통합 기기 설정 저장소; `schemaVersion = 1` 페이로드는 언어 미설정으로 깔끔하게 정방향 마이그레이션하며, 부재·손상 시 `true/true/null` 기본값 사용)로부터 `bgm-toggle`과 `sfx-toggle`을 무음 동기화한다. BGM 토글은 대기 중인 클립을 잃지 않고 활성 BGM을 즉시 중지·재개한다. SFX 토글은 활성 SFX를 즉시 중지하고 이후 재생을 차단해 SFX를 끌 때는 무음, 켤 때는 클릭 효과음이 재생되게 한다. 오디오 및 언어 변경은 서로 덮어쓰지 않고 즉시 영속 저장되며 앱 재시작 후에도 유지된다.
* **`Title` 전용 언어 선택**: `LanguageWindow`와 `MenuWindow`의 언어 행은 `Title` 전용이다. `Home`에서는 `MenuWindow`가 언어 행을 숨기고 대신 `Button_02_Dark` 스타일의 타이틀로 이동 버튼을 표시한다.
* **창 열기·닫기 런타임 범위**: 씬의 `menu-button`(`Title` 또는 `Home`)을 누르면 단일 `MenuWindow` 인스턴스가 열린다(열려 있는 동안 중복 열기 무시). `Title`에서 `language-button`을 누르면 `ILanguageWindowOpener`를 통해 `MenuWindow` 위에 단일 `LanguageWindow` 인스턴스가 열리고, `WindowStack`은 공용 딤 배경을 `LanguageWindow` 바로 뒤로 옮기며 이전 포커스를 해제해 하단 컨트롤이 터치되지 않게 한다([language-window.md](./language-window.md)). 딤 배경 탭은 최상단 창을 닫지 않고 하단 입력만 차단한다. `close-button`을 누르면 `WindowStack`의 `UiSfxHandler`를 통해 클릭 효과음을 재생하고(SFX 활성 시) `MenuWindow`를 닫는다. 소유 `*SceneLoader` 해제 시 씬 언로드 전에 열려 있던 창들을 닫고 `WindowStack.CloseAll()`을 호출한다.
* **제외된 `Settings.prefab` 항목**: Haptic, Support, Rate, Sign In, Account Delete, UID, Version, Privacy 및 Terms of Service 요소는 의도적으로 제거한다.
* **표준 컨트롤 및 순수 USS 스위치**: 커스텀 C# 컨트롤이나 런타임 체크 표시 덮어쓰기 없이 표준 `ui:Toggle`과 `ui:Button`([implementation.md](../implementation.md))을 사용하고 토글 시각 상태는 USS `:checked` 선택자로만 제어한다.
* **내재화된 벤더 스프라이트**: 사용 스프라이트는 새 `.meta`/GUID와 함께 `Assets/UI/Menu/Sprites/`로 복제하고 UI Toolkit 안전 9-슬라이스 경계(`left + right < width`, `top + bottom < height`)로 `MenuUISpriteAtlas`에 패킹한다([resources.md](../resources.md)).
* **보류 범위**: Android Back 키 처리는 보류한다.
