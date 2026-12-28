using System;
using Core.Menu;
using NUnit.Framework;

namespace Core.Tests
{
    public sealed class MenuWindowPresenterTests
    {
        [Test]
        public void Constructor_NullView_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new MenuWindowPresenter(null));
        }

        [Test]
        public void Enter_CalledTwice_SubscribesOnce()
        {
            var fakeView = new FakeMenuWindowView();
            using var presenter = new MenuWindowPresenter(fakeView);

            presenter.Enter();
            presenter.Enter();

            Assert.That(fakeView.CloseButtonSubscriberCount, Is.EqualTo(1));
        }

        [Test]
        public void CloseButtonClicked_AfterEnter_ClosesViewOnce()
        {
            var fakeView = new FakeMenuWindowView();
            using var presenter = new MenuWindowPresenter(fakeView);
            presenter.Enter();

            fakeView.ClickCloseButton();

            Assert.That(fakeView.CloseCallCount, Is.EqualTo(1));
        }

        [Test]
        public void Dispose_BeforeEnter_DoesNotThrowAndBlocksSubsequentEnter()
        {
            var fakeView = new FakeMenuWindowView();
            var presenter = new MenuWindowPresenter(fakeView);

            Assert.DoesNotThrow(presenter.Dispose);
            Assert.That(fakeView.CloseButtonSubscriberCount, Is.EqualTo(0));
            Assert.Throws<ObjectDisposedException>(presenter.Enter);
        }

        [Test]
        public void Dispose_AfterEnter_UnsubscribesIsIdempotentAndBlocksSubsequentEnter()
        {
            var fakeView = new FakeMenuWindowView();
            var presenter = new MenuWindowPresenter(fakeView);
            presenter.Enter();

            presenter.Dispose();
            presenter.Dispose();

            Assert.That(fakeView.CloseButtonSubscriberCount, Is.EqualTo(0));
            Assert.Throws<ObjectDisposedException>(presenter.Enter);
        }

        private sealed class FakeMenuWindowView : IMenuWindowView
        {
            private Action _closeButtonClicked;

            public int CloseCallCount { get; private set; }
            public int CloseButtonSubscriberCount => _closeButtonClicked?.GetInvocationList().Length ?? 0;

            public event Action CloseButtonClicked
            {
                add => _closeButtonClicked += value;
                remove => _closeButtonClicked -= value;
            }

            public void Close()
            {
                CloseCallCount++;
            }

            public void ClickCloseButton()
            {
                _closeButtonClicked?.Invoke();
            }
        }
    }
}
