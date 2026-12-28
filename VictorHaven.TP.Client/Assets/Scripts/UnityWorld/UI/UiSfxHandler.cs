using System;
using System.Collections.Generic;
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
        private readonly List<Button> _trackedButtons = new List<Button>(2);
        private readonly EventCallback<PointerUpEvent> _onButtonPointerUp;
        private readonly EventCallback<PointerCancelEvent> _onButtonPointerCancel;
        private readonly EventCallback<PointerCaptureOutEvent> _onButtonPointerCaptureOut;
        private readonly EventCallback<DetachFromPanelEvent> _onButtonDetachFromPanel;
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
            _onButtonPointerUp = OnButtonPointerUp;
            _onButtonPointerCancel = OnButtonPointerCancel;
            _onButtonPointerCaptureOut = OnButtonPointerCaptureOut;
            _onButtonDetachFromPanel = OnButtonDetachFromPanel;

            // Why: Captured PointerUpEvent targets the Button directly (bypassing _root) and triggers Button.clicked before ClickEvent, which closing buttons suppress.
            _root.RegisterCallback<PointerCaptureEvent>(OnPointerCapture, TrickleDown.TrickleDown);
            _root.RegisterCallback<NavigationSubmitEvent>(OnNavigationSubmit, TrickleDown.TrickleDown);
            // Why: Bubble-up ChangeEvent<bool> runs after AtTarget toggle handlers so game settings updates take effect before SFX plays.
            _root.RegisterCallback<ChangeEvent<bool>>(OnToggleValueChanged);
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _root.UnregisterCallback<PointerCaptureEvent>(OnPointerCapture, TrickleDown.TrickleDown);
            _root.UnregisterCallback<NavigationSubmitEvent>(OnNavigationSubmit, TrickleDown.TrickleDown);
            _root.UnregisterCallback<ChangeEvent<bool>>(OnToggleValueChanged);
            for (int i = _trackedButtons.Count - 1; i >= 0; i--)
            {
                UntrackButton(_trackedButtons[i]);
            }

            _isDisposed = true;
        }

        private void OnPointerCapture(PointerCaptureEvent captureEvent)
        {
            Button button = FindOwningButton(captureEvent.target as VisualElement);
            if (button == null || button.clickable == null || !button.enabledInHierarchy || button.ClassListContains(NoSfxClassName))
            {
                return;
            }

            TrackButton(button);
        }

        private void TrackButton(Button button)
        {
            if (_trackedButtons.Contains(button))
            {
                return;
            }

            _trackedButtons.Add(button);
            button.RegisterCallback(_onButtonPointerUp, TrickleDown.TrickleDown);
            button.RegisterCallback(_onButtonPointerCancel, TrickleDown.TrickleDown);
            button.RegisterCallback(_onButtonPointerCaptureOut);
            button.RegisterCallback(_onButtonDetachFromPanel);
        }

        private void UntrackButton(Button button)
        {
            if (!_trackedButtons.Remove(button))
            {
                return;
            }

            button.UnregisterCallback(_onButtonPointerUp, TrickleDown.TrickleDown);
            button.UnregisterCallback(_onButtonPointerCancel, TrickleDown.TrickleDown);
            button.UnregisterCallback(_onButtonPointerCaptureOut);
            button.UnregisterCallback(_onButtonDetachFromPanel);
        }

        private void OnButtonPointerUp(PointerUpEvent pointerUpEvent)
        {
            Button button = pointerUpEvent.currentTarget as Button;
            if (button == null || !button.HasPointerCapture(pointerUpEvent.pointerId))
            {
                return;
            }

            bool committed = pointerUpEvent.button == 0
                && button.clickable != null
                && button.ContainsPoint(button.WorldToLocal((Vector2)pointerUpEvent.position));
            UntrackButton(button);
            if (committed)
            {
                TryPlayButtonClick(button);
            }
        }

        private void OnButtonPointerCancel(PointerCancelEvent pointerCancelEvent)
        {
            if (pointerCancelEvent.currentTarget is Button button && button.HasPointerCapture(pointerCancelEvent.pointerId))
            {
                UntrackButton(button);
            }
        }

        private void OnButtonPointerCaptureOut(PointerCaptureOutEvent captureOutEvent)
        {
            if (captureOutEvent.currentTarget is Button button)
            {
                UntrackButton(button);
            }
        }

        private void OnButtonDetachFromPanel(DetachFromPanelEvent detachEvent)
        {
            if (detachEvent.currentTarget is Button button)
            {
                UntrackButton(button);
            }
        }

        private void OnNavigationSubmit(NavigationSubmitEvent submitEvent)
        {
            TryPlayButtonClick(FindOwningButton(submitEvent.target as VisualElement));
        }

        private void OnToggleValueChanged(ChangeEvent<bool> changeEvent)
        {
            if (changeEvent.target is Toggle toggle
                && toggle.enabledInHierarchy
                && !toggle.ClassListContains(NoSfxClassName))
            {
                _sfxPlayer.Play(_defaultButtonClickClip);
            }
        }

        private void TryPlayButtonClick(Button button)
        {
            if (button == null || button.clickable == null || !button.enabledInHierarchy || button.ClassListContains(NoSfxClassName))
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
