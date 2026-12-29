using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using UnityWorld.Bootstrap;
using UnityWorld.Home;
using UnityWorld.Settings;
using UnityWorld.Title;

namespace UnityWorld.PlayModeTests.Home
{
    public sealed class HomeFlowPlayModeTests
    {
        private const float LoadTimeoutSeconds = 10f;
        private const float LocalizationTimeoutSeconds = 15f;

        private string _gameSettingsPath;
        private bool _hadExistingGameSettings;
        private byte[] _existingGameSettingsBytes;

        [SetUp]
        public void SetUp()
        {
            _gameSettingsPath = Path.Combine(
                Application.persistentDataPath,
                JsonGameSettingsRepository.DefaultFileName);
            _hadExistingGameSettings = File.Exists(_gameSettingsPath);
            _existingGameSettingsBytes = _hadExistingGameSettings ? File.ReadAllBytes(_gameSettingsPath) : null;
            if (_hadExistingGameSettings)
            {
                File.Delete(_gameSettingsPath);
            }
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            yield return DestroyActiveStarter();
            yield return WaitUntilNoFeatureScenesLoaded();

            if (_hadExistingGameSettings)
            {
                File.WriteAllBytes(_gameSettingsPath, _existingGameSettingsBytes);
            }
            else if (File.Exists(_gameSettingsPath))
            {
                File.Delete(_gameSettingsPath);
            }
        }

        [UnityTest]
        public IEnumerator HomeScene_DisplaysTitleIdenticalMenuButtonAndHandlesHomeMenuSfxAndTeardown()
        {
            TitleView titleView = null;
            TransitionCoverView transitionCover = null;
            yield return BootToTitle((view, cover) =>
            {
                titleView = view;
                transitionCover = cover;
            });

            VisualElement titleRoot = titleView.GetComponent<UIDocument>().rootVisualElement;
            Button titleMenuButton = titleRoot.Q<Button>("menu-button");
            Button startButton = titleRoot.Q<Button>("start-button");
            Assert.That(titleMenuButton, Is.Not.Null);
            Assert.That(startButton, Is.Not.Null);

            Rect titleMenuButtonBound = titleMenuButton.worldBound;

            SendPointerClick(startButton, startButton.worldBound.center);

            float deadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            while (Time.realtimeSinceStartup < deadline)
            {
                if (SceneManager.GetActiveScene().name == "Home" && !transitionCover.IsVisible)
                {
                    break;
                }

                yield return null;
            }

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Home"));
            Assert.That(transitionCover.IsVisible, Is.False);
            yield return null;

            Scene homeScene = SceneManager.GetActiveScene();
            HomeView homeView = Object.FindAnyObjectByType<HomeView>();
            HomeSceneLoader homeSceneLoader = Object.FindAnyObjectByType<HomeSceneLoader>();
            UIDocument windowStackDocument = FindRootComponentByName<UIDocument>(homeScene, "WindowStack");
            AudioSource sfxAudioSource = FindRootComponentByName<AudioSource>(homeScene, "SfxAudioSource");
            Assert.That(homeView, Is.Not.Null);
            Assert.That(homeSceneLoader, Is.Not.Null);
            Assert.That(windowStackDocument, Is.Not.Null);
            Assert.That(sfxAudioSource, Is.Not.Null);
            Assert.That(CountEnabledAudioListeners(), Is.EqualTo(1));

            VisualElement homeRoot = homeView.GetComponent<UIDocument>().rootVisualElement;
            Button homeMenuButton = homeRoot.Q<Button>("menu-button");
            Assert.That(homeMenuButton, Is.Not.Null);
            Assert.That(homeMenuButton.resolvedStyle.visibility, Is.EqualTo(Visibility.Visible));
            Assert.That(homeRoot.panel.Pick(homeMenuButton.worldBound.center), Is.SameAs(homeMenuButton));
            Assert.That(homeMenuButton.worldBound.x, Is.EqualTo(titleMenuButtonBound.x).Within(1f));
            Assert.That(homeMenuButton.worldBound.y, Is.EqualTo(titleMenuButtonBound.y).Within(1f));
            Assert.That(homeMenuButton.worldBound.width, Is.EqualTo(titleMenuButtonBound.width).Within(1f));
            Assert.That(homeMenuButton.worldBound.height, Is.EqualTo(titleMenuButtonBound.height).Within(1f));

            VisualElement windowStackRoot = windowStackDocument.rootVisualElement;
            VisualElement windowStackContainer = windowStackRoot.Q<VisualElement>("window-stack-root");
            VisualElement dimBackdrop = windowStackContainer.Q<VisualElement>("window-stack-dim");
            Assert.That(dimBackdrop, Is.Not.Null);
            Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));

            SendPointerClick(homeMenuButton, homeMenuButton.worldBound.center);
            yield return null;
            Assert.That(sfxAudioSource.isPlaying, Is.True);

