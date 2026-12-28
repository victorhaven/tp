using System;
using Core.Title;
using UnityEngine;
using UnityEngine.UIElements;

namespace UnityWorld.Title
{
    public sealed class TitleView : MonoBehaviour, ITitleView
    {
        private const string StartButtonName = "start-button";
        private const string VersionLabelName = "version-label";

        [SerializeField] private UIDocument _uiDocument;

        private Button _startButton;
        private Label _versionLabel;
        private bool _isInitialized;

        public event Action StartButtonClicked;

        public void Initialize()
        {
            VisualElement root = _uiDocument.rootVisualElement;
            _startButton = root.Q<Button>(StartButtonName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{StartButtonName}'.");
            _versionLabel = root.Q<Label>(VersionLabelName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{VersionLabelName}'.");

            _startButton.clicked += OnStartButtonClicked;
            _isInitialized = true;
        }

        public void SetVersionText(string versionText)
        {
            _versionLabel.text = versionText;
        }

        private void OnStartButtonClicked()
        {
            StartButtonClicked?.Invoke();
        }

        private void OnDestroy()
        {
            if (!_isInitialized)
            {
                return;
            }

            _startButton.clicked -= OnStartButtonClicked;
            _isInitialized = false;
        }
    }
}
