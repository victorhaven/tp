#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Core.Settings;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using UnityWorld.Bootstrap;
using UnityWorld.Language;
using UnityWorld.Logging;
using UnityWorld.Resources;
using UnityWorld.Scenes;
using UnityWorld.Settings;
using UnityWorld.Title;

namespace UnityWorld.PlayModeTests.Scenes
{
    public sealed class SceneTransitionerPlayModeTests
    {
        private const string TitleScenePath = "Assets/Addressables/Scenes/Title.unity";
        private const string BlindCoverUxmlPath = "Assets/UI/Boot/BlindCover.uxml";
        private const string BlindCoverPanelSettingsPath = "Assets/UI/Boot/BlindCoverPanelSettings.asset";
        private const string TestAppVersion = "0.1.0";

        private string _gameSettingsPath;
        private bool _hadExistingGameSettings;
        private byte[] _existingGameSettingsBytes;
        private GameObject _transitionCoverObject;
        private GameObject _fallbackCameraObject;
        private LocalizationLanguageSwitcher _languageSwitcher;
        private SceneTransitioner _sceneTransitioner;
        private string _activeProbeObjectName;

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
            _sceneTransitioner?.Dispose();
            _sceneTransitioner = null;

            yield return WaitUntilNoFeatureScenesLoaded();

            _languageSwitcher?.Dispose();
            _languageSwitcher = null;

            if (!string.IsNullOrEmpty(_activeProbeObjectName))
            {
                GameObject leftoverProbe = GameObject.Find(_activeProbeObjectName);
                if (leftoverProbe != null)
                {
                    UnityEngine.Object.Destroy(leftoverProbe);
                }

                _activeProbeObjectName = null;
            }

            if (_transitionCoverObject != null)
            {
                UnityEngine.Object.Destroy(_transitionCoverObject);
                _transitionCoverObject = null;
            }

            if (_fallbackCameraObject != null)
            {
                UnityEngine.Object.Destroy(_fallbackCameraObject);
                _fallbackCameraObject = null;
            }

