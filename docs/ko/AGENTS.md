# 에이전트 부트스트랩 지침

## 1. 범위 및 프로젝트 기본 사항

* **범위 및 승인 규율**: 의견, 검토, 분석 또는 계획 수정을 요청받았을 때는 구현을 지시받기 전까지 코드나 Unity 에셋을 수정하지 않고 해당 범위 내에서만 응답한다.
* **프로젝트 기본 사항**: `tp` (`VictorHaven.TP.Client`), Unity 6 (`6000.7.0f1`), URP 2D, 모바일 세로(`9:16`), UI Toolkit(`UIElements`) 전용(uGUI 미사용), 몬스터 강화 컨셉, 장기 라이브 서비스.

## 2. 핵심 아키텍처 및 코딩 규칙 (상시 요약)

* **MVP 분리**: `Core`(순수 C#, `UnityEngine`/`UnityEditor`/`Debug` 참조 `0`건) ↔ `UnityWorld`(View, 어댑터, 컴포지션).
* **단방향 부트스트랩**: `Starter`(`DontDestroyOnLoad`는 `TransitionCover`, `BootFallbackCamera`로 엄격히 제한) → `Bootstrapper`(세션 상태 + `SceneTransitioner`) → `*SceneLoader`(씬 스코프 `WindowStack`, 오디오 플레이어, UI SFX 핸들러, Presenter, View 조립 및 해제).
* **DI 및 스타일**: 수동 DI, 기본 순수 C#(Inspector 참조·수명주기가 필요한 경우만 `MonoBehaviour`), fail-fast 전제조건 및 필수 `[SerializeField]`/UXML 조회, 추측성 `UnityWorld` 인터페이스 금지, 최상위 타입명과 파일명 1:1 일치.
* **비동기 및 위생**: `Task`(`Core`) / `Awaitable`(`UnityWorld`) 사용; `StartCoroutine`, `Task.Run`, `TODO` 주석 및 `What`/`How` 주석 금지(최후 수단 영어 `Why` 주석만 허용).
* **UI 및 벤더 격리**: 표준 UI Toolkit 컨트롤(`ui:Button`, `ui:Toggle`) 사용, 핵심 UI를 `Screen.safeArea` 내로 제한, 벤더 루트(`Assets/Layer Lab/`, `Assets/Plugins/`)를 엄격히 불변으로 유지하며 사용 스프라이트를 소유 `Assets/UI/<Feature>/Sprites/` + `SpriteAtlasV2`로 내재화한다.

## 3. 도구 및 컨텍스트 효율성

* **Unity CLI 전용**: 모든 Unity 에디터 작업에는 `unity` CLI(`unity recompile`, `unity test`, `unity cmd`, `unity status`)를 사용하며, Unity MCP는 사용하지 않는다.
* **검색 제외**: 광범위 검색 및 스캔에서 `VictorHaven.TP.Client/Assets/Layer Lab/`(15,600개 이상의 벤더 파일)을 제외한다.
* **세션 위생**: 기능 단위를 완료하거나 Game View 스크린샷 캡처가 누적된 뒤에는 이미지와 이전 로그가 매 턴 재전송되지 않도록 `/compact` 또는 새 세션을 권장한다.

## 4. 온디맨드 문서 라우팅

매 작업마다 `README.md`나 무관한 `docs/*.md`를 미리 읽지 않는다. 관련 영문 기본 문서만 읽는다:

| 필요 항목 | 기본 문서 |
| :--- | :--- |
| 기능 동작, 컨트롤, 확정 결정 | 관련 `docs/specs/<topic>.md` (사양·스크립트 탐색 시에만 [README.md](./README.md) 확인) |
| MVP 경계, 부트스트랩, `WindowStack`, 영속성 | [docs/architecture.md](./architecture.md) |
| 상세 C# / DI / `Id` / UI Toolkit / 비동기 / 로깅 | [docs/implementation.md](./implementation.md) |
| Addressables, `SpriteAtlasV2`, 내재화, 씬 전환 | [docs/resources.md](./resources.md) |
| 외부 `GameData` 테이블(도입 시) | [docs/game-data.md](./game-data.md) |
| Unity 6 Localization(`com.unity.localization`) 및 런타임 언어 전환 | [docs/localization.md](./localization.md) |
| 검증 기준 및 수렴 런북 | [docs/verification.md](./verification.md), [.agents/skills/verify-convergence/SKILL.md](../../.agents/skills/verify-convergence/SKILL.md) |
| 문서 작성 및 요청 기반 한국어 동기화 규칙 | [docs/ai-principles.md](./ai-principles.md) |
| Git 커밋 메시지(한국어 Conventional Commits) | [docs/commit-convention.md](./commit-convention.md) |

## 5. 문서화 정책 (영문 단일 원본)

* 대화 중 결정이나 구현 변경이 사양, 규칙 또는 도입 시스템 상태에 영향을 줄 때는 영문 기본 문서(`AGENTS.md`, `README.md`, `docs/**`)**만** 갱신한다.
* `docs/specs/**`는 동작 계약, UX 의도, 확정 결정(`Why`), 보류 범위에 집중하며 소스·에셋에서 읽을 수 있는 픽셀 크기, HEX 색상, 에셋 목록, 임포트 설정, 내부 이벤트 메커니즘을 미러링하지 않는다.
* **컨텍스트 수집을 위해 `docs/ko/**`를 절대 읽지 않으며**, 사용자가 한국어 번역 동기화를 명시적으로 요청하지 않는 한 `docs/ko/**`를 갱신하지 않는다.

## 6. 검증 및 인도

구현 또는 리팩터링 작업을 완료하기 전에 적용 가능한 결정론적 게이트를 실행한다:

* `unity recompile --project-path VictorHaven.TP.Client --strict --format json`
* `unity test VictorHaven.TP.Client --mode EditMode --format json -o /tmp/tp-editmode.xml` (또는 에디터가 열려 있을 때 `unity cmd test run --mode editor`)
* `unity test VictorHaven.TP.Client --mode PlayMode --format json -o /tmp/tp-playmode.xml` (또는 `unity cmd test run --mode playmode --async-tests true`: 내부 반복과 국소 변경에는 대상 `--filter` 사용, 공용 인프라 변경이나 커밋 전 마일스톤에는 감사 후 전체 스위트 1회 실행 — [docs/verification.md](./verification.md) 참조)
* `python3 scripts/verify-hygiene.py` (명시적 `docs/ko/**` 동기화 시에만 `--check-ko-parity` 추가)

[.agents/skills/verify-convergence/SKILL.md](../../.agents/skills/verify-convergence/SKILL.md) 및 [docs/verification.md](./verification.md)를 따라 미해소 위반 `0`건에 도달한 뒤, 지시자에게 코드 리뷰를 요구하지 않고 관측 가능한 결과와 Unity 에디터 확인 포인트 중심으로 간결하게 완료를 보고한다.
