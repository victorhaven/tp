using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

namespace UnityWorld.Tests
{
    public sealed class AssetHygieneTests
    {
        private const string VendorLayerLabPrefix = "Assets/Layer Lab/";
        private const string UiAssetRoot = "Assets/UI";

        private static readonly string[] ProjectOwnedRoots =
        {
            "Assets/Scenes",
            "Assets/Addressables",
            "Assets/Audio",
            "Assets/UI",
            "Assets/Scripts"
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

        private static List<SpriteAtlas> CollectAndValidateSpriteAtlases(List<string> violations)
        {
            string[] atlasGuids = AssetDatabase.FindAssets("t:SpriteAtlas", new[] { UiAssetRoot });
            HashSet<string> visitedPaths = new HashSet<string>(StringComparer.Ordinal);
            List<SpriteAtlas> atlases = new List<SpriteAtlas>();

            for (int i = 0; i < atlasGuids.Length; i++)
            {
                string atlasPath = AssetDatabase.GUIDToAssetPath(atlasGuids[i]);
                if (!visitedPaths.Add(atlasPath))
                {
                    continue;
                }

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
            string[] spriteGuids = AssetDatabase.FindAssets("t:Sprite", new[] { UiAssetRoot });
            HashSet<string> visitedPaths = new HashSet<string>(StringComparer.Ordinal);

            for (int i = 0; i < spriteGuids.Length; i++)
            {
                string spritePath = AssetDatabase.GUIDToAssetPath(spriteGuids[i]);
                if (!visitedPaths.Add(spritePath))
                {
                    continue;
                }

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
    }
}
