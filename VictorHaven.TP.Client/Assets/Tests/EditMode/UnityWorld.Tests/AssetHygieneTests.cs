using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;

namespace UnityWorld.Tests
{
    public sealed class AssetHygieneTests
    {
        private const string VendorLayerLabPrefix = "Assets/Layer Lab/";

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
    }
}
