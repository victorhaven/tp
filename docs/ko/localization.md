# 로컬라이제이션 원칙

> **상태**: **도입 시 확정 원칙 (Apply Upon Introduction)**. 현재 `VictorHaven.TP.Client`에 `com.unity.localization`이 아직 설치되지 않았으며, 도입 시 이 문서를 현행 테이블명과 로캘 설정으로 갱신한다.

## 1. 공식 Unity 6 Localization 표준

* **패키지 표준**: Addressables 및 UI Toolkit 네이티브 데이터 바인딩과 통합된 Unity 6 공식 **`com.unity.localization`** 패키지를 사용한다.
* **자체 우회 구현 금지**: 언어 전환을 위해 자체 `Text.csv` 로더, 커스텀 USS 클래스 기반 로컬라이저 스크립트, 수동 Dynamic `FontAsset` 번들 교체 또는 전체 세션 소프트 재부팅(`Reboot()`)을 구현하지 않는다([architecture.md](./architecture.md)).

---

## 2. 런타임 및 작성 규칙

* **실시간 언어 전환**: 게임 세션을 재시작하지 않고 런타임에 활성 로캘을 즉시 전환한다.
* **표시 텍스트 하드코딩 금지**: 플레이어에게 노출되는 모든 UI Toolkit 레이블, 플레이스홀더 및 메시지는 Localization 문자열 테이블 항목에 바인딩하며, 변수 보간과 복수형 처리는 Smart Strings를 사용한다.
* **언어별 폰트 및 에셋**: 로캘별 폰트와 현지화 시각 에셋은 공식 Localization 에셋 테이블로 관리해 활성 로캘 리소스만 로드한다.
