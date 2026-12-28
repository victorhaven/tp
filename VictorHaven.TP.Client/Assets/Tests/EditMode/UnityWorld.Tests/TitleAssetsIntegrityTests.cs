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
            Assert.That(EditorSettings.spritePackerMode, Is.EqualTo(SpritePackerMode.SpriteAtlasV2));

            SpriteAtlas atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(BootUISpriteAtlasPath);
            Assert.That(atlas, Is.Not.Null);
            Assert.That(atlas.spriteCount, Is.EqualTo(ExpectedLoadingFrameCount));

            SpriteAtlasImporter atlasImporter = AssetImporter.GetAtPath(BootUISpriteAtlasPath) as SpriteAtlasImporter;
            Assert.That(atlasImporter, Is.Not.Null);
            Assert.That(atlasImporter.includeInBuild, Is.True);

            SpriteAtlasPackingSettings packingSettings = atlasImporter.packingSettings;
            Assert.That(packingSettings.enableRotation, Is.False);
            Assert.That(packingSettings.enableTightPacking, Is.False);

            for (int i = 1; i <= ExpectedLoadingFrameCount; i++)
            {
                string spritePath = $"{LoadingSpriteFolder}/Loading_01_{i}.png";
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
                Assert.That(sprite, Is.Not.Null, $"Sprite missing at '{spritePath}'.");
                Assert.That(atlas.CanBindTo(sprite), Is.True, $"Sprite '{sprite.name}' must belong to '{BootUISpriteAtlasPath}'.");
            }
        }

        [Test]
        public void TitleScreenUxml_ContainsStartButtonAndVersionLabel()
        {
            VisualTreeAsset uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(TitleScreenUxmlPath);
            Assert.That(uxml, Is.Not.Null);

            TemplateContainer instance = uxml.Instantiate();
            Button startButton = instance.Q<Button>("start-button");
            Label versionLabel = instance.Q<Label>("version-label");
            SafeAreaContainer safeArea = instance.Q<SafeAreaContainer>("safe-area");

            Assert.That(startButton, Is.Not.Null);
            Assert.That(startButton.text, Is.Empty);
            Assert.That(versionLabel, Is.Not.Null);
            Assert.That(versionLabel.pickingMode, Is.EqualTo(PickingMode.Ignore));
            Assert.That(safeArea, Is.Not.Null);
            Assert.That(safeArea.pickingMode, Is.EqualTo(PickingMode.Ignore));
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
