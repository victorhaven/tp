using System;
using System.Collections.Generic;
using System.Threading;
using Core.Language;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace UnityWorld.Language
{
    public sealed class LocalizationLanguageSwitcher : ILanguageSwitcher, IDisposable
    {
        private const string UiStringsTableName = "UI_Strings";

        private readonly Core.Logging.ILogger _logger;
        private string _lastNotifiedLanguageCode = string.Empty;
        private bool _isLocaleSelectionReady;
        private bool _isDisposed;

        public string ActiveLanguageCode =>
            _isLocaleSelectionReady && LocalizationSettings.HasSettings
                ? LocalizationSettings.SelectedLocale?.Identifier.Code ?? string.Empty
                : string.Empty;

        public event Action<string> ActiveLanguageChanged;

        public LocalizationLanguageSwitcher(Core.Logging.ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;
        }

        public async Awaitable InitializeAsync(string savedLanguageCode, CancellationToken cancellationToken)
        {
            ThrowIfDisposed();
            if (!LocalizationSettings.HasSettings)
            {
                throw new InvalidOperationException("LocalizationSettings is not configured.");
            }

            await LocalizationSettings.InitializationOperation.Task;
            cancellationToken.ThrowIfCancellationRequested();

            if (!string.IsNullOrWhiteSpace(savedLanguageCode))
            {
                if (TryFindAvailableLocale(savedLanguageCode, out Locale savedLocale))
                {
                    LocalizationSettings.SelectedLocale = savedLocale;
                }
                else
                {
                    _logger.LogWarning(
                        $"Saved language '{savedLanguageCode}' is unavailable. Falling back to startup locale selection.");
                    ApplyStartupLocale();
                }
            }
            else
            {
                ApplyStartupLocale();
            }

            if (!LocalizationSettings.InitializationOperation.IsDone)
            {
                await LocalizationSettings.InitializationOperation.Task;
                cancellationToken.ThrowIfCancellationRequested();
            }

            if (LocalizationSettings.SelectedLocale == null)
            {
                throw new InvalidOperationException("LocalizationSettings initialized without a selected locale.");
            }

            await LocalizationSettings.StringDatabase.GetTableAsync(UiStringsTableName).Task;
            cancellationToken.ThrowIfCancellationRequested();

            _isLocaleSelectionReady = true;
            _lastNotifiedLanguageCode = LocalizationSettings.SelectedLocale?.Identifier.Code ?? string.Empty;
        }

        public bool TrySwitchLanguage(string languageCode)
        {
            ThrowIfDisposed();
            if (!LocalizationSettings.HasSettings || string.IsNullOrWhiteSpace(languageCode))
            {
                return false;
            }

            if (!TryFindAvailableLocale(languageCode, out Locale targetLocale))
            {
                return false;
            }

            LocalizationSettings.SelectedLocale = targetLocale;
            _isLocaleSelectionReady = true;
            NotifyActiveLanguageChangedIfNeeded(targetLocale.Identifier.Code);
            return true;
        }

        public static Locale EvaluateStartupLocale(
            IReadOnlyList<IStartupLocaleSelector> selectors,
            ILocalesProvider availableLocales)
        {
            if (selectors == null || availableLocales == null)
            {
                return null;
            }

            for (int i = 0; i < selectors.Count; i++)
            {
                IStartupLocaleSelector selector = selectors[i];
                Locale matched = selector?.GetStartupLocale(availableLocales);
                if (matched != null)
                {
                    return matched;
                }
            }

            return null;
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;
            _isDisposed = true;
        }

        private void OnSelectedLocaleChanged(Locale locale)
        {
            if (locale != null && !ReferenceEquals(locale, LocalizationSettings.SelectedLocale))
            {
                return;
            }

            _isLocaleSelectionReady = true;
            NotifyActiveLanguageChangedIfNeeded(locale?.Identifier.Code ?? string.Empty);
        }

        private void NotifyActiveLanguageChangedIfNeeded(string languageCode)
        {
            if (string.Equals(_lastNotifiedLanguageCode, languageCode, StringComparison.Ordinal))
            {
                return;
            }

            _lastNotifiedLanguageCode = languageCode;
            ActiveLanguageChanged?.Invoke(languageCode);
        }

        private void ThrowIfDisposed()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(LocalizationLanguageSwitcher));
            }
        }

        private static void ApplyStartupLocale()
        {
            // Why: InitializationOperation runs once per process, so warm restarts without a saved language must re-evaluate startup selectors explicitly.
            Locale startupLocale = EvaluateStartupLocale(
                LocalizationSettings.StartupLocaleSelectors,
                LocalizationSettings.AvailableLocales);
            if (startupLocale != null)
            {
                LocalizationSettings.SelectedLocale = startupLocale;
            }
        }

        private static bool TryFindAvailableLocale(string languageCode, out Locale matchedLocale)
        {
            string normalized = languageCode.Trim();
            List<Locale> availableLocales = LocalizationSettings.AvailableLocales?.Locales;
            if (availableLocales == null)
            {
                matchedLocale = null;
                return false;
            }

            for (int i = 0; i < availableLocales.Count; i++)
            {
                Locale candidate = availableLocales[i];
                if (candidate != null
                    && string.Equals(candidate.Identifier.Code, normalized, StringComparison.Ordinal))
                {
                    matchedLocale = candidate;
                    return true;
                }
            }

            matchedLocale = null;
            return false;
        }
    }
}
