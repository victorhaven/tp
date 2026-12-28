using System;
using System.Threading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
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
        private readonly SessionContext _sessionContext;
        private readonly SceneTransitioner _sceneTransitioner;

        public Bootstrapper(
            TransitionCoverView transitionCover,
            Camera fallbackCamera,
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

            _transitionCover = transitionCover;
            _titleScene = titleScene ?? throw new ArgumentNullException(nameof(titleScene));
            if (appVersion == null)
            {
                throw new ArgumentNullException(nameof(appVersion));
            }

            _logger = new UnityLogger();
            _sessionContext = new SessionContext(appVersion);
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
            await _sceneTransitioner.TransitionToAsync(_titleScene, _sessionContext, cancellationToken);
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
