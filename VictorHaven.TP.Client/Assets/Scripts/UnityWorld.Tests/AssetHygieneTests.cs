using System;
using System.Collections.Generic;
using NUnit.Framework;
using Unity.Localization;
using Unity.Localization.Editor;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Build.AnalyzeRules;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.Localization.Addressables;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.Text;
using UnityEngine.U2D;
using UnityEngine.UIElements;
using UnityWorld.Bootstrap;

namespace UnityWorld.Tests
{
    public sealed class AssetHygieneTests
    {
        private const string VendorLayerLabPrefix = "Assets/Layer Lab/";
        private const string BootScenePath = "Assets/Scenes/Boot.unity";
        private const string ScenesRoot = "Assets/Scenes";
        private const string AddressableScenesRoot = "Assets/Addressables/Scenes";
        private const string ScenesGroupName = "Scenes";
        private const string UiAssetRoot = "Assets/UI";
        private const string AudioRoot = "Assets/Audio";
        private const string BgmAudioRoot = "Assets/Audio/Bgm";
        private const string SfxAudioRoot = "Assets/Audio/Sfx";
        private const string EnglishLocaleCode = "en";
        private const string KoreanLocaleCode = "ko";
        private const string UiStringsTableName = "UI_Strings";
        private const string UiAssetsTableName = "UI_Assets";
        private const string PrimaryFontKeyName = "PrimaryFont";
        private const string SharedAssetsGroupName = "Localization-Assets-Shared";
        private const string ModuleTableAnalyzeRuleTypeName = "UnityEditor.Localization.Addressables.ModuleTableAnalyzeRule, Unity.Localization.Editor";
        private const int PortraitReferenceWidth = 1080;
        private const int PortraitReferenceHeight = 1920;
        private const float PortraitMatch = 0.5f;

        private static readonly string[] ProjectOwnedRoots =
        {
            "Assets/Scenes",
            "Assets/Addressables",
            "Assets/Audio",
            "Assets/UI",
            "Assets/Scripts",
            "Assets/Settings"
        };

        [Test]
        public void ProjectOwnedAssets_DoNotDependOnThirdPartyVendorArt()
        {
            string[] assetGuids = AssetDatabase.FindAssets(string.Empty, ProjectOwnedRoots);
            HashSet<string> visitedPaths = new HashSet<string>(StringComparer.Ordinal);
            List<string> violations = new List<string>();

            for (int i = 0; i < assetGuids.Length; i++)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(assetGuids[i]);
                if (!visitedPaths.Add(assetPath) || AssetDatabase.IsValidFolder(assetPath))
                {
                    continue;
                }

                string[] dependencies = AssetDatabase.GetDependencies(assetPath, recursive: true);
                for (int j = 0; j < dependencies.Length; j++)
                {
                    string dependencyPath = dependencies[j];
                    if (dependencyPath.StartsWith(VendorLayerLabPrefix, StringComparison.OrdinalIgnoreCase))
                    {
                        violations.Add($"{assetPath} -> {dependencyPath}");
                    }
                }
            }

            Assert.That(
                violations,
                Is.Empty,
                $"Project-owned assets must not reference '{VendorLayerLabPrefix}':\n{string.Join("\n", violations)}");
        }

        [Test]
        public void UiSpriteAtlasesAndSprites_UseSafeSpriteAtlasV2PackingAndNineSliceBorders()
        {
            Assert.That(EditorSettings.spritePackerMode, Is.EqualTo(SpritePackerMode.SpriteAtlasV2));

            List<string> violations = new List<string>();
            List<SpriteAtlas> atlases = CollectAndValidateSpriteAtlases(violations);
            ValidateUiSprites(atlases, violations);

            Assert.That(
                violations,
                Is.Empty,
                $"UI SpriteAtlas/Sprite hygiene violations found:\n{string.Join("\n", violations)}");
        }

        [Test]
        public void BuildSettings_ContainsOnlyBootScene()
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;

