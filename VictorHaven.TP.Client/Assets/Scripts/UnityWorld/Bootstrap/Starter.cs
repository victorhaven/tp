using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityWorld.Resources;

namespace UnityWorld.Bootstrap
{
    public sealed class Starter : MonoBehaviour
    {
        [SerializeField] private TransitionCoverView _transitionCover;
        [SerializeField] private Camera _fallbackCamera;
        [SerializeField] private AssetReferenceScene _titleScene;

        private Bootstrapper _bootstrapper;
        private Scene _hostScene;

        private void Awake()
        {
            _hostScene = gameObject.scene;
            DontDestroyOnLoad(gameObject);
        }

        private async void Start()
        {
            _bootstrapper = new Bootstrapper(
                _transitionCover,
                _fallbackCamera,
                _hostScene,
                _titleScene,
                Application.version,
                Application.persistentDataPath,
                destroyCancellationToken);
            try
            {
                await _bootstrapper.RunAsync(destroyCancellationToken);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception exception)
            {
                _bootstrapper.HandleFatalError("Failed to bootstrap application.", exception);
            }
        }

        private void OnDestroy()
        {
            _bootstrapper?.Dispose();
        }
    }
}
