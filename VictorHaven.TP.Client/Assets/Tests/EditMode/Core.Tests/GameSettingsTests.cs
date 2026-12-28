using System;
using System.Collections.Generic;
using Core.Settings;
using NUnit.Framework;

namespace Core.Tests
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

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void Load_InitializesStateFromRepository(bool isBgmEnabled, bool isSfxEnabled)
        {
            var repository = new FakeGameSettingsRepository(new GameSettingsData(isBgmEnabled, isSfxEnabled));

            GameSettings settings = GameSettings.Load(repository);

            Assert.That(settings.IsBgmEnabled, Is.EqualTo(isBgmEnabled));
            Assert.That(settings.IsSfxEnabled, Is.EqualTo(isSfxEnabled));
            Assert.That(repository.SavedSettings.Count, Is.EqualTo(0));
        }

        [Test]
        public void SetBgmEnabled_WhenChanged_SavesUpdatedDataAndRaisesOnlyBgmEvent()
        {
            var repository = new FakeGameSettingsRepository(new GameSettingsData(isBgmEnabled: true, isSfxEnabled: false));
            GameSettings settings = GameSettings.Load(repository);
            var bgmChanges = new List<bool>();
            var sfxChanges = new List<bool>();
            settings.BgmEnabledChanged += value => bgmChanges.Add(value);
            settings.SfxEnabledChanged += value => sfxChanges.Add(value);

            settings.SetBgmEnabled(false);

            Assert.That(settings.IsBgmEnabled, Is.False);
            Assert.That(settings.IsSfxEnabled, Is.False);
            Assert.That(repository.SavedSettings, Is.EqualTo(new[] { new GameSettingsData(isBgmEnabled: false, isSfxEnabled: false) }));
            Assert.That(bgmChanges, Is.EqualTo(new[] { false }));
            Assert.That(sfxChanges, Is.Empty);
        }

        [Test]
        public void SetSfxEnabled_WhenChanged_SavesUpdatedDataAndRaisesOnlySfxEvent()
        {
            var repository = new FakeGameSettingsRepository(new GameSettingsData(isBgmEnabled: false, isSfxEnabled: true));
            GameSettings settings = GameSettings.Load(repository);
            var bgmChanges = new List<bool>();
            var sfxChanges = new List<bool>();
            settings.BgmEnabledChanged += value => bgmChanges.Add(value);
            settings.SfxEnabledChanged += value => sfxChanges.Add(value);

            settings.SetSfxEnabled(false);

            Assert.That(settings.IsBgmEnabled, Is.False);
            Assert.That(settings.IsSfxEnabled, Is.False);
            Assert.That(repository.SavedSettings, Is.EqualTo(new[] { new GameSettingsData(isBgmEnabled: false, isSfxEnabled: false) }));
            Assert.That(bgmChanges, Is.Empty);
            Assert.That(sfxChanges, Is.EqualTo(new[] { false }));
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
