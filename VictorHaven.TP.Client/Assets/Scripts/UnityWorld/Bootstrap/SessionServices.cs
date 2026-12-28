using System;

namespace UnityWorld.Bootstrap
{
    public sealed class SessionServices
    {
        public string AppVersion { get; }

        public SessionServices(string appVersion)
        {
            AppVersion = appVersion ?? throw new ArgumentNullException(nameof(appVersion));
        }
    }
}
