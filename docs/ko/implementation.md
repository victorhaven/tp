# 구현 가이드라인

## 1. 핵심 원칙

* **SOLID 원칙**: [architecture.md](./architecture.md)를 구현할 때 모든 클래스, 인터페이스 및 모듈을 SOLID 원칙에 맞게 설계·구현한다.

---

## 2. 수동 의존성 주입 (DI)

* **수동 연결**: 외부 DI 컨테이너, 서비스 로케이터 또는 전역 싱글톤 없이 Composition Root와 팩토리에서 수동으로 의존성을 연결한다.
* **기본 순수 C# 구현**: Inspector 직렬화 참조나 Unity 수명주기 콜백이 필요한 경우가 아니면 `UnityWorld` 클래스도 생성자 주입을 사용하는 순수 C# 클래스로 구현한다.
* **명시적 생성자 사전 조건**: 필수 생성자 협력 객체는 `?? throw new ArgumentNullException(nameof(...))`로 검사하며, 대체 협력 객체 생성을 숨기는 선택적 `= null` 기본 매개변수를 금지한다.
* **필수 프로퍼티 사전 조건**: `MonoBehaviour`의 필수 협력 객체는 사용 전 `{ private get; set; }` 자동 프로퍼티로 주입하고, null 조건부(`?.`)로 누락을 감추지 않고 비-null 사전 조건으로 다룬다.
* **Fail-Fast 직렬화 및 UXML 참조**: 필수 `[SerializeField]` 참조와 필수 UXML 요소는 침묵성 `if (_field != null)` 방어 없이 직접 접근해 누락 시 즉시 실패시킨다.
* **추측성 인터페이스 금지**: 인터페이스는 `Core`→`UnityWorld` 의존성 역전 또는 실제 다중 구현이 있을 때만 정의하며, `UnityWorld` 내부의 단일 구현 래퍼 인터페이스는 생략한다.
* **자급자족 헬퍼**: 협력 객체나 서비스 의존성을 생성·전파하지 않는 데이터 객체와 내부 헬퍼에는 직접 `new` 인스턴스화를 허용한다.

---

## 3. 식별자 (`Id` 값 타입)

* **사전 해시 캐싱 문자열 식별자**: 도메인 키, 논리 키, 에셋 키 및 런타임 엔티티 UID(`NewUnique()`)는 사전 계산된 결정론적 32비트 해시와 원본 `string` 값을 함께 보관하는 `readonly struct Id : IEquatable<Id>`로 표현한다.
* **동등성 및 가독성**: `GetHashCode()`는 캐시된 해시를 반환하고, `Equals()`는 해시 불일치 시 즉시 실패한 뒤 `StringComparison.Ordinal`로 원본 문자열을 비교하며, 가독성과 라이브 진단을 위해 직렬화 경계(세이브 파일, 외부 테이블, Inspector)에서는 원본 문자열을 유지한다.
* **중복 해시 충돌 거부 가드 금지**: `Id.Equals`가 정확한 문자열 동등성을 검증하므로 테이블이나 카탈로그에 수동 해시 충돌 거부 보일러플레이트를 추가하지 않는다.

---

## 4. 코딩 및 자기 문서화 원칙

* **공식 표준 및 분석기 강제**: 공식 Microsoft C# 코딩 규약, .NET Framework 디자인 가이드라인 및 `VictorHaven.TP.Client/.editorconfig`를 따른다.
* **자기 문서화 코드**: 명확한 명명, 작은 단일 책임 메서드, 명시적 타입 및 명명된 인수를 통해 숨은 부수효과 없이 의도, 도메인 어휘 및 전체 관측 동작을 코드 자체로 표현한다.
* **일관된 도메인 어휘**: 도메인 개념당 하나의 일관된 용어만 사용하고 문맥 없는 중간 축약을 피하며, 모든 최상위 타입명을 파일명과 1:1로 일치시킨다.
* **예상된 실패 vs 상위 불변식**: 예상되는 조회·검증 실패는 예외를 던지지 않고 `bool`(`Try*`)이나 전용 결과 타입으로 반환하며, 이미 검증된 상위 저장소가 보장하는 불변식을 중복 검증하지 않는다.
* **데이터 모델 분리**: 영속 데이터 및 외부 데이터 레코드에는 UI 정렬이나 표현 정책을 섞지 않는다.

### 4.1 최후 수단 주석 정책

