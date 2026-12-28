using System;
using System.Threading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityWorld.Audio;
using UnityWorld.Logging;
using UnityWorld.Resources;
using UnityWorld.Scenes;

namespace UnityWorld.Bootstrap
{
    public sealed class Bootstrapper : IDisposable
    {
        private const string FatalErrorNotice = "Unable to start the app. Please restart.";

        private readonly TransitionCoverView _transitionCover;
        private readonly AssetReferenceScene _titleScene;
        private readonly Core.Logging.ILogger _logger;
        private readonly SessionServices _sessionServices;
        private readonly SceneTransitioner _sceneTransitioner;

        public Bootstrapper(
            TransitionCoverView transitionCover,
            Camera fallbackCamera,
            AudioSource bgmAudioSource,
            AudioSource sfxAudioSource,
            AudioClip defaultButtonClickClip,
            AssetReferenceScene titleScene,
            string appVersion)
        {
            if (transitionCover == null)
            {
                throw new ArgumentNullException(nameof(transitionCover));
            }

            if (fallbackCamera == null)
            {
                throw new ArgumentNullException(nameof(fallbackCamera));
            }

            if (bgmAudioSource == null)
            {
                throw new ArgumentNullException(nameof(bgmAudioSource));
            }

            if (sfxAudioSource == null)
            {
                throw new ArgumentNullException(nameof(sfxAudioSource));
            }

            if (defaultButtonClickClip == null)
            {
                throw new ArgumentNullException(nameof(defaultButtonClickClip));
            }

            _transitionCover = transitionCover;
            _titleScene = titleScene ?? throw new ArgumentNullException(nameof(titleScene));
            if (appVersion == null)
            {
                throw new ArgumentNullException(nameof(appVersion));
            }

            _logger = new UnityLogger();
            var bgmPlayer = new BgmPlayer(bgmAudioSource);
            var sfxPlayer = new SfxPlayer(sfxAudioSource);
            _sessionServices = new SessionServices(appVersion, bgmPlayer, sfxPlayer, defaultButtonClickClip);
            _sceneTransitioner = new SceneTransitioner(_transitionCover, fallbackCamera);
        }

        public async Awaitable RunAsync(CancellationToken cancellationToken)
        {
            AsyncOperationHandle<IResourceLocator> initHandle = Addressables.InitializeAsync(autoReleaseHandle: false);
            try
            {
                await initHandle.Task;
                if (initHandle.Status != AsyncOperationStatus.Succeeded)
                {
                    throw new InvalidOperationException("Failed to initialize Addressables.", initHandle.OperationException);
                }
            }
            finally
            {
                if (initHandle.IsValid())
                {
                    Addressables.Release(initHandle);
                }
            }

            cancellationToken.ThrowIfCancellationRequested();
            await _sceneTransitioner.TransitionToAsync(_titleScene, _sessionServices, cancellationToken);
        }

        public void HandleFatalError(string message, Exception exception)
        {
            _logger.LogFatal(message, exception);
            _transitionCover.ShowError(FatalErrorNotice);
        }

        public void Dispose()
        {
            _sceneTransitioner.Dispose();
        }
    }
}
