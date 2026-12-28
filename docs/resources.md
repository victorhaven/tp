# Resources & Scene Transition Principles

> **Status**: `com.unity.addressables` (`4.2.0`) is installed. Built-in boot scene: `Assets/Scenes/Boot.unity`. Addressables `Scenes` group (`PackSeparately`): `Assets/Addressables/Scenes/Title.unity` (`Default Local Group` empty). Third-party internalization and `SpriteAtlas` rules remain **Adopted Principles (Apply Upon Introduction)**.

## 1. Addressables & Handle Lifecycle

* **Typed Asset References Only**: Reference Addressable assets and scenes exclusively via typed `AssetReferenceT<T>` or `AssetReferenceScene` fields; prohibit hardcoded address strings, Addressables labels, and custom `ResourceScope` wrappers.
* **Direct Handle Ownership**: Acquire and release `AsyncOperationHandle` directly inside each owning loader, relying on Unity Addressables reference counting for AssetBundle lifetimes.
* **Explicit Release on Auto-Releasing APIs**: Pass `autoReleaseHandle: false` when awaiting Addressables APIs that auto-release by default (such as `InitializeAsync` and `UnloadSceneAsync`), then release the handle explicitly after validating status.
* **Single-Use Data Release**: Release raw data asset handles immediately after parsing their contents into memory.

---

## 2. Packaging & Asset Isolation

* **Folder-Aligned Groups**: Place non-scene Addressable assets under `Assets/Addressables/<Group>/` and register group folders directly while keeping `Default Local Group` empty.
* **Third-Party Internalization**: Leave imported third-party vendor packages unmodified, duplicate production-used sprites, animations, and materials into the owning Addressables group folder, pack 2D sprites into group-owned `SpriteAtlas` assets, and strip vendor demo scripts.

---

## 3. Scene Registration & Transitions

* **Minimal Built-in Scenes**: Keep only the boot entry scene (and bridge scene if needed to isolate unload/load memory peaks) in `EditorBuildSettings.asset`, loading all feature scenes through Addressables (`PackSeparately`).
* **Blind Cover**: Keep a transition cover active across outgoing scene teardown, target scene loading, and post-load initialization before revealing the target scene.
