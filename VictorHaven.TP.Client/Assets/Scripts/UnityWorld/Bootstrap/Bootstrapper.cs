using System;
using System.IO;
using System.Threading;
using Core.Settings;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using UnityWorld.Language;
using UnityWorld.Logging;
using UnityWorld.Resources;
using UnityWorld.Scenes;
using UnityWorld.Settings;

namespace UnityWorld.Bootstrap
{
    public sealed class Bootstrapper : IDisposable
    {
        private readonly AssetReferenceScene _titleScene;
        private readonly FatalErrorReporter _fatalErrorReporter;
        private readonly LocalizationLanguageSwitcher _languageSwitcher;
        private readonly SessionContext _sessionContext;
        private readonly SceneTransitioner _sceneTransitioner;
        private readonly CancellationTokenSource _sessionCancellationTokenSource;
        private bool _isDisposed;

        public Bootstrapper(
            TransitionCoverView transitionCover,
            Camera fallbackCamera,
            Scene hostScene,
            AssetReferenceScene titleScene,
            string appVersion,
            string persistentDataPath,
            CancellationToken sessionCancellationToken)
        {
            if (transitionCover == null)
            {
                throw new ArgumentNullException(nameof(transitionCover));
            }

            if (fallbackCamera == null)
            {
                throw new ArgumentNullException(nameof(fallbackCamera));
            }

            if (!hostScene.IsValid() || !hostScene.isLoaded)
            {
                throw new ArgumentException("Host scene must be valid and loaded.", nameof(hostScene));
            }

            _titleScene = titleScene ?? throw new ArgumentNullException(nameof(titleScene));
            if (appVersion == null)
            {
                throw new ArgumentNullException(nameof(appVersion));
            }

            if (string.IsNullOrWhiteSpace(persistentDataPath))
            {
                throw new ArgumentException("Persistent data path must not be null or whitespace.", nameof(persistentDataPath));
            }

            var logger = new UnityLogger();
            string gameSettingsPath = Path.Combine(
                persistentDataPath,
                JsonGameSettingsRepository.DefaultFileName);
            var gameSettingsRepository = new JsonGameSettingsRepository(gameSettingsPath, logger);
            GameSettings gameSettings = GameSettings.Load(gameSettingsRepository);
            _fatalErrorReporter = new FatalErrorReporter(logger, transitionCover);
            _languageSwitcher = new LocalizationLanguageSwitcher(logger);
            _sessionCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(sessionCancellationToken);
            _sceneTransitioner = new SceneTransitioner(transitionCover, fallbackCamera, hostScene);
            _sessionContext = new SessionContext(
                appVersion,
                gameSettings,
                _languageSwitcher,
                _sceneTransitioner,
                _fatalErrorReporter,
                _sessionCancellationTokenSource.Token);
        }

        public async Awaitable RunAsync(CancellationToken cancellationToken)
        {
            using CancellationTokenSource linkedCancellation = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                _sessionCancellationTokenSource.Token);
            CancellationToken effectiveToken = linkedCancellation.Token;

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

            effectiveToken.ThrowIfCancellationRequested();
            await _languageSwitcher.InitializeAsync(_sessionContext.GameSettings.LanguageCode, effectiveToken);
            effectiveToken.ThrowIfCancellationRequested();
            await _sceneTransitioner.TransitionToAsync(_titleScene, _sessionContext, effectiveToken);
        }

        public void HandleFatalError(string message, Exception exception)
        {
            _fatalErrorReporter.ReportFatal(message, exception);
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _sessionCancellationTokenSource.Cancel();
            _sceneTransitioner.Dispose();
            _languageSwitcher.Dispose();
            _sessionCancellationTokenSource.Dispose();
        }
    }
}