            yield return null;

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
        public IEnumerator TransitionToAsync_UnloadsOutgoingSceneAndFlushesResourcesBeforeLoadingNextScene()
        {
            yield return WaitUntilNoFeatureScenesLoaded();
            Scene hostScene = SceneManager.GetActiveScene();
            Assert.That(
                CountLoadedScenes(),
                Is.EqualTo(1),
                $"Expected 1 loaded host scene before test start; scenes were [{GetLoadedSceneNames()}].");

            SessionContext sessionContext = null;
            TransitionCoverView transitionCover = null;
            Camera fallbackCamera = null;
            AssetReferenceScene titleScene = CreateTitleSceneReference();

            yield return RunAwaitable(async () =>
            {
                (sessionContext, transitionCover, fallbackCamera) = await SetUpTransitionFixtureAsync(hostScene);
            });

            yield return RunAwaitable(() =>
                _sceneTransitioner.TransitionToAsync(titleScene, sessionContext, CancellationToken.None));

            Scene outgoingScene = SceneManager.GetActiveScene();
            Assert.That(outgoingScene.name, Is.EqualTo("Title"));
            Assert.That(fallbackCamera.enabled, Is.False);
            Assert.That(transitionCover.IsVisible, Is.False);

            TitleView outgoingTitleView = UnityEngine.Object.FindAnyObjectByType<TitleView>();
            TitleSceneLoader outgoingTitleSceneLoader = UnityEngine.Object.FindAnyObjectByType<TitleSceneLoader>();
            AudioSource outgoingBgmSource = FindRootComponentByName<AudioSource>(outgoingScene, "BgmAudioSource");
            UIDocument outgoingWindowStackDocument = FindRootComponentByName<UIDocument>(outgoingScene, "WindowStack");
            Assert.That(outgoingTitleView, Is.Not.Null);
            Assert.That(outgoingTitleSceneLoader, Is.Not.Null);
            Assert.That(outgoingBgmSource, Is.Not.Null);
            Assert.That(outgoingWindowStackDocument, Is.Not.Null);
            Assert.That(outgoingBgmSource.isPlaying, Is.True);

            Button menuButton = outgoingTitleView.GetComponent<UIDocument>().rootVisualElement.Q<Button>("menu-button");
            Assert.That(menuButton, Is.Not.Null);
            SendPointerClick(menuButton, menuButton.worldBound.center);
            yield return null;

            VisualElement outgoingWindowStackRoot = outgoingWindowStackDocument.rootVisualElement;
            Assert.That(outgoingWindowStackRoot.Q<VisualElement>("menu-window-root"), Is.Not.Null);

            string probeTextureName = AttachProbeTexture(outgoingScene, out _activeProbeObjectName);

            bool unloadedBeforeNextLoad = false;
            bool sceneUnloadedFired = false;
            bool incomingSceneLoaded = false;
            Scene activeSceneOnUnload = default;
            bool outgoingSceneLoadedOnUnload = true;
            int loadedSceneCountOnUnload = -1;
            int sceneCountOnIncomingLoad = -1;
            string sceneNamesOnUnload = string.Empty;
            bool coverVisibleOnUnload = false;
            bool fallbackEnabledOnUnload = false;
            bool bgmStoppedOnUnload = false;
            bool menuClosedOnUnload = false;
            bool probePresentOnIncomingLoad = true;

            void OnSceneUnloaded(Scene unloadedScene)
            {
                if (unloadedScene != outgoingScene)
                {
                    return;
                }

                sceneUnloadedFired = true;
                unloadedBeforeNextLoad = !incomingSceneLoaded;
                outgoingSceneLoadedOnUnload = unloadedScene.isLoaded;
                activeSceneOnUnload = SceneManager.GetActiveScene();
                loadedSceneCountOnUnload = CountLoadedScenes();
                sceneNamesOnUnload = GetLoadedSceneNames();
                coverVisibleOnUnload = transitionCover.IsVisible;
                fallbackEnabledOnUnload = fallbackCamera.enabled;
                bgmStoppedOnUnload = outgoingBgmSource == null || !outgoingBgmSource.isPlaying;
                menuClosedOnUnload = outgoingWindowStackRoot.Q<VisualElement>("menu-window-root") == null;
            }

            void OnSceneLoaded(Scene loadedScene, LoadSceneMode mode)
            {
                if (loadedScene.name != "Title")
                {
                    return;
                }

                incomingSceneLoaded = true;
                sceneCountOnIncomingLoad = SceneManager.sceneCount;
                probePresentOnIncomingLoad = IsTextureLoaded(probeTextureName);
            }

            SceneManager.sceneUnloaded += OnSceneUnloaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            try
            {
                yield return RunAwaitable(() =>
                    _sceneTransitioner.TransitionToAsync(titleScene, sessionContext, CancellationToken.None));
            }
            finally
            {
                SceneManager.sceneUnloaded -= OnSceneUnloaded;
                SceneManager.sceneLoaded -= OnSceneLoaded;
            }

            Assert.That(sceneUnloadedFired, Is.True);
            Assert.That(incomingSceneLoaded, Is.True);
            Assert.That(unloadedBeforeNextLoad, Is.True);
            Assert.That(outgoingSceneLoadedOnUnload, Is.False);
            Assert.That(activeSceneOnUnload, Is.EqualTo(hostScene));
            Assert.That(
                loadedSceneCountOnUnload,
                Is.EqualTo(1),
                $"Expected 1 loaded scene on unload; scenes were [{sceneNamesOnUnload}].");
            Assert.That(sceneCountOnIncomingLoad, Is.EqualTo(2));
            Assert.That(coverVisibleOnUnload, Is.True);
            Assert.That(fallbackEnabledOnUnload, Is.True);
            Assert.That(bgmStoppedOnUnload, Is.True);
            Assert.That(menuClosedOnUnload, Is.True);
            Assert.That(probePresentOnIncomingLoad, Is.False);
            _activeProbeObjectName = null;

            Assert.That(outgoingTitleView == null, Is.True);
            Assert.That(outgoingTitleSceneLoader == null, Is.True);

            Scene incomingScene = SceneManager.GetActiveScene();
            Assert.That(incomingScene.name, Is.EqualTo("Title"));
            Assert.That(SceneManager.sceneCount, Is.EqualTo(2));
            Assert.That(fallbackCamera.enabled, Is.False);
            Assert.That(transitionCover.IsVisible, Is.False);
            Assert.That(CountEnabledAudioListeners(), Is.EqualTo(1));

            AudioSource incomingBgmSource = FindRootComponentByName<AudioSource>(incomingScene, "BgmAudioSource");
            UIDocument incomingWindowStackDocument = FindRootComponentByName<UIDocument>(incomingScene, "WindowStack");
            Assert.That(incomingBgmSource, Is.Not.Null);
            Assert.That(incomingWindowStackDocument, Is.Not.Null);
            Assert.That(incomingBgmSource.isPlaying, Is.True);
            Assert.That(incomingWindowStackDocument.rootVisualElement.Q<VisualElement>("menu-window-root"), Is.Null);

            sessionContext.GameSettings.SetBgmEnabled(false);
            Assert.That(incomingBgmSource.isPlaying, Is.False);
            sessionContext.GameSettings.SetBgmEnabled(true);
            Assert.That(incomingBgmSource.isPlaying, Is.True);
        }

