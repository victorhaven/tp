using System;
using Core.Language;
using Core.Logging;
using Core.Menu;
using Core.Settings;
using Core.Title;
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
        private readonly ITitleSceneNavigator _titleSceneNavigator;
        private readonly IFatalErrorReporter _fatalErrorReporter;
        private VisualElement _openWindowElement;
        private bool _isDisposed;

        private MenuWindowOpener(
            WindowStack windowStack,
            VisualTreeAsset menuWindowAsset,
            GameSettings gameSettings,
            ILanguageWindowOpener languageWindowOpener,
            ITitleSceneNavigator titleSceneNavigator,
            IFatalErrorReporter fatalErrorReporter)
        {
            _windowStack = windowStack;
            _menuWindowAsset = menuWindowAsset;
            _gameSettings = gameSettings;
            _languageWindowOpener = languageWindowOpener;
            _titleSceneNavigator = titleSceneNavigator;
            _fatalErrorReporter = fatalErrorReporter;
        }

        public static MenuWindowOpener CreateWithLanguageOption(
            WindowStack windowStack,
            VisualTreeAsset menuWindowAsset,
            GameSettings gameSettings,
            ILanguageWindowOpener languageWindowOpener)
        {
            if (windowStack == null)
            {
                throw new ArgumentNullException(nameof(windowStack));
            }

            if (menuWindowAsset == null)
            {
                throw new ArgumentNullException(nameof(menuWindowAsset));
            }

            if (gameSettings == null)
            {
                throw new ArgumentNullException(nameof(gameSettings));
            }

            if (languageWindowOpener == null)
            {
                throw new ArgumentNullException(nameof(languageWindowOpener));
            }

            return new MenuWindowOpener(
                windowStack,
                menuWindowAsset,
                gameSettings,
                languageWindowOpener,
                titleSceneNavigator: null,
                fatalErrorReporter: null);
        }

        public static MenuWindowOpener CreateWithGoToTitleButton(
            WindowStack windowStack,
            VisualTreeAsset menuWindowAsset,
            GameSettings gameSettings,
            ITitleSceneNavigator titleSceneNavigator,
            IFatalErrorReporter fatalErrorReporter)
        {
            if (windowStack == null)
            {
                throw new ArgumentNullException(nameof(windowStack));
            }

            if (menuWindowAsset == null)
            {
                throw new ArgumentNullException(nameof(menuWindowAsset));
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

            return new MenuWindowOpener(
                windowStack,
                menuWindowAsset,
                gameSettings,
                languageWindowOpener: null,
                titleSceneNavigator,
                fatalErrorReporter);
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
            MenuWindowPresenter presenter = _languageWindowOpener != null
                ? MenuWindowPresenter.CreateWithLanguageOption(view, _gameSettings, _languageWindowOpener)
                : MenuWindowPresenter.CreateWithGoToTitleButton(view, _gameSettings, _titleSceneNavigator, _fatalErrorReporter);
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
