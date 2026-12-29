using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityWorld.Language;

namespace UnityWorld.Tests.Language
{
    public sealed class LocalizationLanguageSwitcherTests
    {
        private Locale _originalSelectedLocale;
        private Locale _englishLocale;
        private Locale _koreanLocale;

        [SetUp]
        public void SetUp()
        {
            _originalSelectedLocale = LocalizationSettings.SelectedLocale;
            _englishLocale = Locale.CreateLocale("en");
            _koreanLocale = Locale.CreateLocale("ko");
        }

        [TearDown]
        public void TearDown()
        {
            if (_englishLocale != null)
            {
                UnityEngine.Object.DestroyImmediate(_englishLocale);
                _englishLocale = null;
            }

            if (_koreanLocale != null)
            {
                UnityEngine.Object.DestroyImmediate(_koreanLocale);
                _koreanLocale = null;
            }

            if (LocalizationSettings.HasSettings && _originalSelectedLocale != null)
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
        public void Constructor_BeforeInitialization_ReportsEmptyActiveLanguage()
        {
            var logger = new RecordingLogger();
            using var switcher = new LocalizationLanguageSwitcher(logger);

            Assert.That(switcher.ActiveLanguageCode, Is.Empty);
        }

        [Test]
        public void EvaluateStartupLocale_WhenPrimarySelectorDefers_FallsBackToEnglish()
        {
            var provider = new StubLocalesProvider(new[] { _englishLocale, _koreanLocale });
            var selectors = new IStartupLocaleSelector[]
            {
                new NullStartupLocaleSelector(),
                new SpecificLocaleSelector { LocaleId = new LocaleIdentifier("en") }
            };

            Locale resolved = LocalizationLanguageSwitcher.EvaluateStartupLocale(selectors, provider);

            Assert.That(resolved, Is.Not.Null);
            Assert.That(resolved.Identifier.Code, Is.EqualTo("en"));
        }

        [TestCase("ko")]
        [TestCase("en")]
        public void EvaluateStartupLocale_WhenPrimarySelectorMatches_SelectsMatchedLocaleBeforeFallback(
            string expectedLocaleCode)
        {
            var provider = new StubLocalesProvider(new[] { _englishLocale, _koreanLocale });
            var selectors = new IStartupLocaleSelector[]
            {
                new SpecificLocaleSelector { LocaleId = new LocaleIdentifier(expectedLocaleCode) },
                new SpecificLocaleSelector { LocaleId = new LocaleIdentifier("en") }
            };

            Locale resolved = LocalizationLanguageSwitcher.EvaluateStartupLocale(selectors, provider);

            Assert.That(resolved, Is.Not.Null);
            Assert.That(resolved.Identifier.Code, Is.EqualTo(expectedLocaleCode));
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
            Assert.That(LocalizationSettings.SelectedLocale.Identifier.Code, Is.EqualTo("en"));
            Assert.That(switcher.ActiveLanguageCode, Is.EqualTo("en"));

            changedCodes.Clear();
            bool switchedToKorean = switcher.TrySwitchLanguage("ko");

            Assert.That(switchedToKorean, Is.True);
            Assert.That(LocalizationSettings.SelectedLocale.Identifier.Code, Is.EqualTo("ko"));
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
            Assert.That(LocalizationSettings.SelectedLocale.Identifier.Code, Is.EqualTo("ko"));
            Assert.That(logger.Warnings, Is.Empty);

            await switcher.InitializeAsync("en", CancellationToken.None);
            Assert.That(LocalizationSettings.SelectedLocale.Identifier.Code, Is.EqualTo("en"));
            Assert.That(logger.Warnings, Is.Empty);

            Locale expectedStartupLocale = LocalizationLanguageSwitcher.EvaluateStartupLocale(
                LocalizationSettings.StartupLocaleSelectors,
                LocalizationSettings.AvailableLocales);
            await switcher.InitializeAsync("fr", CancellationToken.None);
            Assert.That(LocalizationSettings.SelectedLocale.Identifier.Code, Is.EqualTo(expectedStartupLocale.Identifier.Code));
            Assert.That(logger.Warnings.Count, Is.EqualTo(1));

            logger.Warnings.Clear();
            await switcher.InitializeAsync(null, CancellationToken.None);
            Assert.That(LocalizationSettings.SelectedLocale.Identifier.Code, Is.EqualTo(expectedStartupLocale.Identifier.Code));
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
            Locale koreanLocale = LocalizationSettings.AvailableLocales.GetLocale(new LocaleIdentifier("ko"));
            LocalizationSettings.SelectedLocale = koreanLocale;

            Assert.That(eventCount, Is.EqualTo(0));
            Assert.Throws<ObjectDisposedException>(() => switcher.TrySwitchLanguage("en"));
            Assert.ThrowsAsync<ObjectDisposedException>(async () => await switcher.InitializeAsync("en", CancellationToken.None));
        }

        private sealed class NullStartupLocaleSelector : IStartupLocaleSelector
        {
            public Locale GetStartupLocale(ILocalesProvider availableLocales)
            {
                return null;
            }
        }

        private sealed class StubLocalesProvider : ILocalesProvider
        {
            public List<Locale> Locales { get; }

            public StubLocalesProvider(IEnumerable<Locale> locales)
            {
                Locales = new List<Locale>(locales);
            }

            public Locale GetLocale(LocaleIdentifier id)
            {
                for (int i = 0; i < Locales.Count; i++)
                {
                    if (Locales[i].Identifier == id)
                    {
                        return Locales[i];
                    }
                }

                return null;
            }

            public void AddLocale(Locale locale)
            {
                Locales.Add(locale);
            }

            public bool RemoveLocale(Locale locale)
            {
                return Locales.Remove(locale);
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
