using System;
using Core.Language;
using UnityEngine.UIElements;
using UnityWorld.UI;

namespace UnityWorld.Language
{
    public sealed class LanguageWindowView : ILanguageWindowView, IDisposable
    {
        private const string CloseButtonName = "close-button";

        private readonly VisualElement _rootElement;
        private readonly WindowStack _windowStack;
        private readonly Button _closeButton;
        private bool _isDisposed;

        public event Action CloseButtonClicked;

        public LanguageWindowView(VisualElement rootElement, WindowStack windowStack)
        {
            _rootElement = rootElement ?? throw new ArgumentNullException(nameof(rootElement));
            _windowStack = windowStack ?? throw new ArgumentNullException(nameof(windowStack));
            _closeButton = _rootElement.Q<Button>(CloseButtonName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{CloseButtonName}'.");

            _closeButton.clicked += OnCloseButtonClicked;
        }

        public void Close()
        {
            _windowStack.Close(_rootElement);
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _closeButton.clicked -= OnCloseButtonClicked;
            _isDisposed = true;
        }

        private void OnCloseButtonClicked()
        {
            CloseButtonClicked?.Invoke();
        }
    }
}
