using System;
using Core.Title;
using UnityEngine;
using UnityEngine.UIElements;
using UnityWorld.Audio;
using UnityWorld.Bootstrap;
using UnityWorld.Menu;
using UnityWorld.Scenes;
using UnityWorld.UI;

namespace UnityWorld.Title
{
    public sealed class TitleSceneLoader : SceneLoader
    {
        [SerializeField] private TitleView _titleView;
        [SerializeField] private UIDocument _windowStackDocument;
        [SerializeField] private VisualTreeAsset _menuWindowAsset;
        [SerializeField] private AudioSource _bgmAudioSource;
        [SerializeField] private AudioSource _sfxAudioSource;
        [SerializeField] private AudioClip _defaultButtonClickClip;

        private WindowStack _windowStack;
        private TitlePresenter _presenter;
        private MenuWindowOpener _menuWindowOpener;
        private UiSfxHandler _titleUiSfxHandler;
        private UiSfxHandler _windowStackUiSfxHandler;

        public override void Initialize(SessionContext sessionContext)
        {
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

            VisualElement windowStackRoot = _windowStackDocument.rootVisualElement
                ?? throw new InvalidOperationException("WindowStack UIDocument has no rootVisualElement.");

            var bgmPlayer = new BgmPlayer(_bgmAudioSource);
            var sfxPlayer = new SfxPlayer(_sfxAudioSource);
            _windowStack = new WindowStack(windowStackRoot);

            _titleView.BgmPlayer = bgmPlayer;
            _titleView.Initialize();
            _titleUiSfxHandler = new UiSfxHandler(
                _titleView.RootVisualElement,
                sfxPlayer,
                _defaultButtonClickClip);
            _windowStackUiSfxHandler = new UiSfxHandler(
                windowStackRoot,
                sfxPlayer,
                _defaultButtonClickClip);

            _menuWindowOpener = new MenuWindowOpener(_windowStack, _menuWindowAsset);
            _presenter = new TitlePresenter(_titleView, _menuWindowOpener, sessionContext.AppVersion);
            _presenter.Enter();
        }

        private void OnDestroy()
        {
            _presenter?.Dispose();
            _menuWindowOpener?.Dispose();
            _windowStack?.CloseAll();
            _windowStackUiSfxHandler?.Dispose();
            _titleUiSfxHandler?.Dispose();
        }
    }
}
