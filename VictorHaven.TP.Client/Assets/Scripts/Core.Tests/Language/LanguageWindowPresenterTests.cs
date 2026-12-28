using System;
using System.Collections.Generic;
using Core.Language;
using Core.Settings;
using NUnit.Framework;

namespace Core.Tests.Language
{
    public sealed class LanguageWindowPresenterTests
    {
        [Test]
        public void Constructor_NullView_ThrowsArgumentNullException()
        {
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var languageSwitcher = new FakeLanguageSwitcher("en");

            Assert.Throws<ArgumentNullException>(() => new LanguageWindowPresenter(null, gameSettings, languageSwitcher));
        }

        [Test]
        public void Constructor_NullGameSettings_ThrowsArgumentNullException()
        {
            var fakeView = new FakeLanguageWindowView();
            var languageSwitcher = new FakeLanguageSwitcher("en");

            Assert.Throws<ArgumentNullException>(() => new LanguageWindowPresenter(fakeView, null, languageSwitcher));
        }

        [Test]
        public void Constructor_NullLanguageSwitcher_ThrowsArgumentNullException()
        {
            var fakeView = new FakeLanguageWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);

            Assert.Throws<ArgumentNullException>(() => new LanguageWindowPresenter(fakeView, gameSettings, null));
        }

        [TestCase("en")]
        [TestCase("ko")]
        public void Enter_SynchronizesInitialSelectedLanguageFromActiveLanguage(string activeLanguageCode)
        {
            var fakeView = new FakeLanguageWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var languageSwitcher = new FakeLanguageSwitcher(activeLanguageCode);
            using var presenter = new LanguageWindowPresenter(fakeView, gameSettings, languageSwitcher);

            presenter.Enter();

            Assert.That(fakeView.SelectedLanguageUpdates, Is.EqualTo(new[] { activeLanguageCode }));
        }

        [Test]
        public void Enter_CalledTwice_SynchronizesAndSubscribesOnce()
        {
            var fakeView = new FakeLanguageWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var languageSwitcher = new FakeLanguageSwitcher("en");
            using var presenter = new LanguageWindowPresenter(fakeView, gameSettings, languageSwitcher);

            presenter.Enter();
            presenter.Enter();

            Assert.That(fakeView.SelectedLanguageUpdates.Count, Is.EqualTo(1));
            Assert.That(fakeView.LanguageOptionSubscriberCount, Is.EqualTo(1));
            Assert.That(fakeView.CloseButtonSubscriberCount, Is.EqualTo(1));
            Assert.That(languageSwitcher.ActiveLanguageChangedSubscriberCount, Is.EqualTo(1));
        }

        [Test]
        public void LanguageOptionClicked_SupportedLanguage_SwitchesUpdatesCheckmarkPersistsAndKeepsWindowOpen()
        {
            var fakeView = new FakeLanguageWindowView();
            var repository = new FakeGameSettingsRepository(GameSettingsData.Default);
            GameSettings gameSettings = GameSettings.Load(repository);
            var languageSwitcher = new FakeLanguageSwitcher("en");
            using var presenter = new LanguageWindowPresenter(fakeView, gameSettings, languageSwitcher);
            presenter.Enter();

            fakeView.ClickLanguageOption("ko");

            Assert.That(languageSwitcher.ActiveLanguageCode, Is.EqualTo("ko"));
            Assert.That(gameSettings.LanguageCode, Is.EqualTo("ko"));
            Assert.That(
                repository.SavedSettings,
                Is.EqualTo(new[] { new GameSettingsData(isBgmEnabled: true, isSfxEnabled: true, languageCode: "ko") }));
            Assert.That(fakeView.SelectedLanguageUpdates, Is.EqualTo(new[] { "en", "ko" }));
            Assert.That(fakeView.CloseCallCount, Is.EqualTo(0));
        }

        [Test]
        public void LanguageOptionClicked_AlreadyActiveLanguageOnFirstLaunch_PersistsOnceAndIgnoresDuplicateSave()
        {
            var fakeView = new FakeLanguageWindowView();
            var repository = new FakeGameSettingsRepository(GameSettingsData.Default);
            GameSettings gameSettings = GameSettings.Load(repository);
            var languageSwitcher = new FakeLanguageSwitcher("ko");
            using var presenter = new LanguageWindowPresenter(fakeView, gameSettings, languageSwitcher);
            presenter.Enter();

            fakeView.ClickLanguageOption("ko");
            fakeView.ClickLanguageOption("ko");

            Assert.That(gameSettings.LanguageCode, Is.EqualTo("ko"));
            Assert.That(
                repository.SavedSettings,
                Is.EqualTo(new[] { new GameSettingsData(isBgmEnabled: true, isSfxEnabled: true, languageCode: "ko") }));
            Assert.That(fakeView.CloseCallCount, Is.EqualTo(0));
        }

        [Test]
        public void LanguageOptionClicked_UnsupportedLanguage_DoesNotPersistOrChangeSelection()
        {
            var fakeView = new FakeLanguageWindowView();
            var repository = new FakeGameSettingsRepository(GameSettingsData.Default);
            GameSettings gameSettings = GameSettings.Load(repository);
            var languageSwitcher = new FakeLanguageSwitcher("en");
            using var presenter = new LanguageWindowPresenter(fakeView, gameSettings, languageSwitcher);
            presenter.Enter();

            fakeView.ClickLanguageOption("fr");

            Assert.That(languageSwitcher.ActiveLanguageCode, Is.EqualTo("en"));
            Assert.That(gameSettings.LanguageCode, Is.Null);
            Assert.That(repository.SavedSettings, Is.Empty);
            Assert.That(fakeView.SelectedLanguageUpdates, Is.EqualTo(new[] { "en" }));
        }

