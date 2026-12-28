using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using UnityWorld.Bootstrap;
using UnityWorld.Title;

namespace UnityWorld.PlayModeTests
{
    public sealed class TitleFlowPlayModeTests
    {
        private const float LoadTimeoutSeconds = 10f;

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Starter starter = Object.FindAnyObjectByType<Starter>();
            if (starter != null)
            {
                Object.Destroy(starter.gameObject);
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator BootScene_TransitionsToTitleAndHandlesStartMenuCloseAndTeardown()
        {
            SceneManager.LoadScene("Boot", LoadSceneMode.Single);

            float deadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            TransitionCoverView transitionCover = null;
            TitleView titleView = null;

            while (Time.realtimeSinceStartup < deadline)
            {
                transitionCover = Object.FindAnyObjectByType<TransitionCoverView>();
                titleView = Object.FindAnyObjectByType<TitleView>();

                if (SceneManager.GetActiveScene().name == "Title"
                    && titleView != null
                    && transitionCover != null
                    && !transitionCover.IsVisible)
                {
                    break;
                }

                yield return null;
            }

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Title"));
            Assert.That(titleView, Is.Not.Null);
            Assert.That(transitionCover, Is.Not.Null);
            Assert.That(transitionCover.IsVisible, Is.False);

            yield return null;

            UIDocument titleDocument = titleView.GetComponent<UIDocument>();
            Assert.That(titleDocument, Is.Not.Null);

            VisualElement root = titleDocument.rootVisualElement;
            Button startButton = root.Q<Button>("start-button");
            Button menuButton = root.Q<Button>("menu-button");
            Label versionLabel = root.Q<Label>("version-label");

            Assert.That(startButton, Is.Not.Null);
            Assert.That(menuButton, Is.Not.Null);
            Assert.That(versionLabel, Is.Not.Null);
            Assert.That(versionLabel.text, Is.EqualTo($"v{Application.version}"));
            Assert.That(versionLabel.resolvedStyle.visibility, Is.EqualTo(Visibility.Visible));
            Assert.That(menuButton.resolvedStyle.visibility, Is.EqualTo(Visibility.Visible));
            Assert.That(root.panel.Pick(menuButton.worldBound.center), Is.SameAs(menuButton));
            Assert.That(root.panel.Pick(root.worldBound.center), Is.SameAs(startButton));

            Assert.That(CountEnabledAudioListeners(), Is.EqualTo(1));

            Scene titleScene = SceneManager.GetActiveScene();
            AudioSource bgmAudioSource = FindRootComponentByName<AudioSource>(titleScene, "BgmAudioSource");
            AudioSource sfxAudioSource = FindRootComponentByName<AudioSource>(titleScene, "SfxAudioSource");
            UIDocument windowStackDocument = FindRootComponentByName<UIDocument>(titleScene, "WindowStack");
            Assert.That(bgmAudioSource, Is.Not.Null);
            Assert.That(bgmAudioSource.isPlaying, Is.True);
            Assert.That(sfxAudioSource, Is.Not.Null);
            Assert.That(sfxAudioSource.isPlaying, Is.False);
            Assert.That(windowStackDocument, Is.Not.Null);

            VisualElement windowStackRoot = windowStackDocument.rootVisualElement;
            VisualElement dimBackdrop = windowStackRoot.Q<VisualElement>("window-stack-dim");
            Assert.That(dimBackdrop, Is.Not.Null);
            Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));

            int startClickCount = 0;
            int menuClickCount = 0;
            void OnStartButtonClicked() => startClickCount++;
            void OnMenuButtonClicked() => menuClickCount++;

            titleView.StartButtonClicked += OnStartButtonClicked;
            titleView.MenuButtonClicked += OnMenuButtonClicked;
            try
            {
                SendPointerClick(startButton, startButton.worldBound.center);
                yield return null;
                Assert.That(startClickCount, Is.EqualTo(1));
                Assert.That(sfxAudioSource.isPlaying, Is.False);
                Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Null);

                SendPointerClick(menuButton, menuButton.worldBound.center);
                yield return null;
                Assert.That(menuClickCount, Is.EqualTo(1));
                Assert.That(sfxAudioSource.isPlaying, Is.True);

                VisualElement menuWindowRoot = windowStackRoot.Q<VisualElement>("menu-window-root");
                Button closeButton = windowStackRoot.Q<Button>("close-button");
                Assert.That(menuWindowRoot, Is.Not.Null);
                Assert.That(closeButton, Is.Not.Null);
                Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));

                sfxAudioSource.Stop();
                yield return null;

                Vector2 outsidePanelPoint = menuButton.worldBound.center;
                Assert.That(windowStackRoot.panel.Pick(outsidePanelPoint), Is.SameAs(dimBackdrop));
                SendPointerClick(dimBackdrop, outsidePanelPoint);
                yield return null;
                Assert.That(sfxAudioSource.isPlaying, Is.False);
                Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Not.Null);

                SendPointerClick(menuButton, menuButton.worldBound.center);
                yield return null;
                Assert.That(windowStackRoot.Query<VisualElement>("menu-window-root").ToList().Count, Is.EqualTo(1));

                sfxAudioSource.Stop();
                yield return null;

                SendPointerClick(closeButton, closeButton.worldBound.center);
                yield return null;
                Assert.That(sfxAudioSource.isPlaying, Is.True);
                Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Null);
                Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));

                SendPointerClick(menuButton, menuButton.worldBound.center);
                yield return null;
                Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Not.Null);
            }
            finally
            {
                titleView.StartButtonClicked -= OnStartButtonClicked;
                titleView.MenuButtonClicked -= OnMenuButtonClicked;
            }

            TitleSceneLoader titleSceneLoader = Object.FindAnyObjectByType<TitleSceneLoader>();
            Assert.That(titleSceneLoader, Is.Not.Null);
            Object.Destroy(titleSceneLoader.gameObject);
            yield return null;

            Assert.That(bgmAudioSource.isPlaying, Is.False);
            Assert.That(bgmAudioSource.clip, Is.Null);
            Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Null);
            Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
        }

        private static int CountEnabledAudioListeners()
        {
            AudioListener[] audioListeners = Object.FindObjectsByType<AudioListener>();
            int enabledCount = 0;
            for (int i = 0; i < audioListeners.Length; i++)
            {
                if (audioListeners[i].enabled)
                {
                    enabledCount++;
                }
            }

            return enabledCount;
        }

        private static TComponent FindRootComponentByName<TComponent>(Scene scene, string objectName)
            where TComponent : Component
        {
            GameObject[] rootObjects = scene.GetRootGameObjects();
            for (int i = 0; i < rootObjects.Length; i++)
            {
                if (rootObjects[i].name == objectName)
                {
                    return rootObjects[i].GetComponent<TComponent>();
                }
            }

            return null;
        }

        private static void SendPointerClick(VisualElement target, Vector2 position)
        {
            var mouseDownEvent = new Event
            {
                type = EventType.MouseDown,
                button = 0,
                mousePosition = position
            };
            using (PointerDownEvent pointerDownEvent = PointerDownEvent.GetPooled(mouseDownEvent))
            {
                pointerDownEvent.target = target;
                target.SendEvent(pointerDownEvent);
            }

            var mouseUpEvent = new Event
            {
                type = EventType.MouseUp,
                button = 0,
                mousePosition = position
            };
            using (PointerUpEvent pointerUpEvent = PointerUpEvent.GetPooled(mouseUpEvent))
            {
                pointerUpEvent.target = target;
                target.SendEvent(pointerUpEvent);
            }
        }
    }
}
