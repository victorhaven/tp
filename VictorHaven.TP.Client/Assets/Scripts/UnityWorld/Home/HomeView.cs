using System;
using Core.Home;
using UnityEngine;
using UnityEngine.UIElements;

namespace UnityWorld.Home
{
    public sealed class HomeView : MonoBehaviour, IHomeView
    {
        private const string MenuButtonName = "menu-button";

        [SerializeField] private UIDocument _uiDocument;

        private Button _menuButton;
        private bool _isInitialized;

        public VisualElement RootVisualElement => _uiDocument.rootVisualElement;

        public event Action MenuButtonClicked;

        public void Initialize()
        {
            if (_isInitialized)
            {
                throw new InvalidOperationException("HomeView has already been initialized.");
            }

            if (_uiDocument == null)
            {
                throw new InvalidOperationException("HomeView requires a serialized UIDocument reference.");
            }

            VisualElement root = _uiDocument.rootVisualElement
                ?? throw new InvalidOperationException("HomeView UIDocument has no rootVisualElement.");
            _menuButton = root.Q<Button>(MenuButtonName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{MenuButtonName}'.");

            _menuButton.clicked += OnMenuButtonClicked;
            _isInitialized = true;
        }

        private void OnMenuButtonClicked()
        {
            MenuButtonClicked?.Invoke();
        }

        private void OnDestroy()
        {
            if (!_isInitialized)
            {
                return;
            }

            _menuButton.clicked -= OnMenuButtonClicked;
            _isInitialized = false;
        }
    }
}
