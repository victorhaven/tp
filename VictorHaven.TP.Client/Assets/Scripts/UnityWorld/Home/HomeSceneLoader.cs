using System;
using Core.Home;
using Core.Settings;
using UnityEngine;
using UnityEngine.UIElements;
using UnityWorld.Audio;
using UnityWorld.Bootstrap;
using UnityWorld.Menu;
using UnityWorld.Resources;
using UnityWorld.Scenes;
using UnityWorld.Title;
using UnityWorld.UI;

namespace UnityWorld.Home
{
    public sealed class HomeSceneLoader : SceneLoader
    {
        [SerializeField] private HomeView _homeView;
        [SerializeField] private UIDocument _windowStackDocument;
        [SerializeField] private VisualTreeAsset _menuWindowAsset;
        [SerializeField] private AudioSource _sfxAudioSource;
        [SerializeField] private AudioClip _defaultButtonClickClip;
        [SerializeField] private AssetReferenceScene _titleScene;

        private GameSettings _gameSettings;
        private SfxPlayer _sfxPlayer;
        private WindowStack _windowStack;
        private HomePresenter _presenter;
        private MenuWindowOpener _menuWindowOpener;
        private UiSfxHandler _homeUiSfxHandler;
        private UiSfxHandler _windowStackUiSfxHandler;
        private bool _isInitialized;
        private bool _isDisposed;

        public override void Initialize(SessionContext sessionContext)
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(HomeSceneLoader));
            }

            if (_isInitialized)
            {
                throw new InvalidOperationException("HomeSceneLoader has already been initialized.");
            }

            if (sessionContext == null)
            {
                throw new ArgumentNullException(nameof(sessionContext));
            }

            if (_homeView == null)
            {
                throw new InvalidOperationException("HomeSceneLoader requires a serialized HomeView reference.");
            }

            if (_windowStackDocument == null)
            {
                throw new InvalidOperationException("HomeSceneLoader requires a serialized WindowStack UIDocument reference.");
            }

            if (_titleScene == null || !_titleScene.RuntimeKeyIsValid())
            {
                throw new InvalidOperationException("HomeSceneLoader requires a valid serialized Title AssetReferenceScene.");
            }

            VisualElement windowStackRoot = _windowStackDocument.rootVisualElement
                ?? throw new InvalidOperationException("WindowStack UIDocument has no rootVisualElement.");

            _gameSettings = sessionContext.GameSettings;
            _sfxPlayer = new SfxPlayer(_sfxAudioSource, _gameSettings.IsSfxEnabled);
            _gameSettings.SfxEnabledChanged += _sfxPlayer.SetEnabled;

            _windowStack = new WindowStack(windowStackRoot);

            _homeView.Initialize();
            _homeUiSfxHandler = new UiSfxHandler(
                _homeView.RootVisualElement,
                _sfxPlayer,
                _defaultButtonClickClip);
            _windowStackUiSfxHandler = new UiSfxHandler(
                windowStackRoot,
                _sfxPlayer,
                _defaultButtonClickClip);

            var titleSceneNavigator = new TitleSceneNavigator(sessionContext, _titleScene);
            _menuWindowOpener = MenuWindowOpener.CreateWithGoToTitleButton(
                _windowStack,
                _menuWindowAsset,
                _gameSettings,
                titleSceneNavigator,
                sessionContext.FatalErrorReporter);
            _presenter = new HomePresenter(_homeView, _menuWindowOpener);
            _presenter.Enter();
            _isInitialized = true;
        }

        public override void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;

            if (_gameSettings != null && _sfxPlayer != null)
            {
                _gameSettings.SfxEnabledChanged -= _sfxPlayer.SetEnabled;
            }

            _presenter?.Dispose();
            _menuWindowOpener?.Dispose();
            _windowStack?.CloseAll();
            _windowStackUiSfxHandler?.Dispose();
            _homeUiSfxHandler?.Dispose();

            _gameSettings = null;
            _sfxPlayer = null;
            _windowStack = null;
            _presenter = null;
            _menuWindowOpener = null;
            _homeUiSfxHandler = null;
            _windowStackUiSfxHandler = null;
        }

        private void OnDestroy()
        {
            Dispose();
        }
    }
}
