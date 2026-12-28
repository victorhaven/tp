using System.IO;
using Unity.Localization;
using Unity.Localization.Editor;
using Unity.Localization.Providers;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditorInternal;
using UnityEngine;

namespace UnityWorld.Editor.Localization
{
    // Why: Unity 6.7 (UUM-168829) deserializes LocalizationSettings during the first cold-start Domain Reload before Unity.Localization loads, causing AssetProvider.OnAfterDeserialize to drop AddressablesProvider in memory; reading the on-disk asset via LoadSerializedFileAndForget restores missing providers without dirtying the asset.
    public sealed class LocalizationSettingsProviderRestorer : IPreprocessBuildWithReport
    {
        public int callbackOrder => -100;

        [InitializeOnLoadMethod]
        private static void RegisterRestoreHooks()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            EditorApplication.delayCall -= OnEditorDelayCall;
            EditorApplication.delayCall += OnEditorDelayCall;
        }

        private static void OnEditorDelayCall()
        {
            RestoreActiveSettingsIfNeeded();
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode)
            {
                RestoreActiveSettingsIfNeeded();
            }
        }

        public void OnPreprocessBuild(BuildReport report)
        {
            RestoreActiveSettingsIfNeeded();
        }

        public static bool RestoreActiveSettingsIfNeeded()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                return false;
            }

            LocalizationSettings activeSettings = LocalizationEditorSettings.ActiveSettings;
            if (activeSettings == null || EditorUtility.IsDirty(activeSettings))
            {
                return false;
            }

            AssetProvider activeProvider = activeSettings.Database?.AssetProvider;
            if (activeProvider == null)
            {
                return false;
            }

            string assetPath = AssetDatabase.GetAssetPath(activeSettings);
            if (string.IsNullOrEmpty(assetPath))
            {
                return false;
            }

            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            string fullPath = Path.GetFullPath(Path.Combine(projectRoot ?? string.Empty, assetPath));
            if (!File.Exists(fullPath))
            {
                return false;
            }

            LocalizationSettings previousInstance = LocalizationSettings.Instance;
            UnityEngine.Object[] loadedObjects = null;
            bool restored = false;

            try
            {
                if (previousInstance == null)
                {
                    LocalizationSettings.Instance = activeSettings;
                }

                loadedObjects = InternalEditorUtility.LoadSerializedFileAndForget(fullPath);
                if (loadedObjects == null || loadedObjects.Length == 0)
                {
                    return false;
                }

                LocalizationSettings persistedSettings = FindLocalizationSettings(loadedObjects);
                AssetProvider persistedProvider = persistedSettings?.Database?.AssetProvider;
                if (!ShouldRestoreProviders(activeProvider, persistedProvider))
                {
                    return false;
                }

                activeSettings.Database.ReleaseAllAssets();
                ReplaceProviders(activeProvider, persistedProvider);
                EditorUtility.ClearDirty(activeSettings);
                restored = true;
                return true;
            }
            finally
            {
                if (loadedObjects != null)
                {
                    for (int i = 0; i < loadedObjects.Length; i++)
                    {
                        if (loadedObjects[i] != null)
                        {
                            UnityEngine.Object.DestroyImmediate(loadedObjects[i]);
                        }
                    }
                }

                LocalizationSettings.Instance = restored ? activeSettings : previousInstance;
            }
        }

        private static LocalizationSettings FindLocalizationSettings(UnityEngine.Object[] loadedObjects)
        {
            for (int i = 0; i < loadedObjects.Length; i++)
            {
                if (loadedObjects[i] is LocalizationSettings settings)
                {
                    return settings;
                }
            }

            return null;
        }

        private static bool ShouldRestoreProviders(AssetProvider targetProvider, AssetProvider persistedProvider)
        {
            if (persistedProvider == null || persistedProvider.Providers.Count == 0)
            {
                return false;
            }

            bool hasMissingProviders = targetProvider.Providers.Count < persistedProvider.Providers.Count;
            bool hasMissingSelection = persistedProvider.Selected != null && targetProvider.Selected == null;
            return hasMissingProviders || hasMissingSelection;
        }

        private static void ReplaceProviders(AssetProvider targetProvider, AssetProvider persistedProvider)
        {
            for (int i = targetProvider.Providers.Count - 1; i >= 0; i--)
            {
                targetProvider.RemoveProvider(targetProvider.Providers[i]);
            }

            for (int i = 0; i < persistedProvider.Providers.Count; i++)
            {
                IAssetProvider provider = persistedProvider.Providers[i];
                if (provider != null)
                {
                    targetProvider.AddProvider(provider);
                }
            }

            targetProvider.Selected = persistedProvider.Selected;
        }
    }
}
