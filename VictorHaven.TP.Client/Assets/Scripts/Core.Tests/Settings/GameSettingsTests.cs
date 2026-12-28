using System;
using System.Collections.Generic;
using Core.Settings;
using NUnit.Framework;

namespace Core.Tests.Settings
{
    public sealed class GameSettingsTests
    {
        [Test]
        public void Constructor_NullRepository_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new GameSettings(GameSettingsData.Default, null));
        }

        [Test]
        public void Load_NullRepository_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => GameSettings.Load(null));
        }

        [TestCase(true, true, null, null)]
        [TestCase(true, false, "en", "en")]
        [TestCase(false, true, " ko ", "ko")]
        [TestCase(false, false, "   ", null)]
        [TestCase(true, true, "", null)]
        public void Load_InitializesStateAndNormalizesLanguageFromRepository(
            bool isBgmEnabled,
            bool isSfxEnabled,
            string storedLanguageCode,
            string expectedLanguageCode)
        {
            var repository = new FakeGameSettingsRepository(
                new GameSettingsData(isBgmEnabled, isSfxEnabled, storedLanguageCode));

            GameSettings settings = GameSettings.Load(repository);

            Assert.That(settings.IsBgmEnabled, Is.EqualTo(isBgmEnabled));
            Assert.That(settings.IsSfxEnabled, Is.EqualTo(isSfxEnabled));
            Assert.That(settings.LanguageCode, Is.EqualTo(expectedLanguageCode));
            Assert.That(repository.SavedSettings.Count, Is.EqualTo(0));
        }

        [Test]
        public void SetBgmEnabled_WhenChanged_SavesUpdatedDataPreservingLanguageAndRaisesOnlyBgmEvent()
        {
            var repository = new FakeGameSettingsRepository(
                new GameSettingsData(isBgmEnabled: true, isSfxEnabled: false, languageCode: "ko"));
            GameSettings settings = GameSettings.Load(repository);
            var bgmChanges = new List<bool>();
            var sfxChanges = new List<bool>();
            var languageChanges = new List<string>();
            settings.BgmEnabledChanged += value => bgmChanges.Add(value);
            settings.SfxEnabledChanged += value => sfxChanges.Add(value);
            settings.LanguageCodeChanged += value => languageChanges.Add(value);

            settings.SetBgmEnabled(false);

            Assert.That(settings.IsBgmEnabled, Is.False);
            Assert.That(settings.IsSfxEnabled, Is.False);
            Assert.That(settings.LanguageCode, Is.EqualTo("ko"));
            Assert.That(
                repository.SavedSettings,
                Is.EqualTo(new[] { new GameSettingsData(isBgmEnabled: false, isSfxEnabled: false, languageCode: "ko") }));
            Assert.That(bgmChanges, Is.EqualTo(new[] { false }));
            Assert.That(sfxChanges, Is.Empty);
            Assert.That(languageChanges, Is.Empty);
        }

        [Test]
        public void SetSfxEnabled_WhenChanged_SavesUpdatedDataPreservingLanguageAndRaisesOnlySfxEvent()
        {
            var repository = new FakeGameSettingsRepository(
                new GameSettingsData(isBgmEnabled: false, isSfxEnabled: true, languageCode: "en"));
            GameSettings settings = GameSettings.Load(repository);
            var bgmChanges = new List<bool>();
            var sfxChanges = new List<bool>();
            var languageChanges = new List<string>();
            settings.BgmEnabledChanged += value => bgmChanges.Add(value);
            settings.SfxEnabledChanged += value => sfxChanges.Add(value);
            settings.LanguageCodeChanged += value => languageChanges.Add(value);

            settings.SetSfxEnabled(false);

            Assert.That(settings.IsBgmEnabled, Is.False);
            Assert.That(settings.IsSfxEnabled, Is.False);
            Assert.That(settings.LanguageCode, Is.EqualTo("en"));
            Assert.That(
                repository.SavedSettings,
                Is.EqualTo(new[] { new GameSettingsData(isBgmEnabled: false, isSfxEnabled: false, languageCode: "en") }));
            Assert.That(bgmChanges, Is.Empty);
            Assert.That(sfxChanges, Is.EqualTo(new[] { false }));
            Assert.That(languageChanges, Is.Empty);
        }

        [Test]
        public void SetLanguageCode_WhenChanged_SavesUpdatedDataPreservingAudioAndRaisesOnlyLanguageEvent()
        {
            var repository = new FakeGameSettingsRepository(
                new GameSettingsData(isBgmEnabled: false, isSfxEnabled: true, languageCode: null));
            GameSettings settings = GameSettings.Load(repository);
            var bgmChanges = new List<bool>();
            var sfxChanges = new List<bool>();
            var languageChanges = new List<string>();
            settings.BgmEnabledChanged += value => bgmChanges.Add(value);
            settings.SfxEnabledChanged += value => sfxChanges.Add(value);
            settings.LanguageCodeChanged += value => languageChanges.Add(value);

            settings.SetLanguageCode(" ko ");

            Assert.That(settings.IsBgmEnabled, Is.False);
            Assert.That(settings.IsSfxEnabled, Is.True);
            Assert.That(settings.LanguageCode, Is.EqualTo("ko"));
            Assert.That(
                repository.SavedSettings,
                Is.EqualTo(new[] { new GameSettingsData(isBgmEnabled: false, isSfxEnabled: true, languageCode: "ko") }));
            Assert.That(bgmChanges, Is.Empty);
            Assert.That(sfxChanges, Is.Empty);
            Assert.That(languageChanges, Is.EqualTo(new[] { "ko" }));
        }

        [Test]
        public void SetBgmEnabled_WhenUnchanged_DoesNotSaveOrRaiseEvent()
        {
            var repository = new FakeGameSettingsRepository(GameSettingsData.Default);
            GameSettings settings = GameSettings.Load(repository);
            int eventCount = 0;
            settings.BgmEnabledChanged += _ => eventCount++;

            settings.SetBgmEnabled(true);

            Assert.That(repository.SavedSettings, Is.Empty);
            Assert.That(eventCount, Is.EqualTo(0));
        }

        [Test]
        public void SetSfxEnabled_WhenUnchanged_DoesNotSaveOrRaiseEvent()
        {
            var repository = new FakeGameSettingsRepository(GameSettingsData.Default);
            GameSettings settings = GameSettings.Load(repository);
            int eventCount = 0;
            settings.SfxEnabledChanged += _ => eventCount++;

            settings.SetSfxEnabled(true);

            Assert.That(repository.SavedSettings, Is.Empty);
            Assert.That(eventCount, Is.EqualTo(0));
        }

        [Test]
        public void SetLanguageCode_WhenUnchanged_DoesNotSaveOrRaiseEvent()
        {
            var repository = new FakeGameSettingsRepository(
                new GameSettingsData(isBgmEnabled: true, isSfxEnabled: true, languageCode: "ko"));
            GameSettings settings = GameSettings.Load(repository);
            int eventCount = 0;
            settings.LanguageCodeChanged += _ => eventCount++;

            settings.SetLanguageCode(" ko ");

            Assert.That(repository.SavedSettings, Is.Empty);
            Assert.That(eventCount, Is.EqualTo(0));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void SetLanguageCode_NullOrWhitespace_ThrowsArgumentException(string languageCode)
        {
            var repository = new FakeGameSettingsRepository(GameSettingsData.Default);
            GameSettings settings = GameSettings.Load(repository);

            Assert.Throws<ArgumentException>(() => settings.SetLanguageCode(languageCode));
            Assert.That(repository.SavedSettings, Is.Empty);
        }

        private sealed class FakeGameSettingsRepository : IGameSettingsRepository
        {
            private readonly GameSettingsData _loadedSettings;

            public List<GameSettingsData> SavedSettings { get; } = new List<GameSettingsData>();

            public FakeGameSettingsRepository(GameSettingsData loadedSettings)
            {
                _loadedSettings = loadedSettings;
            }

            public GameSettingsData Load()
            {
                return _loadedSettings;
            }

            public void Save(GameSettingsData settings)
            {
                SavedSettings.Add(settings);
            }
        }
    }
}
