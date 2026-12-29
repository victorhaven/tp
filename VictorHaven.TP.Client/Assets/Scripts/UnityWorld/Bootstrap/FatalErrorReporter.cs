using System;
using Core.Logging;
using UnityEngine.Localization.Settings;

namespace UnityWorld.Bootstrap
{
    public sealed class FatalErrorReporter : IFatalErrorReporter
    {
        private const string UiStringsTableName = "UI_Strings";
        private const string FatalErrorEntryKey = "Boot.FatalError";
        private const string FatalErrorFallbackNotice = "Unable to start the app. Please restart.";

        private readonly ILogger _logger;
        private readonly TransitionCoverView _transitionCover;

        public FatalErrorReporter(ILogger logger, TransitionCoverView transitionCover)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            if (transitionCover == null)
            {
                throw new ArgumentNullException(nameof(transitionCover));
            }

            _transitionCover = transitionCover;
        }

        public void ReportFatal(string message, Exception exception)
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
    }
}
