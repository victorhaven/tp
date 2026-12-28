using System;
using Core.Settings;

namespace Core.Language
{
    public sealed class LanguageWindowPresenter : IDisposable
    {
        private readonly ILanguageWindowView _view;
        private readonly GameSettings _gameSettings;
        private readonly ILanguageSwitcher _languageSwitcher;
        private bool _isEntered;
        private bool _isDisposed;

        public LanguageWindowPresenter(
            ILanguageWindowView view,
            GameSettings gameSettings,
            ILanguageSwitcher languageSwitcher)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _gameSettings = gameSettings ?? throw new ArgumentNullException(nameof(gameSettings));
            _languageSwitcher = languageSwitcher ?? throw new ArgumentNullException(nameof(languageSwitcher));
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

            _view.SetSelectedLanguage(_languageSwitcher.ActiveLanguageCode);
            _view.LanguageOptionClicked += OnLanguageOptionClicked;
            _view.CloseButtonClicked += OnCloseButtonClicked;
            _languageSwitcher.ActiveLanguageChanged += OnActiveLanguageChanged;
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
                _view.LanguageOptionClicked -= OnLanguageOptionClicked;
                _view.CloseButtonClicked -= OnCloseButtonClicked;
                _languageSwitcher.ActiveLanguageChanged -= OnActiveLanguageChanged;
                _isEntered = false;
            }

            _isDisposed = true;
        }

        private void OnLanguageOptionClicked(string languageCode)
        {
            if (_languageSwitcher.TrySwitchLanguage(languageCode))
            {
                _gameSettings.SetLanguageCode(languageCode);
            }
        }

        private void OnActiveLanguageChanged(string languageCode)
        {
            _view.SetSelectedLanguage(languageCode);
        }

        private void OnCloseButtonClicked()
        {
            _view.Close();
        }
    }
}
