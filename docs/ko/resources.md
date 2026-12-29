# 리소스 및 씬 전환 원칙

> **상태**: `com.unity.addressables`(`4.2.0`), `SpriteAtlasV2` 패킹(`Assets/UI/Boot/BootUISpriteAtlas.spriteatlasv2`, `Assets/UI/Menu/MenuUISpriteAtlas.spriteatlasv2`, `Assets/UI/Language/LanguageUISpriteAtlas.spriteatlasv2`) 및 서드파티 에셋 내재화(`Assets/UI/Boot/Sprites/Loading_01_1.png`–`Loading_01_5.png`, `Assets/UI/Menu/Sprites/*.png` [공용 `Icon_Menu.png`, `Button_02_White_Bg.png`, `Button_02_White_Light.png`, `Button_02_White_HighLight.png` 포함 19종], `Assets/UI/Language/Sprites/*.png` [12종]; 벤더 패키지 미수정)가 활성화되어 있다. 내장 부트 씬: `Assets/Scenes/Boot.unity`. Addressables `Scenes` 그룹(`PackSeparately`): `Assets/Addressables/Scenes/Title.unity`, `Assets/Addressables/Scenes/Home.unity`(`Default Local Group` 비어 있음). 씬 간 공용 UI/SFX 에셋(`Assets/UI/Menu/`, `Assets/UI/WindowStack/`, `Assets/Audio/Sfx/button_click.wav`)은 현재 경로에 유지하며, 패키징된 번들 빌드와 번들 중복 최적화를 도입할 때 `Assets/Addressables/` 하위 전용 공용 Addressables 그룹으로 승격하는 것은 **도입 시 확정 원칙 (Apply Upon Introduction)**으로 유지한다. Localization Addressables 컬렉션(`Assets/Addressables/Localization/Locales/`, `UI_Strings/`, `UI_Assets/`) 및 로캘 격리 Dynamic SDF 폰트(`Assets/Addressables/Localization/Fonts/en/NotoSans-Regular SDF.asset`, `ko/NotoSansKR-Regular SDF.asset`)는 `Assets/Settings/LocalizationAddressableGroupRules.asset`(`Localization-Locales`, `Localization-Assets-Shared`, `Localization-String-Tables-English (en)`, `Localization-String-Tables-Korean (ko)`, `Localization-Asset-Tables-English (en)`, `Localization-Asset-Tables-Korean (ko)`, `Localization-Assets-English (en)`, `Localization-Assets-Korean (ko)`)을 사용한다.

## 1. Addressables 및 핸들 수명주기

* **타입 지정 에셋 참조 전용**: Addressable 에셋과 씬은 타입 지정 `AssetReferenceT<T>` 또는 `AssetReferenceScene` 필드로만 참조하며, 하드코딩된 주소 문자열, Addressables 라벨 및 커스텀 `ResourceScope` 래퍼를 금지한다.
* **직접 핸들 소유**: 각 소유 로더 내부에서 `AsyncOperationHandle`을 직접 획득·해제하고, AssetBundle 수명 관리는 Unity Addressables 참조 카운팅에 위임한다.
* **자동 해제 API의 명시적 해제**: 기본으로 핸들을 자동 해제하는 Addressables API(`InitializeAsync`, `UnloadSceneAsync` 등)를 대기할 때는 `autoReleaseHandle: false`를 전달하고 상태 검증 후 명시적으로 해제한다.
* **일회성 데이터 해제**: 원시 데이터 에셋 핸들은 메모리에 파싱한 직후 즉시 해제한다.

---

## 2. 패키징 및 에셋 격리

* **폴더 정렬 그룹**: 씬 외 Addressable 에셋은 `Assets/Addressables/<Group>/` 아래에 배치해 그룹 폴더를 직접 등록하고 `Default Local Group`은 비워 둔다.
* **씬 전용 vs 공용 Addressables 그룹화**: 씬 전용 에셋은 소유 씬 또는 씬 범위 Addressables 그룹에 엄격히 묶고, `Boot.unity`는 기능 씬 에셋 및 `PanelSettings`로부터 격리하며, 여러 씬에서 공유하는 에셋은 전용 공용 Addressables 그룹으로 승격해 중복 번들 의존성을 방지하면서 Addressables 참조 카운팅이 ref-count `0`에서 언로드할 수 있게 한다.
* **서드파티 내재화**: 가져온 서드파티 벤더 패키지는 원본 그대로 유지하고, 프로덕션에 사용하는 스프라이트·애니메이션·머티리얼만 소유 프로젝트 폴더(내장 Boot 또는 소유 Addressables 그룹 폴더)로 복제해 소유 `SpriteAtlas`로 패킹하며 벤더 데모 스크립트를 제거한다.
* **UI Toolkit `SpriteAtlas` 패킹**: UI용 `SpriteAtlas`(`SpriteAtlasV2`, `SpriteAtlasImporter` 기준)는 UI 쿼드 왜곡과 가장자리 번짐을 막기 위해 `includeInBuild = true`, `enableRotation = false`, `enableTightPacking = false`로 설정하고, 9-슬라이스 스프라이트 경계는 텍스처 크기보다 작게(`left + right < width`, `top + bottom < height`) 유지하며, 빌드 타임 `SpriteAtlas`로 패킹된 스프라이트에 대해서는 `PanelSettings` Dynamic Atlas 크기를 기본값으로 유지한다.

---

## 3. 씬 등록 및 전환

* **최소 내장 씬**: `EditorBuildSettings.asset`에는 부트 진입 씬(및 언로드·로드 메모리 피크 격리가 필요할 때의 브리지 씬)만 유지하고, 모든 기능 씬은 Addressables(`PackSeparately`)로 로드한다.
* **로드 전 언로드 전환 파이프라인**: `Starter`가 `DontDestroyOnLoad`로 이동하므로 `Boot.unity`는 언로드·로드 메모리 피크를 격리하는 빈 호스트 씬 역할을 한다. 블라인드 커버 아래 전환 시 `SceneLoader.Dispose()`를 동기 호출하고, 활성 씬을 호스트 씬으로 복원하며, `Addressables.UnloadSceneAsync(..., UnloadSceneOptions.UnloadAllEmbeddedSceneObjects, autoReleaseHandle: false)`로 나가는 씬을 언로드한 뒤 언로드 핸들을 명시적으로 해제하고, Unity가 파괴된 씬 오브젝트와 UI Toolkit 패널을 마무리할 수 있도록 1프레임을 대기한 후 `Resources.UnloadUnusedAssets()`를 호출하고 나서야 대상 씬을 로드·초기화한다.
* **블라인드 커버**: 기존 씬 정리, 대상 씬 로드 및 로드 후 초기화가 완료될 때까지 전환 커버를 유지한 뒤 대상 씬을 노출하며, 활성 중에는 Safe Area로 제한된 우하단 프레임 애니메이션 로딩 인디케이터를 표시하고 치명적 오류 안내 시에는 이를 숨긴다.
