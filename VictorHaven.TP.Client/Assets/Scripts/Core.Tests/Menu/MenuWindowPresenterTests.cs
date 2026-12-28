using System;
using System.Collections.Generic;
using Core.Language;
using Core.Menu;
using Core.Settings;
using NUnit.Framework;

namespace Core.Tests.Menu
{
    public sealed class MenuWindowPresenterTests
    {
        [Test]
        public void Constructor_NullView_ThrowsArgumentNullException()
        {
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var languageWindowOpener = new FakeLanguageWindowOpener();

            Assert.Throws<ArgumentNullException>(() => new MenuWindowPresenter(null, gameSettings, languageWindowOpener));
        }

        [Test]
        public void Constructor_NullGameSettings_ThrowsArgumentNullException()
        {
            var fakeView = new FakeMenuWindowView();
            var languageWindowOpener = new FakeLanguageWindowOpener();

            Assert.Throws<ArgumentNullException>(() => new MenuWindowPresenter(fakeView, null, languageWindowOpener));
        }

        [Test]
        public void Constructor_NullLanguageWindowOpener_ThrowsArgumentNullException()
        {
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);

            Assert.Throws<ArgumentNullException>(() => new MenuWindowPresenter(fakeView, gameSettings, null));
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void Enter_SynchronizesInitialGameSettingsState(bool isBgmEnabled, bool isSfxEnabled)
        {
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(new GameSettingsData(isBgmEnabled, isSfxEnabled, languageCode: null));
            var languageWindowOpener = new FakeLanguageWindowOpener();
            using var presenter = new MenuWindowPresenter(fakeView, gameSettings, languageWindowOpener);

            presenter.Enter();

            Assert.That(fakeView.BgmUpdates, Is.EqualTo(new[] { isBgmEnabled }));
            Assert.That(fakeView.SfxUpdates, Is.EqualTo(new[] { isSfxEnabled }));
        }

        [Test]
        public void Enter_CalledTwice_SynchronizesAndSubscribesOnce()
        {
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var languageWindowOpener = new FakeLanguageWindowOpener();
            using var presenter = new MenuWindowPresenter(fakeView, gameSettings, languageWindowOpener);

            presenter.Enter();
            presenter.Enter();

            Assert.That(fakeView.BgmUpdates.Count, Is.EqualTo(1));
            Assert.That(fakeView.SfxUpdates.Count, Is.EqualTo(1));
            Assert.That(fakeView.BgmToggleSubscriberCount, Is.EqualTo(1));
            Assert.That(fakeView.SfxToggleSubscriberCount, Is.EqualTo(1));
            Assert.That(fakeView.LanguageButtonSubscriberCount, Is.EqualTo(1));
            Assert.That(fakeView.CloseButtonSubscriberCount, Is.EqualTo(1));
        }

        [Test]
        public void ToggleEvents_AfterEnter_PersistThroughGameSettings()
        {
            var fakeView = new FakeMenuWindowView();
            var repository = new FakeGameSettingsRepository(GameSettingsData.Default);
            var gameSettings = GameSettings.Load(repository);
            var languageWindowOpener = new FakeLanguageWindowOpener();
            using var presenter = new MenuWindowPresenter(fakeView, gameSettings, languageWindowOpener);
            presenter.Enter();

            fakeView.ChangeBgmToggle(false);
            fakeView.ChangeSfxToggle(false);

            Assert.That(gameSettings.IsBgmEnabled, Is.False);
            Assert.That(gameSettings.IsSfxEnabled, Is.False);
            Assert.That(
                repository.SavedSettings,
                Is.EqualTo(new[]
                {
                    new GameSettingsData(isBgmEnabled: false, isSfxEnabled: true, languageCode: null),
                    new GameSettingsData(isBgmEnabled: false, isSfxEnabled: false, languageCode: null)
                }));
        }

        [Test]
        public void ExternalGameSettingsChanges_AfterEnter_UpdateView()
        {
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var languageWindowOpener = new FakeLanguageWindowOpener();
            using var presenter = new MenuWindowPresenter(fakeView, gameSettings, languageWindowOpener);
            presenter.Enter();

            gameSettings.SetBgmEnabled(false);
            gameSettings.SetSfxEnabled(false);

            Assert.That(fakeView.BgmUpdates, Is.EqualTo(new[] { true, false }));
            Assert.That(fakeView.SfxUpdates, Is.EqualTo(new[] { true, false }));
        }

        [Test]
        public void LanguageButtonClicked_AfterEnter_OpensLanguageWindow()
        {
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var languageWindowOpener = new FakeLanguageWindowOpener();
            using var presenter = new MenuWindowPresenter(fakeView, gameSettings, languageWindowOpener);
            presenter.Enter();

            fakeView.ClickLanguageButton();

            Assert.That(languageWindowOpener.OpenCallCount, Is.EqualTo(1));
        }

