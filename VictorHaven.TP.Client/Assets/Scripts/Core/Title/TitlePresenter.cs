using System;
using Core.Menu;

namespace Core.Title
{
    public sealed class TitlePresenter : IDisposable
    {
        private readonly ITitleView _view;
        private readonly IMenuWindowOpener _menuWindowOpener;
        private readonly string _appVersion;
        private bool _isEntered;
        private bool _isDisposed;

        public TitlePresenter(ITitleView view, IMenuWindowOpener menuWindowOpener, string appVersion)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _menuWindowOpener = menuWindowOpener ?? throw new ArgumentNullException(nameof(menuWindowOpener));
            _appVersion = appVersion ?? throw new ArgumentNullException(nameof(appVersion));
        }

        public void Enter()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(TitlePresenter));
            }

            if (_isEntered)
            {
                return;
            }

            _view.SetVersionText(FormatVersionText(_appVersion));
            _view.PlayBgm();
            _view.StartButtonClicked += OnStartButtonClicked;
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
                _view.StartButtonClicked -= OnStartButtonClicked;
                _view.MenuButtonClicked -= OnMenuButtonClicked;
                _view.StopBgm();
                _isEntered = false;
            }

            _isDisposed = true;
        }

        private static string FormatVersionText(string appVersion)
        {
            string trimmed = appVersion.Trim();
            if (trimmed.Length == 0)
            {
                return string.Empty;
            }

            if (trimmed[0] == 'v' || trimmed[0] == 'V')
            {
                string withoutPrefix = trimmed.Substring(1).TrimStart();
                return withoutPrefix.Length == 0 ? string.Empty : $"v{withoutPrefix}";
            }

            return $"v{trimmed}";
        }

        private void OnStartButtonClicked()
        {
            // Why: Start button navigation is intentionally deferred until the next screen is introduced.
        }

        private void OnMenuButtonClicked()
        {
            _menuWindowOpener.Open();
        }
    }
}
