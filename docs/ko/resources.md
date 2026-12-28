# 리소스 및 씬 전환 원칙

> **상태**: `com.unity.addressables`(`4.2.0`)가 설치되어 있다. 내장 부트 씬: `Assets/Scenes/Boot.unity`. Addressables `Scenes` 그룹(`PackSeparately`): `Assets/Addressables/Scenes/Title.unity`(`Default Local Group` 비어 있음). 서드파티 내재화 및 `SpriteAtlas` 규칙은 **도입 시 확정 원칙 (Apply Upon Introduction)**으로 유지한다.

## 1. Addressables 및 핸들 수명주기

* **타입 지정 에셋 참조 전용**: Addressable 에셋과 씬은 타입 지정 `AssetReferenceT<T>` 또는 `AssetReferenceScene` 필드로만 참조하며, 하드코딩된 주소 문자열, Addressables 라벨 및 커스텀 `ResourceScope` 래퍼를 금지한다.
* **직접 핸들 소유**: 각 소유 로더 내부에서 `AsyncOperationHandle`을 직접 획득·해제하고, AssetBundle 수명 관리는 Unity Addressables 참조 카운팅에 위임한다.
* **자동 해제 API의 명시적 해제**: 기본으로 핸들을 자동 해제하는 Addressables API(`InitializeAsync`, `UnloadSceneAsync` 등)를 대기할 때는 `autoReleaseHandle: false`를 전달하고 상태 검증 후 명시적으로 해제한다.
* **일회성 데이터 해제**: 원시 데이터 에셋 핸들은 메모리에 파싱한 직후 즉시 해제한다.

---

## 2. 패키징 및 에셋 격리

* **폴더 정렬 그룹**: 씬 외 Addressable 에셋은 `Assets/Addressables/<Group>/` 아래에 배치해 그룹 폴더를 직접 등록하고 `Default Local Group`은 비워 둔다.
* **서드파티 내재화**: 가져온 서드파티 벤더 패키지는 원본 그대로 유지하고, 프로덕션에 사용하는 스프라이트·애니메이션·머티리얼만 소유 Addressables 그룹 폴더로 복제해 그룹 소유 `SpriteAtlas`로 패킹하며 벤더 데모 스크립트를 제거한다.

---

## 3. 씬 등록 및 전환

* **최소 내장 씬**: `EditorBuildSettings.asset`에는 부트 진입 씬(및 언로드·로드 메모리 피크 격리가 필요할 때의 브리지 씬)만 유지하고, 모든 기능 씬은 Addressables(`PackSeparately`)로 로드한다.
* **블라인드 커버**: 기존 씬 정리, 대상 씬 로드 및 로드 후 초기화가 완료될 때까지 전환 커버를 유지한 뒤 대상 씬을 노출한다.
