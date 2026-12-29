using System;
using System.IO;
using System.Threading;
using Core.Settings;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.Localization.Settings;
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
        private const string UiStringsTableName = "UI_Strings";
        private const string FatalErrorEntryKey = "Boot.FatalError";
        private const string FatalErrorFallbackNotice = "Unable to start the app. Please restart.";

        private readonly TransitionCoverView _transitionCover;
        private readonly AssetReferenceScene _titleScene;
        private readonly Core.Logging.ILogger _logger;
        private readonly LocalizationLanguageSwitcher _languageSwitcher;
        private readonly SessionContext _sessionContext;
        private readonly SceneTransitioner _sceneTransitioner;

        public Bootstrapper(
            TransitionCoverView transitionCover,
            Camera fallbackCamera,
            Scene hostScene,
            AssetReferenceScene titleScene,
            string appVersion,
            string persistentDataPath)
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

            _transitionCover = transitionCover;
            _titleScene = titleScene ?? throw new ArgumentNullException(nameof(titleScene));
            if (appVersion == null)
            {
                throw new ArgumentNullException(nameof(appVersion));
            }

            if (string.IsNullOrWhiteSpace(persistentDataPath))
            {
                throw new ArgumentException("Persistent data path must not be null or whitespace.", nameof(persistentDataPath));
            }

            _logger = new UnityLogger();
            string gameSettingsPath = Path.Combine(
                persistentDataPath,
                JsonGameSettingsRepository.DefaultFileName);
            var gameSettingsRepository = new JsonGameSettingsRepository(gameSettingsPath, _logger);
            GameSettings gameSettings = GameSettings.Load(gameSettingsRepository);
            _languageSwitcher = new LocalizationLanguageSwitcher(_logger);
            _sessionContext = new SessionContext(appVersion, gameSettings, _languageSwitcher);
            _sceneTransitioner = new SceneTransitioner(_transitionCover, fallbackCamera, hostScene);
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
            await _languageSwitcher.InitializeAsync(_sessionContext.GameSettings.LanguageCode, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            await _sceneTransitioner.TransitionToAsync(_titleScene, _sessionContext, cancellationToken);
        }

        public void HandleFatalError(string message, Exception exception)
        {
            _logger.LogFatal(message, exception);
            _transitionCover.ShowError(ResolveFatalErrorNotice());
        }

        private static string ResolveFatalErrorNotice()
        {
            try
            {
                if (!LocalizationSettings.HasSettings
                    || !LocalizationSettings.InitializationOperation.IsDone
                    || LocalizationSettings.SelectedLocale == null)
                {
                    return FatalErrorFallbackNotice;
                }

                string localizedNotice = LocalizationSettings.StringDatabase.GetLocalizedString(
                    UiStringsTableName,
                    FatalErrorEntryKey);
                return string.IsNullOrWhiteSpace(localizedNotice) ? FatalErrorFallbackNotice : localizedNotice;
            }
            catch (Exception)
            {
                return FatalErrorFallbackNotice;
            }
        }

        public void Dispose()
        {
            _sceneTransitioner.Dispose();
            _languageSwitcher.Dispose();
        }
    }
}
