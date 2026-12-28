using System;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEngine.UIElements;
using UnityWorld.Bootstrap;
using UnityWorld.Title;
using UnityWorld.UI;

namespace UnityWorld.Tests
{
    public sealed class TitleAssetsIntegrityTests
    {
        private const string BootScenePath = "Assets/Scenes/Boot.unity";
        private const string TitleScenePath = "Assets/Addressables/Scenes/Title.unity";
        private const string BlindCoverUxmlPath = "Assets/UI/Boot/BlindCover.uxml";
        private const string LoadingIndicatorClipPath = "Assets/UI/Boot/LoadingIndicator.asset";
        private const string BootUISpriteAtlasPath = "Assets/UI/Boot/BootUISpriteAtlas.spriteatlasv2";
        private const string TitleScreenUxmlPath = "Assets/UI/Title/TitleScreen.uxml";
        private const string TitlePanelSettingsPath = "Assets/UI/Title/TitlePanelSettings.asset";
        private const string BlindCoverPanelSettingsPath = "Assets/UI/Boot/BlindCoverPanelSettings.asset";
        private const string WindowStackUxmlPath = "Assets/UI/WindowStack/WindowStack.uxml";
        private const string WindowStackPanelSettingsPath = "Assets/UI/WindowStack/WindowStackPanelSettings.asset";
        private const string MenuWindowUxmlPath = "Assets/UI/Menu/MenuWindow.uxml";
        private const string TitleUISpriteAtlasPath = "Assets/UI/Title/TitleUISpriteAtlas.spriteatlasv2";
        private const string TitleBgmClipPath = "Assets/Audio/Bgm/bgm_title.ogg";
        private const string ButtonClickSfxClipPath = "Assets/Audio/Sfx/button_click.wav";
        private const string TitleSpriteFolder = "Assets/UI/Title/Sprites";
        private const string MenuButtonBackgroundSpriteName = "Button_02_White_Bg.png";
        private const string MenuButtonIconSpriteName = "Icon_Menu.png";
        private const string LoadingSpriteFolder = "Assets/UI/Boot/Sprites";
        private const int ExpectedLoadingFrameCount = 5;
        private const float ExpectedLoadingClipLengthSeconds = 0.625f;
        private const string ScenesGroupName = "Scenes";

        [Test]
        public void BuildSettings_ContainsOnlyBootScene()
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;

            Assert.That(scenes.Length, Is.EqualTo(1));
            Assert.That(scenes[0].path, Is.EqualTo(BootScenePath));
            Assert.That(scenes[0].enabled, Is.True);
        }

        [Test]
        public void Addressables_RegistersTitleSceneInPackSeparatelyScenesGroup()
        {
            AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;
            Assert.That(settings, Is.Not.Null);

            AddressableAssetGroup defaultGroup = settings.DefaultGroup;
            Assert.That(defaultGroup, Is.Not.Null);
            Assert.That(defaultGroup.entries.Count, Is.EqualTo(0));

            AddressableAssetGroup scenesGroup = settings.FindGroup(ScenesGroupName);
            Assert.That(scenesGroup, Is.Not.Null);

            BundledAssetGroupSchema bundleSchema = scenesGroup.GetSchema<BundledAssetGroupSchema>();
            Assert.That(bundleSchema, Is.Not.Null);
            Assert.That(bundleSchema.BundleMode, Is.EqualTo(BundledAssetGroupSchema.BundlePackingMode.PackSeparately));

            string titleGuid = AssetDatabase.AssetPathToGUID(TitleScenePath);
            AddressableAssetEntry entry = settings.FindAssetEntry(titleGuid);
            Assert.That(entry, Is.Not.Null);
            Assert.That(entry.parentGroup, Is.EqualTo(scenesGroup));
        }

        [Test]
        public void BootAndTitleScenes_AssignPanelSettingsAndVisualTreeAssets()
        {
            AssertSceneUiDocumentAssigned<TransitionCoverView>(BootScenePath);
            AssertSceneUiDocumentAssigned<TitleView>(TitleScenePath);
        }

