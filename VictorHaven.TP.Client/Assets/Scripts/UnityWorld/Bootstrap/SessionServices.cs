using System;
using UnityEngine;
using UnityWorld.Audio;

namespace UnityWorld.Bootstrap
{
    public sealed class SessionServices
    {
        public string AppVersion { get; }
        public BgmPlayer BgmPlayer { get; }
        public SfxPlayer SfxPlayer { get; }
        public AudioClip DefaultButtonClickClip { get; }

        public SessionServices(
            string appVersion,
            BgmPlayer bgmPlayer,
            SfxPlayer sfxPlayer,
            AudioClip defaultButtonClickClip)
        {
            AppVersion = appVersion ?? throw new ArgumentNullException(nameof(appVersion));
            BgmPlayer = bgmPlayer ?? throw new ArgumentNullException(nameof(bgmPlayer));
            SfxPlayer = sfxPlayer ?? throw new ArgumentNullException(nameof(sfxPlayer));
            if (defaultButtonClickClip == null)
            {
                throw new ArgumentNullException(nameof(defaultButtonClickClip));
            }

            DefaultButtonClickClip = defaultButtonClickClip;
        }
    }
}
