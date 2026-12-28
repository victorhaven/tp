using NUnit.Framework;
using Unity.Localization;
using Unity.Localization.Editor;
using Unity.Localization.Providers;
using UnityEditor;
using UnityEngine.Localization.Addressables;
using UnityEngine.TextCore.Text;
using UnityWorld.Editor.Localization;

namespace UnityWorld.Tests.Editor.Localization
{
    public sealed class LocalizationSettingsProviderRestorerTests
    {
        [TearDown]
        public void TearDown()
        {
            LocalizationSettings currentSettings = LocalizationEditorSettings.ActiveSettings;
            if (currentSettings != null)
            {
                EditorUtility.ClearDirty(currentSettings);
                LocalizationSettingsProviderRestorer.RestoreActiveSettingsIfNeeded();
            }
        }

        [Test]
        public void RestoreActiveSettingsIfNeeded_WhenProvidersIntact_ReturnsFalseAndKeepsSelection()
        {
            LocalizationSettings settings = LocalizationEditorSettings.ActiveSettings;
            Assert.That(settings, Is.Not.Null);
            Assert.That(settings.Database.AssetProvider.Selected, Is.InstanceOf<AddressablesProvider>());

            bool restored = LocalizationSettingsProviderRestorer.RestoreActiveSettingsIfNeeded();

            Assert.That(restored, Is.False);
            Assert.That(settings.Database.AssetProvider.Selected, Is.InstanceOf<AddressablesProvider>());
        }

        [Test]
        public void RestoreActiveSettingsIfNeeded_WhenProviderStrippedAndClean_RestoresFromDisk()
        {
            LocalizationSettings settings = LocalizationEditorSettings.ActiveSettings;
            Assert.That(settings, Is.Not.Null);

            RemoveAddressablesProvider(settings);
            EditorUtility.ClearDirty(settings);
            Assert.That(settings.Database.AssetProvider.Providers.Count, Is.EqualTo(0));

            bool restored = LocalizationSettingsProviderRestorer.RestoreActiveSettingsIfNeeded();

            Assert.That(restored, Is.True);
            LocalizationSettings currentSettings = LocalizationEditorSettings.ActiveSettings;
            Assert.That(currentSettings.Database.AssetProvider.Selected, Is.InstanceOf<AddressablesProvider>());
            Assert.That(EditorUtility.IsDirty(currentSettings), Is.False);

            string resolvedTitle = LocalizationSettings.Instance.Database.GetLocalizedString("UI_Strings", "Menu.Title");
            Assert.That(resolvedTitle, Is.EqualTo("Menu").Or.EqualTo("메뉴"));

            FontAsset resolvedFont = LocalizationSettings.Instance.Database.GetLocalizedAsset<FontAsset>("UI_Assets", "PrimaryFont");
            Assert.That(resolvedFont, Is.Not.Null);
        }

        [Test]
        public void RestoreActiveSettingsIfNeeded_WhenSettingsDirty_DoesNotOverwriteUnsavedEdits()
        {
            LocalizationSettings settings = LocalizationEditorSettings.ActiveSettings;
            Assert.That(settings, Is.Not.Null);

            RemoveAddressablesProvider(settings);
            EditorUtility.SetDirty(settings);
            Assert.That(EditorUtility.IsDirty(settings), Is.True);

            bool restored = LocalizationSettingsProviderRestorer.RestoreActiveSettingsIfNeeded();

            Assert.That(restored, Is.False);
            Assert.That(settings.Database.AssetProvider.Providers.Count, Is.EqualTo(0));
        }

        private static void RemoveAddressablesProvider(LocalizationSettings settings)
        {
            AssetProvider assetProvider = settings.Database.AssetProvider;
            AddressablesProvider addressablesProvider = assetProvider.GetProvider<AddressablesProvider>();
            Assert.That(addressablesProvider, Is.Not.Null);
            assetProvider.RemoveProvider(addressablesProvider);
        }
    }
}
