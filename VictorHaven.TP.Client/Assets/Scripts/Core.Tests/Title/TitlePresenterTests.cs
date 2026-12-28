using System;
using System.Collections.Generic;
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

            Assert.Throws<ArgumentNullException>(() => new TitlePresenter(null, fakeMenuWindowOpener, "0.1.0"));
        }

        [Test]
        public void Constructor_NullMenuWindowOpener_ThrowsArgumentNullException()
        {
            var fakeView = new FakeTitleView();

            Assert.Throws<ArgumentNullException>(() => new TitlePresenter(fakeView, null, "0.1.0"));
        }

        [Test]
        public void Constructor_NullAppVersion_ThrowsArgumentNullException()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();

            Assert.Throws<ArgumentNullException>(() => new TitlePresenter(fakeView, fakeMenuWindowOpener, null));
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
            using var presenter = new TitlePresenter(fakeView, fakeMenuWindowOpener, appVersion);

            presenter.Enter();

            Assert.That(fakeView.VersionUpdates, Is.EqualTo(new[] { expected }));
        }

        [Test]
        public void Enter_CalledTwice_UpdatesVersionStartsBgmAndSubscribesOnce()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            using var presenter = new TitlePresenter(fakeView, fakeMenuWindowOpener, "0.1.0");

            presenter.Enter();
            presenter.Enter();

            Assert.That(fakeView.VersionUpdates.Count, Is.EqualTo(1));
            Assert.That(fakeView.PlayBgmCallCount, Is.EqualTo(1));
            Assert.That(fakeView.StartButtonSubscriberCount, Is.EqualTo(1));
            Assert.That(fakeView.MenuButtonSubscriberCount, Is.EqualTo(1));
        }

        [Test]
        public void StartButtonClicked_AfterEnter_PerformsNoAction()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            using var presenter = new TitlePresenter(fakeView, fakeMenuWindowOpener, "0.1.0");
            presenter.Enter();

            Assert.DoesNotThrow(fakeView.ClickStartButton);
            Assert.That(fakeView.VersionUpdates, Is.EqualTo(new[] { "v0.1.0" }));
            Assert.That(fakeMenuWindowOpener.OpenCallCount, Is.EqualTo(0));
        }

        [Test]
        public void MenuButtonClicked_AfterEnter_OpensMenuWindow()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            using var presenter = new TitlePresenter(fakeView, fakeMenuWindowOpener, "0.1.0");
            presenter.Enter();

            fakeView.ClickMenuButton();

            Assert.That(fakeMenuWindowOpener.OpenCallCount, Is.EqualTo(1));
        }

        [Test]
        public void Enter_CallsPlayBgm()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            using var presenter = new TitlePresenter(fakeView, fakeMenuWindowOpener, "0.1.0");

            presenter.Enter();

            Assert.That(fakeView.PlayBgmCallCount, Is.EqualTo(1));
            Assert.That(fakeView.StopBgmCallCount, Is.EqualTo(0));
        }

        [Test]
        public void Dispose_BeforeEnter_DoesNotStopBgm()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var presenter = new TitlePresenter(fakeView, fakeMenuWindowOpener, "0.1.0");

            presenter.Dispose();

            Assert.That(fakeView.StopBgmCallCount, Is.EqualTo(0));
        }

        [Test]
        public void Dispose_UnsubscribesStopsBgmAndBlocksSubsequentEnter()
        {
            var fakeView = new FakeTitleView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var presenter = new TitlePresenter(fakeView, fakeMenuWindowOpener, "0.1.0");
            presenter.Enter();

            presenter.Dispose();
            presenter.Dispose();

            Assert.That(fakeView.StartButtonSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.MenuButtonSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.StopBgmCallCount, Is.EqualTo(1));
            Assert.Throws<ObjectDisposedException>(presenter.Enter);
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
