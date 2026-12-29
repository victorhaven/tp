# Resources & Scene Transition Principles

> **Status**: `com.unity.addressables` (`4.2.0`), `SpriteAtlasV2` packing (`Assets/UI/Boot/BootUISpriteAtlas.spriteatlasv2`, `Assets/UI/Title/TitleUISpriteAtlas.spriteatlasv2`, `Assets/UI/Menu/MenuUISpriteAtlas.spriteatlasv2`, `Assets/UI/Language/LanguageUISpriteAtlas.spriteatlasv2`), and third-party asset internalization (`Assets/UI/Boot/Sprites/Loading_01_1.png`–`Loading_01_5.png`, `Assets/UI/Title/Sprites/Button_02_White_Bg.png`, `Assets/UI/Title/Sprites/Icon_Menu.png`, `Assets/UI/Menu/Sprites/*.png` [16 sprites], `Assets/UI/Language/Sprites/*.png` [12 sprites]; vendor packages unmodified) are active. Built-in boot scene: `Assets/Scenes/Boot.unity`. Addressables `Scenes` group (`PackSeparately`): `Assets/Addressables/Scenes/Title.unity` (`Default Local Group` empty). Localization Addressables collections (`Assets/Addressables/Localization/Locales/`, `UI_Strings/`, `UI_Assets/`) and locale-isolated Dynamic SDF fonts (`Assets/Addressables/Localization/Fonts/en/NotoSans-Regular SDF.asset`, `ko/NotoSansKR-Regular SDF.asset`) use `Assets/Settings/LocalizationAddressableGroupRules.asset` (`Localization-Locales`, `Localization-Assets-Shared`, `Localization-String-Tables-English (en)`, `Localization-String-Tables-Korean (ko)`, `Localization-Asset-Tables-English (en)`, `Localization-Asset-Tables-Korean (ko)`, `Localization-Assets-English (en)`, `Localization-Assets-Korean (ko)`).

## 1. Addressables & Handle Lifecycle

* **Typed Asset References Only**: Reference Addressable assets and scenes exclusively via typed `AssetReferenceT<T>` or `AssetReferenceScene` fields; prohibit hardcoded address strings, Addressables labels, and custom `ResourceScope` wrappers.
* **Direct Handle Ownership**: Acquire and release `AsyncOperationHandle` directly inside each owning loader, relying on Unity Addressables reference counting for AssetBundle lifetimes.
* **Explicit Release on Auto-Releasing APIs**: Pass `autoReleaseHandle: false` when awaiting Addressables APIs that auto-release by default (such as `InitializeAsync` and `UnloadSceneAsync`), then release the handle explicitly after validating status.
* **Single-Use Data Release**: Release raw data asset handles immediately after parsing their contents into memory.

---

## 2. Packaging & Asset Isolation

* **Folder-Aligned Groups**: Place non-scene Addressable assets under `Assets/Addressables/<Group>/` and register group folders directly while keeping `Default Local Group` empty.
* **Third-Party Internalization**: Leave imported third-party vendor packages unmodified, duplicate production-used sprites, animations, and materials into the owning project folder (built-in Boot or owning Addressables group folder), pack 2D sprites into owning `SpriteAtlas` assets, and strip vendor demo scripts.
* **UI Toolkit `SpriteAtlas` Packing**: Configure UI `SpriteAtlas` assets (`SpriteAtlasV2` via `SpriteAtlasImporter`) with `includeInBuild = true`, `enableRotation = false`, and `enableTightPacking = false` to prevent UI quad distortion or edge bleed; keep 9-slice sprite borders strictly within texture bounds (`left + right < width`, `top + bottom < height`); and keep `PanelSettings` Dynamic Atlas sizes at defaults for sprites already packed into build-time `SpriteAtlas` assets.

---

## 3. Scene Registration & Transitions

* **Minimal Built-in Scenes**: Keep only the boot entry scene (and bridge scene if needed to isolate unload/load memory peaks) in `EditorBuildSettings.asset`, loading all feature scenes through Addressables (`PackSeparately`).
* **Blind Cover**: Keep a transition cover active across outgoing scene teardown, target scene loading, and post-load initialization before revealing the target scene, displaying a Safe-Area-constrained bottom-right frame-animated loading indicator while active and hiding it during fatal error notices.
