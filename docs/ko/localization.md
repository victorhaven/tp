# 로컬라이제이션 원칙

> **상태**: `com.unity.localization`(`2.0.0`) 클래식 `UnityEngine.Localization` 워크플로 및 Addressables 연동이 활성화되어 있다(Unity 6.7의 신규 내장 `Unity.Localization` 모듈은 에디터 `UUM-168829` 및 런타임 `AddressablesAssetEntry.Deliver` 잘못된 핸들 결함이 발생하므로 미사용). 활성 설정: `Assets/Settings/LocalizationSettings.asset`(`ProjectLocale`: `en`, `Assets/Addressables/Localization/Locales/` 하위 `Locales`: `English (en)` 및 `Korean (ko)` [`FallbackLocale` → `en`], `StartupLocaleSelectors`: `SystemLocaleSelector` → `SpecificLocaleSelector("en")`, `InitializeSynchronously`: `false`, `PreloadBehavior`: `NoPreloading` — `LocalizationLanguageSwitcher.InitializeAsync` 중 활성 로캘 `UI_Strings`를 사전 로드하고 `UI_Assets`는 `PreloadAssetTableMetadata.NoPreload` + 온디맨드 Addressables 로드를 사용해 빠른 언어 전환 시 `InitializationOperation` 프리로드 경합을 방지한다). `LocalizationLanguageSwitcher`를 통한 `Bootstrapper` 시작 우선순위: 영속 저장된 `GameSettings.LanguageCode` → `SystemLocaleSelector` → `SpecificLocaleSelector("en")`. `Assets/Addressables/Localization/` 하위 활성 컬렉션: `UI_Strings`(`StringTableCollection`; 플레이어에게 노출되는 모든 레이블은 `TitleScreen.uxml`, `MenuWindow.uxml`, `LanguageWindow.uxml`에서 `UnityEngine.Localization.LocalizedString`으로 바인딩되며, `Boot.FatalError`는 `Bootstrapper.HandleFatalError`에서 초기화 전 영문 폴백과 함께 해석한다) 및 `UI_Assets`(`AssetTableCollection`; `PrimaryFont`: `en` → `NotoSans-Regular SDF`, `ko` → `NotoSansKR-Regular SDF`, `BlindCover.uxml`, `TitleScreen.uxml`, `WindowStack.uxml`에 내장 `UnityEngine.Localization.LocalizedTextCoreFontAsset`으로 바인딩; 초기화 전 치명적 오류 발생 시 `Boot`는 Unity 기본 폰트로 폴백한다). `LanguageWindow` 실시간 전환, 체크 표시 동기화 및 영속 저장(`GameSettings` `schemaVersion = 2`)이 활성화되어 있다. Unity가 내장 `Unity.Localization` 파이프라인을 안정화하면 `com.unity.localization`은 공식 Upgrade Wizard 마이그레이션 경로를 제공한다.

## 1. 공식 Unity 6 Localization 표준

* **패키지 표준**: Addressables 및 UI Toolkit 네이티브 데이터 바인딩과 통합된 Unity 6 공식 **`com.unity.localization`** 패키지를 사용한다.
* **자체 우회 구현 금지**: 언어 전환을 위해 자체 `Text.csv` 로더, 커스텀 USS 클래스 기반 로컬라이저 스크립트, 수동 Dynamic `FontAsset` 번들 교체 또는 전체 세션 소프트 재부팅(`Reboot()`)을 구현하지 않는다([architecture.md](./architecture.md)).

---

## 2. 런타임 및 작성 규칙

* **실시간 언어 전환**: 게임 세션을 재시작하지 않고 런타임에 활성 로캘을 즉시 전환한다.
* **표시 텍스트 하드코딩 금지**: 플레이어에게 노출되는 모든 UI Toolkit 레이블, 플레이스홀더 및 메시지는 Localization 문자열 테이블 항목에 바인딩하며, 변수 보간과 복수형 처리는 Smart Strings를 사용한다.
* **언어별 폰트 및 에셋**: 로캘별 폰트와 현지화 시각 에셋은 공식 Localization 에셋 테이블로 관리해 활성 로캘 리소스만 로드한다.
