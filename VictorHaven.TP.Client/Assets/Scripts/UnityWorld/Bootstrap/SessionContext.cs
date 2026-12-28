using System;
using Core.Settings;

namespace UnityWorld.Bootstrap
{
    public sealed class SessionContext
    {
        public string AppVersion { get; }
        public GameSettings GameSettings { get; }

        public SessionContext(string appVersion, GameSettings gameSettings)
        {
            AppVersion = appVersion ?? throw new ArgumentNullException(nameof(appVersion));
            GameSettings = gameSettings ?? throw new ArgumentNullException(nameof(gameSettings));
        }
    }
}
