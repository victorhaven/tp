using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using Unity.Localization;
using UnityEngine;
using UnityWorld.Language;

namespace UnityWorld.Tests.Language
{
    public sealed class LocalizationLanguageSwitcherTests
    {
        private Locale _originalSelectedLocale;
        private LocalizationSettings _temporarySettings;

        [SetUp]
        public void SetUp()
        {
            _originalSelectedLocale = LocalizationSettings.SelectedLocale;
        }

        [TearDown]
        public void TearDown()
        {
            if (_temporarySettings != null)
            {
                UnityEngine.Object.DestroyImmediate(_temporarySettings);
                _temporarySettings = null;
            }

            if (LocalizationSettings.HasSettings)
            {
                LocalizationSettings.SelectedLocale = _originalSelectedLocale;
            }
        }

        [Test]
        public void Constructor_NullLogger_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new LocalizationLanguageSwitcher(null));
        }

        [Test]
        public void StartupLocaleSelectorChain_WhenPrimarySelectorDefers_FallsBackToEnglish()
        {
            _temporarySettings = ScriptableObject.CreateInstance<LocalizationSettings>();
            var englishLocale = new Locale("en", "English");
            var koreanLocale = new Locale("ko", "Korean") { FallbackCode = "en" };
            _temporarySettings.AddLocale(englishLocale);
            _temporarySettings.AddLocale(koreanLocale);
            _temporarySettings.ProjectLocale = koreanLocale;
            _temporarySettings.StartupSelectors.Clear();
            _temporarySettings.StartupSelectors.Add(new NullStartupLocaleSelector());
            _temporarySettings.StartupSelectors.Add(new SpecificLocaleSelector { LocaleId = new LocaleIdentifier("en") });

            Locale resolved = _temporarySettings.EvaluateStartupLocale();

            Assert.That(resolved, Is.Not.Null);
            Assert.That(resolved.Code, Is.EqualTo("en"));
        }

        [TestCase("ko")]
        [TestCase("en")]
        public void StartupLocaleSelectorChain_WhenPrimarySelectorMatches_SelectsMatchedLocaleBeforeFallback(
            string expectedLocaleCode)
        {
            _temporarySettings = ScriptableObject.CreateInstance<LocalizationSettings>();
            var englishLocale = new Locale("en", "English");
            var koreanLocale = new Locale("ko", "Korean") { FallbackCode = "en" };
            _temporarySettings.AddLocale(englishLocale);
            _temporarySettings.AddLocale(koreanLocale);
            _temporarySettings.ProjectLocale = englishLocale;
            _temporarySettings.StartupSelectors.Clear();
            _temporarySettings.StartupSelectors.Add(new SpecificLocaleSelector { LocaleId = new LocaleIdentifier(expectedLocaleCode) });
            _temporarySettings.StartupSelectors.Add(new SpecificLocaleSelector { LocaleId = new LocaleIdentifier("en") });

            Locale resolved = _temporarySettings.EvaluateStartupLocale();

            Assert.That(resolved, Is.Not.Null);
            Assert.That(resolved.Code, Is.EqualTo(expectedLocaleCode));
        }

        [Test]
        public void TrySwitchLanguage_SupportedCodes_SwitchLocaleAndRaiseEvent()
        {
            var logger = new RecordingLogger();
            using var switcher = new LocalizationLanguageSwitcher(logger);
            var changedCodes = new List<string>();
            switcher.ActiveLanguageChanged += code => changedCodes.Add(code);

            bool switchedToEnglish = switcher.TrySwitchLanguage("en");
            Assert.That(switchedToEnglish, Is.True);
            Assert.That(LocalizationSettings.SelectedLocale.Code, Is.EqualTo("en"));
            Assert.That(switcher.ActiveLanguageCode, Is.EqualTo("en"));

            changedCodes.Clear();
            bool switchedToKorean = switcher.TrySwitchLanguage("ko");

            Assert.That(switchedToKorean, Is.True);
            Assert.That(LocalizationSettings.SelectedLocale.Code, Is.EqualTo("ko"));
            Assert.That(switcher.ActiveLanguageCode, Is.EqualTo("ko"));
            Assert.That(changedCodes, Is.EqualTo(new[] { "ko" }));
            Assert.That(logger.Warnings, Is.Empty);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase("fr")]
        public void TrySwitchLanguage_UnsupportedOrInvalidCode_ReturnsFalseWithoutChangingLocale(string languageCode)
        {
            var logger = new RecordingLogger();
            using var switcher = new LocalizationLanguageSwitcher(logger);
            Assert.That(switcher.TrySwitchLanguage("en"), Is.True);

            var changedCodes = new List<string>();
            switcher.ActiveLanguageChanged += code => changedCodes.Add(code);

            bool result = switcher.TrySwitchLanguage(languageCode);

            Assert.That(result, Is.False);
            Assert.That(switcher.ActiveLanguageCode, Is.EqualTo("en"));
            Assert.That(changedCodes, Is.Empty);
        }

        [Test]
        public async Task InitializeAsync_SelectsSavedLocaleOrFallsBackWithWarning()
        {
            var logger = new RecordingLogger();
            using var switcher = new LocalizationLanguageSwitcher(logger);

            await switcher.InitializeAsync("ko", CancellationToken.None);
            Assert.That(LocalizationSettings.SelectedLocale.Code, Is.EqualTo("ko"));
            Assert.That(logger.Warnings, Is.Empty);

            await switcher.InitializeAsync("en", CancellationToken.None);
            Assert.That(LocalizationSettings.SelectedLocale.Code, Is.EqualTo("en"));
            Assert.That(logger.Warnings, Is.Empty);

            Locale expectedStartupLocale = LocalizationSettings.Instance.EvaluateStartupLocale();
            await switcher.InitializeAsync("fr", CancellationToken.None);
            Assert.That(LocalizationSettings.SelectedLocale.Code, Is.EqualTo(expectedStartupLocale.Code));
            Assert.That(logger.Warnings.Count, Is.EqualTo(1));

            logger.Warnings.Clear();
            await switcher.InitializeAsync(null, CancellationToken.None);
            Assert.That(LocalizationSettings.SelectedLocale.Code, Is.EqualTo(expectedStartupLocale.Code));
            Assert.That(logger.Warnings, Is.Empty);
        }

        [Test]
        public void Dispose_UnsubscribesAndBlocksSubsequentCalls()
        {
            var logger = new RecordingLogger();
            var switcher = new LocalizationLanguageSwitcher(logger);
            Assert.That(switcher.TrySwitchLanguage("en"), Is.True);

            int eventCount = 0;
            switcher.ActiveLanguageChanged += _ => eventCount++;

            switcher.Dispose();
            switcher.Dispose();
            Locale koreanLocale = LocalizationSettings.Instance.GetLocale(new LocaleIdentifier("ko"));
            LocalizationSettings.SelectedLocale = koreanLocale;

            Assert.That(eventCount, Is.EqualTo(0));
            Assert.Throws<ObjectDisposedException>(() => switcher.TrySwitchLanguage("en"));
            Assert.ThrowsAsync<ObjectDisposedException>(async () => await switcher.InitializeAsync("en", CancellationToken.None));
        }

        private sealed class NullStartupLocaleSelector : IStartupLocaleSelector
        {
            public Locale GetStartupLocale(LocalizationSettings settings)
            {
                return null;
            }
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
