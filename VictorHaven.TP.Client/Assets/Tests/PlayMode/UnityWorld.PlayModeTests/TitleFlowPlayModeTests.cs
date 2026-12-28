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
        public IEnumerator BootScene_TransitionsToTitleScreenWithExpectedUiBgmAndMenuClickSfx()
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

            UIDocument uiDocument = titleView.GetComponent<UIDocument>();
            Assert.That(uiDocument, Is.Not.Null);

            VisualElement root = uiDocument.rootVisualElement;
            Button startButton = root.Q<Button>("start-button");
            Button menuButton = root.Q<Button>("menu-button");
            VisualElement menuButtonIcon = root.Q<VisualElement>("menu-button-icon");
            Label versionLabel = root.Q<Label>("version-label");

            Assert.That(startButton, Is.Not.Null);
            Assert.That(menuButton, Is.Not.Null);
            Assert.That(menuButtonIcon, Is.Not.Null);
            Assert.That(versionLabel, Is.Not.Null);
            Assert.That(versionLabel.text, Is.EqualTo($"v{Application.version}"));
            Assert.That(versionLabel.resolvedStyle.display, Is.Not.EqualTo(DisplayStyle.None));
            Assert.That(versionLabel.resolvedStyle.visibility, Is.EqualTo(Visibility.Visible));

            AudioListener[] audioListeners = Object.FindObjectsByType<AudioListener>();
            int enabledListenerCount = 0;
            for (int i = 0; i < audioListeners.Length; i++)
            {
                if (audioListeners[i].enabled)
                {
                    enabledListenerCount++;
                }
            }

            Assert.That(enabledListenerCount, Is.EqualTo(1));

            Starter starter = Object.FindAnyObjectByType<Starter>();
            Assert.That(starter, Is.Not.Null);
            Transform bgmTransform = starter.transform.Find("BgmAudioSource");
            Assert.That(bgmTransform, Is.Not.Null);

            AudioSource bgmAudioSource = bgmTransform.GetComponent<AudioSource>();
            Assert.That(bgmAudioSource, Is.Not.Null);
            Assert.That(bgmAudioSource.isPlaying, Is.True);
            Assert.That(bgmAudioSource.loop, Is.True);
            Assert.That(bgmAudioSource.spatialBlend, Is.EqualTo(0f));
            Assert.That(bgmAudioSource.clip, Is.Not.Null);
            Assert.That(bgmAudioSource.clip.name, Is.EqualTo("bgm_title"));

            Transform sfxTransform = starter.transform.Find("SfxAudioSource");
            Assert.That(sfxTransform, Is.Not.Null);

            AudioSource sfxAudioSource = sfxTransform.GetComponent<AudioSource>();
            Assert.That(sfxAudioSource, Is.Not.Null);
            Assert.That(sfxAudioSource.loop, Is.False);
            Assert.That(sfxAudioSource.spatialBlend, Is.EqualTo(0f));
            Assert.That(sfxAudioSource.isPlaying, Is.False);

            Assert.That(menuButton.text, Is.Empty);
            Assert.That(menuButton.resolvedStyle.display, Is.Not.EqualTo(DisplayStyle.None));
            Assert.That(menuButton.resolvedStyle.visibility, Is.EqualTo(Visibility.Visible));
            Assert.That(menuButtonIcon.resolvedStyle.display, Is.Not.EqualTo(DisplayStyle.None));
            Assert.That(menuButtonIcon.resolvedStyle.visibility, Is.EqualTo(Visibility.Visible));
            Assert.That(menuButton.layout.width, Is.EqualTo(86f).Within(1f));
            Assert.That(menuButton.layout.height, Is.EqualTo(87f).Within(1f));

            Rect rootBounds = root.worldBound;
            Rect menuBounds = menuButton.worldBound;
            Assert.That(menuBounds.xMin, Is.GreaterThan(rootBounds.center.x));
            Assert.That(menuBounds.yMax, Is.LessThan(rootBounds.center.y));
            Assert.That(menuBounds.xMax, Is.LessThanOrEqualTo(rootBounds.xMax + 1f));
            Assert.That(menuBounds.yMin, Is.GreaterThanOrEqualTo(rootBounds.yMin - 1f));

            Sprite menuBgSprite = menuButton.resolvedStyle.backgroundImage.sprite;
            Sprite menuIconSprite = menuButtonIcon.resolvedStyle.backgroundImage.sprite;
            Assert.That(menuBgSprite, Is.Not.Null);
            Assert.That(menuBgSprite.name, Does.StartWith("Button_02_White_Bg"));
            Assert.That(menuIconSprite, Is.Not.Null);
            Assert.That(menuIconSprite.name, Does.StartWith("Icon_Menu"));

            Assert.That(startButton.text, Is.Empty);
            Assert.That(startButton.resolvedStyle.backgroundColor.a, Is.EqualTo(0f).Within(0.001f));
            Assert.That(startButton.layout.width, Is.EqualTo(root.layout.width).Within(1f));
            Assert.That(startButton.layout.height, Is.EqualTo(root.layout.height).Within(1f));

            Assert.That(root.panel.Pick(menuButton.worldBound.center), Is.SameAs(menuButton));
            Assert.That(root.panel.Pick(root.worldBound.center), Is.SameAs(startButton));
            Assert.That(root.panel.Pick(versionLabel.worldBound.center), Is.SameAs(startButton));

            int startClickCount = 0;
            int menuClickCount = 0;
            void OnStartButtonClicked()
            {
                startClickCount++;
            }

            void OnMenuButtonClicked()
            {
                menuClickCount++;
            }

            titleView.StartButtonClicked += OnStartButtonClicked;
            titleView.MenuButtonClicked += OnMenuButtonClicked;
            try
            {
                using (NavigationSubmitEvent submitEvent = NavigationSubmitEvent.GetPooled())
                {
                    submitEvent.target = menuButton;
                    menuButton.SendEvent(submitEvent);
                }

                yield return null;

                Assert.That(menuClickCount, Is.EqualTo(1));
                Assert.That(startClickCount, Is.EqualTo(0));
                Assert.That(sfxAudioSource.isPlaying, Is.True);

                sfxAudioSource.Stop();
                yield return null;
                Assert.That(sfxAudioSource.isPlaying, Is.False);

                using (ClickEvent primaryClickEvent = CreateClickEvent(button: 0))
                {
                    primaryClickEvent.target = menuButton;
                    menuButton.SendEvent(primaryClickEvent);
                }

                yield return null;
                Assert.That(sfxAudioSource.isPlaying, Is.True);

                sfxAudioSource.Stop();
                yield return null;

                using (ClickEvent secondaryClickEvent = CreateClickEvent(button: 1))
                {
                    secondaryClickEvent.target = menuButton;
                    menuButton.SendEvent(secondaryClickEvent);
                }

                yield return null;
                Assert.That(sfxAudioSource.isPlaying, Is.False);

                menuButton.SetEnabled(false);
                try
                {
                    using (ClickEvent disabledClickEvent = CreateClickEvent(button: 0))
                    {
                        disabledClickEvent.target = menuButton;
                        menuButton.SendEvent(disabledClickEvent);
                    }

                    yield return null;
                    Assert.That(sfxAudioSource.isPlaying, Is.False);
                }
                finally
                {
                    menuButton.SetEnabled(true);
                }

                using (NavigationSubmitEvent submitEvent = NavigationSubmitEvent.GetPooled())
                {
                    submitEvent.target = startButton;
                    startButton.SendEvent(submitEvent);
                }

                yield return null;

                Assert.That(startClickCount, Is.EqualTo(1));
                Assert.That(menuClickCount, Is.EqualTo(1));
                Assert.That(sfxAudioSource.isPlaying, Is.False);

                using (ClickEvent startClickEvent = CreateClickEvent(button: 0))
                {
                    startClickEvent.target = startButton;
                    startButton.SendEvent(startClickEvent);
                }

                yield return null;

                Assert.That(sfxAudioSource.isPlaying, Is.False);
                Assert.That(versionLabel.text, Is.EqualTo($"v{Application.version}"));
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

            using (ClickEvent afterDisposeClickEvent = CreateClickEvent(button: 0))
            {
                afterDisposeClickEvent.target = menuButton;
                menuButton.SendEvent(afterDisposeClickEvent);
            }

            yield return null;
            Assert.That(sfxAudioSource.isPlaying, Is.False);
        }

        private static ClickEvent CreateClickEvent(int button)
        {
            var mouseUpEvent = new Event
            {
                type = EventType.MouseUp,
                button = button
            };
            return ClickEvent.GetPooled(mouseUpEvent);
        }
    }
}
