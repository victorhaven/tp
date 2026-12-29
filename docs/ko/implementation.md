# 구현 가이드라인

## 1. 핵심 원칙

* **SOLID 원칙**: [architecture.md](./architecture.md)를 구현할 때 모든 클래스, 인터페이스, 모듈을 SOLID 원칙에 맞춰 설계하고 구현합니다.

---

## 2. 수동 의존성 주입 (DI)

* **수동 연결**: 외부 DI 컨테이너, 서비스 로케이터, 전역 싱글톤 없이 컴포지션 루트와 팩토리에서 의존성을 수동으로 연결합니다.
* **기본 순수 C#**: Inspector 직렬화 참조나 Unity 수명주기 콜백에 `MonoBehaviour`가 필요한 경우를 제외하고 `UnityWorld` 클래스는 생성자 주입을 사용하는 순수 C# 클래스로 구현합니다.
* **명시적 생성자 전제조건**: 필수 생성자 협력 객체는 `?? throw new ArgumentNullException(nameof(...))`로 검사하고, 폴백 협력 객체 생성을 숨기는 선택적 `= null` 매개변수를 금지합니다.
* **필수 속성 전제조건**: 필수 `MonoBehaviour` 협력 객체는 사용 전 `{ private get; set; }` 자동 속성으로 주입하고 null 조건(`?.`) 마스킹 없이 non-null 전제조건으로 취급합니다.
* **Fail-Fast 직렬화 및 UXML 참조**: 필수 `[SerializeField]` 참조와 필수 UXML 요소는 조용한 `if (_field != null)` 가드 없이 직접 접근합니다(누락 시 즉시 실패).
* **추측성 인터페이스 금지**: 인터페이스는 `Core`→`UnityWorld` 의존성 역전이나 실제 다중 구현이 있는 경우에만 정의하며, `UnityWorld` 내부의 단일 구현 래퍼를 생략합니다.
* **자체 완결 헬퍼**: 협력 객체나 서비스 의존성을 생성하거나 전파하지 않는 데이터 객체 및 내부 헬퍼는 직접 `new` 인스턴스화를 허용합니다.

---

## 3. 식별자 (`Id` 값 타입)

* **해시 캐싱 문자열 식별자**: 도메인 키, 논리 키, 에셋 키, 런타임 엔티티 UID(`NewUnique()`)는 사전 계산된 결정론적 32비트 해시와 원본 `string` 값을 함께 보관하는 `readonly struct Id : IEquatable<Id>`로 표현합니다.
* **동등성 및 가독성**: `GetHashCode()`에서 캐싱된 해시를 반환하고, `StringComparison.Ordinal`로 원본 문자열을 비교하기 전에 해시 불일치 시 빠르게 실패하며, 가독성과 라이브 진단을 위해 직렬화 경계(세이브 파일, 외부 테이블, Inspector)에는 원본 문자열을 유지합니다.
* **불필요한 충돌 거부 가드 금지**: `Id.Equals`가 정확한 문자열 동등성을 검증하므로 테이블이나 카탈로그에 수동 해시 충돌 거부 보일러플레이트를 추가하지 않습니다.

---

## 4. 코딩 및 자기 문서화 원칙

* **공식 표준 및 분석기 강제**: 공식 Microsoft C# 코딩 규칙, .NET Framework Design Guidelines, `VictorHaven.TP.Client/.editorconfig`를 준수합니다.
* **자기 문서화 코드**: 숨겨진 부작용 없이 명확한 이름, 단일 책임의 작은 메서드, 명시적 타입, 명명된 인수를 통해 의도, 도메인 어휘, 전체 관찰 가능 동작을 표현합니다.
* **일관된 도메인 어휘**: 맥락 없는 약어 없이 코드베이스 전반에서 도메인 개념당 하나의 일관된 용어를 사용하며, 모든 최상위 타입 이름을 파일 이름과 1:1로 일치시킵니다.
* **통합 C# 어셈블리 배치 (.NET 표준)**: `Assets/Scripts/`를 단일 C# 어셈블리 루트로 취급하고(각 `.asmdef` 이름 및 `rootNamespace`와 일치하는 `<AssemblyName>/`), 프로덕션·에디터·테스트 어셈블리 전반에서 각 어셈블리의 네임스페이스 계층을 내부 하위 폴더와 1:1로 미러링합니다. 엔진 제약이 필요한 경우에만 Unity 관례를 적용합니다.
* **예상 실패 vs. 상위 불변식**: 예상되는 조회나 검증 실패에는 예외를 던지지 않고 `bool`(`Try*`)이나 전용 결과 타입을 반환하며, 검증된 상위 저장소가 이미 보장하는 불변식을 재검증하지 않습니다.
* **데이터 모델 분리**: 영속 데이터 및 외부 데이터 레코드에는 UI 정렬이나 프레젠테이션 정책을 포함하지 않습니다.

### 4.1 최후 수단 주석 정책

