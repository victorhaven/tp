# 프로젝트 아키텍처

> **상태 메모**: 어셈블리 정의(`Core`, `Core.Tests`, `UnityWorld`, `UnityWorld.Tests`, `UnityWorld.PlayModeTests`), 단방향 부트스트랩(`Starter`, `Bootstrapper`, `TitleSceneLoader`, `HomeSceneLoader`), 통합 기기 설정 영속성(`Core.Settings`의 `GameSettings`·`IGameSettingsRepository`, `UnityWorld.Settings`의 `JsonGameSettingsRepository`) 및 씬 범위 오디오·모달 서비스(`UnityWorld.Audio` 하위 `BgmPlayer` 및 `SfxPlayer`, `UnityWorld.UI` 하위 `UiSfxHandler` 및 `WindowStack`, `Assets/UI/WindowStack/`, 각 `*SceneLoader` 소유)가 `VictorHaven.TP.Client/Assets/Scripts/` 아래에서 활성화되어 있습니다. 게임플레이 세이브 데이터 영속성 및 마이그레이션은 **도입 시 확정 원칙 (Apply Upon Introduction)** 상태를 유지합니다.

## 1. 개요

`tp`는 두 개의 격리된 어셈블리 **`Core`**와 **`UnityWorld`**로 분리된 **MVP (Model-View-Presenter) 아키텍처**를 사용합니다.

* **`Core`**: 도메인 데이터, 게임 규칙, 서버 이식 가능 로직을 소유하는 순수 C# 어셈블리(`UnityEngine` 참조 금지).
* **`UnityWorld`**: `Core`를 참조하며 엔진 어댑터, View, UI Toolkit 바인딩, 오디오, 영속성 I/O, 컴포지션을 소유하는 UnityEngine 어셈블리.

---

## 2. MVP 및 영역 매핑

| MVP 구성 요소 | 영역 | 환경 | 역할 및 접근 규칙 |
| :--- | :--- | :--- | :--- |
| **Model** | `Core` | 순수 C# (`UnityEngine` 금지) | 도메인 상태, 계산 및 진행 규칙 소유 |
| **Presenter** | `Core` | 순수 C# (`UnityEngine` 금지) | 도메인 유스케이스를 조율하고 View 인터페이스를 통해서만 View에 접근 |
| **View 인터페이스** | `Core` | 순수 C# (`UnityEngine` 금지) | `Core`와 `UnityWorld` 간 엔진 비의존 계약 정의 |
| **View** | `UnityWorld` | `UnityEngine` | View 인터페이스를 구현하고 Unity 렌더링, UI, 입력, 오디오 실행 |

---

## 3. 계층 경계 규칙

* **서버 이식 가능 도메인 코어**: 게임 진행, 강화 수식, 비용, 검증 규칙을 Unity 의존성 없이 `Core` 내부에 엄격히 유지하여 향후 라이브 서버에 테스트 가능하고 이식 가능하게 유지합니다.
* **엔진 비의존 도메인 식별자**: `Core`와 외부 게임 데이터를 추상 도메인 및 시각 식별자로 제한하고, 구체적인 Unity 에셋(`Prefab`, `Sprite`, `AudioClip`)은 `UnityWorld` 내부에서만 해석합니다.
* **도메인 비의존 View 계약**: View 인터페이스에는 범용 UI 기본 타입과 시각 값만 노출하고(이벤트 왕복용 불투명 `Id` 토큰만 허용), 도메인 모델이나 암묵적 컬렉션 인덱스 가정을 누출하지 않습니다.
* **사실 보고형 View 이벤트**: View 이벤트는 `Core`의 비즈니스 의도를 단정하지 않고 구체적인 UI 상호작용 또는 수명주기 사실(예: `EnhanceButtonClicked`, `Destroyed`)을 기준으로 명명합니다.
* **증분 View 변경**: 증분 상태 변경 시 전체 목록을 다시 구성하거나 요소를 재생성하지 않고 개별 항목 또는 속성 업데이트 메서드를 View 인터페이스에 노출합니다.
* **View 소유 오디오 재생**: `AudioClip` 에셋 바인딩과 `SfxPlayer` 또는 `BgmPlayer` 재생 트리거는 `UnityWorld` View 및 루트 레벨 UI 핸들러 내부에서만 수행하고, `Core`는 사용자 설정(`GameSettings`)만 관리합니다.
* **단일 윈도우 스택 및 모달 격리**: 모달 스택 관리와 단일 공용 단색 딤/터치 차단 배경(텍스처 이미지 없음)은 `WindowStack` 내부에서만 관리하며, 열린 창이 하나 이상일 때 활성화하고 남은 창이 없을 때 비활성화합니다. 개별 창은 딤 배경, 직접 동료 창 참조, 도메인 콜백을 소유하지 않으며 전용 윈도우 오프너를 통해 동료 창이나 자식 창을 엽니다.

