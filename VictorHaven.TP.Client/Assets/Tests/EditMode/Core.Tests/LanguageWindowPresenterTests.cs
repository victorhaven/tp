using System;
using Core.Language;
using NUnit.Framework;

namespace Core.Tests
{
    public sealed class LanguageWindowPresenterTests
    {
        [Test]
        public void Constructor_NullView_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new LanguageWindowPresenter(null));
        }

        [Test]
        public void Enter_CalledTwice_SubscribesOnce()
        {
            var fakeView = new FakeLanguageWindowView();
            using var presenter = new LanguageWindowPresenter(fakeView);

            presenter.Enter();
            presenter.Enter();

            Assert.That(fakeView.CloseButtonSubscriberCount, Is.EqualTo(1));
        }

        [Test]
        public void CloseButtonClicked_AfterEnter_ClosesViewOnce()
        {
            var fakeView = new FakeLanguageWindowView();
            using var presenter = new LanguageWindowPresenter(fakeView);
            presenter.Enter();

            fakeView.ClickCloseButton();

            Assert.That(fakeView.CloseCallCount, Is.EqualTo(1));
        }

        [Test]
        public void Dispose_BeforeEnter_DoesNotThrowAndBlocksSubsequentEnter()
        {
            var fakeView = new FakeLanguageWindowView();
            var presenter = new LanguageWindowPresenter(fakeView);

            Assert.DoesNotThrow(presenter.Dispose);
            Assert.That(fakeView.CloseButtonSubscriberCount, Is.EqualTo(0));
            Assert.Throws<ObjectDisposedException>(presenter.Enter);
        }

        [Test]
        public void Dispose_AfterEnter_UnsubscribesAndBlocksSubsequentEnter()
        {
            var fakeView = new FakeLanguageWindowView();
            var presenter = new LanguageWindowPresenter(fakeView);
            presenter.Enter();

            presenter.Dispose();
            presenter.Dispose();
            fakeView.ClickCloseButton();

            Assert.That(fakeView.CloseButtonSubscriberCount, Is.EqualTo(0));
            Assert.That(fakeView.CloseCallCount, Is.EqualTo(0));
            Assert.Throws<ObjectDisposedException>(presenter.Enter);
        }

        private sealed class FakeLanguageWindowView : ILanguageWindowView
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
