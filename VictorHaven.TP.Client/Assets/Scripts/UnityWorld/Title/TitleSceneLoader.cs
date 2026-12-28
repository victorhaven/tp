using System;
using Core.Title;
using UnityEngine;
using UnityWorld.Bootstrap;
using UnityWorld.Scenes;
using UnityWorld.UI;

namespace UnityWorld.Title
{
    public sealed class TitleSceneLoader : SceneLoader
    {
        [SerializeField] private TitleView _titleView;

        private TitlePresenter _presenter;
        private UiSfxHandler _uiSfxHandler;

        public override void Initialize(SessionServices sessionServices)
        {
            if (sessionServices == null)
            {
                throw new ArgumentNullException(nameof(sessionServices));
            }

            _titleView.BgmPlayer = sessionServices.BgmPlayer;
            _titleView.Initialize();
            _uiSfxHandler = new UiSfxHandler(
                _titleView.RootVisualElement,
                sessionServices.SfxPlayer,
                sessionServices.DefaultButtonClickClip);

            _presenter = new TitlePresenter(_titleView, sessionServices.AppVersion);
            _presenter.Enter();
        }

        private void OnDestroy()
        {
            _presenter?.Dispose();
            _uiSfxHandler?.Dispose();
        }
    }
}
