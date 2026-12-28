using System;
using UnityEngine;

namespace UnityWorld.Audio
{
    public sealed class BgmPlayer
    {
        private readonly AudioSource _audioSource;
        private bool _isEnabled;

        public AudioClip CurrentClip => _audioSource.clip;
        public bool IsPlaying => _audioSource.isPlaying;
        public bool IsEnabled => _isEnabled;

        public BgmPlayer(AudioSource audioSource, bool isEnabled)
        {
            if (audioSource == null)
            {
                throw new ArgumentNullException(nameof(audioSource));
            }

            _audioSource = audioSource;
            _audioSource.playOnAwake = false;
            _audioSource.loop = true;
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

            if (_isEnabled)
            {
                if (_audioSource.clip != null && !_audioSource.isPlaying)
                {
                    _audioSource.loop = true;
                    _audioSource.Play();
                }
            }
            else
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

            if (!_isEnabled)
            {
                _audioSource.clip = clip;
                _audioSource.loop = true;
                if (_audioSource.isPlaying)
                {
                    _audioSource.Stop();
                }

                return;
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
