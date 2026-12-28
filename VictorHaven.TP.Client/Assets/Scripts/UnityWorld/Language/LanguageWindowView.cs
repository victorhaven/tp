using System;
using Core.Language;
using UnityEngine.UIElements;
using UnityWorld.UI;

namespace UnityWorld.Language
{
    public sealed class LanguageWindowView : ILanguageWindowView, IDisposable
    {
        private const string EnglishButtonName = "language-english-button";
        private const string KoreanButtonName = "language-korean-button";
        private const string CloseButtonName = "close-button";
        private const string SelectedOptionClassName = "language-option-button--selected";
        private const string EnglishLanguageCode = "en";
        private const string KoreanLanguageCode = "ko";

        private readonly VisualElement _rootElement;
        private readonly WindowStack _windowStack;
        private readonly Button _englishButton;
        private readonly Button _koreanButton;
        private readonly Button _closeButton;
        private bool _isDisposed;

        public event Action<string> LanguageOptionClicked;
        public event Action CloseButtonClicked;

        public LanguageWindowView(VisualElement rootElement, WindowStack windowStack)
        {
            _rootElement = rootElement ?? throw new ArgumentNullException(nameof(rootElement));
            _windowStack = windowStack ?? throw new ArgumentNullException(nameof(windowStack));
            _englishButton = _rootElement.Q<Button>(EnglishButtonName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{EnglishButtonName}'.");
            _koreanButton = _rootElement.Q<Button>(KoreanButtonName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{KoreanButtonName}'.");
            _closeButton = _rootElement.Q<Button>(CloseButtonName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{CloseButtonName}'.");

            _englishButton.clicked += OnEnglishButtonClicked;
            _koreanButton.clicked += OnKoreanButtonClicked;
            _closeButton.clicked += OnCloseButtonClicked;
        }

        public void SetSelectedLanguage(string languageCode)
        {
            _englishButton.EnableInClassList(
                SelectedOptionClassName,
                string.Equals(languageCode, EnglishLanguageCode, StringComparison.Ordinal));
            _koreanButton.EnableInClassList(
                SelectedOptionClassName,
                string.Equals(languageCode, KoreanLanguageCode, StringComparison.Ordinal));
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

            _englishButton.clicked -= OnEnglishButtonClicked;
            _koreanButton.clicked -= OnKoreanButtonClicked;
            _closeButton.clicked -= OnCloseButtonClicked;
            _isDisposed = true;
        }

        private void OnEnglishButtonClicked()
        {
            LanguageOptionClicked?.Invoke(EnglishLanguageCode);
        }

        private void OnKoreanButtonClicked()
        {
            LanguageOptionClicked?.Invoke(KoreanLanguageCode);
        }

        private void OnCloseButtonClicked()
        {
            CloseButtonClicked?.Invoke();
        }
    }
}