* **최후 수단 및 언어 규칙**: 기본적으로 주석을 작성하지 않으며, 리팩터링으로 표현할 수 없는 비자명한 제약(설계 의도 `Why`, 비자명한 함정·실행 순서 제약 경고, 수정 불가한 외부/Unity API 명확화, 정규식·포맷 설명, 법적 고지)에 한해 간결한 **영문** 주석만 허용한다.
* **금지 주석**: `What`/`How` 반복 설명, 주석 처리된 코드, `TODO` 플레이스홀더, 내부 타입의 형식적 `///` XML 문서 주석은 작성하지 않는다.

---

## 5. UI Toolkit, 오디오 및 모바일 세로 UX

* **표준 컨트롤 및 루트 레벨 UI SFX**: 상호작용 가능한 UXML 버튼, 토글, 탭 영역은 컨트롤별 SFX 서브클래스 대신 표준 UI Toolkit 컨트롤(`ui:Button`, `ui:Toggle`)로 작성한다. UI SFX 도입 시에는 UXML에 `AudioClip`을 직접 바인딩하지 않고 `UIDocument.rootVisualElement`에서 `ClickEvent`나 내비게이션 이벤트를 받아 기본 효과음을 재생하며, 예외는 USS 클래스나 사운드 키로 분기한다.
* **무음 프로그래밍 UI 동기화**: 상태가 있는 UI 컨트롤을 코드로 갱신할 때는 초기화·동기화가 사용자 콜백이나 SFX를 유발하지 않도록 `SetValueWithoutNotify`를 사용한다.
* **모바일 세로 Safe Area**: 노치, 둥근 모서리 및 홈 인디케이터가 조작 요소나 핵심 콘텐츠를 가리지 않도록 `Screen.safeArea` 내부에 배치한다.
* **모바일 터치 영역 및 뒤로가기 탐색**: 한 손 세로 조작에 충분한 터치 영역을 확보하고, Android 뒤로가기(Back) 입력을 활성 `WindowStack` 또는 씬 핸들러로 일관되게 라우팅한다.
* **내장 선언형 UI 애니메이션**: UI 프레임 애니메이션 및 전환 연출은 커스텀 C# 프레임 타이머나 `Update()` 루프 대신 Unity 6 UI Toolkit 선언형 애니메이션(`UIAnimationClip` + USS 애니메이션 속성, 기본 unscaled 패널 시간 사용)을 우선한다.
* **루트 상태 기반 뷰 격리**: 장식용 또는 상태 종속 하위 UI의 표시·애니메이션 제어는 View C# 코드에서 하위 요소를 직접 조회·토글하지 않고 루트 USS 상태 클래스(예: `--hidden`, `--error`)와 하위 선택자로 제어한다.

---

## 6. 비동기, 성능 및 로깅

* **비동기 반환 타입**: `Core` 비동기 계약에는 `System.Threading.Tasks.Task`, `UnityWorld` 전용 비동기 메서드에는 Unity 6 `Awaitable`을 사용하며, Unity 코루틴과 `Task.Run`을 금지한다.
* **취소 전파 및 구독 정리**: 비동기 호출 전반에 `CancellationToken`(`Application.exitCancellationToken`, `MonoBehaviour.destroyCancellationToken` 또는 스코프 소유 `CancellationTokenSource`)을 전파하고, 수명이 다른 이벤트 구독은 해제 시점에 정리한다.
* **최상위 `async void` 경계**: `async void`는 동기 수명주기·이벤트 진입점에만 제한하고, `OperationCanceledException`은 무시하며 미처리 예외는 `ILogger.LogFatal`로 전달한다.
* **무할당 핫 패스**: 매 프레임·매 틱 반복 루프에서 힙 할당(LINQ, 클로저, 박싱, 반복 문자열 할당)을 피하고, 사전 할당 버퍼를 재사용하며 반복 생성되는 `GameObject`·`VisualElement`·VFX는 풀링한다.
* **로깅 (`ILogger`)**: `Core`에서 `UnityEngine.Debug` 대신 `Core.Logging.ILogger`를 주입하며, 복구 가능한 폴백에는 `LogWarning`, 복구 불가 장애에는 `LogFatal`과 함께 침묵성 깨진 화면 대신 안전한 사용자 복구·안내를 제공한다.
* **최소 패키지 위생**: 선택적 패키지나 서드파티 Unity 패키지는 실제 라이브 기능에 필요할 때만 설치한다.