        [Test]
        public void BlindCoverUxml_ContainsErrorLabelAndSafeAreaLoadingIndicator()
        {
            VisualTreeAsset uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(BlindCoverUxmlPath);
            Assert.That(uxml, Is.Not.Null);

            TemplateContainer instance = uxml.Instantiate();
            Label errorLabel = instance.Q<Label>("error-label");
            SafeAreaContainer safeArea = instance.Q<SafeAreaContainer>("safe-area");
            VisualElement loadingIndicator = safeArea?.Q<VisualElement>("loading-indicator");

            Assert.That(errorLabel, Is.Not.Null);
            Assert.That(errorLabel.pickingMode, Is.EqualTo(PickingMode.Ignore));
            Assert.That(safeArea, Is.Not.Null);
            Assert.That(safeArea.pickingMode, Is.EqualTo(PickingMode.Ignore));
            Assert.That(loadingIndicator, Is.Not.Null);
            Assert.That(loadingIndicator.pickingMode, Is.EqualTo(PickingMode.Ignore));
        }

        [Test]
        public void LoadingIndicatorClip_ReferencesInternalizedLoadingSprites()
        {
            UIAnimationClip uiClip = AssetDatabase.LoadAssetAtPath<UIAnimationClip>(LoadingIndicatorClipPath);
            Assert.That(uiClip, Is.Not.Null);

            AnimationClip animationClip = null;
            UnityEngine.Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(LoadingIndicatorClipPath);
            for (int i = 0; i < subAssets.Length; i++)
            {
                if (subAssets[i] is AnimationClip clip)
                {
                    animationClip = clip;
                    break;
                }
            }

            Assert.That(animationClip, Is.Not.Null);
            Assert.That(AnimationUtility.GetAnimationClipSettings(animationClip).loopTime, Is.True);
            Assert.That(animationClip.length, Is.EqualTo(ExpectedLoadingClipLengthSeconds).Within(0.001f));

            EditorCurveBinding[] bindings = AnimationUtility.GetObjectReferenceCurveBindings(animationClip);
            Assert.That(bindings.Length, Is.EqualTo(1));
            Assert.That(bindings[0].propertyName, Is.EqualTo("BackgroundImage.image"));

            ObjectReferenceKeyframe[] keyframes = AnimationUtility.GetObjectReferenceCurve(animationClip, bindings[0]);
            Assert.That(keyframes.Length, Is.EqualTo(ExpectedLoadingFrameCount));

            for (int i = 0; i < ExpectedLoadingFrameCount; i++)
            {
                Sprite sprite = keyframes[i].value as Sprite;
                Assert.That(sprite, Is.Not.Null, $"Keyframe {i} must reference a Sprite.");
                string assetPath = AssetDatabase.GetAssetPath(sprite);
                Assert.That(assetPath, Is.EqualTo($"{LoadingSpriteFolder}/Loading_01_{i + 1}.png"));
            }
        }

        [Test]
        public void BootUISpriteAtlas_PacksAllInternalizedLoadingSprites()
        {
            string[] spritePaths = new string[ExpectedLoadingFrameCount];
            for (int i = 0; i < ExpectedLoadingFrameCount; i++)
            {
                spritePaths[i] = $"{LoadingSpriteFolder}/Loading_01_{i + 1}.png";
            }

            AssertSpriteAtlasPacksSprites(BootUISpriteAtlasPath, spritePaths);
        }

        [Test]
        public void TitleUISpriteAtlas_PacksAllInternalizedTitleSprites()
        {
            string bgSpritePath = $"{TitleSpriteFolder}/{MenuButtonBackgroundSpriteName}";
            string iconSpritePath = $"{TitleSpriteFolder}/{MenuButtonIconSpriteName}";

            AssertSpriteAtlasPacksSprites(TitleUISpriteAtlasPath, bgSpritePath, iconSpritePath);

            Sprite bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(bgSpritePath);
            Assert.That(bgSprite.border, Is.EqualTo(new Vector4(30f, 30f, 30f, 30f)));
        }

        [Test]
        public void TitleBgmClip_UsesStreamingVorbisStereoImportSettings()
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(TitleBgmClipPath);
            Assert.That(clip, Is.Not.Null);

