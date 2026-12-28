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
        public IEnumerator BootScene_TransitionsToTitleScreenWithExpectedUiBgmMenuAndCloseSfx()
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
            Assert.That(starter.transform.childCount, Is.EqualTo(2));
            Assert.That(starter.transform.Find("BootFallbackCamera"), Is.Not.Null);
            Assert.That(starter.transform.Find("TransitionCover"), Is.Not.Null);
            Assert.That(starter.transform.Find("BgmAudioSource"), Is.Null);
            Assert.That(starter.transform.Find("SfxAudioSource"), Is.Null);
            Assert.That(starter.transform.Find("WindowStack"), Is.Null);

            Scene titleScene = SceneManager.GetActiveScene();
            GameObject bgmObject = FindRootObjectByName(titleScene, "BgmAudioSource");
            Assert.That(bgmObject, Is.Not.Null);
            Assert.That(bgmObject.scene.name, Is.EqualTo("Title"));

            AudioSource bgmAudioSource = bgmObject.GetComponent<AudioSource>();
            Assert.That(bgmAudioSource, Is.Not.Null);
            Assert.That(bgmAudioSource.isPlaying, Is.True);
            Assert.That(bgmAudioSource.loop, Is.True);
            Assert.That(bgmAudioSource.spatialBlend, Is.EqualTo(0f));
            Assert.That(bgmAudioSource.clip, Is.Not.Null);
            Assert.That(bgmAudioSource.clip.name, Is.EqualTo("bgm_title"));

            GameObject sfxObject = FindRootObjectByName(titleScene, "SfxAudioSource");
            Assert.That(sfxObject, Is.Not.Null);
            Assert.That(sfxObject.scene.name, Is.EqualTo("Title"));

            AudioSource sfxAudioSource = sfxObject.GetComponent<AudioSource>();
            Assert.That(sfxAudioSource, Is.Not.Null);
            Assert.That(sfxAudioSource.loop, Is.False);
            Assert.That(sfxAudioSource.spatialBlend, Is.EqualTo(0f));
            Assert.That(sfxAudioSource.isPlaying, Is.False);

            GameObject windowStackObject = FindRootObjectByName(titleScene, "WindowStack");
            Assert.That(windowStackObject, Is.Not.Null);
            Assert.That(windowStackObject.scene.name, Is.EqualTo("Title"));

            UIDocument windowStackDocument = windowStackObject.GetComponent<UIDocument>();
            Assert.That(windowStackDocument, Is.Not.Null);

            VisualElement windowStackRoot = windowStackDocument.rootVisualElement;
            VisualElement dimBackdrop = windowStackRoot.Q<VisualElement>("window-stack-dim");
            Assert.That(dimBackdrop, Is.Not.Null);
            Assert.That(dimBackdrop.pickingMode, Is.EqualTo(PickingMode.Position));
            Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
            Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Null);
            Assert.That(windowStackRoot.panel.Pick(windowStackRoot.worldBound.center), Is.Null);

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
                SendPointerClick(startButton, startButton.worldBound.center);

                yield return null;

                Assert.That(startClickCount, Is.EqualTo(1));
                Assert.That(menuClickCount, Is.EqualTo(0));
                Assert.That(sfxAudioSource.isPlaying, Is.False);
                Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
                Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Null);

                using (NavigationSubmitEvent submitEvent = NavigationSubmitEvent.GetPooled())
                {
                    submitEvent.target = startButton;
                    startButton.SendEvent(submitEvent);
                }

                yield return null;

                Assert.That(startClickCount, Is.EqualTo(2));
                Assert.That(sfxAudioSource.isPlaying, Is.False);

                menuButton.SetEnabled(false);
                try
                {
                    SendPointerClick(menuButton, menuButton.worldBound.center);

                    yield return null;
                    Assert.That(sfxAudioSource.isPlaying, Is.False);
                    Assert.That(menuClickCount, Is.EqualTo(0));
                }
                finally
                {
                    menuButton.SetEnabled(true);
                }

                SendPointerClick(menuButton, menuButton.worldBound.center, button: 1);

                yield return null;
                Assert.That(sfxAudioSource.isPlaying, Is.False);
                Assert.That(menuClickCount, Is.EqualTo(0));

                SendPointerDown(menuButton, menuButton.worldBound.center);
                SendPointerUp(menuButton, Vector2.zero);

                yield return null;
                Assert.That(sfxAudioSource.isPlaying, Is.False);
                Assert.That(menuClickCount, Is.EqualTo(0));
                Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Null);

                SendPointerClick(menuButton, menuButton.worldBound.center);

                yield return null;

                Assert.That(menuClickCount, Is.EqualTo(1));
                Assert.That(startClickCount, Is.EqualTo(2));
                Assert.That(sfxAudioSource.isPlaying, Is.True);

                VisualElement menuWindowRoot = windowStackRoot.Q<VisualElement>("menu-window-root");
                VisualElement menuWindowPanel = windowStackRoot.Q<VisualElement>("menu-window-panel");
                Button closeButton = windowStackRoot.Q<Button>("close-button");
                Assert.That(menuWindowRoot, Is.Not.Null);
                Assert.That(menuWindowPanel, Is.Not.Null);
                Assert.That(closeButton, Is.Not.Null);
                Assert.That(menuWindowPanel.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
                Assert.That(closeButton.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
                Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
                Assert.That(dimBackdrop.resolvedStyle.backgroundColor.a, Is.GreaterThan(0f));
                Assert.That(dimBackdrop.resolvedStyle.backgroundImage.texture, Is.Null);
                Assert.That(dimBackdrop.resolvedStyle.backgroundImage.sprite, Is.Null);
                Assert.That(dimBackdrop.pickingMode, Is.EqualTo(PickingMode.Position));

                sfxAudioSource.Stop();
                yield return null;
                Assert.That(sfxAudioSource.isPlaying, Is.False);

                Vector2 outsidePanelPoint = menuButton.worldBound.center;
                Assert.That(windowStackRoot.panel.Pick(outsidePanelPoint), Is.SameAs(dimBackdrop));
                SendPointerClick(dimBackdrop, outsidePanelPoint);

                yield return null;
                Assert.That(sfxAudioSource.isPlaying, Is.False);
                Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Not.Null);
                Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));

                int menuClicksBeforeDuplicate = menuClickCount;
                SendPointerClick(menuButton, menuButton.worldBound.center);

                yield return null;
                Assert.That(menuClickCount, Is.EqualTo(menuClicksBeforeDuplicate + 1));
                Assert.That(sfxAudioSource.isPlaying, Is.True);
                Assert.That(windowStackRoot.Query<VisualElement>("menu-window-root").ToList().Count, Is.EqualTo(1));

                sfxAudioSource.Stop();
                yield return null;

                SendPointerDown(menuButton, menuButton.worldBound.center);
                using (PointerCancelEvent cancelEvent = PointerCancelEvent.GetPooled())
                {
                    cancelEvent.target = menuButton;
                    menuButton.SendEvent(cancelEvent);
                }

                SendPointerUp(menuButton, menuButton.worldBound.center);
                yield return null;
                Assert.That(sfxAudioSource.isPlaying, Is.False);

                SendPointerDown(menuButton, menuButton.worldBound.center);
                menuButton.ReleasePointer(PointerId.mousePointerId);
                SendPointerUp(menuButton, menuButton.worldBound.center);
                yield return null;
                Assert.That(sfxAudioSource.isPlaying, Is.False);

                SendPointerDown(closeButton, closeButton.worldBound.center);
                SendPointerUp(closeButton, Vector2.zero);

                yield return null;
                Assert.That(sfxAudioSource.isPlaying, Is.False);
                Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Not.Null);
                Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));

                SendPointerClick(closeButton, closeButton.worldBound.center);

                yield return null;

                Assert.That(sfxAudioSource.isPlaying, Is.True);
                Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Null);
                Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
                Assert.That(windowStackRoot.panel.Pick(windowStackRoot.worldBound.center), Is.Null);

                sfxAudioSource.Stop();
                yield return null;

                using (NavigationSubmitEvent reopenSubmitEvent = NavigationSubmitEvent.GetPooled())
                {
                    reopenSubmitEvent.target = menuButton;
                    menuButton.SendEvent(reopenSubmitEvent);
                }

                yield return null;

                Assert.That(sfxAudioSource.isPlaying, Is.True);
                Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Not.Null);
                Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));

                Button reopenedCloseButton = windowStackRoot.Q<Button>("close-button");
                Assert.That(reopenedCloseButton, Is.Not.Null);
                sfxAudioSource.Stop();
                yield return null;

                using (NavigationSubmitEvent closeSubmitEvent = NavigationSubmitEvent.GetPooled())
                {
                    closeSubmitEvent.target = reopenedCloseButton;
                    reopenedCloseButton.SendEvent(closeSubmitEvent);
                }

                yield return null;

                Assert.That(sfxAudioSource.isPlaying, Is.True);
                Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Null);
                Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));

                SendPointerClick(menuButton, menuButton.worldBound.center);
                yield return null;

                Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Not.Null);
                Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
                Assert.That(versionLabel.text, Is.EqualTo($"v{Application.version}"));
            }
            finally
            {
                titleView.StartButtonClicked -= OnStartButtonClicked;
                titleView.MenuButtonClicked -= OnMenuButtonClicked;
            }

            sfxAudioSource.Stop();
            SendPointerDown(menuButton, menuButton.worldBound.center);
            TitleSceneLoader titleSceneLoader = Object.FindAnyObjectByType<TitleSceneLoader>();
            Assert.That(titleSceneLoader, Is.Not.Null);
            Object.Destroy(titleSceneLoader.gameObject);
            yield return null;

            Assert.That(bgmAudioSource.isPlaying, Is.False);
            Assert.That(bgmAudioSource.clip, Is.Null);
            Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Null);
            Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));

            SendPointerUp(menuButton, menuButton.worldBound.center);
            yield return null;
            Assert.That(sfxAudioSource.isPlaying, Is.False);

            SendPointerClick(menuButton, menuButton.worldBound.center);

            yield return null;
            Assert.That(sfxAudioSource.isPlaying, Is.False);
        }

        private static GameObject FindRootObjectByName(Scene scene, string objectName)
        {
            GameObject[] rootObjects = scene.GetRootGameObjects();
            for (int i = 0; i < rootObjects.Length; i++)
            {
                if (rootObjects[i].name == objectName)
                {
                    return rootObjects[i];
                }
            }

            return null;
        }

        private static void SendPointerClick(VisualElement target, Vector2 position, int button = 0)
        {
            SendPointerDown(target, position, button);
            SendPointerUp(target, position, button);
        }

        private static void SendPointerDown(VisualElement target, Vector2 position, int button = 0)
        {
            var mouseDownEvent = new Event
            {
                type = EventType.MouseDown,
                button = button,
                mousePosition = position
            };
            using PointerDownEvent pointerDownEvent = PointerDownEvent.GetPooled(mouseDownEvent);
            pointerDownEvent.target = target;
            target.SendEvent(pointerDownEvent);
        }

        private static void SendPointerUp(VisualElement target, Vector2 position, int button = 0)
        {
            var mouseUpEvent = new Event
            {
                type = EventType.MouseUp,
                button = button,
                mousePosition = position
            };
            using PointerUpEvent pointerUpEvent = PointerUpEvent.GetPooled(mouseUpEvent);
            pointerUpEvent.target = target;
            target.SendEvent(pointerUpEvent);
        }
    }
}
