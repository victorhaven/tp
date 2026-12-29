using System;
using Core.Language;
using Core.Logging;
using Core.Settings;
using Core.Title;

namespace Core.Menu
{
    public sealed class MenuWindowPresenter : IDisposable
    {
        private readonly IMenuWindowView _view;
        private readonly GameSettings _gameSettings;
        private readonly ILanguageWindowOpener _languageWindowOpener;
        private readonly ITitleSceneNavigator _titleSceneNavigator;
        private readonly IFatalErrorReporter _fatalErrorReporter;
        private bool _isEntered;
        private bool _isNavigatingToTitle;
        private bool _isDisposed;

        private MenuWindowPresenter(
            IMenuWindowView view,
            GameSettings gameSettings,
            ILanguageWindowOpener languageWindowOpener,
            ITitleSceneNavigator titleSceneNavigator,
            IFatalErrorReporter fatalErrorReporter)
        {
            _view = view;
            _gameSettings = gameSettings;
            _languageWindowOpener = languageWindowOpener;
            _titleSceneNavigator = titleSceneNavigator;
            _fatalErrorReporter = fatalErrorReporter;
        }

        public static MenuWindowPresenter CreateWithLanguageOption(
            IMenuWindowView view,
            GameSettings gameSettings,
            ILanguageWindowOpener languageWindowOpener)
        {
            if (view == null)
            {
                throw new ArgumentNullException(nameof(view));
            }

            if (gameSettings == null)
            {
                throw new ArgumentNullException(nameof(gameSettings));
            }

            if (languageWindowOpener == null)
            {
                throw new ArgumentNullException(nameof(languageWindowOpener));
            }

            return new MenuWindowPresenter(
                view,
                gameSettings,
                languageWindowOpener,
                titleSceneNavigator: null,
                fatalErrorReporter: null);
        }

        public static MenuWindowPresenter CreateWithGoToTitleButton(
            IMenuWindowView view,
            GameSettings gameSettings,
            ITitleSceneNavigator titleSceneNavigator,
            IFatalErrorReporter fatalErrorReporter)
        {
            if (view == null)
            {
                throw new ArgumentNullException(nameof(view));
            }

            if (gameSettings == null)
            {
                throw new ArgumentNullException(nameof(gameSettings));
            }

            if (titleSceneNavigator == null)
            {
                throw new ArgumentNullException(nameof(titleSceneNavigator));
            }

            if (fatalErrorReporter == null)
            {
                throw new ArgumentNullException(nameof(fatalErrorReporter));
            }

            return new MenuWindowPresenter(
                view,
                gameSettings,
                languageWindowOpener: null,
                titleSceneNavigator,
                fatalErrorReporter);
        }

        public void Enter()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(MenuWindowPresenter));
            }

            if (_isEntered)
            {
                return;
            }

            _view.SetBgmEnabled(_gameSettings.IsBgmEnabled);
            _view.SetSfxEnabled(_gameSettings.IsSfxEnabled);
            _view.SetLanguageOptionVisible(_languageWindowOpener != null);
            _view.SetGoToTitleButtonVisible(_titleSceneNavigator != null);
            _view.BgmToggleChanged += OnBgmToggleChanged;
            _view.SfxToggleChanged += OnSfxToggleChanged;
            if (_languageWindowOpener != null)
            {
                _view.LanguageButtonClicked += OnLanguageButtonClicked;
            }

            if (_titleSceneNavigator != null)
            {
                _view.GoToTitleButtonClicked += OnGoToTitleButtonClicked;
            }

            _view.CloseButtonClicked += OnCloseButtonClicked;
            _gameSettings.BgmEnabledChanged += OnBgmEnabledChanged;
            _gameSettings.SfxEnabledChanged += OnSfxEnabledChanged;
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
                _view.BgmToggleChanged -= OnBgmToggleChanged;
                _view.SfxToggleChanged -= OnSfxToggleChanged;
                if (_languageWindowOpener != null)
                {
                    _view.LanguageButtonClicked -= OnLanguageButtonClicked;
                }

                if (_titleSceneNavigator != null)
                {
                    _view.GoToTitleButtonClicked -= OnGoToTitleButtonClicked;
                }

                _view.CloseButtonClicked -= OnCloseButtonClicked;
                _gameSettings.BgmEnabledChanged -= OnBgmEnabledChanged;
                _gameSettings.SfxEnabledChanged -= OnSfxEnabledChanged;
                _isEntered = false;
            }

            _isDisposed = true;
        }

        private void OnBgmToggleChanged(bool isEnabled)
        {
            _gameSettings.SetBgmEnabled(isEnabled);
        }

        private void OnSfxToggleChanged(bool isEnabled)
        {
            _gameSettings.SetSfxEnabled(isEnabled);
        }

        private void OnBgmEnabledChanged(bool isEnabled)
        {
            _view.SetBgmEnabled(isEnabled);
        }

        private void OnSfxEnabledChanged(bool isEnabled)
        {
            _view.SetSfxEnabled(isEnabled);
        }

        private void OnLanguageButtonClicked()
        {
            _languageWindowOpener.Open();
        }

        private async void OnGoToTitleButtonClicked()
        {
            if (_isDisposed || _isNavigatingToTitle)
            {
                return;
            }

            _isNavigatingToTitle = true;
            try
            {
                bool navigated = await _titleSceneNavigator.TryNavigateToTitleAsync();
                if (!navigated && !_isDisposed)
                {
                    _isNavigatingToTitle = false;
                }
            }
            catch (OperationCanceledException)
            {
                if (!_isDisposed)
                {
                    _isNavigatingToTitle = false;
                }
            }
            catch (Exception exception)
            {
                _fatalErrorReporter.ReportFatal("Failed to navigate to Title.", exception);
            }
        }

        private void OnCloseButtonClicked()
        {
            if (_isNavigatingToTitle)
            {
                return;
            }

            _view.Close();
        }
    }
}
