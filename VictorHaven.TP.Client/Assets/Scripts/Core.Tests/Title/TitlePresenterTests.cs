using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Home;
using Core.Logging;
using Core.Menu;
using Core.Title;
using NUnit.Framework;

namespace Core.Tests.Title
{
    public sealed class TitlePresenterTests
    {
        [Test]
        public void Constructor_NullView_ThrowsArgumentNullException()
        {
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator();
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();

            Assert.Throws<ArgumentNullException>(() =>
                new TitlePresenter(null, fakeMenuWindowOpener, fakeHomeSceneNavigator, fakeFatalErrorReporter, "0.1.0"));
        }

        [Test]
        public void Constructor_NullMenuWindowOpener_ThrowsArgumentNullException()
        {
            var fakeView = new FakeTitleView();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator();
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();

            Assert.Throws<ArgumentNullException>(() =>
                new TitlePresenter(fakeView, null, fakeHomeSceneNavigator, fakeFatalErrorReporter, "0.1.0"));
        }

        [Test]
        public void Constructor_NullHomeSceneNavigator_ThrowsArgumentNullException()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();

            Assert.Throws<ArgumentNullException>(() =>
                new TitlePresenter(fakeView, fakeMenuWindowOpener, null, fakeFatalErrorReporter, "0.1.0"));
        }

        [Test]
        public void Constructor_NullFatalErrorReporter_ThrowsArgumentNullException()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator();

