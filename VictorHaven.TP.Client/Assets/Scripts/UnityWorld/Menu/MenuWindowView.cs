using System;
using Core.Menu;
using UnityEngine.UIElements;
using UnityWorld.UI;

namespace UnityWorld.Menu
{
    public sealed class MenuWindowView : IMenuWindowView, IDisposable
    {
        private const string BgmToggleName = "bgm-toggle";
        private const string SfxToggleName = "sfx-toggle";
        private const string LanguageButtonName = "language-button";
        private const string GoToTitleButtonName = "go-to-title-button";
        private const string CloseButtonName = "close-button";
        private const string LanguageHiddenClassName = "menu-window--language-hidden";
        private const string GoToTitleButtonHiddenClassName = "menu-window--go-to-title-button-hidden";

        private readonly VisualElement _rootElement;
        private readonly WindowStack _windowStack;
        private readonly Toggle _bgmToggle;
        private readonly Toggle _sfxToggle;
        private readonly Button _languageButton;
        private readonly Button _goToTitleButton;
        private readonly Button _closeButton;
        private bool _isDisposed;

        public event Action<bool> BgmToggleChanged;
        public event Action<bool> SfxToggleChanged;
        public event Action LanguageButtonClicked;
        public event Action GoToTitleButtonClicked;
        public event Action CloseButtonClicked;

        public MenuWindowView(VisualElement rootElement, WindowStack windowStack)
        {
            _rootElement = rootElement ?? throw new ArgumentNullException(nameof(rootElement));
            _windowStack = windowStack ?? throw new ArgumentNullException(nameof(windowStack));
            _bgmToggle = _rootElement.Q<Toggle>(BgmToggleName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{BgmToggleName}'.");
            _sfxToggle = _rootElement.Q<Toggle>(SfxToggleName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{SfxToggleName}'.");
            _languageButton = _rootElement.Q<Button>(LanguageButtonName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{LanguageButtonName}'.");
            _goToTitleButton = _rootElement.Q<Button>(GoToTitleButtonName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{GoToTitleButtonName}'.");
            _closeButton = _rootElement.Q<Button>(CloseButtonName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{CloseButtonName}'.");

            _bgmToggle.RegisterValueChangedCallback(OnBgmToggleValueChanged);
            _sfxToggle.RegisterValueChangedCallback(OnSfxToggleValueChanged);
            _languageButton.clicked += OnLanguageButtonClicked;
            _goToTitleButton.clicked += OnGoToTitleButtonClicked;
            _closeButton.clicked += OnCloseButtonClicked;
        }

        public void SetBgmEnabled(bool isEnabled)
        {
            _bgmToggle.SetValueWithoutNotify(isEnabled);
        }

        public void SetSfxEnabled(bool isEnabled)
        {
            _sfxToggle.SetValueWithoutNotify(isEnabled);
        }

        public void SetLanguageOptionVisible(bool isVisible)
        {
            _rootElement.EnableInClassList(LanguageHiddenClassName, !isVisible);
        }

        public void SetGoToTitleButtonVisible(bool isVisible)
        {
            _rootElement.EnableInClassList(GoToTitleButtonHiddenClassName, !isVisible);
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

            _bgmToggle.UnregisterValueChangedCallback(OnBgmToggleValueChanged);
            _sfxToggle.UnregisterValueChangedCallback(OnSfxToggleValueChanged);
            _languageButton.clicked -= OnLanguageButtonClicked;
            _goToTitleButton.clicked -= OnGoToTitleButtonClicked;
            _closeButton.clicked -= OnCloseButtonClicked;
            _isDisposed = true;
        }

        private void OnBgmToggleValueChanged(ChangeEvent<bool> changeEvent)
        {
            BgmToggleChanged?.Invoke(changeEvent.newValue);
        }

        private void OnSfxToggleValueChanged(ChangeEvent<bool> changeEvent)
        {
            SfxToggleChanged?.Invoke(changeEvent.newValue);
        }

        private void OnLanguageButtonClicked()
        {
            LanguageButtonClicked?.Invoke();
        }

        private void OnGoToTitleButtonClicked()
        {
            GoToTitleButtonClicked?.Invoke();
        }

        private void OnCloseButtonClicked()
        {
            CloseButtonClicked?.Invoke();
        }
    }
}
