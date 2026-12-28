using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using UnityWorld.Audio;
using UnityWorld.UI;

namespace UnityWorld.Tests.UI
{
    public sealed class UiSfxHandlerTests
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
        public void Constructor_NullRoot_ThrowsArgumentNullException()
        {
            SfxPlayer sfxPlayer = CreateSfxPlayer();
            AudioClip clip = CreateSilentClip("test-click");

            Assert.Throws<ArgumentNullException>(() => new UiSfxHandler(null, sfxPlayer, clip));
        }

        [Test]
        public void Constructor_NullSfxPlayer_ThrowsArgumentNullException()
        {
            var root = new VisualElement();
            AudioClip clip = CreateSilentClip("test-click");

            Assert.Throws<ArgumentNullException>(() => new UiSfxHandler(root, null, clip));
        }

        [Test]
        public void Constructor_NullDefaultButtonClickClip_ThrowsArgumentNullException()
        {
            var root = new VisualElement();
            SfxPlayer sfxPlayer = CreateSfxPlayer();

            Assert.Throws<ArgumentNullException>(() => new UiSfxHandler(root, sfxPlayer, null));
        }

        [Test]
        public void Dispose_CalledTwice_DoesNotThrow()
        {
            var root = new VisualElement();
            SfxPlayer sfxPlayer = CreateSfxPlayer();
            AudioClip clip = CreateSilentClip("test-click");
            var handler = new UiSfxHandler(root, sfxPlayer, clip);

            Assert.DoesNotThrow(() =>
            {
                handler.Dispose();
                handler.Dispose();
            });
        }

        private SfxPlayer CreateSfxPlayer()
        {
            var host = new GameObject("TestUiSfxAudioSource");
            _createdObjects.Add(host);
            return new SfxPlayer(host.AddComponent<AudioSource>(), isEnabled: true);
        }

        private AudioClip CreateSilentClip(string clipName)
        {
            AudioClip clip = AudioClip.Create(clipName, 4410, 1, 44100, stream: false);
            _createdObjects.Add(clip);
            return clip;
        }
    }
}