            Assert.That(scenes.Length, Is.EqualTo(1));
            Assert.That(scenes[0].path, Is.EqualTo(BootScenePath));
            Assert.That(scenes[0].enabled, Is.True);
        }

        [Test]
        public void AddressableScenes_AreRegisteredInPackSeparatelyScenesGroupWithEmptyDefaultGroup()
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

            List<string> scenePaths = FindAssetPaths("t:Scene", AddressableScenesRoot);
            Assert.That(scenePaths, Is.Not.Empty, $"Expected at least one scene under '{AddressableScenesRoot}'.");

            List<string> violations = new List<string>();
            for (int i = 0; i < scenePaths.Count; i++)
            {
                string scenePath = scenePaths[i];
                string guid = AssetDatabase.AssetPathToGUID(scenePath);
                AddressableAssetEntry entry = settings.FindAssetEntry(guid);
                if (entry == null)
                {
                    violations.Add($"{scenePath}: Missing Addressables entry.");
                }
                else if (entry.parentGroup != scenesGroup)
                {
                    violations.Add($"{scenePath}: Assigned to group '{entry.parentGroup.Name}' instead of '{ScenesGroupName}'.");
                }
            }

            Assert.That(
                violations,
                Is.Empty,
                $"Addressable scene hygiene violations found:\n{string.Join("\n", violations)}");
        }

        [Test]
        public void ProjectScenes_AssignUiDocumentAssetsUsePortraitPanelSettingsAndKeepBootMinimal()
        {
            List<string> violations = new List<string>();
            HashSet<PanelSettings> validatedPanelSettings = new HashSet<PanelSettings>();
            ValidatePortraitPanelSettings(validatedPanelSettings, violations);

            List<string> scenePaths = FindAssetPaths("t:Scene", ScenesRoot, AddressableScenesRoot);
            Assert.That(scenePaths, Is.Not.Empty);

            for (int i = 0; i < scenePaths.Count; i++)
            {
                string scenePath = scenePaths[i];
                WithLoadedScene(scenePath, openedScene =>
                {
                    List<UIDocument> documents = FindComponentsInScene<UIDocument>(openedScene);
                    for (int j = 0; j < documents.Count; j++)
                    {
                        UIDocument document = documents[j];
                        if (document.panelSettings == null)
                        {
                            violations.Add($"{scenePath} ({document.name}): UIDocument is missing PanelSettings.");
                        }
                        else if (validatedPanelSettings.Add(document.panelSettings))
                        {
                            ValidatePanelSettings(
                                document.panelSettings,
                                AssetDatabase.GetAssetPath(document.panelSettings),
                                violations);
                        }

                        if (document.visualTreeAsset == null)
                        {
                            violations.Add($"{scenePath} ({document.name}): UIDocument is missing VisualTreeAsset.");
                        }
                    }

                    if (string.Equals(scenePath, BootScenePath, StringComparison.Ordinal))
                    {
                        ValidateBootSceneMinimalism(scenePath, openedScene, documents.Count, violations);
                    }
                });
            }

            Assert.That(
                violations,
                Is.Empty,
                $"Scene/PanelSettings hygiene violations found:\n{string.Join("\n", violations)}");
        }

        [Test]
        public void ProjectAudioClips_UseExpectedImportSettingsForBgmAndSfx()
        {
            List<string> violations = new List<string>();

            if (!AssetDatabase.IsValidFolder(BgmAudioRoot))
            {
                violations.Add($"{BgmAudioRoot}: Expected BGM audio folder is missing.");
            }
            else
            {
                ValidateAudioFolder(
                    BgmAudioRoot,
                    AudioClipLoadType.Streaming,
                    AudioCompressionFormat.Vorbis,
                    requirePreloadAudioData: false,
                    forbidLoadInBackground: false,
                    violations);
            }

            if (!AssetDatabase.IsValidFolder(SfxAudioRoot))
            {
                violations.Add($"{SfxAudioRoot}: Expected SFX audio folder is missing.");
            }
            else
            {
                ValidateAudioFolder(
                    SfxAudioRoot,
                    AudioClipLoadType.DecompressOnLoad,
                    AudioCompressionFormat.PCM,
                    requirePreloadAudioData: true,
                    forbidLoadInBackground: true,
                    violations);
            }

            if (AssetDatabase.IsValidFolder(AudioRoot))
            {
                List<string> allClipPaths = FindAssetPaths("t:AudioClip", AudioRoot);
                for (int i = 0; i < allClipPaths.Count; i++)
                {
                    string clipPath = allClipPaths[i];
                    if (!clipPath.StartsWith(BgmAudioRoot + "/", StringComparison.Ordinal)
                        && !clipPath.StartsWith(SfxAudioRoot + "/", StringComparison.Ordinal))
                    {
                        violations.Add($"{clipPath}: AudioClip must be placed under '{BgmAudioRoot}/' or '{SfxAudioRoot}/'.");
                    }
                }
            }

            Assert.That(
                violations,
                Is.Empty,
                $"Audio import hygiene violations found:\n{string.Join("\n", violations)}");
        }

        [Test]
        public void LocalizationSettingsAndTables_UseAddressablesProviderAndExpectedLocalePolicy()
        {
            LocalizationSettings settings = LocalizationEditorSettings.ActiveSettings;
            Assert.That(settings, Is.Not.Null, "Active LocalizationSettings must be configured.");
            Assert.That(settings.ProjectLocale, Is.Not.Null);
            Assert.That(settings.ProjectLocale.Code, Is.EqualTo(EnglishLocaleCode));

            Locale englishLocale = settings.GetLocale(new LocaleIdentifier(EnglishLocaleCode));
            Locale koreanLocale = settings.GetLocale(new LocaleIdentifier(KoreanLocaleCode));
            Assert.That(englishLocale, Is.Not.Null);
            Assert.That(koreanLocale, Is.Not.Null);
            Assert.That(koreanLocale.FallbackCode, Is.EqualTo(EnglishLocaleCode));

            Assert.That(settings.StartupSelectors.Count, Is.GreaterThanOrEqualTo(2));
            Assert.That(settings.StartupSelectors[0], Is.InstanceOf<SystemLocaleSelector>());
            Assert.That(settings.StartupSelectors[1], Is.InstanceOf<SpecificLocaleSelector>());
            SpecificLocaleSelector fallbackSelector = (SpecificLocaleSelector)settings.StartupSelectors[1];
            Assert.That(fallbackSelector.LocaleId.Code, Is.EqualTo(EnglishLocaleCode));

            Assert.That(settings.DeferInitialization, Is.True);
            Assert.That(settings.Database.AssetProvider.Selected, Is.InstanceOf<AddressablesProvider>());
            string expectedProviderId = typeof(AddressablesProvider).FullName;

            string[] requiredCollections = { UiStringsTableName, UiAssetsTableName };
            for (int i = 0; i < requiredCollections.Length; i++)
            {
                string collectionName = requiredCollections[i];
                ResourceTableCollection collection = LocalizationEditorSettings.GetCollection(collectionName);
                Assert.That(collection, Is.Not.Null, $"Missing ResourceTableCollection '{collectionName}'.");
                Assert.That(collection.ProviderId, Is.EqualTo(expectedProviderId));
                Assert.That(collection.GetTable(new LocaleIdentifier(EnglishLocaleCode)), Is.Not.Null);
                Assert.That(collection.GetTable(new LocaleIdentifier(KoreanLocaleCode)), Is.Not.Null);
            }

            var requiredUiStringEntries = new (string Key, string English, string Korean)[]
            {
                ("Menu.Title", "Menu", "메뉴"),
                ("Menu.Bgm", "BGM", "배경음"),
                ("Menu.Sfx", "SFX", "효과음"),
                ("Menu.Language", "Language", "언어"),
                ("Common.On", "ON", "켜짐"),
                ("Common.Off", "OFF", "꺼짐"),
                ("Language.Title", "Language", "언어"),
                ("Language.CurrentName", "English", "한국어"),
                ("Boot.FatalError", "Unable to start the app. Please restart.", "앱을 시작할 수 없습니다. 다시 실행해 주세요.")
            };

            ResourceTableCollection uiStrings = LocalizationEditorSettings.GetCollection(UiStringsTableName);
            ResourceTable englishStrings = uiStrings.GetTable(new LocaleIdentifier(EnglishLocaleCode));
            ResourceTable koreanStrings = uiStrings.GetTable(new LocaleIdentifier(KoreanLocaleCode));
            for (int i = 0; i < requiredUiStringEntries.Length; i++)
            {
                (string key, string expectedEnglish, string expectedKorean) = requiredUiStringEntries[i];
                Assert.That(
                    englishStrings.GetEntry<StringEntry>(key)?.Value,
                    Is.EqualTo(expectedEnglish),
                    $"Unexpected English '{UiStringsTableName}' value for '{key}'.");
                Assert.That(
                    koreanStrings.GetEntry<StringEntry>(key)?.Value,
                    Is.EqualTo(expectedKorean),
                    $"Unexpected Korean '{UiStringsTableName}' value for '{key}'.");
            }

            AddressableAssetSettings aaSettings = AddressableAssetSettingsDefaultObject.Settings;
            Assert.That(aaSettings, Is.Not.Null);
            Assert.That(aaSettings.DefaultGroup.entries.Count, Is.EqualTo(0));

            Type analyzeRuleType = Type.GetType(ModuleTableAnalyzeRuleTypeName);
            Assert.That(analyzeRuleType, Is.Not.Null, $"Could not resolve '{ModuleTableAnalyzeRuleTypeName}'.");
            AnalyzeRule analyzeRule = (AnalyzeRule)Activator.CreateInstance(analyzeRuleType);
            List<AnalyzeRule.AnalyzeResult> results = analyzeRule.RefreshAnalysis(aaSettings);

            List<string> violations = new List<string>();
            for (int i = 0; i < results.Count; i++)
            {
                AnalyzeRule.AnalyzeResult result = results[i];
                if (result.severity == MessageType.Error || result.severity == MessageType.Warning)
                {
                    violations.Add($"[{result.severity}] {result.resultName}");
                }
            }

            Assert.That(
                violations,
                Is.Empty,
                $"Module Localization Addressables analyze violations found:\n{string.Join("\n", violations)}");
        }

        [Test]
        public void LocalizedPrimaryFonts_UseDynamicSdfIsolatedByLocaleAndUnreferencedByBootScene()
        {
            ResourceTableCollection uiAssets = LocalizationEditorSettings.GetCollection(UiAssetsTableName);
            Assert.That(uiAssets, Is.Not.Null);

            AddressableAssetSettings aaSettings = AddressableAssetSettingsDefaultObject.Settings;
            Assert.That(aaSettings, Is.Not.Null);

            string[] bootDependencies = AssetDatabase.GetDependencies(BootScenePath, recursive: true);
            HashSet<string> bootDependencySet = new HashSet<string>(bootDependencies, StringComparer.OrdinalIgnoreCase);

            string[] localeCodes = { EnglishLocaleCode, KoreanLocaleCode };
            HashSet<AddressableAssetGroup> localeGroups = new HashSet<AddressableAssetGroup>();
            HashSet<string> fontAssetPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < localeCodes.Length; i++)
            {
                string localeCode = localeCodes[i];
                ResourceTable table = uiAssets.GetTable(new LocaleIdentifier(localeCode));
                Assert.That(table, Is.Not.Null, $"Missing '{UiAssetsTableName}' table for '{localeCode}'.");

                AddressablesAssetEntry fontEntry = table.GetEntry<AddressablesAssetEntry>(PrimaryFontKeyName);
                Assert.That(fontEntry, Is.Not.Null, $"Missing Addressables '{PrimaryFontKeyName}' entry for '{localeCode}'.");
                Assert.That(fontEntry.Default, Is.Not.Empty);

                string fontAssetPath = AssetDatabase.GUIDToAssetPath(fontEntry.Default);
                Assert.That(fontAssetPath, Is.Not.Empty, $"Unresolvable GUID for '{PrimaryFontKeyName}' ({localeCode}).");
                Assert.That(fontAssetPaths.Add(fontAssetPath), Is.True, $"'{PrimaryFontKeyName}' must use distinct assets per locale.");

                FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<FontAsset>(fontAssetPath);
                Assert.That(fontAsset, Is.Not.Null, $"Expected FontAsset at '{fontAssetPath}'.");
                Assert.That(fontAsset.sourceFontFile, Is.Not.Null, $"{fontAssetPath}: Missing sourceFontFile.");
                Assert.That(fontAsset.atlasTexture, Is.Not.Null, $"{fontAssetPath}: Missing atlasTexture sub-asset.");
                Assert.That(fontAsset.material, Is.Not.Null, $"{fontAssetPath}: Missing material sub-asset.");
                Assert.That(fontAsset.atlasPopulationMode, Is.EqualTo(AtlasPopulationMode.Dynamic));
                Assert.That(fontAsset.isMultiAtlasTexturesEnabled, Is.True);

                AddressableAssetEntry aaEntry = aaSettings.FindAssetEntry(fontEntry.Default);
                Assert.That(aaEntry, Is.Not.Null, $"{fontAssetPath}: Must be marked Addressable.");
                Assert.That(aaEntry.parentGroup, Is.Not.SameAs(aaSettings.DefaultGroup));
                Assert.That(aaEntry.parentGroup.Name, Is.Not.EqualTo(SharedAssetsGroupName));
                Assert.That(localeGroups.Add(aaEntry.parentGroup), Is.True, $"Locale '{localeCode}' font must live in its own Addressables group.");

                string sourceFontPath = AssetDatabase.GetAssetPath(fontAsset.sourceFontFile);
                Assert.That(bootDependencySet.Contains(fontAssetPath), Is.False, $"{BootScenePath} must not directly depend on '{fontAssetPath}'.");
                Assert.That(bootDependencySet.Contains(sourceFontPath), Is.False, $"{BootScenePath} must not directly depend on '{sourceFontPath}'.");
            }
        }

        private static List<SpriteAtlas> CollectAndValidateSpriteAtlases(List<string> violations)
        {
            List<string> atlasPaths = FindAssetPaths("t:SpriteAtlas", UiAssetRoot);
            List<SpriteAtlas> atlases = new List<SpriteAtlas>();

            for (int i = 0; i < atlasPaths.Count; i++)
            {
                string atlasPath = atlasPaths[i];
                SpriteAtlas atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(atlasPath);
                if (atlas == null)
                {
                    violations.Add($"{atlasPath}: Failed to load SpriteAtlas asset.");
                    continue;
                }

                SpriteAtlasImporter importer = AssetImporter.GetAtPath(atlasPath) as SpriteAtlasImporter;
                if (importer == null)
                {
                    violations.Add($"{atlasPath}: Missing SpriteAtlasImporter.");
                    continue;
                }

                if (!importer.includeInBuild)
                {
                    violations.Add($"{atlasPath}: includeInBuild must be true.");
                }

                SpriteAtlasPackingSettings packingSettings = importer.packingSettings;
                if (packingSettings.enableRotation)
                {
                    violations.Add($"{atlasPath}: enableRotation must be false.");
                }

                if (packingSettings.enableTightPacking)
                {
                    violations.Add($"{atlasPath}: enableTightPacking must be false.");
                }

                if (atlas.spriteCount == 0)
                {
                    violations.Add($"{atlasPath}: spriteCount must be greater than 0.");
                }

                atlases.Add(atlas);
            }

            return atlases;
        }

        private static void ValidateUiSprites(List<SpriteAtlas> atlases, List<string> violations)
        {
            List<string> spritePaths = FindAssetPaths("t:Sprite", UiAssetRoot);

            for (int i = 0; i < spritePaths.Count; i++)
            {
                string spritePath = spritePaths[i];
                UnityEngine.Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(spritePath);
                int spriteCount = 0;
                for (int j = 0; j < subAssets.Length; j++)
                {
                    Sprite sprite = subAssets[j] as Sprite;
                    if (sprite == null)
                    {
                        continue;
                    }

                    spriteCount++;
                    Vector4 border = sprite.border;
                    Rect rect = sprite.rect;
                    if (border.x + border.z >= rect.width)
                    {
                        violations.Add($"{spritePath} ({sprite.name}): Horizontal 9-slice borders ({border.x} + {border.z}) must be less than width ({rect.width}).");
                    }

                    if (border.y + border.w >= rect.height)
                    {
                        violations.Add($"{spritePath} ({sprite.name}): Vertical 9-slice borders ({border.y} + {border.w}) must be less than height ({rect.height}).");
                    }

                    bool boundToAtlas = false;
                    for (int k = 0; k < atlases.Count; k++)
                    {
                        if (atlases[k].CanBindTo(sprite))
                        {
                            boundToAtlas = true;
                            break;
                        }
                    }

                    if (!boundToAtlas)
                    {
                        violations.Add($"{spritePath} ({sprite.name}): Sprite must be packed into a UI SpriteAtlas.");
                    }
                }

                if (spriteCount == 0)
                {
                    violations.Add($"{spritePath}: Failed to load any Sprite sub-asset.");
                }
            }
        }

        private static void ValidatePortraitPanelSettings(HashSet<PanelSettings> validatedPanelSettings, List<string> violations)
        {
            List<string> panelSettingsPaths = FindAssetPaths("t:PanelSettings", UiAssetRoot);
            Assert.That(panelSettingsPaths, Is.Not.Empty, $"Expected at least one PanelSettings asset under '{UiAssetRoot}'.");

            for (int i = 0; i < panelSettingsPaths.Count; i++)
            {
                string path = panelSettingsPaths[i];
                PanelSettings panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(path);
                if (panelSettings == null)
                {
                    violations.Add($"{path}: Failed to load PanelSettings asset.");
                    continue;
                }

                if (validatedPanelSettings.Add(panelSettings))
                {
                    ValidatePanelSettings(panelSettings, path, violations);
                }
            }
        }

        private static void ValidatePanelSettings(PanelSettings panelSettings, string path, List<string> violations)
        {
            Vector2Int expectedResolution = new Vector2Int(PortraitReferenceWidth, PortraitReferenceHeight);
            if (panelSettings.scaleMode != PanelScaleMode.ScaleWithScreenSize)
            {
                violations.Add($"{path}: scaleMode must be ScaleWithScreenSize.");
            }

            if (panelSettings.referenceResolution != expectedResolution)
            {
                violations.Add($"{path}: referenceResolution must be {PortraitReferenceWidth}x{PortraitReferenceHeight}.");
            }

            if (Mathf.Abs(panelSettings.match - PortraitMatch) > 0.001f)
            {
                violations.Add($"{path}: match must be {PortraitMatch:0.0}.");
            }
        }

        private static void ValidateBootSceneMinimalism(string scenePath, Scene bootScene, int uiDocumentCount, List<string> violations)
        {
            if (FindComponentsInScene<Starter>(bootScene).Count != 1)
            {
                violations.Add($"{scenePath}: Boot scene must contain exactly one Starter.");
            }

            if (FindComponentsInScene<TransitionCoverView>(bootScene).Count != 1)
            {
                violations.Add($"{scenePath}: Boot scene must contain exactly one TransitionCoverView.");
            }

            if (FindComponentsInScene<AudioSource>(bootScene).Count != 0)
            {
                violations.Add($"{scenePath}: Boot scene must not contain AudioSource components.");
            }

            if (FindComponentsInScene<AudioListener>(bootScene).Count != 0)
            {
                violations.Add($"{scenePath}: Boot scene must not contain AudioListener components.");
            }

            if (uiDocumentCount != 1)
            {
                violations.Add($"{scenePath}: Boot scene must contain only TransitionCoverView's UIDocument (found {uiDocumentCount}).");
            }
        }

        private static void ValidateAudioFolder(
            string folderPath,
            AudioClipLoadType expectedLoadType,
            AudioCompressionFormat expectedCompressionFormat,
            bool requirePreloadAudioData,
            bool forbidLoadInBackground,
            List<string> violations)
        {
            List<string> clipPaths = FindAssetPaths("t:AudioClip", folderPath);
            for (int i = 0; i < clipPaths.Count; i++)
            {
                string clipPath = clipPaths[i];
                AudioImporter importer = AssetImporter.GetAtPath(clipPath) as AudioImporter;
                if (importer == null)
                {
                    violations.Add($"{clipPath}: Missing AudioImporter.");
                    continue;
                }

                if (importer.forceToMono)
                {
                    violations.Add($"{clipPath}: forceToMono must be false.");
                }

                if (importer.ambisonic)
                {
                    violations.Add($"{clipPath}: ambisonic must be false.");
                }

                AudioImporterSampleSettings settings = importer.defaultSampleSettings;
                if (settings.loadType != expectedLoadType)
                {
                    violations.Add($"{clipPath}: loadType must be {expectedLoadType}.");
                }

                if (settings.compressionFormat != expectedCompressionFormat)
                {
                    violations.Add($"{clipPath}: compressionFormat must be {expectedCompressionFormat}.");
                }

                if (settings.sampleRateSetting != AudioSampleRateSetting.PreserveSampleRate)
                {
                    violations.Add($"{clipPath}: sampleRateSetting must be PreserveSampleRate.");
                }

                if (forbidLoadInBackground && importer.loadInBackground)
                {
                    violations.Add($"{clipPath}: loadInBackground must be false.");
                }

                if (requirePreloadAudioData && !settings.preloadAudioData)
                {
                    violations.Add($"{clipPath}: preloadAudioData must be true.");
                }
            }
        }

        private static List<string> FindAssetPaths(string filter, params string[] searchFolders)
        {
            string[] guids = AssetDatabase.FindAssets(filter, searchFolders);
            HashSet<string> visited = new HashSet<string>(StringComparer.Ordinal);
            List<string> paths = new List<string>(guids.Length);

            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (visited.Add(path))
                {
                    paths.Add(path);
                }
            }

            return paths;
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

        private static List<TComponent> FindComponentsInScene<TComponent>(Scene scene)
            where TComponent : Component
        {
            List<TComponent> results = new List<TComponent>();
            GameObject[] rootObjects = scene.GetRootGameObjects();
            for (int i = 0; i < rootObjects.Length; i++)
            {
                results.AddRange(rootObjects[i].GetComponentsInChildren<TComponent>(includeInactive: true));
            }

            return results;
        }
    }
}
