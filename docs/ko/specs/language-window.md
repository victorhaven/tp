# 언어 창 사양

## 1. 개요

`LanguageWindow`(`Assets/UI/Language/LanguageWindow.uxml`, `LanguageWindow.uss`)는 `MenuWindow`와 동일한 외부 모달 프레임 및 상단 걸침 타이틀 배너를 사용하면서 언어 옵션 카드는 Layer Lab의 `Settings_Language.prefab` 구성을 따른 `Title` 씬 전용 다크 테마 언어 선택 모달을 제공한다. MVP 런타임 배선(`ILanguageWindowView`, `LanguageWindowPresenter`, `ILanguageWindowOpener`, `LanguageWindowView`, `LanguageWindowOpener`, `ILanguageSwitcher`, `LocalizationLanguageSwitcher`)을 통해 실시간 `en`/`ko` 로캘 전환, 활성 체크 표시 동기화 및 재시작 간 선택 유지를 지원한다. 딤/터치 차단 배경은 `LanguageWindow`에서 의도적으로 제외되며 `WindowStack`이 소유한다([architecture.md](../architecture.md)).

---

## 2. 레이아웃 및 컨트롤 계약

| 요소 | 규칙 |
| :--- | :--- |
| **루트 오버레이** | 패널, 타이틀 배너, 닫기 버튼 바깥의 탭이 `WindowStack`의 공용 배경에 도달하도록 `picking-mode="Ignore"`가 설정된 전체 뷰포트 `VisualElement`(`language-window-root`). |
| **Safe Area 컨테이너** | `SafeAreaContainer`(`safe-area`, `picking-mode="Ignore"`)가 모달을 `Screen.safeArea` 중앙에 배치한다. |
| **창 패널 및 배너** | `MenuWindow` 외부 프레임과 일치하는 중앙 다크 모달 패널(`language-window-panel`, 피킹 차단)과 상단 걸침 타이틀 배너(`language-window-title`, 피킹 차단; `language-window-title-label`은 `UnityEngine.Localization.LocalizedString`으로 `UI_Strings` / `Language.Title`(`Language` / `언어`)에 바인딩). |
| **언어 옵션 그리드** | 패널 내부의 2열 컨테이너(`language-option-grid`, `picking-mode="Ignore"`)에 이미지-텍스트 레이블(`English`, `한국어`)을 표시하는 표준 `ui:Button` 옵션(`language-english-button`, `language-korean-button`)을 배치한다. |
| **선택 시각 상태** | 런타임 C# 스타일 덮어쓰기나 UXML 내 정적 선택 기본값 없이 USS 상태 클래스(`language-option-button--selected`)로 활성 옵션을 강조하고 우측 정렬 체크 표시를 노출한다. |
| **닫기 버튼** | 패널 하단 중앙에 닫기 아이콘을 표시하는 `ui:Button`(`close-button`). |

---

## 3. 확정 결정 및 보류 범위

* **창 열기, 전환 및 닫기 런타임 동작**: `Title` 전용이며(`Home`은 `MenuWindow`에서 언어 행을 숨기고 `LanguageWindowOpener`를 호스팅하지 않음), `Title`의 `MenuWindow`에서 `language-button`을 누르면 `WindowStack` 최상단에 단일 `LanguageWindow` 인스턴스가 열린다(열려 있는 동안 중복 열기 무시). `WindowStack`은 단일 공용 단색 딤 배경을 `LanguageWindow` 바로 뒤에 배치하고 이전 포커스를 해제해 뒤의 `MenuWindow` 컨트롤이 터치되지 않게 한다. 딤 배경 탭은 `LanguageWindow`를 닫지 않고 하단 입력만 차단한다. `LanguageWindow`를 열면 `language-option-button--selected`(강조 및 체크 표시)가 활성 로캘에 맞춰 동기화된다. `language-english-button` 또는 `language-korean-button`을 누르면 `LocalizationSettings.SelectedLocale`이 즉시 전환되고, 체크 표시가 클릭한 옵션으로 이동하며, 선택한 언어 코드가 `GameSettings`에 영속 저장되고, 현지화 바인딩(`MenuWindow`의 `language-button` 레이블 및 활성 폰트 포함)이 실시간 갱신되며 `LanguageWindow`는 열린 상태를 유지한다. `close-button`을 누르면 `WindowStack`의 `UiSfxHandler`를 통해 클릭 효과음을 재생하고(SFX 활성 시) `LanguageWindow`를 닫아 딤 배경을 `MenuWindow` 뒤로 되돌린다. `TitleSceneLoader` 해제 시 씬 언로드 전에 `LanguageWindowOpener`를 해제하고 `WindowStack.CloseAll()`을 호출한다.
* **첫 실행 및 저장된 시작 언어 우선순위**: 첫 실행(`GameSettings.LanguageCode` 미설정) 시 `SystemLocaleSelector`로 기기 언어를 따르며 지원하지 않는 언어면 영어(`en`)로 폴백한다. 플레이어가 언어를 한 번 선택하면(현재 활성 언어를 확인 선택한 경우 포함) 이후 실행 시 부트스트랩 중 로컬라이제이션 테이블을 프리로드하기 전에 저장된 언어를 직접 복원하며, 저장된 코드가 더 이상 유효하지 않으면 경고를 로깅하고 시작 셀렉터 체인으로 폴백한다.
* **공용 외부 모달 프레임**: `LanguageWindow`가 `MenuWindow` 및 딤 배경 위에서 시각적으로 통일되고 안정감 있게 보이도록 프레임 없는 `Settings_Language.prefab` 구성 대신 `MenuWindow`의 외부 모달 패널 프레임과 상단 걸침 타이틀 배너를 채택한다.
* **초기 언어 2종만 배치**: 현재는 `English`와 `한국어`만 배치하며, 다국어 지원이 확장될 때까지 `Settings_Language.prefab`에 있는 나머지 8개 언어는 제외/숨김 처리한다.
* **공용 단색 딤 배경**: `LanguageWindow`는 자체 딤 배경을 소유하지 않으며, `WindowStack`이 최상단 열린 창 바로 뒤에서 단일 공용 단색 터치 차단 배경을 관리한다([architecture.md](../architecture.md)).
* **표준 컨트롤 및 USS 상태 스타일링**: 커스텀 C# 버튼 서브클래스 대신 표준 `ui:Button` 컨트롤([implementation.md](../implementation.md))과 `.language-option-button--selected` 하위 선택자를 사용한다.
* **내재화된 벤더 스프라이트**: 사용 스프라이트는 새 `.meta`/GUID와 함께 `Assets/UI/Language/Sprites/`로 복제하고 UI Toolkit 안전 9-슬라이스 경계(`left + right < width`, `top + bottom < height`)로 `LanguageUISpriteAtlas`에 패킹한다([resources.md](../resources.md)).
* **보류 범위**: Android Back 키 처리는 보류한다.
