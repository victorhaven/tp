using System;
using UnityEngine;
using UnityEngine.UIElements;
using UnityWorld.Audio;

namespace UnityWorld.UI
{
    public sealed class UiSfxHandler : IDisposable
    {
        public const string NoSfxClassName = "ui-sfx-none";

        private readonly VisualElement _root;
        private readonly SfxPlayer _sfxPlayer;
        private readonly AudioClip _defaultButtonClickClip;
        private bool _isDisposed;

        public UiSfxHandler(VisualElement root, SfxPlayer sfxPlayer, AudioClip defaultButtonClickClip)
        {
            _root = root ?? throw new ArgumentNullException(nameof(root));
            _sfxPlayer = sfxPlayer ?? throw new ArgumentNullException(nameof(sfxPlayer));
            if (defaultButtonClickClip == null)
            {
                throw new ArgumentNullException(nameof(defaultButtonClickClip));
            }

            _defaultButtonClickClip = defaultButtonClickClip;
            _root.RegisterCallback<ClickEvent>(OnClick, TrickleDown.TrickleDown);
            _root.RegisterCallback<NavigationSubmitEvent>(OnNavigationSubmit, TrickleDown.TrickleDown);
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _root.UnregisterCallback<ClickEvent>(OnClick, TrickleDown.TrickleDown);
            _root.UnregisterCallback<NavigationSubmitEvent>(OnNavigationSubmit, TrickleDown.TrickleDown);
            _isDisposed = true;
        }

        private void OnClick(ClickEvent clickEvent)
        {
            if (clickEvent.button != 0)
            {
                return;
            }

            TryPlayButtonClick(clickEvent.target as VisualElement);
        }

        private void OnNavigationSubmit(NavigationSubmitEvent submitEvent)
        {
            TryPlayButtonClick(submitEvent.target as VisualElement);
        }

        private void TryPlayButtonClick(VisualElement target)
        {
            Button button = FindOwningButton(target);
            if (button == null || !button.enabledInHierarchy || button.ClassListContains(NoSfxClassName))
            {
                return;
            }

            _sfxPlayer.Play(_defaultButtonClickClip);
        }

        private Button FindOwningButton(VisualElement target)
        {
            VisualElement current = target;
            while (current != null)
            {
                if (current is Button button)
                {
                    return button;
                }

                if (current == _root)
                {
                    break;
                }

                current = current.parent;
            }

            return null;
        }
    }
}
