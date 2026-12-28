using System;
using System.Collections.Generic;
using System.Threading;
using Core.Language;
using Unity.Localization;
using UnityEngine;

namespace UnityWorld.Language
{
    public sealed class LocalizationLanguageSwitcher : ILanguageSwitcher, IDisposable
    {
        private readonly Core.Logging.ILogger _logger;
        private bool _isDisposed;

        public string ActiveLanguageCode => LocalizationSettings.SelectedLocale?.Code ?? string.Empty;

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

            LocalizationSettings settings = LocalizationSettings.Instance;
            if (!string.IsNullOrWhiteSpace(savedLanguageCode))
            {
                if (TryFindEnabledLocale(settings, savedLanguageCode, out Locale savedLocale))
                {
                    // Why: Assigning even when SelectedLocale already matches ProjectLocaleCode marks it as explicitly chosen so InitializeAsync skips startup selectors.
                    LocalizationSettings.SelectedLocale = savedLocale;
                }
                else
                {
                    _logger.LogWarning(
                        $"Saved language '{savedLanguageCode}' is unavailable. Falling back to startup locale selection.");
                    ApplyStartupLocaleIfAlreadyInitialized(settings);
                }
            }
            else
            {
                ApplyStartupLocaleIfAlreadyInitialized(settings);
            }

            await LocalizationSettings.InitializeAsync();
            cancellationToken.ThrowIfCancellationRequested();

            if (LocalizationSettings.SelectedLocale == null)
            {
                throw new InvalidOperationException("LocalizationSettings initialized without a selected locale.");
            }
        }

        public bool TrySwitchLanguage(string languageCode)
        {
            ThrowIfDisposed();
            if (!LocalizationSettings.HasSettings || string.IsNullOrWhiteSpace(languageCode))
            {
                return false;
            }

            if (!TryFindEnabledLocale(LocalizationSettings.Instance, languageCode, out Locale targetLocale))
            {
                return false;
            }

            LocalizationSettings.SelectedLocale = targetLocale;
            return true;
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
            ActiveLanguageChanged?.Invoke(locale?.Code ?? string.Empty);
        }

        private void ThrowIfDisposed()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(LocalizationLanguageSwitcher));
            }
        }

        private static void ApplyStartupLocaleIfAlreadyInitialized(LocalizationSettings settings)
        {
            // Why: InitializeAsync runs once per process, so warm restarts without a saved language must re-evaluate startup selectors explicitly.
            if (!settings.IsInitialized)
            {
                return;
            }

            Locale startupLocale = settings.EvaluateStartupLocale();
            if (startupLocale != null)
            {
                LocalizationSettings.SelectedLocale = startupLocale;
            }
        }

        private static bool TryFindEnabledLocale(LocalizationSettings settings, string languageCode, out Locale matchedLocale)
        {
            string normalized = languageCode.Trim();
            IReadOnlyList<Locale> availableLocales = settings.AvailableLocales;
            for (int i = 0; i < availableLocales.Count; i++)
            {
                Locale candidate = availableLocales[i];
                if (candidate != null
                    && candidate.Enabled
                    && string.Equals(candidate.Code, normalized, StringComparison.Ordinal))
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
