# 프로젝트 아키텍처

> **상태 안내**: 어셈블리 정의(`Core`, `UnityWorld`), 단방향 부트스트랩(`Starter`, `Bootstrapper`, `TitleSceneLoader`), 세션 범위 BGM 재생(`UnityWorld.Audio`의 `BgmPlayer`) 및 루트 레벨 UI SFX 재생(`UnityWorld.Audio`의 `SfxPlayer`, `UnityWorld.UI`의 `UiSfxHandler`)은 `VictorHaven.TP.Client/Assets/Scripts/`에서 활성 상태다. `WindowStack`과 장기 라이브 서비스 세이브 영속화는 **도입 시 확정 원칙 (Apply Upon Introduction)**으로 유지한다.

## 1. 개요

`tp`는 **MVP (Model-View-Presenter) 아키텍처**를 사용하며 코드베이스를 두 개의 격리된 어셈블리인 **`Core`**와 **`UnityWorld`**로 분리한다.

* **`Core`**: 순수 C# 어셈블리(`UnityEngine` 참조 금지)로 도메인 데이터, 게임 규칙 및 서버 이식 가능한 로직을 소유한다.
* **`UnityWorld`**: `Core`를 참조하는 UnityEngine 어셈블리로 엔진 어댑터, View, UI Toolkit 바인딩, 오디오, 저장소 I/O 및 의존성 조립을 소유한다.

---

## 2. MVP 및 영역 매핑

| MVP 구성 요소 | 영역 | 실행 환경 | 역할 및 접근 규칙 |
| :--- | :--- | :--- | :--- |
| **Model** | `Core` | 순수 C# (`UnityEngine` 금지) | 도메인 상태, 계산 및 성장 규칙 소유 |
| **Presenter** | `Core` | 순수 C# (`UnityEngine` 금지) | 도메인 유스케이스를 조율하며 View 인터페이스를 통해서만 View에 접근 |
| **View 인터페이스** | `Core` | 순수 C# (`UnityEngine` 금지) | `Core`와 `UnityWorld` 사이의 엔진 독립적 계약 정의 |
| **View** | `UnityWorld` | `UnityEngine` | View 인터페이스를 구현하고 Unity 렌더링, UI, 입력, 오디오를 실행 |

---

## 3. 계층 경계 규칙

* **서버 이식 가능한 도메인 코어**: 게임 진행, 강화 수학, 비용 및 검증 규칙을 Unity 의존성 없이 `Core` 내부에 엄격히 유지해 테스트 가능성과 향후 라이브 서버 이식성을 확보한다.
* **엔진 독립적 도메인 식별자**: `Core`와 외부 게임 데이터는 추상 도메인·비주얼 식별자만 사용하며, 구체 Unity 에셋(`Prefab`, `Sprite`, `AudioClip`) 해석은 전적으로 `UnityWorld` 내부에서만 수행한다.
* **도메인 독립적 View 계약**: View 인터페이스에는 범용 UI 기본 타입과 시각 값만 노출하고(이벤트 왕복용 불투명 `Id` 토큰만 허용), 도메인 모델이나 암묵적 컬렉션 인덱스 가정을 노출하지 않는다.
* **사실 보고형 View 이벤트**: View 이벤트는 `Core`의 비즈니스 의도를 전제하지 않고 실제 발생한 UI 상호작용이나 수명주기 사실(예: `EnhanceButtonClicked`, `Destroyed`)로 명명한다.
* **증분 View 갱신**: 부분 상태 변경 시 전체 리스트를 재구성하거나 요소를 다시 생성하지 않고 개별 항목·속성을 갱신하는 세분화된 메서드를 View 인터페이스에 제공한다.
* **View 소유 오디오 재생**: `AudioClip` 바인딩과 `SfxPlayer`/`BgmPlayer` 재생은 전적으로 `UnityWorld` View와 루트 레벨 UI 핸들러에서만 수행하며, `Core`는 유저 오디오 설정 상태만 관리한다.
* **단일 창 스택 및 모달 격리**: 모달 적층과 단일 공용 단색 딤·터치 차단 배경(텍스처 이미지 미사용)은 전적으로 `WindowStack`에서만 관리해 열린 창이 하나 이상일 때 활성화하고 없으면 비활성화하며, 개별 창은 딤 배경, 동급 창 직접 참조, 도메인 콜백을 소유하지 않고 전용 창 오프너를 통해 동급·하위 창을 연다.

---

## 4. 단방향 부트스트랩 및 조립

* **단계별 Composition Root**: `Starter`는 영구 루트 초기화와 `Bootstrapper` 기동만 담당하고, `Bootstrapper`는 세션 범위 서비스를 조립하며, 각 `*SceneLoader`는 씬 범위 `Core`·`View` 객체 그래프를 조립한다.
* **로더 vs 씬 표현 책임**: 씬 진입 연출이나 씬 BGM 시작 같은 표현 동작은 `*SceneLoader`가 아니라 씬 Presenter와 View 내부에 둔다.
* **소프트 재부팅 금지**: 세션 부트스트랩은 전체 세션 `Reboot()` 순환 없는 단방향 구조로 유지하며, 런타임 언어 전환은 공식 Unity Localization으로 즉시 반영한다([localization.md](./localization.md)).

---

## 5. 장기 라이브 서비스 영속성

* **저장소 추상화**: `Core`에서 플레이어 세이브 데이터는 반드시 저장소 인터페이스를 통해서만 접근해, 도메인 로직 변경 없이 로컬 저장을 클라우드·서버 동기화로 확장할 수 있게 한다.
* **스키마 버전 및 마이그레이션**: 모든 영속 유저 데이터 루트에 명시적 `schemaVersion` 필드를 포함하고, 라이브 업데이트로 세이브 스키마가 변경될 때마다 결정론적 전방 마이그레이션 단계를 제공한다.
* **원자적 세이브 쓰기**: 로컬 세이브 파일은 임시 파일에 먼저 쓴 뒤 대상 파일을 원자적으로 교체해, 쓰기 도중 크래시나 전원 차단으로 기존 플레이어 진행 데이터가 손상되지 않게 보장한다.
