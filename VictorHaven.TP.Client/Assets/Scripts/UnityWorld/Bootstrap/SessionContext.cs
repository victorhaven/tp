using System;

namespace UnityWorld.Bootstrap
{
    public sealed class SessionContext
    {
        public string AppVersion { get; }

        public SessionContext(string appVersion)
        {
            AppVersion = appVersion ?? throw new ArgumentNullException(nameof(appVersion));
        }
    }
}
