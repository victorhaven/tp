using System;
using UnityEngine;

namespace UnityWorld.Audio
{
    public sealed class BgmPlayer
    {
        private readonly AudioSource _audioSource;

        public AudioClip CurrentClip => _audioSource.clip;
        public bool IsPlaying => _audioSource.isPlaying;

        public BgmPlayer(AudioSource audioSource)
        {
            if (audioSource == null)
            {
                throw new ArgumentNullException(nameof(audioSource));
            }

            _audioSource = audioSource;
            _audioSource.playOnAwake = false;
            _audioSource.loop = true;
            _audioSource.spatialBlend = 0f;
        }

        public void Play(AudioClip clip)
        {
            if (clip == null)
            {
                throw new ArgumentNullException(nameof(clip));
            }

            if (_audioSource.clip == clip && _audioSource.isPlaying)
            {
                return;
            }

            _audioSource.clip = clip;
            _audioSource.loop = true;
            _audioSource.Play();
        }

        public void Stop()
        {
            // Why: Scene-scoped AudioSource may already be destroyed before Stop() runs during scene teardown or PlayMode exit.
            if (_audioSource == null)
            {
                return;
            }

            _audioSource.Stop();
            _audioSource.clip = null;
        }
    }
}
