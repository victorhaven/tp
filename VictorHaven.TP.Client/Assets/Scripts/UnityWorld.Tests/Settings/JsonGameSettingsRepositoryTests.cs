using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Core.Settings;
using NUnit.Framework;
using UnityWorld.Settings;

namespace UnityWorld.Tests.Settings
{
    public sealed class JsonGameSettingsRepositoryTests
    {
        private string _tempDirectory;

        [SetUp]
        public void SetUp()
        {
            _tempDirectory = Path.Combine(
                Path.GetTempPath(),
                $"tp-game-settings-{Guid.NewGuid():N}");
            Directory.CreateDirectory(_tempDirectory);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_tempDirectory))
            {
                Directory.Delete(_tempDirectory, recursive: true);
            }
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_InvalidFilePath_ThrowsArgumentException(string filePath)
        {
            var logger = new RecordingLogger();

            Assert.Throws<ArgumentException>(() => new JsonGameSettingsRepository(filePath, logger));
        }

        [Test]
        public void Constructor_NullLogger_ThrowsArgumentNullException()
        {
            string filePath = Path.Combine(_tempDirectory, JsonGameSettingsRepository.DefaultFileName);

            Assert.Throws<ArgumentNullException>(() => new JsonGameSettingsRepository(filePath, null));
        }

        [Test]
        public void Load_WhenFileDoesNotExist_ReturnsDefaultWithoutWarning()
        {
            string filePath = Path.Combine(_tempDirectory, JsonGameSettingsRepository.DefaultFileName);
            var logger = new RecordingLogger();
            var repository = new JsonGameSettingsRepository(filePath, logger);

            GameSettingsData loaded = repository.Load();

            Assert.That(loaded, Is.EqualTo(GameSettingsData.Default));
            Assert.That(logger.Warnings, Is.Empty);
        }

        [TestCase(true, true, null)]
        [TestCase(true, false, "en")]
        [TestCase(false, true, "ko")]
        [TestCase(false, false, "")]
        public void SaveAndLoad_RoundTripsAllCombinationsWithSchemaVersion(
            bool isBgmEnabled,
            bool isSfxEnabled,
            string languageCode)
        {
            string nestedPath = Path.Combine(_tempDirectory, "nested", JsonGameSettingsRepository.DefaultFileName);
            var logger = new RecordingLogger();
            var repository = new JsonGameSettingsRepository(nestedPath, logger);
            var expected = new GameSettingsData(isBgmEnabled, isSfxEnabled, languageCode);

            repository.Save(expected);
            GameSettingsData loaded = repository.Load();
            string json = File.ReadAllText(nestedPath, Encoding.UTF8);

            Assert.That(loaded, Is.EqualTo(expected));
            Assert.That(json, Does.Contain($"\"schemaVersion\":{JsonGameSettingsRepository.CurrentSchemaVersion}"));
            Assert.That(Directory.GetFiles(Path.GetDirectoryName(nestedPath), "*.tmp"), Is.Empty);
            Assert.That(logger.Warnings, Is.Empty);
        }

        [Test]
        public void Save_OverwritingExistingFile_ReplacesAtomicallyWithoutTempFiles()
        {
            string filePath = Path.Combine(_tempDirectory, JsonGameSettingsRepository.DefaultFileName);
            var logger = new RecordingLogger();
            var repository = new JsonGameSettingsRepository(filePath, logger);

            repository.Save(new GameSettingsData(isBgmEnabled: false, isSfxEnabled: true, languageCode: "ko"));
            repository.Save(new GameSettingsData(isBgmEnabled: true, isSfxEnabled: false, languageCode: "en"));

            Assert.That(
                repository.Load(),
                Is.EqualTo(new GameSettingsData(isBgmEnabled: true, isSfxEnabled: false, languageCode: "en")));
            Assert.That(Directory.GetFiles(_tempDirectory, "*.tmp"), Is.Empty);
            Assert.That(logger.Warnings, Is.Empty);
        }

        [Test]
        public void Load_Version1Payload_MigratesCleanlyWithNullLanguageAndResavesAsCurrentVersion()
        {
            string filePath = Path.Combine(_tempDirectory, JsonGameSettingsRepository.DefaultFileName);
            File.WriteAllText(
                filePath,
                "{\"schemaVersion\":1,\"isBgmEnabled\":false,\"isSfxEnabled\":true}",
                Encoding.UTF8);
            var logger = new RecordingLogger();
            var repository = new JsonGameSettingsRepository(filePath, logger);

            GameSettingsData loaded = repository.Load();

            Assert.That(loaded, Is.EqualTo(new GameSettingsData(isBgmEnabled: false, isSfxEnabled: true, languageCode: null)));
            Assert.That(logger.Warnings, Is.Empty);

            repository.Save(new GameSettingsData(loaded.IsBgmEnabled, loaded.IsSfxEnabled, "ko"));
            string resavedJson = File.ReadAllText(filePath, Encoding.UTF8);

            Assert.That(resavedJson, Does.Contain($"\"schemaVersion\":{JsonGameSettingsRepository.CurrentSchemaVersion}"));
            Assert.That(
                repository.Load(),
                Is.EqualTo(new GameSettingsData(isBgmEnabled: false, isSfxEnabled: true, languageCode: "ko")));
        }

        [TestCase("{invalid-json")]
        [TestCase("")]
        [TestCase("{}")]
        [TestCase("{\"schemaVersion\":0,\"isBgmEnabled\":false,\"isSfxEnabled\":false}")]
        [TestCase("{\"schemaVersion\":99,\"isBgmEnabled\":false,\"isSfxEnabled\":false,\"languageCode\":\"ko\"}")]
        public void Load_InvalidOrUnsupportedPayload_LogsWarningAndReturnsDefault(string content)
        {
            string filePath = Path.Combine(_tempDirectory, JsonGameSettingsRepository.DefaultFileName);
            File.WriteAllText(filePath, content, Encoding.UTF8);
            var logger = new RecordingLogger();
            var repository = new JsonGameSettingsRepository(filePath, logger);

            GameSettingsData loaded = repository.Load();

            Assert.That(loaded, Is.EqualTo(GameSettingsData.Default));
            Assert.That(logger.Warnings.Count, Is.EqualTo(1));
        }

        private sealed class RecordingLogger : Core.Logging.ILogger
        {
            public List<string> Warnings { get; } = new List<string>();

            public void LogWarning(string message)
            {
                Warnings.Add(message);
            }

            public void LogFatal(string message)
            {
            }

            public void LogFatal(string message, Exception exception)
            {
            }
        }
    }
}
