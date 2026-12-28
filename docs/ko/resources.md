# 리소스 및 씬 전환 원칙

> **상태**: `com.unity.addressables`(`4.2.0`), `SpriteAtlasV2` 패킹(`Assets/UI/Boot/BootUISpriteAtlas.spriteatlasv2`, `Assets/UI/Title/TitleUISpriteAtlas.spriteatlasv2`, `Assets/UI/Menu/MenuUISpriteAtlas.spriteatlasv2`) 및 서드파티 에셋 내재화(`Assets/UI/Boot/Sprites/Loading_01_1.png`–`Loading_01_5.png`, `Assets/UI/Title/Sprites/Button_02_White_Bg.png`, `Assets/UI/Title/Sprites/Icon_Menu.png`, `Assets/UI/Menu/Sprites/*.png` [16종]; 벤더 패키지 미수정)가 활성화되어 있다. 내장 부트 씬: `Assets/Scenes/Boot.unity`. Addressables `Scenes` 그룹(`PackSeparately`): `Assets/Addressables/Scenes/Title.unity`(`Default Local Group` 비어 있음). 씬 외 Addressables 그룹 패키징(`Assets/Addressables/<Group>/`)은 **도입 시 확정 원칙 (Apply Upon Introduction)**으로 유지한다.

## 1. Addressables 및 핸들 수명주기

* **타입 지정 에셋 참조 전용**: Addressable 에셋과 씬은 타입 지정 `AssetReferenceT<T>` 또는 `AssetReferenceScene` 필드로만 참조하며, 하드코딩된 주소 문자열, Addressables 라벨 및 커스텀 `ResourceScope` 래퍼를 금지한다.
* **직접 핸들 소유**: 각 소유 로더 내부에서 `AsyncOperationHandle`을 직접 획득·해제하고, AssetBundle 수명 관리는 Unity Addressables 참조 카운팅에 위임한다.
* **자동 해제 API의 명시적 해제**: 기본으로 핸들을 자동 해제하는 Addressables API(`InitializeAsync`, `UnloadSceneAsync` 등)를 대기할 때는 `autoReleaseHandle: false`를 전달하고 상태 검증 후 명시적으로 해제한다.
* **일회성 데이터 해제**: 원시 데이터 에셋 핸들은 메모리에 파싱한 직후 즉시 해제한다.

---

## 2. 패키징 및 에셋 격리

* **폴더 정렬 그룹**: 씬 외 Addressable 에셋은 `Assets/Addressables/<Group>/` 아래에 배치해 그룹 폴더를 직접 등록하고 `Default Local Group`은 비워 둔다.
* **서드파티 내재화**: 가져온 서드파티 벤더 패키지는 원본 그대로 유지하고, 프로덕션에 사용하는 스프라이트·애니메이션·머티리얼만 소유 프로젝트 폴더(내장 Boot 또는 소유 Addressables 그룹 폴더)로 복제해 소유 `SpriteAtlas`로 패킹하며 벤더 데모 스크립트를 제거한다.
* **UI Toolkit `SpriteAtlas` 패킹**: UI용 `SpriteAtlas`(`SpriteAtlasV2`, `SpriteAtlasImporter` 기준)는 UI 쿼드 왜곡과 가장자리 번짐을 막기 위해 `includeInBuild = true`, `enableRotation = false`, `enableTightPacking = false`로 설정하고, 9-슬라이스 스프라이트 경계는 텍스처 크기보다 작게(`left + right < width`, `top + bottom < height`) 유지하며, 빌드 타임 `SpriteAtlas`로 패킹된 스프라이트에 대해서는 `PanelSettings` Dynamic Atlas 크기를 기본값으로 유지한다.

---

## 3. 씬 등록 및 전환

* **최소 내장 씬**: `EditorBuildSettings.asset`에는 부트 진입 씬(및 언로드·로드 메모리 피크 격리가 필요할 때의 브리지 씬)만 유지하고, 모든 기능 씬은 Addressables(`PackSeparately`)로 로드한다.
* **블라인드 커버**: 기존 씬 정리, 대상 씬 로드 및 로드 후 초기화가 완료될 때까지 전환 커버를 유지한 뒤 대상 씬을 노출하며, 활성 중에는 Safe Area로 제한된 우하단 프레임 애니메이션 로딩 인디케이터를 표시하고 치명적 오류 안내 시에는 이를 숨긴다.