            VisualElement menuWindowRoot = windowStackContainer.Q<VisualElement>("menu-window-root");
            Assert.That(menuWindowRoot, Is.Not.Null);
            Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));

            VisualElement languageRow = menuWindowRoot.Q<VisualElement>("language-row");
            VisualElement goToTitleButtonRow = menuWindowRoot.Q<VisualElement>("go-to-title-button-row");
            Button goToTitleButton = menuWindowRoot.Q<Button>("go-to-title-button");
            Label goToTitleLabel = menuWindowRoot.Q<Label>("go-to-title-button-label");
            Assert.That(languageRow, Is.Not.Null);
            Assert.That(goToTitleButtonRow, Is.Not.Null);
            Assert.That(goToTitleButton, Is.Not.Null);
            Assert.That(goToTitleLabel, Is.Not.Null);
            Assert.That(languageRow.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
            Assert.That(goToTitleButtonRow.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
            Assert.That(goToTitleButton.resolvedStyle.visibility, Is.EqualTo(Visibility.Visible));
            Assert.That(windowStackRoot.panel.Pick(goToTitleButton.worldBound.center), Is.SameAs(goToTitleButton));

            string expectedGoToTitleText = LocalizationSettings.SelectedLocale.Identifier.Code == "ko"
                ? "타이틀로 이동"
                : "Go to Title";
            yield return WaitForLabelText(goToTitleLabel, expectedGoToTitleText);

            sfxAudioSource.Stop();
            yield return null;

            Vector2 outsidePanelPoint = homeMenuButton.worldBound.center;
            Assert.That(windowStackRoot.panel.Pick(outsidePanelPoint), Is.SameAs(dimBackdrop));
            SendPointerClick(dimBackdrop, outsidePanelPoint);
            yield return null;
            Assert.That(sfxAudioSource.isPlaying, Is.False);
            Assert.That(windowStackContainer.Q<VisualElement>("menu-window-root"), Is.Not.Null);

            SendPointerClick(homeMenuButton, homeMenuButton.worldBound.center);
            yield return null;
            Assert.That(windowStackContainer.Query<VisualElement>("menu-window-root").ToList().Count, Is.EqualTo(1));

            Toggle sfxToggle = menuWindowRoot.Q<Toggle>("sfx-toggle");
            Button menuCloseButton = menuWindowRoot.Q<Button>("close-button");
            Assert.That(sfxToggle, Is.Not.Null);
            Assert.That(menuCloseButton, Is.Not.Null);

            sfxAudioSource.Stop();
            yield return null;

            SendToggleClick(sfxToggle);
            yield return null;
            Assert.That(sfxToggle.value, Is.False);
            Assert.That(sfxAudioSource.isPlaying, Is.False);

            SendPointerClick(menuCloseButton, menuCloseButton.worldBound.center);
            yield return null;
            Assert.That(sfxAudioSource.isPlaying, Is.False);
            Assert.That(windowStackContainer.Q<VisualElement>("menu-window-root"), Is.Null);
            Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));

            SendPointerClick(homeMenuButton, homeMenuButton.worldBound.center);
            yield return null;
            Assert.That(windowStackContainer.Q<VisualElement>("menu-window-root"), Is.Not.Null);

            Object.Destroy(homeSceneLoader.gameObject);
            yield return null;

            Assert.That(windowStackContainer.Q<VisualElement>("menu-window-root"), Is.Null);
            Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
        }

        [UnityTest]
        public IEnumerator HomeMenuGoToTitleButton_TransitionsToTitleAndUnloadsHomeResources()
        {
            TitleView titleView = null;
            TransitionCoverView transitionCover = null;
            yield return BootToTitle((view, cover) =>
            {
                titleView = view;
                transitionCover = cover;
            });

            Button startButton = titleView.GetComponent<UIDocument>().rootVisualElement.Q<Button>("start-button");
            Starter starter = Object.FindAnyObjectByType<Starter>();
            Assert.That(startButton, Is.Not.Null);
            Assert.That(starter, Is.Not.Null);

            SendPointerClick(startButton, startButton.worldBound.center);

            float homeDeadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            while (Time.realtimeSinceStartup < homeDeadline)
            {
                if (SceneManager.GetActiveScene().name == "Home" && !transitionCover.IsVisible)
                {
                    break;
                }

                yield return null;
            }

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Home"));
            Assert.That(transitionCover.IsVisible, Is.False);
            yield return null;

            Scene homeScene = SceneManager.GetActiveScene();
            HomeView homeView = Object.FindAnyObjectByType<HomeView>();
            UIDocument homeWindowStackDocument = FindRootComponentByName<UIDocument>(homeScene, "WindowStack");
            AudioSource homeSfxAudioSource = FindRootComponentByName<AudioSource>(homeScene, "SfxAudioSource");
            Assert.That(homeView, Is.Not.Null);
            Assert.That(homeWindowStackDocument, Is.Not.Null);
            Assert.That(homeSfxAudioSource, Is.Not.Null);

            Button homeMenuButton = homeView.GetComponent<UIDocument>().rootVisualElement.Q<Button>("menu-button");
            Assert.That(homeMenuButton, Is.Not.Null);
            SendPointerClick(homeMenuButton, homeMenuButton.worldBound.center);
            yield return null;

            homeSfxAudioSource.Stop();
            yield return null;

            Button goToTitleButton = homeWindowStackDocument.rootVisualElement.Q<Button>("go-to-title-button");
            Assert.That(goToTitleButton, Is.Not.Null);

            SendPointerClick(goToTitleButton, goToTitleButton.worldBound.center);
            Assert.That(homeSfxAudioSource.isPlaying, Is.True);
            Assert.That(transitionCover.IsVisible, Is.True);

            float titleDeadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            while (Time.realtimeSinceStartup < titleDeadline)
            {
                if (SceneManager.GetActiveScene().name == "Title" && !transitionCover.IsVisible)
                {
                    break;
                }

                yield return null;
            }

            yield return null;

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Title"));
            Assert.That(transitionCover.IsVisible, Is.False);
            Assert.That(IsSceneLoaded("Home"), Is.False);
            Assert.That(Object.FindAnyObjectByType<HomeView>() == null, Is.True);
            Assert.That(Object.FindAnyObjectByType<HomeSceneLoader>() == null, Is.True);
            Assert.That(Object.FindAnyObjectByType<TitleView>(), Is.Not.Null);
            Assert.That(Object.FindAnyObjectByType<TitleSceneLoader>(), Is.Not.Null);
            Assert.That(SceneManager.sceneCount, Is.EqualTo(2));
            Assert.That(CountEnabledAudioListeners(), Is.EqualTo(1));
            Assert.That(Camera.main, Is.Not.Null);
            Assert.That(Camera.main.enabled, Is.True);

            Transform fallbackCameraTransform = starter.transform.Find("BootFallbackCamera");
            Assert.That(fallbackCameraTransform, Is.Not.Null);
            Camera fallbackCamera = fallbackCameraTransform.GetComponent<Camera>();
            Assert.That(fallbackCamera, Is.Not.Null);
            Assert.That(fallbackCamera.enabled, Is.False);

            Scene titleScene = SceneManager.GetActiveScene();
            AudioSource titleBgmAudioSource = FindRootComponentByName<AudioSource>(titleScene, "BgmAudioSource");
            UIDocument titleWindowStackDocument = FindRootComponentByName<UIDocument>(titleScene, "WindowStack");
            Assert.That(titleBgmAudioSource, Is.Not.Null);
            Assert.That(titleBgmAudioSource.isPlaying, Is.True);
            Assert.That(titleWindowStackDocument, Is.Not.Null);

            VisualElement titleWindowStackRoot = titleWindowStackDocument.rootVisualElement;
            Assert.That(titleWindowStackRoot.Q<VisualElement>("menu-window-root"), Is.Null);
            Assert.That(titleWindowStackRoot.Q<VisualElement>("window-stack-dim").resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
        }

        private static IEnumerator WaitForLabelText(Label label, string expectedText)
        {
            float deadline = Time.realtimeSinceStartup + LocalizationTimeoutSeconds;
            while (true)
            {
                if (label.text == expectedText)
                {
                    yield break;
                }

                if (Time.realtimeSinceStartup >= deadline)
                {
                    break;
                }

                yield return null;
            }

            Assert.Fail($"Timed out waiting for label '{label.name}' text '{expectedText}'. Actual: '{label.text}'.");
        }

        private static IEnumerator BootToTitle(System.Action<TitleView, TransitionCoverView> onLoaded)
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
            onLoaded(titleView, transitionCover);
        }

        private static IEnumerator WaitUntilNoFeatureScenesLoaded(float timeoutSeconds = 5f)
        {
            float unloadDeadline = Time.realtimeSinceStartup + timeoutSeconds;
            while ((IsSceneLoaded("Title") || IsSceneLoaded("Home")) && Time.realtimeSinceStartup < unloadDeadline)
            {
                yield return null;
            }
        }

        private static bool IsSceneLoaded(string sceneName)
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded && scene.name == sceneName)
                {
                    return true;
                }
            }

            return false;
        }

        private static IEnumerator DestroyActiveStarter()
        {
            Starter starter = Object.FindAnyObjectByType<Starter>();
            if (starter != null)
            {
                Object.Destroy(starter.gameObject);
            }

            yield return null;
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

        private static void SendToggleClick(Toggle toggle)
        {
            Vector2 center = toggle.worldBound.center;
            VisualElement target = toggle.panel.Pick(center);
            Assert.That(target, Is.Not.Null);
            SendPointerClick(target, center);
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
