using NUnit.Framework;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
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
        private const string TitleScreenUxmlPath = "Assets/UI/Title/TitleScreen.uxml";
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
        public void BlindCoverUxml_ContainsErrorLabel()
        {
            VisualTreeAsset uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(BlindCoverUxmlPath);
            Assert.That(uxml, Is.Not.Null);

            TemplateContainer instance = uxml.Instantiate();
            Label errorLabel = instance.Q<Label>("error-label");

            Assert.That(errorLabel, Is.Not.Null);
            Assert.That(errorLabel.pickingMode, Is.EqualTo(PickingMode.Ignore));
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
            Scene openedScene = SceneManager.GetSceneByPath(scenePath);
            bool openedByTest = !openedScene.isLoaded;
            if (openedByTest)
            {
                openedScene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            }

            try
            {
                TView view = null;
                GameObject[] rootObjects = openedScene.GetRootGameObjects();
                for (int i = 0; i < rootObjects.Length; i++)
                {
                    view = rootObjects[i].GetComponentInChildren<TView>(includeInactive: true);
                    if (view != null)
                    {
                        break;
                    }
                }

                Assert.That(view, Is.Not.Null, $"Scene '{scenePath}' must contain '{typeof(TView).Name}'.");
                UIDocument uiDocument = view.GetComponent<UIDocument>();
                Assert.That(uiDocument, Is.Not.Null);
                Assert.That(uiDocument.panelSettings, Is.Not.Null, $"'{typeof(TView).Name}' UIDocument must assign PanelSettings.");
                Assert.That(uiDocument.visualTreeAsset, Is.Not.Null, $"'{typeof(TView).Name}' UIDocument must assign VisualTreeAsset.");
            }
            finally
            {
                if (openedByTest && openedScene.isLoaded)
                {
                    EditorSceneManager.CloseScene(openedScene, removeScene: true);
                }
            }
        }
    }
}
