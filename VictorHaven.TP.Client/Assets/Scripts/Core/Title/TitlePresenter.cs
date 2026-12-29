using System;
using Core.Home;
using Core.Logging;
using Core.Menu;

namespace Core.Title
{
    public sealed class TitlePresenter : IDisposable
    {
        private readonly ITitleView _view;
        private readonly IMenuWindowOpener _menuWindowOpener;
        private readonly IHomeSceneNavigator _homeSceneNavigator;
        private readonly IFatalErrorReporter _fatalErrorReporter;
        private readonly string _appVersion;
        private bool _isEntered;
        private bool _isNavigatingToHome;
        private bool _isDisposed;

        public TitlePresenter(
            ITitleView view,
            IMenuWindowOpener menuWindowOpener,
            IHomeSceneNavigator homeSceneNavigator,
            IFatalErrorReporter fatalErrorReporter,
            string appVersion)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _menuWindowOpener = menuWindowOpener ?? throw new ArgumentNullException(nameof(menuWindowOpener));
            _homeSceneNavigator = homeSceneNavigator ?? throw new ArgumentNullException(nameof(homeSceneNavigator));
            _fatalErrorReporter = fatalErrorReporter ?? throw new ArgumentNullException(nameof(fatalErrorReporter));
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

        private async void OnStartButtonClicked()
        {
            if (_isDisposed || _isNavigatingToHome)
            {
                return;
            }

            _isNavigatingToHome = true;
            try
            {
                bool navigated = await _homeSceneNavigator.TryNavigateToHomeAsync();
                if (!navigated && !_isDisposed)
                {
                    _isNavigatingToHome = false;
                }
            }
            catch (OperationCanceledException)
            {
                if (!_isDisposed)
                {
                    _isNavigatingToHome = false;
                }
            }
            catch (Exception exception)
            {
                _fatalErrorReporter.ReportFatal("Failed to navigate from Title to Home.", exception);
            }
        }

        private void OnMenuButtonClicked()
        {
            if (_isNavigatingToHome)
            {
                return;
            }

            _menuWindowOpener.Open();
        }
    }
}