            Assert.Throws<ArgumentNullException>(() =>
                new TitlePresenter(fakeView, fakeMenuWindowOpener, fakeHomeSceneNavigator, null, "0.1.0"));
        }

        [Test]
        public void Constructor_NullAppVersion_ThrowsArgumentNullException()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator();
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();

            Assert.Throws<ArgumentNullException>(() =>
                new TitlePresenter(fakeView, fakeMenuWindowOpener, fakeHomeSceneNavigator, fakeFatalErrorReporter, null));
        }

        [TestCase("0.1.0", "v0.1.0")]
        [TestCase("v1.2.3", "v1.2.3")]
        [TestCase("V2.0.0", "v2.0.0")]
        [TestCase(" 0.1.0 ", "v0.1.0")]
        [TestCase("v 1.0.0", "v1.0.0")]
        [TestCase("", "")]
        [TestCase("   ", "")]
        [TestCase("v", "")]
        public void Enter_FormatsVersionText(string appVersion, string expected)
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator();
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();
            using var presenter = new TitlePresenter(
                fakeView,
                fakeMenuWindowOpener,
                fakeHomeSceneNavigator,
                fakeFatalErrorReporter,
                appVersion);

            presenter.Enter();

            Assert.That(fakeView.VersionUpdates, Is.EqualTo(new[] { expected }));
        }

        [Test]
        public void Enter_CalledTwice_UpdatesVersionStartsBgmAndSubscribesOnce()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator();
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();
            using var presenter = new TitlePresenter(
                fakeView,
                fakeMenuWindowOpener,
                fakeHomeSceneNavigator,
                fakeFatalErrorReporter,
                "0.1.0");

            presenter.Enter();
            presenter.Enter();

            Assert.That(fakeView.VersionUpdates.Count, Is.EqualTo(1));
            Assert.That(fakeView.PlayBgmCallCount, Is.EqualTo(1));
            Assert.That(fakeView.StartButtonSubscriberCount, Is.EqualTo(1));
            Assert.That(fakeView.MenuButtonSubscriberCount, Is.EqualTo(1));
        }

        [Test]
        public void StartButtonClicked_AfterEnter_NavigatesToHome()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator();
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();
            using var presenter = new TitlePresenter(
                fakeView,
                fakeMenuWindowOpener,
                fakeHomeSceneNavigator,
                fakeFatalErrorReporter,
                "0.1.0");
            presenter.Enter();

            fakeView.ClickStartButton();

            Assert.That(fakeHomeSceneNavigator.NavigateCallCount, Is.EqualTo(1));
            Assert.That(fakeMenuWindowOpener.OpenCallCount, Is.EqualTo(0));
            Assert.That(fakeFatalErrorReporter.FatalReportCount, Is.EqualTo(0));
        }

        [Test]
        public void StartButtonClicked_WhileNavigationInProgress_IgnoresDuplicateStartAndMenuClicks()
        {
            var navigationCompletion = new TaskCompletionSource<bool>();
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator(() => navigationCompletion.Task);
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();
            using var presenter = new TitlePresenter(
                fakeView,
                fakeMenuWindowOpener,
                fakeHomeSceneNavigator,
                fakeFatalErrorReporter,
                "0.1.0");
            presenter.Enter();

            fakeView.ClickStartButton();
            fakeView.ClickStartButton();
            fakeView.ClickMenuButton();

            Assert.That(fakeHomeSceneNavigator.NavigateCallCount, Is.EqualTo(1));
            Assert.That(fakeMenuWindowOpener.OpenCallCount, Is.EqualTo(0));
            Assert.That(fakeFatalErrorReporter.FatalReportCount, Is.EqualTo(0));

            navigationCompletion.SetResult(true);
        }

        [Test]
        public void StartButtonClicked_WhenNavigationSkipped_AllowsSubsequentStartAndMenuClicks()
        {
            int attempt = 0;
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator(() =>
            {
                attempt++;
                return Task.FromResult(attempt > 1);
            });
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();
            using var presenter = new TitlePresenter(
                fakeView,
                fakeMenuWindowOpener,
                fakeHomeSceneNavigator,
                fakeFatalErrorReporter,
                "0.1.0");
            presenter.Enter();

            fakeView.ClickStartButton();
            fakeView.ClickMenuButton();
            fakeView.ClickStartButton();

            Assert.That(fakeHomeSceneNavigator.NavigateCallCount, Is.EqualTo(2));
            Assert.That(fakeMenuWindowOpener.OpenCallCount, Is.EqualTo(1));
            Assert.That(fakeFatalErrorReporter.FatalReportCount, Is.EqualTo(0));
        }

        [Test]
        public void StartButtonClicked_WhenNavigationCanceledBeforeDispose_DoesNotReportFatalAndAllowsRetry()
        {
            int attempt = 0;
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator(() =>
            {
                attempt++;
                return attempt == 1
                    ? Task.FromException<bool>(new OperationCanceledException())
                    : Task.FromResult(true);
            });
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();
            using var presenter = new TitlePresenter(
                fakeView,
                fakeMenuWindowOpener,
                fakeHomeSceneNavigator,
                fakeFatalErrorReporter,
                "0.1.0");
            presenter.Enter();

            fakeView.ClickStartButton();
            fakeView.ClickMenuButton();
            fakeView.ClickStartButton();

            Assert.That(fakeHomeSceneNavigator.NavigateCallCount, Is.EqualTo(2));
            Assert.That(fakeMenuWindowOpener.OpenCallCount, Is.EqualTo(1));
            Assert.That(fakeFatalErrorReporter.FatalReportCount, Is.EqualTo(0));
        }

        [Test]
        public void StartButtonClicked_WhenNavigationFails_ReportsFatal()
        {
            var expectedException = new InvalidOperationException("Boom");
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator(
                () => Task.FromException<bool>(expectedException));
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();
            using var presenter = new TitlePresenter(
                fakeView,
                fakeMenuWindowOpener,
                fakeHomeSceneNavigator,
                fakeFatalErrorReporter,
                "0.1.0");
            presenter.Enter();

            fakeView.ClickStartButton();

            Assert.That(fakeHomeSceneNavigator.NavigateCallCount, Is.EqualTo(1));
            Assert.That(fakeFatalErrorReporter.FatalReportCount, Is.EqualTo(1));
            Assert.That(fakeFatalErrorReporter.LastFatalException, Is.SameAs(expectedException));
        }

        [Test]
        public void StartButtonClicked_WhenNavigationFailsAfterDispose_StillReportsFatal()
        {
            var navigationCompletion = new TaskCompletionSource<bool>();
            var expectedException = new InvalidOperationException("Post-unload failure");
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator(() => navigationCompletion.Task);
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();
            var presenter = new TitlePresenter(
                fakeView,
                fakeMenuWindowOpener,
                fakeHomeSceneNavigator,
                fakeFatalErrorReporter,
                "0.1.0");
            presenter.Enter();

            fakeView.ClickStartButton();
            presenter.Dispose();
            navigationCompletion.SetException(expectedException);

            Assert.That(fakeHomeSceneNavigator.NavigateCallCount, Is.EqualTo(1));
            Assert.That(fakeFatalErrorReporter.FatalReportCount, Is.EqualTo(1));
            Assert.That(fakeFatalErrorReporter.LastFatalException, Is.SameAs(expectedException));
        }

        [Test]
        public void MenuButtonClicked_AfterEnter_OpensMenuWindow()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator();
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();
            using var presenter = new TitlePresenter(
                fakeView,
                fakeMenuWindowOpener,
                fakeHomeSceneNavigator,
                fakeFatalErrorReporter,
                "0.1.0");
            presenter.Enter();

            fakeView.ClickMenuButton();

            Assert.That(fakeMenuWindowOpener.OpenCallCount, Is.EqualTo(1));
        }

        [Test]
        public void Enter_CallsPlayBgm()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator();
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();
            using var presenter = new TitlePresenter(
                fakeView,
                fakeMenuWindowOpener,
                fakeHomeSceneNavigator,
                fakeFatalErrorReporter,
                "0.1.0");

            presenter.Enter();

            Assert.That(fakeView.PlayBgmCallCount, Is.EqualTo(1));
            Assert.That(fakeView.StopBgmCallCount, Is.EqualTo(0));
        }

        [Test]
        public void Dispose_BeforeEnter_DoesNotStopBgm()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator();
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();
            var presenter = new TitlePresenter(
                fakeView,
                fakeMenuWindowOpener,
                fakeHomeSceneNavigator,
                fakeFatalErrorReporter,
                "0.1.0");

            presenter.Dispose();

            Assert.That(fakeView.StopBgmCallCount, Is.EqualTo(0));
        }

        [Test]
        public void Dispose_UnsubscribesStopsBgmAndBlocksSubsequentEnter()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var fakeHomeSceneNavigator = new FakeHomeSceneNavigator();
            var fakeFatalErrorReporter = new FakeFatalErrorReporter();
            var presenter = new TitlePresenter(
                fakeView,
                fakeMenuWindowOpener,
                fakeHomeSceneNavigator,
                fakeFatalErrorReporter,
                "0.1.0");
            presenter.Enter();

            presenter.Dispose();
            presenter.Dispose();

            Assert.That(fakeView.StartButtonSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.MenuButtonSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.StopBgmCallCount, Is.EqualTo(1));
            Assert.Throws<ObjectDisposedException>(presenter.Enter);
        }

        private sealed class FakeHomeSceneNavigator : IHomeSceneNavigator
        {
            private readonly Func<Task<bool>> _onNavigate;

            public int NavigateCallCount { get; private set; }

            public FakeHomeSceneNavigator(Func<Task<bool>> onNavigate = null)
            {
                _onNavigate = onNavigate;
            }

            public Task<bool> TryNavigateToHomeAsync()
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

        private sealed class FakeMenuWindowOpener : IMenuWindowOpener
        {
            public int OpenCallCount { get; private set; }

            public void Open()
            {
                OpenCallCount++;
            }
        }

        private sealed class FakeTitleView : ITitleView
        {
            private Action _startButtonClicked;
            private Action _menuButtonClicked;

            public List<string> VersionUpdates { get; } = new List<string>();
            public int PlayBgmCallCount { get; private set; }
            public int StopBgmCallCount { get; private set; }
            public int StartButtonSubscriberCount => _startButtonClicked?.GetInvocationList().Length ?? 0;
            public int MenuButtonSubscriberCount => _menuButtonClicked?.GetInvocationList().Length ?? 0;

            public event Action StartButtonClicked
            {
                add => _startButtonClicked += value;
                remove => _startButtonClicked -= value;
            }

            public event Action MenuButtonClicked
            {
                add => _menuButtonClicked += value;
                remove => _menuButtonClicked -= value;
            }

            public void SetVersionText(string versionText)
            {
                VersionUpdates.Add(versionText);
            }

            public void PlayBgm()
            {
                PlayBgmCallCount++;
            }

            public void StopBgm()
            {
                StopBgmCallCount++;
            }

            public void ClickStartButton()
            {
                _startButtonClicked?.Invoke();
            }

            public void ClickMenuButton()
            {
                _menuButtonClicked?.Invoke();
            }
        }
    }
}
