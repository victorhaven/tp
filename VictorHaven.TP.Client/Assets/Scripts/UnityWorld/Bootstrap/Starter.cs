using System;
using UnityEngine;
using UnityWorld.Resources;

namespace UnityWorld.Bootstrap
{
    public sealed class Starter : MonoBehaviour
    {
        [SerializeField] private TransitionCoverView _transitionCover;
        [SerializeField] private Camera _fallbackCamera;
        [SerializeField] private AudioSource _bgmAudioSource;
        [SerializeField] private AudioSource _sfxAudioSource;
        [SerializeField] private AudioClip _defaultButtonClickClip;
        [SerializeField] private AssetReferenceScene _titleScene;

        private Bootstrapper _bootstrapper;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private async void Start()
        {
            _bootstrapper = new Bootstrapper(
                _transitionCover,
                _fallbackCamera,
                _bgmAudioSource,
                _sfxAudioSource,
                _defaultButtonClickClip,
                _titleScene,
                Application.version);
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
