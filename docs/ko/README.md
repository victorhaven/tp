# tp

## 1. AI 컨텍스트 지침

* **선택적 읽기**: 아래 **문서 색인**에서 현재 지시에 관련된 문서만 읽는다. 컨텍스트 수집을 위해 `docs/ko/**`를 절대 읽지 않는다.
* **문서 및 결정 동기화**: 문서를 생성·수정·삭제하거나 대화 중 확정된 결정을 기록하기 전에 항상 [docs/ai-principles.md](./ai-principles.md)를 먼저 읽고 현행 사양 및 1:1 한국어 번역 워크플로를 따른다.
* **현행 기능 사양 (`docs/specs/**`)**: 기능을 계획하거나 구현하기 전에 2.2절에 등재된 관련 사양 문서를 반드시 모두 읽고, 사양 문서가 추가·삭제될 때마다 2.2절을 동기화한다.
* **프로젝트 스크립트 (`scripts/**`)**: 일회성 점검 코드를 작성하기 전에 2.3절을 확인하고, 스크립트가 추가·삭제될 때마다 2.3절을 동기화하며, 인자를 받는 스크립트에는 `--help`를 제공한다.

---

## 2. 문서 색인

### 2.1 개발 지침

| 문서 | 범위 및 읽는 시점 |
| :--- | :--- |
| [docs/overview.md](./overview.md) | **프로젝트 개요 및 사양**: 대상 플랫폼, 세로 화면 방향, 장기 라이브 서비스 목표, 몬스터 강화 컨셉, Unity 6 / URP 구성, 2D 그래픽, UI Toolkit 표준 또는 다국어 지원 범위를 확인할 때 읽는다. |
| [docs/ai-principles.md](./ai-principles.md) | **AI 주도 개발 및 문서화 원칙**: 공식 표준 기준으로 트레이드오프를 평가하거나, 대화 중 확정된 결정을 기록하고, 작업 변경 사항을 문서에 동기화하거나, `docs/ko/**` 1:1 번역을 검증할 때 읽는다. |
| [docs/architecture.md](./architecture.md) | **프로젝트 아키텍처**: MVP(`Core` ↔ `UnityWorld`) 설계·구현, 계층 경계·오디오·창 규칙 확인, 단방향 부트스트랩 조립 또는 장기 서비스 세이브 저장·마이그레이션 구현 시 읽는다. |
| [docs/implementation.md](./implementation.md) | **구현 가이드라인**: C# 코드 작성·리팩터링, 수동 DI 연결, `Id` 구조체 사용, UI Toolkit 컨트롤·SFX·모바일 세로 UX 작성, 비동기/이벤트 수명주기 관리, 핫 패스 할당 최적화 또는 `ILogger` 로깅 시 읽는다. |
| [docs/resources.md](./resources.md) | **리소스 및 씬 전환 원칙**: Addressables 도입·운용, 타입 지정 에셋 참조, 핸들 수명주기, 그룹 패키징, 서드파티 에셋 내재화 또는 씬 전환 구현 시 읽는다. |
| [docs/game-data.md](./game-data.md) | **게임 데이터 원칙**: 외부 `GameData` 테이블 및 정적 정합성 검증을 도입·작성·검증할 때 읽는다. |
| [docs/localization.md](./localization.md) | **로컬라이제이션 원칙**: Unity 6 Localization(`com.unity.localization`), UI Toolkit 바인딩, 언어별 폰트/에셋 또는 런타임 언어 전환을 도입·구성할 때 읽는다. |
| [docs/verification.md](./verification.md) | **검증 및 품질 기준**: EditMode TDD / PlayMode 통합 테스트 작성·실행, 런타임 화면·콘솔 확인, 자기 문서화 및 명명 품질 점검 또는 완료 기준 확인 시 읽는다. |
| [docs/commit-convention.md](./commit-convention.md) | **커밋 메시지 규약**: Git 커밋을 생성하거나 커밋 메시지를 제안할 때 읽는다. |

### 2.2 현행 기능 사양

| 사양 문서 | 범위 및 읽는 시점 |
| :--- | :--- |
| [docs/specs/title-screen.md](./specs/title-screen.md) | **타이틀 화면 사양**: Boot→Title 진입 흐름, 화면 전체 투명 시작하기 버튼, 우상단 메뉴 버튼, 메뉴 버튼 클릭 효과음, Safe Area 배치, 우하단 앱 버전 표시 또는 타이틀 BGM 재생을 변경할 때 읽는다. |
| [docs/specs/menu-window.md](./specs/menu-window.md) | **메뉴 창 사양**: 시각 전용 `MenuWindow` 레이아웃, 타이틀 배너, BGM/SFX 토글, 언어 버튼, 닫기 버튼 또는 `MenuUISpriteAtlas` 스프라이트를 변경할 때 읽는다. |

### 2.3 프로젝트 스크립트

| 스크립트 | 범위 및 사용법 |
| :--- | :--- |
| [scripts/verify-hygiene.py](../../scripts/verify-hygiene.py) | **저장소 위생 게이트**: `python3 scripts/verify-hygiene.py`를 실행(통과 시 종료 코드 `0`)해 `git diff HEAD --check`, LF/EOF 개행, Unity `.meta`/GUID 짝·고유성, 벤더 무변경, 금지 C# 패턴, `docs/**` ↔ `docs/ko/**` 구조 패리티 및 `README.md` 링크를 검증한다. |
