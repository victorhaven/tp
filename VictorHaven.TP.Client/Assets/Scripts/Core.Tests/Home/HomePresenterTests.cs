using System;
using Core.Home;
using Core.Menu;
using NUnit.Framework;

namespace Core.Tests.Home
{
    public sealed class HomePresenterTests
    {
        [Test]
        public void Constructor_NullView_ThrowsArgumentNullException()
        {
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();

            Assert.Throws<ArgumentNullException>(() => new HomePresenter(null, fakeMenuWindowOpener));
        }

        [Test]
        public void Constructor_NullMenuWindowOpener_ThrowsArgumentNullException()
        {
            var fakeView = new FakeHomeView();

            Assert.Throws<ArgumentNullException>(() => new HomePresenter(fakeView, null));
        }

        [Test]
        public void Enter_CalledTwice_SubscribesOnce()
        {
            var fakeView = new FakeHomeView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            using var presenter = new HomePresenter(fakeView, fakeMenuWindowOpener);

            presenter.Enter();
            presenter.Enter();

            Assert.That(fakeView.MenuButtonSubscriberCount, Is.EqualTo(1));
        }

        [Test]
        public void MenuButtonClicked_BeforeEnter_DoesNotOpenMenuWindow()
        {
            var fakeView = new FakeHomeView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            using var presenter = new HomePresenter(fakeView, fakeMenuWindowOpener);

            fakeView.ClickMenuButton();

            Assert.That(fakeMenuWindowOpener.OpenCallCount, Is.EqualTo(0));
        }

        [Test]
        public void MenuButtonClicked_AfterEnter_OpensMenuWindow()
        {
            var fakeView = new FakeHomeView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            using var presenter = new HomePresenter(fakeView, fakeMenuWindowOpener);
            presenter.Enter();

            fakeView.ClickMenuButton();

            Assert.That(fakeMenuWindowOpener.OpenCallCount, Is.EqualTo(1));
        }

        [Test]
        public void Dispose_BeforeEnter_BlocksSubsequentEnter()
        {
            var fakeView = new FakeHomeView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var presenter = new HomePresenter(fakeView, fakeMenuWindowOpener);

            presenter.Dispose();

            Assert.That(fakeView.MenuButtonSubscriberCount, Is.EqualTo(0));
            Assert.Throws<ObjectDisposedException>(presenter.Enter);
        }

        [Test]
        public void Dispose_UnsubscribesAndBlocksSubsequentEnter()
        {
            var fakeView = new FakeHomeView();
            var fakeMenuWindowOpener = new FakeMenuWindowOpener();
            var presenter = new HomePresenter(fakeView, fakeMenuWindowOpener);
            presenter.Enter();

            presenter.Dispose();
            presenter.Dispose();
            fakeView.ClickMenuButton();

            Assert.That(fakeView.MenuButtonSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeMenuWindowOpener.OpenCallCount, Is.EqualTo(0));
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

        private sealed class FakeHomeView : IHomeView
        {
            private Action _menuButtonClicked;

            public int MenuButtonSubscriberCount => _menuButtonClicked?.GetInvocationList().Length ?? 0;

            public event Action MenuButtonClicked
            {
                add => _menuButtonClicked += value;
                remove => _menuButtonClicked -= value;
            }

            public void ClickMenuButton()
            {
                _menuButtonClicked?.Invoke();
            }
        }
    }
}
