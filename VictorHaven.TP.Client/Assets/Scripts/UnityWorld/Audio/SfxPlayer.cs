using System;
using UnityEngine;

namespace UnityWorld.Audio
{
    public sealed class SfxPlayer
    {
        private readonly AudioSource _audioSource;

        public SfxPlayer(AudioSource audioSource)
        {
            if (audioSource == null)
            {
                throw new ArgumentNullException(nameof(audioSource));
            }

            _audioSource = audioSource;
            _audioSource.playOnAwake = false;
            _audioSource.loop = false;
            _audioSource.spatialBlend = 0f;
        }

        public void Play(AudioClip clip)
        {
            if (clip == null)
            {
                throw new ArgumentNullException(nameof(clip));
            }

            _audioSource.PlayOneShot(clip);
        }
    }
}