        [UnityTest]
        public IEnumerator Dispose_DisposesActiveSceneLoaderAndRejectsSubsequentTransitions()
        {
            yield return WaitUntilNoFeatureScenesLoaded();
            Scene hostScene = SceneManager.GetActiveScene();
            Assert.That(
                CountLoadedScenes(),
                Is.EqualTo(1),
                $"Expected 1 loaded host scene before test start; scenes were [{GetLoadedSceneNames()}].");

            SessionContext sessionContext = null;
            AssetReferenceScene titleScene = CreateTitleSceneReference();

            yield return RunAwaitable(async () =>
            {
                (sessionContext, _, _) = await SetUpTransitionFixtureAsync(hostScene);
            });

            yield return RunAwaitable(() =>
                _sceneTransitioner.TransitionToAsync(titleScene, sessionContext, CancellationToken.None));

            Scene titleSceneInstance = SceneManager.GetActiveScene();
            AudioSource bgmSource = FindRootComponentByName<AudioSource>(titleSceneInstance, "BgmAudioSource");
            Assert.That(bgmSource, Is.Not.Null);
            Assert.That(bgmSource.isPlaying, Is.True);

            _sceneTransitioner.Dispose();

            Assert.That(bgmSource.isPlaying, Is.False);
            Assert.That(bgmSource.clip, Is.Null);

            Exception thrown = null;
            yield return RunAwaitable(async () =>
            {
                try
                {
                    await _sceneTransitioner.TransitionToAsync(titleScene, sessionContext, CancellationToken.None);
                }
                catch (Exception exception)
                {
                    thrown = exception;
                }
            });

            Assert.That(thrown, Is.InstanceOf<ObjectDisposedException>());
        }

        private async Awaitable<(SessionContext, TransitionCoverView, Camera)> SetUpTransitionFixtureAsync(Scene hostScene)
        {
            AsyncOperationHandle<IResourceLocator> initHandle = Addressables.InitializeAsync(autoReleaseHandle: false);
            try
            {
                await initHandle.Task;
                if (initHandle.Status != AsyncOperationStatus.Succeeded)
                {
                    throw new InvalidOperationException("Failed to initialize Addressables.", initHandle.OperationException);
                }
            }
            finally
            {
                if (initHandle.IsValid())
                {
                    Addressables.Release(initHandle);
                }
            }

            var logger = new UnityLogger();
            var repository = new JsonGameSettingsRepository(_gameSettingsPath, logger);
            GameSettings gameSettings = GameSettings.Load(repository);
            _languageSwitcher = new LocalizationLanguageSwitcher(logger);
            await _languageSwitcher.InitializeAsync(gameSettings.LanguageCode, CancellationToken.None);

            TransitionCoverView transitionCover = CreateTransitionCover();
            Camera fallbackCamera = CreateFallbackCamera();
            var fatalErrorReporter = new FatalErrorReporter(logger, transitionCover);
            _sceneTransitioner = new SceneTransitioner(transitionCover, fallbackCamera, hostScene);

            var sessionContext = new SessionContext(
                TestAppVersion,
                gameSettings,
                _languageSwitcher,
                _sceneTransitioner,
                fatalErrorReporter,
                CancellationToken.None);
            return (sessionContext, transitionCover, fallbackCamera);
        }

