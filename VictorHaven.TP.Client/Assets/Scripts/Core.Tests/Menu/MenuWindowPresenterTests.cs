using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Language;
using Core.Logging;
using Core.Menu;
using Core.Settings;
using Core.Title;
using NUnit.Framework;

namespace Core.Tests.Menu
{
    public sealed class MenuWindowPresenterTests
    {
        [Test]
        public void CreateWithLanguageOption_NullView_ThrowsArgumentNullException()
        {
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var languageWindowOpener = new FakeLanguageWindowOpener();

            Assert.Throws<ArgumentNullException>(() =>
                MenuWindowPresenter.CreateWithLanguageOption(null, gameSettings, languageWindowOpener));
        }

        [Test]
        public void CreateWithLanguageOption_NullGameSettings_ThrowsArgumentNullException()
        {
            var fakeView = new FakeMenuWindowView();
            var languageWindowOpener = new FakeLanguageWindowOpener();

            Assert.Throws<ArgumentNullException>(() =>
                MenuWindowPresenter.CreateWithLanguageOption(fakeView, null, languageWindowOpener));
        }

        [Test]
        public void CreateWithLanguageOption_NullLanguageWindowOpener_ThrowsArgumentNullException()
        {
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);

            Assert.Throws<ArgumentNullException>(() =>
                MenuWindowPresenter.CreateWithLanguageOption(fakeView, gameSettings, null));
        }

        [Test]
        public void CreateWithGoToTitleButton_NullView_ThrowsArgumentNullException()
        {
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var titleSceneNavigator = new FakeTitleSceneNavigator();
            var fatalErrorReporter = new FakeFatalErrorReporter();

            Assert.Throws<ArgumentNullException>(() =>
                MenuWindowPresenter.CreateWithGoToTitleButton(null, gameSettings, titleSceneNavigator, fatalErrorReporter));
        }

        [Test]
        public void CreateWithGoToTitleButton_NullGameSettings_ThrowsArgumentNullException()
        {
            var fakeView = new FakeMenuWindowView();
            var titleSceneNavigator = new FakeTitleSceneNavigator();
            var fatalErrorReporter = new FakeFatalErrorReporter();

            Assert.Throws<ArgumentNullException>(() =>
                MenuWindowPresenter.CreateWithGoToTitleButton(fakeView, null, titleSceneNavigator, fatalErrorReporter));
        }

        [Test]
        public void CreateWithGoToTitleButton_NullTitleSceneNavigator_ThrowsArgumentNullException()
        {
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var fatalErrorReporter = new FakeFatalErrorReporter();

            Assert.Throws<ArgumentNullException>(() =>
                MenuWindowPresenter.CreateWithGoToTitleButton(fakeView, gameSettings, null, fatalErrorReporter));
        }

