using System;
using Core.Language;
using Core.Settings;

namespace Core.Menu
{
    public sealed class MenuWindowPresenter : IDisposable
    {
        private readonly IMenuWindowView _view;
        private readonly GameSettings _gameSettings;
        private readonly ILanguageWindowOpener _languageWindowOpener;
        private bool _isEntered;
        private bool _isDisposed;

        public MenuWindowPresenter(
            IMenuWindowView view,
            GameSettings gameSettings,
            ILanguageWindowOpener languageWindowOpener)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _gameSettings = gameSettings ?? throw new ArgumentNullException(nameof(gameSettings));
            _languageWindowOpener = languageWindowOpener ?? throw new ArgumentNullException(nameof(languageWindowOpener));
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
            _view.BgmToggleChanged += OnBgmToggleChanged;
            _view.SfxToggleChanged += OnSfxToggleChanged;
            _view.LanguageButtonClicked += OnLanguageButtonClicked;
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
                _view.LanguageButtonClicked -= OnLanguageButtonClicked;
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

        private void OnCloseButtonClicked()
        {
            _view.Close();
        }
    }
}