* **최후 수단 및 언어 규칙**: 기본적으로 주석을 생략하며, 리팩토링만으로 표현할 수 없는 비자명한 제약(설계 이유 `Why`, 비자명한 함정이나 실행 순서 제약 경고, 모호한 외부/Unity API 설명, 정규식/포맷 설명, 법적 고지)에 한해 간결한 **영어** 주석을 허용합니다.
* **금지된 주석**: `What`/`How` 반복 설명, 주석 처리된 코드, `TODO` 플레이스홀더, 내부 타입의 보일러플레이트 `///` XML 문서 주석은 작성하지 않습니다.

---

## 5. UI Toolkit, 오디오 및 모바일 세로 UX

* **표준 컨트롤 및 루트 레벨 UI SFX**: 커스텀 컨트롤별 SFX 서브클래스 대신 표준 UI Toolkit 컨트롤(`ui:Button`, `ui:Toggle`)로 상호작용 UXML 버튼, 토글, 탭 영역을 작성합니다. UXML에 `AudioClip`을 직접 바인딩하지 않고 `UIDocument.rootVisualElement`의 trickle-down 단계에서 `PointerCaptureEvent`를 처리해 캡처된 버튼을 추적하고 확정된 `PointerUpEvent`(`Button.clicked` 실행 전 trickle-down)에서 기본 사운드를 재생하며, `NavigationSubmitEvent`는 `UIDocument.rootVisualElement`의 trickle-down 단계에서 직접 처리하고, `Toggle` 컨트롤은 bubble-up `ChangeEvent<bool>`을 처리해(UI 클릭 SFX가 `SfxPlayer`를 평가하기 전에 토글 핸들러가 `GameSettings`를 갱신하도록) USS 클래스 또는 사운드 키 오버라이드를 적용합니다. 캡처된 `PointerUpEvent`는 버튼으로 직접 디스패치되고 창을 닫거나 분리하는 버튼은 이후 `ClickEvent`를 억제하기 때문입니다.
* **무음 프로그래밍 동기화**: 초기화와 상태 동기화가 사용자 콜백이나 SFX를 트리거하지 않도록 `SetValueWithoutNotify`를 통해 상태 기반 UI 컨트롤을 프로그래밍 방식으로 갱신합니다.
* **모바일 세로 Safe Area**: 노치, 둥근 모서리, 홈 인디케이터가 컨트롤을 잘라내거나 가리지 않도록 상호작용 HUD와 핵심 콘텐츠를 `Screen.safeArea` 내로 제한합니다.
* **모바일 터치 영역 및 뒤로 가기 내비게이션**: 한 손 세로 플레이에 적합하도록 상호작용 터치 영역을 넉넉히 구성하고, Android Back 입력을 활성 `WindowStack` 또는 씬 핸들러로 일관되게 라우팅합니다.
* **네이티브 선언형 UI 애니메이션**: 커스텀 C# 프레임 스테핑 타이머나 `Update()` 루프 대신 Unity 6 UI Toolkit 선언형 애니메이션(`UIAnimationClip` + USS 애니메이션 속성, 기본적으로 unscaled 패널 시간에서 실행)을 우선합니다.
* **루트 상태 기반 View 격리**: 장식용이거나 상태 의존적인 자식 UI 표시 여부와 애니메이션 상태는 View C# 코드에서 자식 요소를 조회하거나 토글하지 않고 루트 USS 상태 클래스(예: `--hidden`, `--error`)와 하위 선택자로 제어합니다.

---

## 6. 비동기, 성능 및 로깅

* **비동기 반환 타입**: `Core` 비동기 계약에는 `System.Threading.Tasks.Task`, `UnityWorld` 전용 비동기 메서드에는 Unity 6 `Awaitable`을 사용하며, Unity 코루틴과 `Task.Run`은 금지합니다.
* **취소 및 정리**: 비동기 호출 전반에 `CancellationToken`(`Application.exitCancellationToken`, `MonoBehaviour.destroyCancellationToken`, 또는 스코프 소유 `CancellationTokenSource`)을 전파하고 종료 시 교차 수명 이벤트 핸들러 구독을 해제합니다.
* **최상위 `async void` 경계**: `async void`는 동기 수명주기 또는 이벤트 진입점으로만 제한하고, `OperationCanceledException`은 무시하며 처리되지 않은 예외는 `ILogger.LogFatal`로 전달합니다.
* **할당 없는 핫 패스**: 프레임당/틱당 힙 할당(LINQ, 클로저, 박싱, 반복 문자열 할당)을 피하고 사전 할당된 버퍼를 재사용하며 반복 생성되는 `GameObject`, `VisualElement`, VFX 인스턴스를 풀링합니다.
* **로깅 (`ILogger`)**: `Core`에서는 `UnityEngine.Debug` 대신 `Core.Logging.ILogger`를 주입합니다. 복구 가능한 폴백에는 `LogWarning`을, 복구 불가능한 실패에는 안전한 사용자 복구/오류 안내와 함께 `LogFatal`을 사용합니다.
* **최소 패키지 위생**: 선택적 패키지나 서드파티 Unity 패키지는 실제 기능에 적극적으로 필요할 때만 설치합니다.