        [Test]
        public void ExternalActiveLanguageChanged_AfterEnter_UpdatesSelectedLanguageInView()
        {
            var fakeView = new FakeLanguageWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var languageSwitcher = new FakeLanguageSwitcher("en");
            using var presenter = new LanguageWindowPresenter(fakeView, gameSettings, languageSwitcher);
            presenter.Enter();

            languageSwitcher.SetActiveLanguage("ko");

            Assert.That(fakeView.SelectedLanguageUpdates, Is.EqualTo(new[] { "en", "ko" }));
        }

        [Test]
        public void CloseButtonClicked_AfterEnter_ClosesViewOnce()
        {
            var fakeView = new FakeLanguageWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var languageSwitcher = new FakeLanguageSwitcher("en");
            using var presenter = new LanguageWindowPresenter(fakeView, gameSettings, languageSwitcher);
            presenter.Enter();

            fakeView.ClickCloseButton();

            Assert.That(fakeView.CloseCallCount, Is.EqualTo(1));
        }

        [Test]
        public void Dispose_BeforeEnter_DoesNotThrowAndBlocksSubsequentEnter()
        {
            var fakeView = new FakeLanguageWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var languageSwitcher = new FakeLanguageSwitcher("en");
            var presenter = new LanguageWindowPresenter(fakeView, gameSettings, languageSwitcher);

            Assert.DoesNotThrow(presenter.Dispose);
            Assert.That(fakeView.LanguageOptionSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.CloseButtonSubscriberCount, Is.EqualTo(0));
            Assert.That(languageSwitcher.ActiveLanguageChangedSubscriberCount, Is.EqualTo(0));
            Assert.Throws<ObjectDisposedException>(presenter.Enter);
        }

        [Test]
        public void Dispose_AfterEnter_UnsubscribesAndBlocksSubsequentEnter()
        {
            var fakeView = new FakeLanguageWindowView();
            var repository = new FakeGameSettingsRepository(GameSettingsData.Default);
            GameSettings gameSettings = GameSettings.Load(repository);
            var languageSwitcher = new FakeLanguageSwitcher("en");
            var presenter = new LanguageWindowPresenter(fakeView, gameSettings, languageSwitcher);
            presenter.Enter();

            presenter.Dispose();
            presenter.Dispose();
            fakeView.ClickLanguageOption("ko");
            fakeView.ClickCloseButton();
            languageSwitcher.SetActiveLanguage("ko");

            Assert.That(fakeView.LanguageOptionSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.CloseButtonSubscriberCount, Is.EqualTo(0));
            Assert.That(languageSwitcher.ActiveLanguageChangedSubscriberCount, Is.EqualTo(0));
            Assert.That(repository.SavedSettings, Is.Empty);
            Assert.That(fakeView.CloseCallCount, Is.EqualTo(0));
            Assert.That(fakeView.SelectedLanguageUpdates, Is.EqualTo(new[] { "en" }));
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

        private sealed class FakeLanguageSwitcher : ILanguageSwitcher
        {
            private readonly HashSet<string> _supportedLanguages = new HashSet<string>(StringComparer.Ordinal)
            {
                "en",
                "ko"
            };

            private Action<string> _activeLanguageChanged;

            public string ActiveLanguageCode { get; private set; }
            public int ActiveLanguageChangedSubscriberCount => _activeLanguageChanged?.GetInvocationList().Length ?? 0;

            public event Action<string> ActiveLanguageChanged
            {
                add => _activeLanguageChanged += value;
                remove => _activeLanguageChanged -= value;
            }

            public FakeLanguageSwitcher(string initialLanguageCode)
            {
                ActiveLanguageCode = initialLanguageCode;
            }

            public bool TrySwitchLanguage(string languageCode)
            {
                if (languageCode == null || !_supportedLanguages.Contains(languageCode))
                {
                    return false;
                }

                SetActiveLanguage(languageCode);
                return true;
            }

            public void SetActiveLanguage(string languageCode)
            {
                if (string.Equals(ActiveLanguageCode, languageCode, StringComparison.Ordinal))
                {
                    return;
                }

                ActiveLanguageCode = languageCode;
                _activeLanguageChanged?.Invoke(languageCode);
            }
        }

        private sealed class FakeLanguageWindowView : ILanguageWindowView
        {
            private Action<string> _languageOptionClicked;
            private Action _closeButtonClicked;

            public List<string> SelectedLanguageUpdates { get; } = new List<string>();
            public int CloseCallCount { get; private set; }
            public int LanguageOptionSubscriberCount => _languageOptionClicked?.GetInvocationList().Length ?? 0;
            public int CloseButtonSubscriberCount => _closeButtonClicked?.GetInvocationList().Length ?? 0;

            public event Action<string> LanguageOptionClicked
            {
                add => _languageOptionClicked += value;
                remove => _languageOptionClicked -= value;
            }

            public event Action CloseButtonClicked
            {
                add => _closeButtonClicked += value;
                remove => _closeButtonClicked -= value;
            }

            public void SetSelectedLanguage(string languageCode)
            {
                SelectedLanguageUpdates.Add(languageCode);
            }

            public void Close()
            {
                CloseCallCount++;
            }

            public void ClickLanguageOption(string languageCode)
            {
                _languageOptionClicked?.Invoke(languageCode);
            }

            public void ClickCloseButton()
            {
                _closeButtonClicked?.Invoke();
            }
        }
    }
}
