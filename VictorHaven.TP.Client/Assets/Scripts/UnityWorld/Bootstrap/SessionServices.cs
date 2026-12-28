using System;
using UnityWorld.Audio;

namespace UnityWorld.Bootstrap
{
    public sealed class SessionServices
    {
        public string AppVersion { get; }
        public BgmPlayer BgmPlayer { get; }

        public SessionServices(string appVersion, BgmPlayer bgmPlayer)
        {
            AppVersion = appVersion ?? throw new ArgumentNullException(nameof(appVersion));
            BgmPlayer = bgmPlayer ?? throw new ArgumentNullException(nameof(bgmPlayer));
        }
    }
}