---

## 4. 단방향 부트스트랩 및 컴포지션

* **단계별 컴포지션 루트**: `Starter`는 전환에 필수적인 영속 컴포넌트(`TransitionCover`, `BootFallbackCamera`)만 유지하고 `Bootstrapper`를 실행하며, `Bootstrapper`는 최소한의 세션 수준 상태와 `SceneTransitioner`를 연결하고, 각 `*SceneLoader`는 모든 씬 범위 서비스(`WindowStack`, 오디오 플레이어, UI SFX 핸들러, `Core` Presenter, `View` 그래프)를 조립하고 해제합니다(`SceneLoader`는 `IDisposable`을 구현해 `SceneTransitioner`가 씬 언로드 및 미사용 에셋 정리 전에 나가는 컴포지션 루트를 동기 해제하며, `OnDestroy`는 멱등 폴백으로 동작합니다).
* **최소 `DontDestroyOnLoad` 및 완전한 씬 리소스 격리**: `DontDestroyOnLoad`는 씬 전환 간 반드시 유지되어야 하는 오브젝트(`TransitionCover`, `BootFallbackCamera`, 부트스트랩/전환 오케스트레이션)로 엄격히 제한합니다. 씬 수준 UI 스택, `AudioSource`, `AudioClip`, 기능 에셋은 절대로 두지 않아 씬 전환 시 언로드되는 이전 씬의 모든 리소스가 메모리에서 완전히 해제되고 다음 씬이 필요한 리소스만 로드하도록 합니다.
* **로더 vs. 씬 프레젠테이션**: 씬 프레젠테이션 동작(씬 진입, 씬 BGM 시작)은 `*SceneLoader`가 아닌 씬 Presenter와 View 내부에 둡니다.
* **소프트 리부트 금지**: 전체 세션 `Reboot()` 사이클 없이 세션 부트스트랩을 엄격히 단방향으로 유지합니다. 런타임 언어 변경은 공식 Unity Localization([localization.md](./localization.md))을 통해 실시간으로 적용합니다.

---

## 5. 장기 라이브 서비스 영속성

* **리포지토리 추상화**: `Core`에서 플레이어 세이브 데이터는 리포지토리 인터페이스를 통해서만 접근하여 도메인 로직 변경 없이 로컬 저장소를 클라우드나 서버 동기화로 확장할 수 있게 합니다.
* **스키마 버전 관리 및 마이그레이션**: 모든 영속 사용자 데이터 루트에 명시적 `schemaVersion` 필드를 포함하고, 라이브 업데이트로 세이브 스키마가 진화할 때마다 결정론적 정방향 마이그레이션 단계를 제공합니다.
* **원자적 저장 쓰기**: 로컬 세이브 파일은 임시 파일에 쓴 뒤 대상 파일을 원자적으로 교체하는 방식으로 저장하여 쓰기 도중 충돌이나 전원 손실로 기존 플레이어 진행 상황이 손상되지 않도록 합니다.
