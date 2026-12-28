using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityWorld.Audio;

namespace UnityWorld.Tests
{
    public sealed class BgmPlayerTests
    {
        private readonly List<UnityEngine.Object> _createdObjects = new List<UnityEngine.Object>();

        [TearDown]
        public void TearDown()
        {
            for (int i = _createdObjects.Count - 1; i >= 0; i--)
            {
                if (_createdObjects[i] != null)
                {
                    UnityEngine.Object.DestroyImmediate(_createdObjects[i]);
                }
            }

            _createdObjects.Clear();
        }

        [Test]
        public void Constructor_NullAudioSource_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new BgmPlayer(null));
        }

        [Test]
        public void Constructor_ConfiguresAudioSourceForLooping2DBgm()
        {
            AudioSource audioSource = CreateAudioSource();
            audioSource.playOnAwake = true;
            audioSource.loop = false;
            audioSource.spatialBlend = 1f;

            _ = new BgmPlayer(audioSource);

            Assert.That(audioSource.playOnAwake, Is.False);
            Assert.That(audioSource.loop, Is.True);
            Assert.That(audioSource.spatialBlend, Is.EqualTo(0f));
        }

        [Test]
        public void Play_NullClip_ThrowsArgumentNullException()
        {
            var player = new BgmPlayer(CreateAudioSource());

            Assert.Throws<ArgumentNullException>(() => player.Play(null));
        }

        [Test]
        public void Stop_ClearsCurrentClip()
        {
            AudioSource audioSource = CreateAudioSource();
            AudioClip clip = CreateSilentClip("test-bgm");
            var player = new BgmPlayer(audioSource);
            audioSource.clip = clip;

            player.Stop();

            Assert.That(player.CurrentClip, Is.Null);
            Assert.That(player.IsPlaying, Is.False);
        }

        [Test]
        public void Stop_AfterAudioSourceDestroyed_DoesNotThrow()
        {
            AudioSource audioSource = CreateAudioSource();
            var player = new BgmPlayer(audioSource);

            UnityEngine.Object.DestroyImmediate(audioSource.gameObject);

            Assert.DoesNotThrow(player.Stop);
        }

        private AudioSource CreateAudioSource()
        {
            var host = new GameObject("TestBgmAudioSource");
            _createdObjects.Add(host);
            return host.AddComponent<AudioSource>();
        }

        private AudioClip CreateSilentClip(string clipName)
        {
            AudioClip clip = AudioClip.Create(clipName, 4410, 1, 44100, stream: false);
            _createdObjects.Add(clip);
            return clip;
        }
    }
}
