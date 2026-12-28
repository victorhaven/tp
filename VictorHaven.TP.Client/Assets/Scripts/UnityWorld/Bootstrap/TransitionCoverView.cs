using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace UnityWorld.Bootstrap
{
    public sealed class TransitionCoverView : MonoBehaviour
    {
        private const string ErrorLabelName = "error-label";
        private const string HiddenStateClassName = "blind-cover--hidden";
        private const string ErrorStateClassName = "blind-cover--error";

        [SerializeField] private UIDocument _uiDocument;

        private VisualElement _boundRoot;
        private Label _errorLabel;

        public bool IsVisible { get; private set; } = true;

        public void Show()
        {
            EnsureVisualElementsBound();

            _errorLabel.text = string.Empty;
            _boundRoot.RemoveFromClassList(ErrorStateClassName);
            _boundRoot.RemoveFromClassList(HiddenStateClassName);
            IsVisible = true;
        }

        public void Hide()
        {
            EnsureVisualElementsBound();

            _boundRoot.RemoveFromClassList(ErrorStateClassName);
            _boundRoot.AddToClassList(HiddenStateClassName);
            IsVisible = false;
        }

        public void ShowError(string message)
        {
            EnsureVisualElementsBound();

            _errorLabel.text = message ?? string.Empty;
            _boundRoot.RemoveFromClassList(HiddenStateClassName);
            _boundRoot.AddToClassList(ErrorStateClassName);
            IsVisible = true;
        }

        private void EnsureVisualElementsBound()
        {
            VisualElement root = _uiDocument.rootVisualElement;
            if (root == _boundRoot && _boundRoot != null)
            {
                return;
            }

            _errorLabel = root.Q<Label>(ErrorLabelName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{ErrorLabelName}'.");
            _boundRoot = root;
        }
    }
}
