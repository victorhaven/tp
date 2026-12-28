using System;
using Core.Language;
using Core.Settings;
using UnityEngine.UIElements;
using UnityWorld.UI;

namespace UnityWorld.Language
{
    public sealed class LanguageWindowOpener : ILanguageWindowOpener, IDisposable
    {
        private readonly WindowStack _windowStack;
        private readonly VisualTreeAsset _languageWindowAsset;
        private readonly GameSettings _gameSettings;
        private readonly ILanguageSwitcher _languageSwitcher;
        private VisualElement _openWindowElement;
        private bool _isDisposed;

        public LanguageWindowOpener(
            WindowStack windowStack,
            VisualTreeAsset languageWindowAsset,
            GameSettings gameSettings,
            ILanguageSwitcher languageSwitcher)
        {
            _windowStack = windowStack ?? throw new ArgumentNullException(nameof(windowStack));
            if (languageWindowAsset == null)
            {
                throw new ArgumentNullException(nameof(languageWindowAsset));
            }

            _languageWindowAsset = languageWindowAsset;
            _gameSettings = gameSettings ?? throw new ArgumentNullException(nameof(gameSettings));
            _languageSwitcher = languageSwitcher ?? throw new ArgumentNullException(nameof(languageSwitcher));
        }

        public void Open()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(LanguageWindowOpener));
            }

            if (_openWindowElement != null)
            {
                return;
            }

            TemplateContainer windowElement = _languageWindowAsset.Instantiate();
            var view = new LanguageWindowView(windowElement, _windowStack);
            var presenter = new LanguageWindowPresenter(view, _gameSettings, _languageSwitcher);
            bool pushed = false;
            try
            {
                _windowStack.Push(
                    windowElement,
                    () =>
                    {
                        presenter.Dispose();
                        view.Dispose();
                        if (_openWindowElement == windowElement)
                        {
                            _openWindowElement = null;
                        }
                    });
                pushed = true;
                _openWindowElement = windowElement;
                presenter.Enter();
            }
            catch
            {
                if (pushed)
                {
                    _windowStack.Close(windowElement);
                }
                else
                {
                    presenter.Dispose();
                    view.Dispose();
                    if (_openWindowElement == windowElement)
                    {
                        _openWindowElement = null;
                    }
                }

                throw;
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            if (_openWindowElement != null)
            {
                _windowStack.Close(_openWindowElement);
            }
        }
    }
}
