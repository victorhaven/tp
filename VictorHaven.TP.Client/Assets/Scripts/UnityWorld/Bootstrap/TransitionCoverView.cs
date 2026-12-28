using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace UnityWorld.Bootstrap
{
    public sealed class TransitionCoverView : MonoBehaviour
    {
        private const string ErrorLabelName = "error-label";

        [SerializeField] private UIDocument _uiDocument;

        public bool IsVisible { get; private set; } = true;

        public void Show()
        {
            ShowWithErrorState(string.Empty, DisplayStyle.None);
        }

        public void Hide()
        {
            _uiDocument.rootVisualElement.style.display = DisplayStyle.None;
            IsVisible = false;
        }

        public void ShowError(string message)
        {
            ShowWithErrorState(message ?? string.Empty, DisplayStyle.Flex);
        }

        private void ShowWithErrorState(string errorMessage, DisplayStyle errorDisplay)
        {
            VisualElement root = _uiDocument.rootVisualElement;
            root.style.display = DisplayStyle.Flex;
            Label errorLabel = root.Q<Label>(ErrorLabelName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{ErrorLabelName}'.");
            errorLabel.text = errorMessage;
            errorLabel.style.display = errorDisplay;
            IsVisible = true;
        }
    }
}
