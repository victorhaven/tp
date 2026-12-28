using System;
using UnityEngine;

namespace UnityWorld.Audio
{
    public sealed class SfxPlayer
    {
        private readonly AudioSource _audioSource;
        private bool _isEnabled;

        public bool IsEnabled => _isEnabled;

        public SfxPlayer(AudioSource audioSource, bool isEnabled)
        {
            if (audioSource == null)
            {
                throw new ArgumentNullException(nameof(audioSource));
            }

            _audioSource = audioSource;
            _audioSource.playOnAwake = false;
            _audioSource.loop = false;
            _audioSource.spatialBlend = 0f;
            _isEnabled = isEnabled;

            if (!_isEnabled && _audioSource.isPlaying)
            {
                _audioSource.Stop();
            }
        }

        public void SetEnabled(bool isEnabled)
        {
            if (_isEnabled == isEnabled)
            {
                return;
            }

            _isEnabled = isEnabled;
            if (_audioSource == null)
            {
                return;
            }

            if (!_isEnabled)
            {
                _audioSource.Stop();
            }
        }

        public void Play(AudioClip clip)
        {
            if (clip == null)
            {
                throw new ArgumentNullException(nameof(clip));
            }

            if (!_isEnabled || _audioSource == null)
            {
                return;
            }

            _audioSource.PlayOneShot(clip);
        }
    }
}