            AudioImporter importer = AssetImporter.GetAtPath(TitleBgmClipPath) as AudioImporter;
            Assert.That(importer, Is.Not.Null);
            Assert.That(importer.forceToMono, Is.False);
            Assert.That(importer.ambisonic, Is.False);

            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            Assert.That(settings.loadType, Is.EqualTo(AudioClipLoadType.Streaming));
            Assert.That(settings.compressionFormat, Is.EqualTo(AudioCompressionFormat.Vorbis));
            Assert.That(settings.sampleRateSetting, Is.EqualTo(AudioSampleRateSetting.PreserveSampleRate));
        }

        [Test]
        public void ButtonClickSfxClip_UsesDecompressOnLoadPcmStereoImportSettings()
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(ButtonClickSfxClipPath);
            Assert.That(clip, Is.Not.Null);

            AudioImporter importer = AssetImporter.GetAtPath(ButtonClickSfxClipPath) as AudioImporter;
            Assert.That(importer, Is.Not.Null);
            Assert.That(importer.forceToMono, Is.False);
            Assert.That(importer.ambisonic, Is.False);
            Assert.That(importer.loadInBackground, Is.False);

            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            Assert.That(settings.loadType, Is.EqualTo(AudioClipLoadType.DecompressOnLoad));
            Assert.That(settings.compressionFormat, Is.EqualTo(AudioCompressionFormat.PCM));
            Assert.That(settings.sampleRateSetting, Is.EqualTo(AudioSampleRateSetting.PreserveSampleRate));
            Assert.That(settings.preloadAudioData, Is.True);
        }

        [Test]
        public void BootScene_ContainsOnlyMinimalPersistentObjectsAndNoAudioOrWindowStack()
        {
            WithLoadedScene(BootScenePath, openedScene =>
            {
                Starter starter = FindComponentInScene<Starter>(openedScene);
                Assert.That(starter, Is.Not.Null);
                Assert.That(starter.transform.childCount, Is.EqualTo(2));
                Assert.That(starter.transform.Find("BootFallbackCamera"), Is.Not.Null);
                Assert.That(starter.transform.Find("TransitionCover"), Is.Not.Null);
                Assert.That(starter.transform.Find("WindowStack"), Is.Null);
                Assert.That(starter.transform.Find("BgmAudioSource"), Is.Null);
                Assert.That(starter.transform.Find("SfxAudioSource"), Is.Null);

                Assert.That(FindComponentInScene<AudioSource>(openedScene), Is.Null);
                Assert.That(FindComponentInScene<AudioListener>(openedScene), Is.Null);

                int uiDocumentCount = 0;
                GameObject[] rootObjects = openedScene.GetRootGameObjects();
                for (int i = 0; i < rootObjects.Length; i++)
                {
                    uiDocumentCount += rootObjects[i].GetComponentsInChildren<UIDocument>(includeInactive: true).Length;
                }

                Assert.That(uiDocumentCount, Is.EqualTo(1));
            });
        }

        [Test]
        public void WindowStackUxml_ContainsIgnoreRootAndBlockingDimBackdrop()
        {
            VisualTreeAsset uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(WindowStackUxmlPath);
            Assert.That(uxml, Is.Not.Null);

            TemplateContainer instance = uxml.Instantiate();
            VisualElement root = instance.Q<VisualElement>("window-stack-root");
            VisualElement dimBackdrop = root?.Q<VisualElement>("window-stack-dim");

            Assert.That(root, Is.Not.Null);
            Assert.That(root.pickingMode, Is.EqualTo(PickingMode.Ignore));
            Assert.That(dimBackdrop, Is.Not.Null);
            Assert.That(dimBackdrop.pickingMode, Is.EqualTo(PickingMode.Position));
        }

        [Test]
        public void TitleScene_AssignsAudioSourcesDefaultClickSfxWindowStackMenuAssetAndAudioListener()
        {
            WithLoadedScene(TitleScenePath, openedScene =>
            {
                TitleView titleView = FindComponentInScene<TitleView>(openedScene);
                Assert.That(titleView, Is.Not.Null);

                var serializedTitleView = new SerializedObject(titleView);
                SerializedProperty bgmClipProperty = serializedTitleView.FindProperty("_bgmClip");
                Assert.That(bgmClipProperty, Is.Not.Null);

                AudioClip bgmClip = bgmClipProperty.objectReferenceValue as AudioClip;
                Assert.That(bgmClip, Is.Not.Null);
                Assert.That(AssetDatabase.GetAssetPath(bgmClip), Is.EqualTo(TitleBgmClipPath));

                TitleSceneLoader titleSceneLoader = FindComponentInScene<TitleSceneLoader>(openedScene);
                Assert.That(titleSceneLoader, Is.Not.Null);

                var serializedLoader = new SerializedObject(titleSceneLoader);
                SerializedProperty titleViewProperty = serializedLoader.FindProperty("_titleView");
                Assert.That(titleViewProperty, Is.Not.Null);
                Assert.That(titleViewProperty.objectReferenceValue, Is.SameAs(titleView));

                SerializedProperty windowStackDocumentProperty = serializedLoader.FindProperty("_windowStackDocument");
                Assert.That(windowStackDocumentProperty, Is.Not.Null);

                UIDocument windowStackDocument = windowStackDocumentProperty.objectReferenceValue as UIDocument;
                Assert.That(windowStackDocument, Is.Not.Null);
                Assert.That(windowStackDocument.panelSettings, Is.Not.Null);
                Assert.That(AssetDatabase.GetAssetPath(windowStackDocument.panelSettings), Is.EqualTo(WindowStackPanelSettingsPath));
                Assert.That(windowStackDocument.visualTreeAsset, Is.Not.Null);
                Assert.That(AssetDatabase.GetAssetPath(windowStackDocument.visualTreeAsset), Is.EqualTo(WindowStackUxmlPath));
                Assert.That(windowStackDocument.sortingOrder, Is.EqualTo(50f));

                PanelSettings titlePanelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(TitlePanelSettingsPath);
                PanelSettings windowStackPanelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(WindowStackPanelSettingsPath);
                PanelSettings blindCoverPanelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(BlindCoverPanelSettingsPath);
                Assert.That(titlePanelSettings, Is.Not.Null);
                Assert.That(windowStackPanelSettings, Is.Not.Null);
                Assert.That(blindCoverPanelSettings, Is.Not.Null);
                Assert.That(windowStackPanelSettings.scaleMode, Is.EqualTo(PanelScaleMode.ScaleWithScreenSize));
                Assert.That(windowStackPanelSettings.referenceResolution, Is.EqualTo(new Vector2Int(1080, 1920)));
                Assert.That(windowStackPanelSettings.match, Is.EqualTo(0.5f).Within(0.001f));
                Assert.That(windowStackPanelSettings.sortingOrder, Is.EqualTo(50f));
                Assert.That(windowStackPanelSettings.sortingOrder, Is.GreaterThan(titlePanelSettings.sortingOrder));
                Assert.That(windowStackPanelSettings.sortingOrder, Is.LessThan(blindCoverPanelSettings.sortingOrder));

                SerializedProperty bgmSourceProperty = serializedLoader.FindProperty("_bgmAudioSource");
                Assert.That(bgmSourceProperty, Is.Not.Null);

                AudioSource bgmAudioSource = bgmSourceProperty.objectReferenceValue as AudioSource;
                Assert.That(bgmAudioSource, Is.Not.Null);
                Assert.That(bgmAudioSource.playOnAwake, Is.False);
                Assert.That(bgmAudioSource.loop, Is.True);
                Assert.That(bgmAudioSource.spatialBlend, Is.EqualTo(0f));
                Assert.That(bgmAudioSource.clip, Is.Null);

                SerializedProperty sfxSourceProperty = serializedLoader.FindProperty("_sfxAudioSource");
                Assert.That(sfxSourceProperty, Is.Not.Null);

                AudioSource sfxAudioSource = sfxSourceProperty.objectReferenceValue as AudioSource;
                Assert.That(sfxAudioSource, Is.Not.Null);
                Assert.That(sfxAudioSource.playOnAwake, Is.False);
                Assert.That(sfxAudioSource.loop, Is.False);
                Assert.That(sfxAudioSource.spatialBlend, Is.EqualTo(0f));
                Assert.That(sfxAudioSource.clip, Is.Null);

                SerializedProperty defaultClickSfxProperty = serializedLoader.FindProperty("_defaultButtonClickClip");
                Assert.That(defaultClickSfxProperty, Is.Not.Null);

                AudioClip defaultClickSfx = defaultClickSfxProperty.objectReferenceValue as AudioClip;
                Assert.That(defaultClickSfx, Is.Not.Null);
                Assert.That(AssetDatabase.GetAssetPath(defaultClickSfx), Is.EqualTo(ButtonClickSfxClipPath));

                SerializedProperty menuWindowAssetProperty = serializedLoader.FindProperty("_menuWindowAsset");
                Assert.That(menuWindowAssetProperty, Is.Not.Null);

                VisualTreeAsset menuWindowAsset = menuWindowAssetProperty.objectReferenceValue as VisualTreeAsset;
                Assert.That(menuWindowAsset, Is.Not.Null);
                Assert.That(AssetDatabase.GetAssetPath(menuWindowAsset), Is.EqualTo(MenuWindowUxmlPath));

                AudioListener listener = FindComponentInScene<AudioListener>(openedScene);
                Assert.That(listener, Is.Not.Null);
                Assert.That(listener.enabled, Is.True);
            });
        }

        [Test]
        public void TitleScreenUxml_ContainsStartButtonMenuButtonAndVersionLabel()
        {
            VisualTreeAsset uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(TitleScreenUxmlPath);
            Assert.That(uxml, Is.Not.Null);

            TemplateContainer instance = uxml.Instantiate();
            Button startButton = instance.Q<Button>("start-button");
            SafeAreaContainer safeArea = instance.Q<SafeAreaContainer>("safe-area");
            Button menuButton = safeArea?.Q<Button>("menu-button");
            VisualElement menuButtonIcon = menuButton?.Q<VisualElement>("menu-button-icon");
            Label versionLabel = safeArea?.Q<Label>("version-label");

            Assert.That(startButton, Is.Not.Null);
            Assert.That(startButton.text, Is.Empty);
            Assert.That(startButton.ClassListContains(UiSfxHandler.NoSfxClassName), Is.True);
            Assert.That(safeArea, Is.Not.Null);
            Assert.That(safeArea.pickingMode, Is.EqualTo(PickingMode.Ignore));
            Assert.That(menuButton, Is.Not.Null);
            Assert.That(menuButton.text, Is.Empty);
            Assert.That(menuButton.ClassListContains(UiSfxHandler.NoSfxClassName), Is.False);
            Assert.That(menuButton.pickingMode, Is.EqualTo(PickingMode.Position));
            Assert.That(menuButtonIcon, Is.Not.Null);
            Assert.That(menuButtonIcon.pickingMode, Is.EqualTo(PickingMode.Ignore));
            Assert.That(versionLabel, Is.Not.Null);
            Assert.That(versionLabel.pickingMode, Is.EqualTo(PickingMode.Ignore));
        }

        private static void AssertSpriteAtlasPacksSprites(string atlasPath, params string[] spritePaths)
        {
            Assert.That(EditorSettings.spritePackerMode, Is.EqualTo(SpritePackerMode.SpriteAtlasV2));

            SpriteAtlas atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(atlasPath);
            Assert.That(atlas, Is.Not.Null);
            Assert.That(atlas.spriteCount, Is.EqualTo(spritePaths.Length));

            SpriteAtlasImporter atlasImporter = AssetImporter.GetAtPath(atlasPath) as SpriteAtlasImporter;
            Assert.That(atlasImporter, Is.Not.Null);
            Assert.That(atlasImporter.includeInBuild, Is.True);

            SpriteAtlasPackingSettings packingSettings = atlasImporter.packingSettings;
            Assert.That(packingSettings.enableRotation, Is.False);
            Assert.That(packingSettings.enableTightPacking, Is.False);

            for (int i = 0; i < spritePaths.Length; i++)
            {
                string spritePath = spritePaths[i];
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
                Assert.That(sprite, Is.Not.Null, $"Sprite missing at '{spritePath}'.");
                Assert.That(atlas.CanBindTo(sprite), Is.True, $"Sprite '{sprite.name}' must belong to '{atlasPath}'.");
            }
        }

        private static void AssertSceneUiDocumentAssigned<TView>(string scenePath)
            where TView : Component
        {
            WithLoadedScene(scenePath, openedScene =>
            {
                TView view = FindComponentInScene<TView>(openedScene);

                Assert.That(view, Is.Not.Null, $"Scene '{scenePath}' must contain '{typeof(TView).Name}'.");
                UIDocument uiDocument = view.GetComponent<UIDocument>();
                Assert.That(uiDocument, Is.Not.Null);
                Assert.That(uiDocument.panelSettings, Is.Not.Null, $"'{typeof(TView).Name}' UIDocument must assign PanelSettings.");
                Assert.That(uiDocument.visualTreeAsset, Is.Not.Null, $"'{typeof(TView).Name}' UIDocument must assign VisualTreeAsset.");
            });
        }

        private static void WithLoadedScene(string scenePath, Action<Scene> assertAction)
        {
            Scene openedScene = SceneManager.GetSceneByPath(scenePath);
            bool openedByTest = !openedScene.isLoaded;
            if (openedByTest)
            {
                openedScene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            }

            try
            {
                assertAction(openedScene);
            }
            finally
            {
                if (openedByTest && openedScene.isLoaded)
                {
                    EditorSceneManager.CloseScene(openedScene, removeScene: true);
                }
            }
        }

        private static TComponent FindComponentInScene<TComponent>(Scene scene)
            where TComponent : Component
        {
            GameObject[] rootObjects = scene.GetRootGameObjects();
            for (int i = 0; i < rootObjects.Length; i++)
            {
                TComponent component = rootObjects[i].GetComponentInChildren<TComponent>(includeInactive: true);
                if (component != null)
                {
                    return component;
                }
            }

            return null;
        }
    }
}
