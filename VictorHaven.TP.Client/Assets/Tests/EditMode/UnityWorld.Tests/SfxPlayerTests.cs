using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityWorld.Audio;

namespace UnityWorld.Tests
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
            Assert.Throws<ArgumentNullException>(() => new SfxPlayer(null));
        }

        [Test]
        public void Constructor_ConfiguresAudioSourceForOneShot2DSfx()
        {
            AudioSource audioSource = CreateAudioSource();
            audioSource.playOnAwake = true;
            audioSource.loop = true;
            audioSource.spatialBlend = 1f;

            _ = new SfxPlayer(audioSource);

            Assert.That(audioSource.playOnAwake, Is.False);
            Assert.That(audioSource.loop, Is.False);
            Assert.That(audioSource.spatialBlend, Is.EqualTo(0f));
        }

        [Test]
        public void Play_NullClip_ThrowsArgumentNullException()
        {
            var player = new SfxPlayer(CreateAudioSource());

            Assert.Throws<ArgumentNullException>(() => player.Play(null));
        }

        private AudioSource CreateAudioSource()
        {
            var host = new GameObject("TestSfxAudioSource");
            _createdObjects.Add(host);
            return host.AddComponent<AudioSource>();
        }
    }
}
