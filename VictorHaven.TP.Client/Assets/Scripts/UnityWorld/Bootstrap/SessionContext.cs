using System;
using System.Threading;
using Core.Language;
using Core.Settings;
using UnityWorld.Scenes;

namespace UnityWorld.Bootstrap
{
    public sealed class SessionContext
    {
        public string AppVersion { get; }
        public GameSettings GameSettings { get; }
        public ILanguageSwitcher LanguageSwitcher { get; }
        public SceneTransitioner SceneTransitioner { get; }
        public FatalErrorReporter FatalErrorReporter { get; }
        public CancellationToken SessionCancellationToken { get; }

        public SessionContext(
            string appVersion,
            GameSettings gameSettings,
            ILanguageSwitcher languageSwitcher,
            SceneTransitioner sceneTransitioner,
            FatalErrorReporter fatalErrorReporter,
            CancellationToken sessionCancellationToken)
        {
            AppVersion = appVersion ?? throw new ArgumentNullException(nameof(appVersion));
            GameSettings = gameSettings ?? throw new ArgumentNullException(nameof(gameSettings));
            LanguageSwitcher = languageSwitcher ?? throw new ArgumentNullException(nameof(languageSwitcher));
            SceneTransitioner = sceneTransitioner ?? throw new ArgumentNullException(nameof(sceneTransitioner));
            FatalErrorReporter = fatalErrorReporter ?? throw new ArgumentNullException(nameof(fatalErrorReporter));
            SessionCancellationToken = sessionCancellationToken;
        }
    }
}
