using System;
using Core.Menu;

namespace Core.Home
{
    public sealed class HomePresenter : IDisposable
    {
        private readonly IHomeView _view;
        private readonly IMenuWindowOpener _menuWindowOpener;
        private bool _isEntered;
        private bool _isDisposed;

        public HomePresenter(IHomeView view, IMenuWindowOpener menuWindowOpener)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _menuWindowOpener = menuWindowOpener ?? throw new ArgumentNullException(nameof(menuWindowOpener));
        }

        public void Enter()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(HomePresenter));
            }

            if (_isEntered)
            {
                return;
            }

            _view.MenuButtonClicked += OnMenuButtonClicked;
            _isEntered = true;
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            if (_isEntered)
            {
                _view.MenuButtonClicked -= OnMenuButtonClicked;
                _isEntered = false;
            }

            _isDisposed = true;
        }

        private void OnMenuButtonClicked()
        {
            _menuWindowOpener.Open();
        }
    }
}
