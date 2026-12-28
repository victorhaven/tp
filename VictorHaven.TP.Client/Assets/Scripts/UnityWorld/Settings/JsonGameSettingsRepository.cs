using System;
using System.IO;
using System.Text;
using Core.Settings;
using UnityEngine;

namespace UnityWorld.Settings
{
    public sealed class JsonGameSettingsRepository : IGameSettingsRepository
    {
        public const string DefaultFileName = "game-settings.json";
        public const int CurrentSchemaVersion = 2;

        private readonly string _filePath;
        private readonly Core.Logging.ILogger _logger;

        public JsonGameSettingsRepository(string filePath, Core.Logging.ILogger logger)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path must not be null or whitespace.", nameof(filePath));
            }

            _filePath = filePath;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public GameSettingsData Load()
        {
            if (!File.Exists(_filePath))
            {
                return GameSettingsData.Default;
            }

            try
            {
                string json = File.ReadAllText(_filePath, Encoding.UTF8);
                PersistedGameSettings persisted = JsonUtility.FromJson<PersistedGameSettings>(json);
                if (persisted == null || persisted.schemaVersion < 1 || persisted.schemaVersion > CurrentSchemaVersion)
                {
                    _logger.LogWarning(
                        $"Game settings at '{_filePath}' have missing or unsupported schema version. Using defaults.");
                    return GameSettingsData.Default;
                }

                if (persisted.schemaVersion == 1)
                {
                    return new GameSettingsData(persisted.isBgmEnabled, persisted.isSfxEnabled, languageCode: null);
                }

                return new GameSettingsData(persisted.isBgmEnabled, persisted.isSfxEnabled, persisted.languageCode);
            }
            catch (Exception exception) when (
                exception is IOException
                || exception is UnauthorizedAccessException
                || exception is ArgumentException)
            {
                _logger.LogWarning(
                    $"Failed to load game settings from '{_filePath}': {exception.Message}. Using defaults.");
                return GameSettingsData.Default;
            }
        }

        public void Save(GameSettingsData settings)
        {
            var persisted = new PersistedGameSettings
            {
                schemaVersion = CurrentSchemaVersion,
                isBgmEnabled = settings.IsBgmEnabled,
                isSfxEnabled = settings.IsSfxEnabled,
                languageCode = settings.LanguageCode ?? string.Empty
            };

            string json = JsonUtility.ToJson(persisted);
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            string tempPath = $"{_filePath}.{Guid.NewGuid():N}.tmp";

            try
            {
                string directoryPath = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                using (var stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(flushToDisk: true);
                }

                if (File.Exists(_filePath))
                {
                    File.Replace(tempPath, _filePath, destinationBackupFileName: null);
                }
                else
                {
                    File.Move(tempPath, _filePath);
                }
            }
            catch (Exception exception) when (
                exception is IOException
                || exception is UnauthorizedAccessException)
            {
                TryDeleteTempFile(tempPath);
                _logger.LogWarning(
                    $"Failed to save game settings to '{_filePath}': {exception.Message}.");
            }
            catch
            {
                TryDeleteTempFile(tempPath);
                throw;
            }
        }

        private static void TryDeleteTempFile(string tempPath)
        {
            try
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        [Serializable]
        private sealed class PersistedGameSettings
        {
            // Why: Default to 0 so payloads missing schemaVersion (e.g., "{}") fail validation instead of matching a valid schema version.
            public int schemaVersion;
            public bool isBgmEnabled = true;
            public bool isSfxEnabled = true;
            public string languageCode = string.Empty;
        }
    }
}
