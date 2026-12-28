using System;

namespace Core.Language
{
    public sealed class LanguageWindowPresenter : IDisposable
    {
        private readonly ILanguageWindowView _view;
        private bool _isEntered;
        private bool _isDisposed;

        public LanguageWindowPresenter(ILanguageWindowView view)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
        }

        public void Enter()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(LanguageWindowPresenter));
            }

            if (_isEntered)
            {
                return;
            }

            _view.CloseButtonClicked += OnCloseButtonClicked;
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
                _view.CloseButtonClicked -= OnCloseButtonClicked;
                _isEntered = false;
            }

            _isDisposed = true;
        }

        private void OnCloseButtonClicked()
        {
            _view.Close();
        }
    }
}
