using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityWorld.Audio;

namespace UnityWorld.Tests.Audio
{
    public sealed class SfxPlayerTests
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
            Assert.Throws<ArgumentNullException>(() => new SfxPlayer(null, isEnabled: true));
        }

        [Test]
        public void Constructor_ConfiguresAudioSourceForOneShot2DSfx()
        {
            AudioSource audioSource = CreateAudioSource();
            audioSource.playOnAwake = true;
            audioSource.loop = true;
            audioSource.spatialBlend = 1f;

            var player = new SfxPlayer(audioSource, isEnabled: true);

            Assert.That(player.IsEnabled, Is.True);
            Assert.That(audioSource.playOnAwake, Is.False);
            Assert.That(audioSource.loop, Is.False);
            Assert.That(audioSource.spatialBlend, Is.EqualTo(0f));
        }

        [Test]
        public void Play_NullClip_ThrowsArgumentNullException()
        {
            var player = new SfxPlayer(CreateAudioSource(), isEnabled: true);

            Assert.Throws<ArgumentNullException>(() => player.Play(null));
        }

        [Test]
        public void Play_NullClipWhileDisabled_ThrowsArgumentNullException()
        {
            var player = new SfxPlayer(CreateAudioSource(), isEnabled: false);

            Assert.Throws<ArgumentNullException>(() => player.Play(null));
        }

        [Test]
        public void SetEnabled_UpdatesStateAndHandlesDestroyedAudioSource()
        {
            AudioSource audioSource = CreateAudioSource();
            var player = new SfxPlayer(audioSource, isEnabled: true);

            player.SetEnabled(false);
            Assert.That(player.IsEnabled, Is.False);

            UnityEngine.Object.DestroyImmediate(audioSource.gameObject);
            Assert.DoesNotThrow(() => player.SetEnabled(true));
            Assert.That(player.IsEnabled, Is.True);
        }

        private AudioSource CreateAudioSource()
        {
            var host = new GameObject("TestSfxAudioSource");
            _createdObjects.Add(host);
            return host.AddComponent<AudioSource>();
        }
    }
}
