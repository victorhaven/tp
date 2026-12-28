using System;
using Core.Title;
using UnityEngine;
using UnityEngine.UIElements;
using UnityWorld.Audio;

namespace UnityWorld.Title
{
    public sealed class TitleView : MonoBehaviour, ITitleView
    {
        private const string StartButtonName = "start-button";
        private const string MenuButtonName = "menu-button";
        private const string VersionLabelName = "version-label";

        [SerializeField] private UIDocument _uiDocument;
        [SerializeField] private AudioClip _bgmClip;

        private Button _startButton;
        private Button _menuButton;
        private Label _versionLabel;
        private bool _isInitialized;

        public BgmPlayer BgmPlayer { private get; set; }
        public VisualElement RootVisualElement => _uiDocument.rootVisualElement;

        public event Action StartButtonClicked;
        public event Action MenuButtonClicked;

        public void Initialize()
        {
            VisualElement root = _uiDocument.rootVisualElement;
            _startButton = root.Q<Button>(StartButtonName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{StartButtonName}'.");
            _menuButton = root.Q<Button>(MenuButtonName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{MenuButtonName}'.");
            _versionLabel = root.Q<Label>(VersionLabelName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{VersionLabelName}'.");

            _startButton.clicked += OnStartButtonClicked;
            _menuButton.clicked += OnMenuButtonClicked;
            _isInitialized = true;
        }

        public void SetVersionText(string versionText)
        {
            _versionLabel.text = versionText;
        }

        public void PlayBgm()
        {
            BgmPlayer.Play(_bgmClip);
        }

        public void StopBgm()
        {
            BgmPlayer.Stop();
        }

        private void OnStartButtonClicked()
        {
            StartButtonClicked?.Invoke();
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

            _startButton.clicked -= OnStartButtonClicked;
            _menuButton.clicked -= OnMenuButtonClicked;
            _isInitialized = false;
        }
    }
}