        [Test]
        public void CreateWithGoToTitleButton_NullFatalErrorReporter_ThrowsArgumentNullException()
        {
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var titleSceneNavigator = new FakeTitleSceneNavigator();

            Assert.Throws<ArgumentNullException>(() =>
                MenuWindowPresenter.CreateWithGoToTitleButton(fakeView, gameSettings, titleSceneNavigator, null));
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void Enter_WithLanguageOption_SynchronizesInitialGameSettingsAndRowVisibility(bool isBgmEnabled, bool isSfxEnabled)
        {
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(new GameSettingsData(isBgmEnabled, isSfxEnabled, languageCode: null));
            var languageWindowOpener = new FakeLanguageWindowOpener();
            using var presenter = MenuWindowPresenter.CreateWithLanguageOption(fakeView, gameSettings, languageWindowOpener);

            presenter.Enter();

            Assert.That(fakeView.BgmUpdates, Is.EqualTo(new[] { isBgmEnabled }));
            Assert.That(fakeView.SfxUpdates, Is.EqualTo(new[] { isSfxEnabled }));
            Assert.That(fakeView.LanguageOptionVisibilityUpdates, Is.EqualTo(new[] { true }));
            Assert.That(fakeView.GoToTitleButtonVisibilityUpdates, Is.EqualTo(new[] { false }));
            Assert.That(fakeView.GoToTitleButtonSubscriberCount, Is.EqualTo(0));
        }

        [Test]
        public void Enter_WithGoToTitleButton_HidesLanguageShowsGoToTitleButtonAndDoesNotSubscribeLanguage()
        {
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var titleSceneNavigator = new FakeTitleSceneNavigator();
            var fatalErrorReporter = new FakeFatalErrorReporter();
            using var presenter = MenuWindowPresenter.CreateWithGoToTitleButton(
                fakeView,
                gameSettings,
                titleSceneNavigator,
                fatalErrorReporter);

            presenter.Enter();

            Assert.That(fakeView.BgmUpdates, Is.EqualTo(new[] { true }));
            Assert.That(fakeView.SfxUpdates, Is.EqualTo(new[] { true }));
            Assert.That(fakeView.LanguageOptionVisibilityUpdates, Is.EqualTo(new[] { false }));
            Assert.That(fakeView.GoToTitleButtonVisibilityUpdates, Is.EqualTo(new[] { true }));
            Assert.That(fakeView.LanguageButtonSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.GoToTitleButtonSubscriberCount, Is.EqualTo(1));
            Assert.That(fakeView.BgmToggleSubscriberCount, Is.EqualTo(1));
            Assert.That(fakeView.SfxToggleSubscriberCount, Is.EqualTo(1));
            Assert.That(fakeView.CloseButtonSubscriberCount, Is.EqualTo(1));
        }

        [Test]
        public void WithGoToTitleButton_ToggleCloseAndDispose_WorkWithoutLanguageOpener()
        {
            var fakeView = new FakeMenuWindowView();
            var repository = new FakeGameSettingsRepository(GameSettingsData.Default);
            var gameSettings = GameSettings.Load(repository);
            var titleSceneNavigator = new FakeTitleSceneNavigator();
            var fatalErrorReporter = new FakeFatalErrorReporter();
            var presenter = MenuWindowPresenter.CreateWithGoToTitleButton(
                fakeView,
                gameSettings,
                titleSceneNavigator,
                fatalErrorReporter);
            presenter.Enter();

            fakeView.ChangeBgmToggle(false);
            fakeView.ChangeSfxToggle(false);
            fakeView.ClickCloseButton();

            Assert.That(gameSettings.IsBgmEnabled, Is.False);
            Assert.That(gameSettings.IsSfxEnabled, Is.False);
            Assert.That(fakeView.CloseCallCount, Is.EqualTo(1));

            presenter.Dispose();
            presenter.Dispose();

            Assert.That(fakeView.BgmToggleSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.SfxToggleSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.LanguageButtonSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.GoToTitleButtonSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.CloseButtonSubscriberCount, Is.EqualTo(0));
            Assert.Throws<ObjectDisposedException>(presenter.Enter);
        }

        [Test]
        public void GoToTitleButtonClicked_AfterEnter_NavigatesToTitle()
        {
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var titleSceneNavigator = new FakeTitleSceneNavigator();
            var fatalErrorReporter = new FakeFatalErrorReporter();
            using var presenter = MenuWindowPresenter.CreateWithGoToTitleButton(
                fakeView,
                gameSettings,
                titleSceneNavigator,
                fatalErrorReporter);
            presenter.Enter();

            fakeView.ClickGoToTitleButton();

            Assert.That(titleSceneNavigator.NavigateCallCount, Is.EqualTo(1));
            Assert.That(fakeView.CloseCallCount, Is.EqualTo(0));
            Assert.That(fatalErrorReporter.FatalReportCount, Is.EqualTo(0));
        }

        [Test]
        public void GoToTitleButtonClicked_WhileNavigationInProgress_IgnoresDuplicateGoToTitleAndCloseClicks()
        {
            var navigationCompletion = new TaskCompletionSource<bool>();
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var titleSceneNavigator = new FakeTitleSceneNavigator(() => navigationCompletion.Task);
            var fatalErrorReporter = new FakeFatalErrorReporter();
            using var presenter = MenuWindowPresenter.CreateWithGoToTitleButton(
                fakeView,
                gameSettings,
                titleSceneNavigator,
                fatalErrorReporter);
            presenter.Enter();

            fakeView.ClickGoToTitleButton();
            fakeView.ClickGoToTitleButton();
            fakeView.ClickCloseButton();

            Assert.That(titleSceneNavigator.NavigateCallCount, Is.EqualTo(1));
            Assert.That(fakeView.CloseCallCount, Is.EqualTo(0));
            Assert.That(fatalErrorReporter.FatalReportCount, Is.EqualTo(0));

            navigationCompletion.SetResult(true);
        }

        [Test]
        public void GoToTitleButtonClicked_WhenNavigationSkipped_AllowsSubsequentGoToTitleAndCloseClicks()
        {
            int attempt = 0;
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var titleSceneNavigator = new FakeTitleSceneNavigator(() =>
            {
                attempt++;
                return Task.FromResult(attempt > 1);
            });
            var fatalErrorReporter = new FakeFatalErrorReporter();
            using var presenter = MenuWindowPresenter.CreateWithGoToTitleButton(
                fakeView,
                gameSettings,
                titleSceneNavigator,
                fatalErrorReporter);
            presenter.Enter();

            fakeView.ClickGoToTitleButton();
            fakeView.ClickCloseButton();
            fakeView.ClickGoToTitleButton();

            Assert.That(titleSceneNavigator.NavigateCallCount, Is.EqualTo(2));
            Assert.That(fakeView.CloseCallCount, Is.EqualTo(1));
            Assert.That(fatalErrorReporter.FatalReportCount, Is.EqualTo(0));
        }

        [Test]
        public void GoToTitleButtonClicked_WhenNavigationCanceledBeforeDispose_DoesNotReportFatalAndAllowsRetry()
        {
            int attempt = 0;
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var titleSceneNavigator = new FakeTitleSceneNavigator(() =>
            {
                attempt++;
                return attempt == 1
                    ? Task.FromException<bool>(new OperationCanceledException())
                    : Task.FromResult(true);
            });
            var fatalErrorReporter = new FakeFatalErrorReporter();
            using var presenter = MenuWindowPresenter.CreateWithGoToTitleButton(
                fakeView,
                gameSettings,
                titleSceneNavigator,
                fatalErrorReporter);
            presenter.Enter();

            fakeView.ClickGoToTitleButton();
            fakeView.ClickCloseButton();
            fakeView.ClickGoToTitleButton();

            Assert.That(titleSceneNavigator.NavigateCallCount, Is.EqualTo(2));
            Assert.That(fakeView.CloseCallCount, Is.EqualTo(1));
            Assert.That(fatalErrorReporter.FatalReportCount, Is.EqualTo(0));
        }

        [Test]
        public void GoToTitleButtonClicked_WhenNavigationFails_ReportsFatal()
        {
            var expectedException = new InvalidOperationException("Boom");
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var titleSceneNavigator = new FakeTitleSceneNavigator(
                () => Task.FromException<bool>(expectedException));
            var fatalErrorReporter = new FakeFatalErrorReporter();
            using var presenter = MenuWindowPresenter.CreateWithGoToTitleButton(
                fakeView,
                gameSettings,
                titleSceneNavigator,
                fatalErrorReporter);
            presenter.Enter();

            fakeView.ClickGoToTitleButton();

            Assert.That(titleSceneNavigator.NavigateCallCount, Is.EqualTo(1));
            Assert.That(fatalErrorReporter.FatalReportCount, Is.EqualTo(1));
            Assert.That(fatalErrorReporter.LastFatalException, Is.SameAs(expectedException));
        }

        [Test]
        public void GoToTitleButtonClicked_WhenNavigationFailsAfterDispose_StillReportsFatal()
        {
            var navigationCompletion = new TaskCompletionSource<bool>();
            var expectedException = new InvalidOperationException("Post-unload failure");
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var titleSceneNavigator = new FakeTitleSceneNavigator(() => navigationCompletion.Task);
            var fatalErrorReporter = new FakeFatalErrorReporter();
            var presenter = MenuWindowPresenter.CreateWithGoToTitleButton(
                fakeView,
                gameSettings,
                titleSceneNavigator,
                fatalErrorReporter);
            presenter.Enter();

            fakeView.ClickGoToTitleButton();
            presenter.Dispose();
            navigationCompletion.SetException(expectedException);

            Assert.That(titleSceneNavigator.NavigateCallCount, Is.EqualTo(1));
            Assert.That(fatalErrorReporter.FatalReportCount, Is.EqualTo(1));
            Assert.That(fatalErrorReporter.LastFatalException, Is.SameAs(expectedException));
        }

        [Test]
        public void Enter_CalledTwice_SynchronizesAndSubscribesOnce()
        {
            var fakeView = new FakeMenuWindowView();
            GameSettings gameSettings = CreateGameSettings(GameSettingsData.Default);
            var languageWindowOpener = new FakeLanguageWindowOpener();
            using var presenter = MenuWindowPresenter.CreateWithLanguageOption(fakeView, gameSettings, languageWindowOpener);

            presenter.Enter();
            presenter.Enter();

            Assert.That(fakeView.BgmUpdates.Count, Is.EqualTo(1));
            Assert.That(fakeView.SfxUpdates.Count, Is.EqualTo(1));
            Assert.That(fakeView.LanguageOptionVisibilityUpdates.Count, Is.EqualTo(1));
            Assert.That(fakeView.GoToTitleButtonVisibilityUpdates.Count, Is.EqualTo(1));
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
            using var presenter = MenuWindowPresenter.CreateWithLanguageOption(fakeView, gameSettings, languageWindowOpener);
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
            using var presenter = MenuWindowPresenter.CreateWithLanguageOption(fakeView, gameSettings, languageWindowOpener);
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
            using var presenter = MenuWindowPresenter.CreateWithLanguageOption(fakeView, gameSettings, languageWindowOpener);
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
            using var presenter = MenuWindowPresenter.CreateWithLanguageOption(fakeView, gameSettings, languageWindowOpener);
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
            var presenter = MenuWindowPresenter.CreateWithLanguageOption(fakeView, gameSettings, languageWindowOpener);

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
            var presenter = MenuWindowPresenter.CreateWithLanguageOption(fakeView, gameSettings, languageWindowOpener);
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

        private sealed class FakeTitleSceneNavigator : ITitleSceneNavigator
        {
            private readonly Func<Task<bool>> _onNavigate;

            public int NavigateCallCount { get; private set; }

            public FakeTitleSceneNavigator(Func<Task<bool>> onNavigate = null)
            {
                _onNavigate = onNavigate;
            }

            public Task<bool> TryNavigateToTitleAsync()
            {
                NavigateCallCount++;
                return _onNavigate != null ? _onNavigate() : Task.FromResult(true);
            }
        }

        private sealed class FakeFatalErrorReporter : IFatalErrorReporter
        {
            public int FatalReportCount { get; private set; }
            public Exception LastFatalException { get; private set; }

            public void ReportFatal(string message, Exception exception)
            {
                FatalReportCount++;
                LastFatalException = exception;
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
            private Action _goToTitleButtonClicked;
            private Action _closeButtonClicked;

            public List<bool> BgmUpdates { get; } = new List<bool>();
            public List<bool> SfxUpdates { get; } = new List<bool>();
            public List<bool> LanguageOptionVisibilityUpdates { get; } = new List<bool>();
            public List<bool> GoToTitleButtonVisibilityUpdates { get; } = new List<bool>();
            public int CloseCallCount { get; private set; }
            public int BgmToggleSubscriberCount => _bgmToggleChanged?.GetInvocationList().Length ?? 0;
            public int SfxToggleSubscriberCount => _sfxToggleChanged?.GetInvocationList().Length ?? 0;
            public int LanguageButtonSubscriberCount => _languageButtonClicked?.GetInvocationList().Length ?? 0;
            public int GoToTitleButtonSubscriberCount => _goToTitleButtonClicked?.GetInvocationList().Length ?? 0;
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

            public event Action GoToTitleButtonClicked
            {
                add => _goToTitleButtonClicked += value;
                remove => _goToTitleButtonClicked -= value;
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

            public void SetLanguageOptionVisible(bool isVisible)
            {
                LanguageOptionVisibilityUpdates.Add(isVisible);
            }

            public void SetGoToTitleButtonVisible(bool isVisible)
            {
                GoToTitleButtonVisibilityUpdates.Add(isVisible);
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

            public void ClickGoToTitleButton()
            {
                _goToTitleButtonClicked?.Invoke();
            }

            public void ClickCloseButton()
            {
                _closeButtonClicked?.Invoke();
            }
        }
    }
}
