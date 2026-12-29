using System;
using Core.Settings;
using Core.Title;
using UnityEngine;
using UnityEngine.UIElements;
using UnityWorld.Audio;
using UnityWorld.Bootstrap;
using UnityWorld.Home;
using UnityWorld.Language;
using UnityWorld.Menu;
using UnityWorld.Resources;
using UnityWorld.Scenes;
using UnityWorld.UI;

namespace UnityWorld.Title
{
    public sealed class TitleSceneLoader : SceneLoader
    {
        [SerializeField] private TitleView _titleView;
        [SerializeField] private UIDocument _windowStackDocument;
        [SerializeField] private VisualTreeAsset _menuWindowAsset;
        [SerializeField] private VisualTreeAsset _languageWindowAsset;
        [SerializeField] private AudioSource _bgmAudioSource;
        [SerializeField] private AudioSource _sfxAudioSource;
        [SerializeField] private AudioClip _defaultButtonClickClip;
        [SerializeField] private AssetReferenceScene _homeScene;

        private GameSettings _gameSettings;
        private BgmPlayer _bgmPlayer;
        private SfxPlayer _sfxPlayer;
        private WindowStack _windowStack;
        private TitlePresenter _presenter;
        private LanguageWindowOpener _languageWindowOpener;
        private MenuWindowOpener _menuWindowOpener;
        private UiSfxHandler _titleUiSfxHandler;
        private UiSfxHandler _windowStackUiSfxHandler;
        private bool _isInitialized;
        private bool _isDisposed;

        public override void Initialize(SessionContext sessionContext)
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(TitleSceneLoader));
            }

            if (_isInitialized)
            {
                throw new InvalidOperationException("TitleSceneLoader has already been initialized.");
            }

            if (sessionContext == null)
            {
                throw new ArgumentNullException(nameof(sessionContext));
            }

            if (_titleView == null)
            {
                throw new InvalidOperationException("TitleSceneLoader requires a serialized TitleView reference.");
            }

            if (_windowStackDocument == null)
            {
                throw new InvalidOperationException("TitleSceneLoader requires a serialized WindowStack UIDocument reference.");
            }

            if (_homeScene == null || !_homeScene.RuntimeKeyIsValid())
            {
                throw new InvalidOperationException("TitleSceneLoader requires a valid serialized Home AssetReferenceScene.");
            }

            VisualElement windowStackRoot = _windowStackDocument.rootVisualElement
                ?? throw new InvalidOperationException("WindowStack UIDocument has no rootVisualElement.");

            _gameSettings = sessionContext.GameSettings;
            _bgmPlayer = new BgmPlayer(_bgmAudioSource, _gameSettings.IsBgmEnabled);
            _sfxPlayer = new SfxPlayer(_sfxAudioSource, _gameSettings.IsSfxEnabled);
            _gameSettings.BgmEnabledChanged += _bgmPlayer.SetEnabled;
            _gameSettings.SfxEnabledChanged += _sfxPlayer.SetEnabled;

            _windowStack = new WindowStack(windowStackRoot);

            _titleView.BgmPlayer = _bgmPlayer;
            _titleView.Initialize();
            _titleUiSfxHandler = new UiSfxHandler(
                _titleView.RootVisualElement,
                _sfxPlayer,
                _defaultButtonClickClip);
            _windowStackUiSfxHandler = new UiSfxHandler(
                windowStackRoot,
                _sfxPlayer,
                _defaultButtonClickClip);

            _languageWindowOpener = new LanguageWindowOpener(
                _windowStack,
                _languageWindowAsset,
                _gameSettings,
                sessionContext.LanguageSwitcher);
            _menuWindowOpener = MenuWindowOpener.CreateWithLanguageOption(
                _windowStack,
                _menuWindowAsset,
                _gameSettings,
                _languageWindowOpener);
            var homeSceneNavigator = new HomeSceneNavigator(sessionContext, _homeScene);
            _presenter = new TitlePresenter(
                _titleView,
                _menuWindowOpener,
                homeSceneNavigator,
                sessionContext.FatalErrorReporter,
                sessionContext.AppVersion);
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

            if (_gameSettings != null)
            {
                if (_bgmPlayer != null)
                {
                    _gameSettings.BgmEnabledChanged -= _bgmPlayer.SetEnabled;
                }

                if (_sfxPlayer != null)
                {
                    _gameSettings.SfxEnabledChanged -= _sfxPlayer.SetEnabled;
                }
            }

            _presenter?.Dispose();
            _languageWindowOpener?.Dispose();
            _menuWindowOpener?.Dispose();
            _windowStack?.CloseAll();
            _windowStackUiSfxHandler?.Dispose();
            _titleUiSfxHandler?.Dispose();

            _gameSettings = null;
            _bgmPlayer = null;
            _sfxPlayer = null;
            _windowStack = null;
            _presenter = null;
            _languageWindowOpener = null;
            _menuWindowOpener = null;
            _titleUiSfxHandler = null;
            _windowStackUiSfxHandler = null;
        }

        private void OnDestroy()
        {
            Dispose();
        }
    }
}
