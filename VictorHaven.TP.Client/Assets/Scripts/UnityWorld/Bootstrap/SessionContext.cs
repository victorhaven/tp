using System;
using Core.Language;
using Core.Settings;

namespace UnityWorld.Bootstrap
{
    public sealed class SessionContext
    {
        public string AppVersion { get; }
        public GameSettings GameSettings { get; }
        public ILanguageSwitcher LanguageSwitcher { get; }

        public SessionContext(
            string appVersion,
            GameSettings gameSettings,
            ILanguageSwitcher languageSwitcher)
        {
            AppVersion = appVersion ?? throw new ArgumentNullException(nameof(appVersion));
            GameSettings = gameSettings ?? throw new ArgumentNullException(nameof(gameSettings));
            LanguageSwitcher = languageSwitcher ?? throw new ArgumentNullException(nameof(languageSwitcher));
        }
    }
}
