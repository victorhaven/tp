using System;
using Core.Language;
using Core.Menu;
using Core.Settings;
using UnityEngine.UIElements;
using UnityWorld.UI;

namespace UnityWorld.Menu
{
    public sealed class MenuWindowOpener : IMenuWindowOpener, IDisposable
    {
        private readonly WindowStack _windowStack;
        private readonly VisualTreeAsset _menuWindowAsset;
        private readonly GameSettings _gameSettings;
        private readonly ILanguageWindowOpener _languageWindowOpener;
        private VisualElement _openWindowElement;
        private bool _isDisposed;

        public MenuWindowOpener(
            WindowStack windowStack,
            VisualTreeAsset menuWindowAsset,
            GameSettings gameSettings,
            ILanguageWindowOpener languageWindowOpener)
        {
            _windowStack = windowStack ?? throw new ArgumentNullException(nameof(windowStack));
            if (menuWindowAsset == null)
            {
                throw new ArgumentNullException(nameof(menuWindowAsset));
            }

            _menuWindowAsset = menuWindowAsset;
            _gameSettings = gameSettings ?? throw new ArgumentNullException(nameof(gameSettings));
            _languageWindowOpener = languageWindowOpener ?? throw new ArgumentNullException(nameof(languageWindowOpener));
        }

        public void Open()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(MenuWindowOpener));
            }

            if (_openWindowElement != null)
            {
                return;
            }

            TemplateContainer windowElement = _menuWindowAsset.Instantiate();
            var view = new MenuWindowView(windowElement, _windowStack);
            var presenter = new MenuWindowPresenter(view, _gameSettings, _languageWindowOpener);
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