        private TransitionCoverView CreateTransitionCover()
        {
            var panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(BlindCoverPanelSettingsPath);
            var visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(BlindCoverUxmlPath);
            Assert.That(panelSettings, Is.Not.Null);
            Assert.That(visualTreeAsset, Is.Not.Null);

            _transitionCoverObject = new GameObject("TestTransitionCover");
            UIDocument uiDocument = _transitionCoverObject.AddComponent<UIDocument>();
            uiDocument.panelSettings = panelSettings;
            uiDocument.visualTreeAsset = visualTreeAsset;

            TransitionCoverView transitionCover = _transitionCoverObject.AddComponent<TransitionCoverView>();
            var serializedObject = new SerializedObject(transitionCover);
            serializedObject.FindProperty("_uiDocument").objectReferenceValue = uiDocument;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();

            return transitionCover;
        }

        private Camera CreateFallbackCamera()
        {
            _fallbackCameraObject = new GameObject("TestFallbackCamera");
            Camera camera = _fallbackCameraObject.AddComponent<Camera>();
            camera.enabled = true;
            return camera;
        }

        private static AssetReferenceScene CreateTitleSceneReference()
        {
            string guid = AssetDatabase.AssetPathToGUID(TitleScenePath);
            Assert.That(guid, Is.Not.Empty);
            return new AssetReferenceScene(guid);
        }

        private static string AttachProbeTexture(Scene targetScene, out string probeObjectName)
        {
            string suffix = Guid.NewGuid().ToString("N");
            string textureName = $"TransitionUnloadProbeTexture_{suffix}";
            probeObjectName = $"TransitionUnloadProbeObject_{suffix}";

            var probeObject = new GameObject(probeObjectName);
            SceneManager.MoveGameObjectToScene(probeObject, targetScene);
            TextureProbeHolder holder = probeObject.AddComponent<TextureProbeHolder>();
            holder.ProbeTexture = new Texture2D(4, 4)
            {
                name = textureName
            };

            return textureName;
        }

        private static bool IsTextureLoaded(string textureName)
        {
            Texture2D[] textures = UnityEngine.Resources.FindObjectsOfTypeAll<Texture2D>();
            for (int i = 0; i < textures.Length; i++)
            {
                if (string.Equals(textures[i].name, textureName, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static IEnumerator RunAwaitable(Func<Awaitable> action)
        {
            float deadline = Time.realtimeSinceStartup + 30f;
            Task task = InvokeAsync(action);
            while (!task.IsCompleted)
            {
                if (Time.realtimeSinceStartup >= deadline)
                {
                    Assert.Fail("Timed out waiting for async transition operation.");
                }

                yield return null;
            }

            task.GetAwaiter().GetResult();
        }

        private static async Task InvokeAsync(Func<Awaitable> action)
        {
            await action();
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
                if (scene.isLoaded && string.Equals(scene.name, sceneName, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static int CountLoadedScenes()
        {
            int loadedCount = 0;
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                if (SceneManager.GetSceneAt(i).isLoaded)
                {
                    loadedCount++;
                }
            }

            return loadedCount;
        }

        private static string GetLoadedSceneNames()
        {
            var names = new string[SceneManager.sceneCount];
            for (int i = 0; i < names.Length; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                names[i] = $"{scene.name}(isLoaded={scene.isLoaded})";
            }

            return string.Join(", ", names);
        }

        private static int CountEnabledAudioListeners()
        {
            AudioListener[] audioListeners = UnityEngine.Object.FindObjectsByType<AudioListener>();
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

        private sealed class TextureProbeHolder : MonoBehaviour
        {
            public Texture2D ProbeTexture;
        }
    }
}
#endif