        [Test]
        public void CloseButtonClicked_AfterEnter_ClosesViewOnce()
        {
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var languageWindowOpener = new FakeLanguageWindowOpener();
            using var presenter = new MenuWindowPresenter(fakeView, gameSettings, languageWindowOpener);
            presenter.Enter();

            fakeView.ClickCloseButton();

            Assert.That(fakeView.CloseCallCount, Is.EqualTo(1));
        }

        [Test]
        public void Dispose_BeforeEnter_DoesNotThrowAndBlocksSubsequentEnter()
        {
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var languageWindowOpener = new FakeLanguageWindowOpener();
            var presenter = new MenuWindowPresenter(fakeView, gameSettings, languageWindowOpener);

            Assert.DoesNotThrow(presenter.Dispose);
            Assert.That(fakeView.BgmToggleSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.SfxToggleSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.LanguageButtonSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.CloseButtonSubscriberCount, Is.EqualTo(0));
            Assert.Throws<ObjectDisposedException>(presenter.Enter);
        }

        [Test]
        public void Dispose_AfterEnter_UnsubscribesFromViewAndGameSettingsAndBlocksSubsequentEnter()
        {
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var languageWindowOpener = new FakeLanguageWindowOpener();
            var presenter = new MenuWindowPresenter(fakeView, gameSettings, languageWindowOpener);
            presenter.Enter();

            presenter.Dispose();
            presenter.Dispose();
            gameSettings.SetBgmEnabled(false);
            gameSettings.SetSfxEnabled(false);
            fakeView.ClickLanguageButton();

            Assert.That(fakeView.BgmToggleSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.SfxToggleSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.LanguageButtonSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.CloseButtonSubscriberCount, Is.EqualTo(0));
            Assert.That(languageWindowOpener.OpenCallCount, Is.EqualTo(0));
            Assert.That(fakeView.BgmUpdates, Is.EqualTo(new[] { true }));
            Assert.That(fakeView.SfxUpdates, Is.EqualTo(new[] { true }));
            Assert.Throws<ObjectDisposedException>(presenter.Enter);
        }

        private static GameSettings CreateGameSettings(GameSettingsData initialData)
        {
            return GameSettings.Load(new FakeGameSettingsRepository(initialData));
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

        private sealed class FakeLanguageWindowOpener : ILanguageWindowOpener
        {
            public int OpenCallCount { get; private set; }

            public void Open()
            {
                OpenCallCount++;
            }
        }

        private sealed class FakeMenuWindowView : IMenuWindowView
        {
            private Action<bool> _bgmToggleChanged;
            private Action<bool> _sfxToggleChanged;
            private Action _languageButtonClicked;
            private Action _closeButtonClicked;

            public List<bool> BgmUpdates { get; } = new List<bool>();
            public List<bool> SfxUpdates { get; } = new List<bool>();
            public int CloseCallCount { get; private set; }
            public int BgmToggleSubscriberCount => _bgmToggleChanged?.GetInvocationList().Length ?? 0;
            public int SfxToggleSubscriberCount => _sfxToggleChanged?.GetInvocationList().Length ?? 0;
            public int LanguageButtonSubscriberCount => _languageButtonClicked?.GetInvocationList().Length ?? 0;
            public int CloseButtonSubscriberCount => _closeButtonClicked?.GetInvocationList().Length ?? 0;

            public event Action<bool> BgmToggleChanged
            {
                add => _bgmToggleChanged += value;
                remove => _bgmToggleChanged -= value;
            }

            public event Action<bool> SfxToggleChanged
            {
                add => _sfxToggleChanged += value;
                remove => _sfxToggleChanged -= value;
            }

            public event Action LanguageButtonClicked
            {
                add => _languageButtonClicked += value;
                remove => _languageButtonClicked -= value;
            }

            public event Action CloseButtonClicked
            {
                add => _closeButtonClicked += value;
                remove => _closeButtonClicked -= value;
            }

            public void SetBgmEnabled(bool isEnabled)
            {
                BgmUpdates.Add(isEnabled);
            }

            public void SetSfxEnabled(bool isEnabled)
            {
                SfxUpdates.Add(isEnabled);
            }

            public void Close()
            {
                CloseCallCount++;
            }

            public void ChangeBgmToggle(bool isEnabled)
            {
                _bgmToggleChanged?.Invoke(isEnabled);
            }

            public void ChangeSfxToggle(bool isEnabled)
            {
                _sfxToggleChanged?.Invoke(isEnabled);
            }

            public void ClickLanguageButton()
            {
                _languageButtonClicked?.Invoke();
            }

            public void ClickCloseButton()
            {
                _closeButtonClicked?.Invoke();
            }
        }
    }
}
