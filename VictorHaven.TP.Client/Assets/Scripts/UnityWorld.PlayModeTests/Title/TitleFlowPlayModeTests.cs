using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using UnityWorld.Bootstrap;
using UnityWorld.Home;
using UnityWorld.Language;
using UnityWorld.Settings;
using UnityWorld.Title;

namespace UnityWorld.PlayModeTests.Title
{
    public sealed class TitleFlowPlayModeTests
    {
        private const float LoadTimeoutSeconds = 10f;
        private const float FontSwitchTimeoutSeconds = 15f;
        private const string EnglishLocaleCode = "en";
        private const string KoreanLocaleCode = "ko";
        private const string EnglishFontAssetName = "NotoSans-Regular SDF";
        private const string KoreanFontAssetName = "NotoSansKR-Regular SDF";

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
        public IEnumerator BootScene_TransitionsToTitleAndHandlesMenuCloseAndTeardown()
        {
            TitleSceneContext context = null;
            yield return BootToTitle(result => context = result);

            UIDocument titleDocument = context.TitleView.GetComponent<UIDocument>();
            Assert.That(titleDocument, Is.Not.Null);

            VisualElement root = titleDocument.rootVisualElement;
            Button startButton = root.Q<Button>("start-button");
            Button menuButton = root.Q<Button>("menu-button");
            Label startPromptLabel = root.Q<Label>("start-prompt-label");
            Label versionLabel = root.Q<Label>("version-label");

            Assert.That(startButton, Is.Not.Null);
            Assert.That(menuButton, Is.Not.Null);
            Assert.That(startPromptLabel, Is.Not.Null);
            Assert.That(versionLabel, Is.Not.Null);
            Assert.That(versionLabel.text, Is.EqualTo($"v{Application.version}"));
            Assert.That(versionLabel.resolvedStyle.visibility, Is.EqualTo(Visibility.Visible));
            Assert.That(menuButton.resolvedStyle.visibility, Is.EqualTo(Visibility.Visible));
            Assert.That(startPromptLabel.resolvedStyle.visibility, Is.EqualTo(Visibility.Visible));
            Assert.That(startPromptLabel.worldBound.yMin, Is.GreaterThan(root.worldBound.center.y));
            Assert.That(startPromptLabel.worldBound.xMin, Is.GreaterThanOrEqualTo(root.worldBound.xMin - 1f));
            Assert.That(startPromptLabel.worldBound.xMax, Is.LessThanOrEqualTo(root.worldBound.xMax + 1f));
            Assert.That(startPromptLabel.worldBound.yMax, Is.LessThanOrEqualTo(root.worldBound.yMax + 1f));
            Assert.That(startPromptLabel.worldBound.Overlaps(versionLabel.worldBound), Is.False);
            Assert.That(root.panel.Pick(menuButton.worldBound.center), Is.SameAs(menuButton));
            Assert.That(root.panel.Pick(startPromptLabel.worldBound.center), Is.SameAs(startButton));
            Assert.That(root.panel.Pick(root.worldBound.center), Is.SameAs(startButton));

            float minOpacity = startPromptLabel.resolvedStyle.opacity;
            float maxOpacity = minOpacity;
            float blinkWaitDeadline = Time.realtimeSinceStartup + 2.5f;
            while (Time.realtimeSinceStartup < blinkWaitDeadline && maxOpacity - minOpacity <= 0.1f)
            {
                yield return null;
                float currentOpacity = startPromptLabel.resolvedStyle.opacity;
                if (currentOpacity < minOpacity)
                {
                    minOpacity = currentOpacity;
                }

                if (currentOpacity > maxOpacity)
                {
                    maxOpacity = currentOpacity;
                }
            }

            Assert.That(
                maxOpacity - minOpacity,
                Is.GreaterThan(0.1f),
                $"Expected start-prompt-label opacity to animate over time (min={minOpacity}, max={maxOpacity}).");

            Assert.That(CountEnabledAudioListeners(), Is.EqualTo(1));

            Assert.That(LocalizationSettings.HasSettings, Is.True);
            Assert.That(LocalizationSettings.InitializationOperation.IsDone, Is.True);
            Assert.That(LocalizationSettings.SelectedLocale, Is.Not.Null);
            Assert.That(
                LocalizationSettings.SelectedLocale.Identifier.Code,
                Is.EqualTo("en").Or.EqualTo("ko"));

            Assert.That(context.BgmAudioSource.isPlaying, Is.True);
            Assert.That(context.SfxAudioSource.isPlaying, Is.False);

            VisualElement windowStackRoot = context.WindowStackDocument.rootVisualElement;
            VisualElement dimBackdrop = windowStackRoot.Q<VisualElement>("window-stack-dim");
            Assert.That(dimBackdrop, Is.Not.Null);
            Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));

            int menuClickCount = 0;
            void OnMenuButtonClicked() => menuClickCount++;

            context.TitleView.MenuButtonClicked += OnMenuButtonClicked;
            try
            {
                SendPointerClick(menuButton, menuButton.worldBound.center);
                yield return null;
                Assert.That(menuClickCount, Is.EqualTo(1));
                Assert.That(context.SfxAudioSource.isPlaying, Is.True);

                VisualElement menuWindowRoot = windowStackRoot.Q<VisualElement>("menu-window-root");
                Assert.That(menuWindowRoot, Is.Not.Null);
                VisualElement languageRow = menuWindowRoot.Q<VisualElement>("language-row");
                VisualElement goToTitleButtonRow = menuWindowRoot.Q<VisualElement>("go-to-title-button-row");
                Assert.That(languageRow, Is.Not.Null);
                Assert.That(goToTitleButtonRow, Is.Not.Null);
                Assert.That(languageRow.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
                Assert.That(goToTitleButtonRow.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
                Button closeButton = menuWindowRoot.Q<Button>("close-button");
                Assert.That(closeButton, Is.Not.Null);
                Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));

                context.SfxAudioSource.Stop();
                yield return null;

                Vector2 outsidePanelPoint = menuButton.worldBound.center;
                Assert.That(windowStackRoot.panel.Pick(outsidePanelPoint), Is.SameAs(dimBackdrop));
                SendPointerClick(dimBackdrop, outsidePanelPoint);
                yield return null;
                Assert.That(context.SfxAudioSource.isPlaying, Is.False);
                Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Not.Null);

                SendPointerClick(menuButton, menuButton.worldBound.center);
                yield return null;
                Assert.That(windowStackRoot.Query<VisualElement>("menu-window-root").ToList().Count, Is.EqualTo(1));

                context.SfxAudioSource.Stop();
                yield return null;

                SendPointerClick(closeButton, closeButton.worldBound.center);
                yield return null;
                Assert.That(context.SfxAudioSource.isPlaying, Is.True);
                Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Null);
                Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));

                SendPointerClick(menuButton, menuButton.worldBound.center);
                yield return null;
                Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Not.Null);
            }
            finally
            {
                context.TitleView.MenuButtonClicked -= OnMenuButtonClicked;
            }

            TitleSceneLoader titleSceneLoader = Object.FindAnyObjectByType<TitleSceneLoader>();
            Assert.That(titleSceneLoader, Is.Not.Null);
            Object.Destroy(titleSceneLoader.gameObject);
            yield return null;

            Assert.That(context.BgmAudioSource.isPlaying, Is.False);
            Assert.That(context.BgmAudioSource.clip, Is.Null);
            Assert.That(windowStackRoot.Q<VisualElement>("menu-window-root"), Is.Null);
            Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
        }

        [UnityTest]
        public IEnumerator TitleStartButton_TransitionsToHomeAndUnloadsTitleResources()
        {
            TitleSceneContext context = null;
            yield return BootToTitle(result => context = result);

            Button startButton = context.TitleView.GetComponent<UIDocument>().rootVisualElement.Q<Button>("start-button");
            TransitionCoverView transitionCover = Object.FindAnyObjectByType<TransitionCoverView>();
            Starter starter = Object.FindAnyObjectByType<Starter>();
            Assert.That(startButton, Is.Not.Null);
            Assert.That(transitionCover, Is.Not.Null);
            Assert.That(starter, Is.Not.Null);
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Title"));
            Assert.That(context.BgmAudioSource.isPlaying, Is.True);

            SendPointerClick(startButton, startButton.worldBound.center);
            Assert.That(context.SfxAudioSource.isPlaying, Is.False);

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
            Assert.That(IsSceneLoaded("Title"), Is.False);
            Assert.That(Object.FindAnyObjectByType<TitleView>() == null, Is.True);
            Assert.That(Object.FindAnyObjectByType<TitleSceneLoader>() == null, Is.True);
            Assert.That(Object.FindAnyObjectByType<HomeSceneLoader>(), Is.Not.Null);
            Assert.That(SceneManager.sceneCount, Is.EqualTo(2));
            Assert.That(CountEnabledAudioListeners(), Is.EqualTo(1));
            Assert.That(Camera.main, Is.Not.Null);
            Assert.That(Camera.main.enabled, Is.True);

            Transform fallbackCameraTransform = starter.transform.Find("BootFallbackCamera");
            Assert.That(fallbackCameraTransform, Is.Not.Null);
            Camera fallbackCamera = fallbackCameraTransform.GetComponent<Camera>();
            Assert.That(fallbackCamera, Is.Not.Null);
            Assert.That(fallbackCamera.enabled, Is.False);
        }

        [UnityTest]
        public IEnumerator MenuAudioToggles_ControlLivePlaybackAndPersistAcrossRestart()
        {
            TitleSceneContext firstLaunch = null;
            yield return BootToTitle(result => firstLaunch = result);

            Button firstMenuButton = firstLaunch.TitleView.GetComponent<UIDocument>().rootVisualElement.Q<Button>("menu-button");
            Assert.That(firstLaunch.BgmAudioSource.isPlaying, Is.True);

            SendPointerClick(firstMenuButton, firstMenuButton.worldBound.center);
            yield return null;

            VisualElement firstWindowStackRoot = firstLaunch.WindowStackDocument.rootVisualElement;
            Toggle firstBgmToggle = firstWindowStackRoot.Q<Toggle>("bgm-toggle");
            Toggle firstSfxToggle = firstWindowStackRoot.Q<Toggle>("sfx-toggle");
            Button firstCloseButton = firstWindowStackRoot.Q<Button>("close-button");
            Assert.That(firstBgmToggle.value, Is.True);
            Assert.That(firstSfxToggle.value, Is.True);

            firstLaunch.SfxAudioSource.Stop();
            yield return null;

            SendToggleClick(firstBgmToggle);
            yield return null;
            Assert.That(firstBgmToggle.value, Is.False);
            Assert.That(firstLaunch.BgmAudioSource.isPlaying, Is.False);
            Assert.That(firstLaunch.SfxAudioSource.isPlaying, Is.True);

            firstLaunch.SfxAudioSource.Stop();
            yield return null;

            SendToggleClick(firstSfxToggle);
            yield return null;
            Assert.That(firstSfxToggle.value, Is.False);
            Assert.That(firstLaunch.SfxAudioSource.isPlaying, Is.False);

            SendPointerClick(firstCloseButton, firstCloseButton.worldBound.center);
            yield return null;
            Assert.That(firstLaunch.SfxAudioSource.isPlaying, Is.False);

            yield return DestroyActiveStarter();

            TitleSceneContext secondLaunch = null;
            yield return BootToTitle(result => secondLaunch = result);

            Assert.That(secondLaunch.BgmAudioSource.isPlaying, Is.False);

            Button secondMenuButton = secondLaunch.TitleView.GetComponent<UIDocument>().rootVisualElement.Q<Button>("menu-button");
            SendPointerClick(secondMenuButton, secondMenuButton.worldBound.center);
            yield return null;
            Assert.That(secondLaunch.SfxAudioSource.isPlaying, Is.False);

            VisualElement secondWindowStackRoot = secondLaunch.WindowStackDocument.rootVisualElement;
            Toggle secondBgmToggle = secondWindowStackRoot.Q<Toggle>("bgm-toggle");
            Toggle secondSfxToggle = secondWindowStackRoot.Q<Toggle>("sfx-toggle");
            Assert.That(secondBgmToggle.value, Is.False);
            Assert.That(secondSfxToggle.value, Is.False);

            SendToggleClick(secondSfxToggle);
            yield return null;
            Assert.That(secondSfxToggle.value, Is.True);
            Assert.That(secondLaunch.SfxAudioSource.isPlaying, Is.True);

            SendToggleClick(secondBgmToggle);
            yield return null;
            Assert.That(secondBgmToggle.value, Is.True);
            Assert.That(secondLaunch.BgmAudioSource.isPlaying, Is.True);

            yield return DestroyActiveStarter();

            TitleSceneContext thirdLaunch = null;
            yield return BootToTitle(result => thirdLaunch = result);

            Assert.That(thirdLaunch.BgmAudioSource.isPlaying, Is.True);

            Button thirdMenuButton = thirdLaunch.TitleView.GetComponent<UIDocument>().rootVisualElement.Q<Button>("menu-button");
            SendPointerClick(thirdMenuButton, thirdMenuButton.worldBound.center);
            yield return null;
            Assert.That(thirdLaunch.SfxAudioSource.isPlaying, Is.True);

            VisualElement thirdWindowStackRoot = thirdLaunch.WindowStackDocument.rootVisualElement;
            Assert.That(thirdWindowStackRoot.Q<Toggle>("bgm-toggle").value, Is.True);
            Assert.That(thirdWindowStackRoot.Q<Toggle>("sfx-toggle").value, Is.True);
        }

        [UnityTest]
        public IEnumerator MenuLanguageButton_OpensLanguageWindowAboveDimBlockingBehindWindowAndCloses()
        {
            TitleSceneContext context = null;
            yield return BootToTitle(result => context = result);

            Button menuButton = context.TitleView.GetComponent<UIDocument>().rootVisualElement.Q<Button>("menu-button");
            VisualElement windowStackRoot = context.WindowStackDocument.rootVisualElement;
            VisualElement windowStackContainer = windowStackRoot.Q<VisualElement>("window-stack-root");
            VisualElement dimBackdrop = windowStackContainer.Q<VisualElement>("window-stack-dim");

            SendPointerClick(menuButton, menuButton.worldBound.center);
            yield return null;

            VisualElement menuWindowRoot = windowStackContainer.Q<VisualElement>("menu-window-root");
            Assert.That(menuWindowRoot, Is.Not.Null);
            VisualElement menuWindowEntry = menuWindowRoot.parent;
            Button menuLanguageButton = menuWindowRoot.Q<Button>("language-button");
            Button menuCloseButton = menuWindowRoot.Q<Button>("close-button");
            Toggle bgmToggle = menuWindowRoot.Q<Toggle>("bgm-toggle");
            Assert.That(menuLanguageButton, Is.Not.Null);
            Assert.That(menuCloseButton, Is.Not.Null);
            Assert.That(bgmToggle, Is.Not.Null);
            Assert.That(windowStackContainer.IndexOf(dimBackdrop), Is.EqualTo(0));
            Assert.That(windowStackContainer.IndexOf(menuWindowEntry), Is.EqualTo(1));

            context.SfxAudioSource.Stop();
            yield return null;

            SendPointerClick(menuLanguageButton, menuLanguageButton.worldBound.center);
            yield return null;

            Assert.That(context.SfxAudioSource.isPlaying, Is.True);
            VisualElement languageWindowRoot = windowStackContainer.Q<VisualElement>("language-window-root");
            Assert.That(languageWindowRoot, Is.Not.Null);
            VisualElement languageWindowEntry = languageWindowRoot.parent;
            Assert.That(windowStackContainer.Q<VisualElement>("menu-window-root"), Is.SameAs(menuWindowRoot));
            Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
            Assert.That(windowStackContainer.IndexOf(menuWindowEntry), Is.EqualTo(0));
            Assert.That(windowStackContainer.IndexOf(dimBackdrop), Is.EqualTo(1));
            Assert.That(windowStackContainer.IndexOf(languageWindowEntry), Is.EqualTo(2));

            context.SfxAudioSource.Stop();
            yield return null;

            Vector2 menuCloseCenter = menuCloseButton.worldBound.center;
            Assert.That(windowStackRoot.panel.Pick(menuCloseCenter), Is.SameAs(dimBackdrop));
            SendPointerClick(dimBackdrop, menuCloseCenter);
            yield return null;
            Assert.That(context.SfxAudioSource.isPlaying, Is.False);
            Assert.That(windowStackContainer.Q<VisualElement>("menu-window-root"), Is.Not.Null);
            Assert.That(windowStackContainer.Q<VisualElement>("language-window-root"), Is.Not.Null);

            Vector2 bgmToggleCenter = bgmToggle.worldBound.center;
            VisualElement bgmPickedTarget = windowStackRoot.panel.Pick(bgmToggleCenter);
            Assert.That(bgmPickedTarget, Is.Not.Null);
            Assert.That(menuWindowRoot.Contains(bgmPickedTarget), Is.False);
            SendPointerClick(bgmPickedTarget, bgmToggleCenter);
            yield return null;
            Assert.That(bgmToggle.value, Is.True);
            Assert.That(context.BgmAudioSource.isPlaying, Is.True);

            Button englishButton = languageWindowRoot.Q<Button>("language-english-button");
            Button koreanButton = languageWindowRoot.Q<Button>("language-korean-button");
            Button languageCloseButton = languageWindowRoot.Q<Button>("close-button");
            Assert.That(englishButton, Is.Not.Null);
            Assert.That(koreanButton, Is.Not.Null);
            Assert.That(languageCloseButton, Is.Not.Null);

            SendPointerClick(koreanButton, koreanButton.worldBound.center);
            yield return null;
            Assert.That(windowStackContainer.Q<VisualElement>("language-window-root"), Is.Not.Null);
            Assert.That(koreanButton.ClassListContains("language-option-button--selected"), Is.True);
            Assert.That(englishButton.ClassListContains("language-option-button--selected"), Is.False);

            SendPointerClick(englishButton, englishButton.worldBound.center);
            yield return null;
            Assert.That(windowStackContainer.Q<VisualElement>("language-window-root"), Is.Not.Null);
            Assert.That(englishButton.ClassListContains("language-option-button--selected"), Is.True);
            Assert.That(koreanButton.ClassListContains("language-option-button--selected"), Is.False);

            context.SfxAudioSource.Stop();
            yield return null;

            SendPointerClick(languageCloseButton, languageCloseButton.worldBound.center);
            yield return null;
            Assert.That(context.SfxAudioSource.isPlaying, Is.True);
            Assert.That(windowStackContainer.Q<VisualElement>("language-window-root"), Is.Null);
            Assert.That(windowStackContainer.Q<VisualElement>("menu-window-root"), Is.SameAs(menuWindowRoot));
            Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
            Assert.That(windowStackContainer.IndexOf(dimBackdrop), Is.EqualTo(0));
            Assert.That(windowStackContainer.IndexOf(menuWindowEntry), Is.EqualTo(1));

            context.SfxAudioSource.Stop();
            yield return null;

            SendPointerClick(menuCloseButton, menuCloseButton.worldBound.center);
            yield return null;
            Assert.That(context.SfxAudioSource.isPlaying, Is.True);
            Assert.That(windowStackContainer.Q<VisualElement>("menu-window-root"), Is.Null);
            Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));

            SendPointerClick(menuButton, menuButton.worldBound.center);
            yield return null;
            menuWindowRoot = windowStackContainer.Q<VisualElement>("menu-window-root");
            Assert.That(menuWindowRoot, Is.Not.Null);
            SendPointerClick(menuWindowRoot.Q<Button>("language-button"), menuWindowRoot.Q<Button>("language-button").worldBound.center);
            yield return null;
            Assert.That(windowStackContainer.Q<VisualElement>("language-window-root"), Is.Not.Null);

            TitleSceneLoader titleSceneLoader = Object.FindAnyObjectByType<TitleSceneLoader>();
            Assert.That(titleSceneLoader, Is.Not.Null);
            Object.Destroy(titleSceneLoader.gameObject);
            yield return null;

            Assert.That(windowStackContainer.Q<VisualElement>("language-window-root"), Is.Null);
            Assert.That(windowStackContainer.Q<VisualElement>("menu-window-root"), Is.Null);
            Assert.That(dimBackdrop.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
        }

        [UnityTest]
        public IEnumerator LanguageWindowSelection_UpdatesCheckmarkSwitchesLocaleAndPersistsAcrossRestart()
        {
            TitleSceneContext firstLaunch = null;
            yield return BootToTitle(result => firstLaunch = result);

            Locale expectedStartupLocale = LocalizationLanguageSwitcher.EvaluateStartupLocale(
                LocalizationSettings.StartupLocaleSelectors,
                LocalizationSettings.AvailableLocales);
            Assert.That(expectedStartupLocale, Is.Not.Null);
            Assert.That(LocalizationSettings.SelectedLocale.Identifier.Code, Is.EqualTo(expectedStartupLocale.Identifier.Code));

            VisualElement firstWindowStack = firstLaunch.WindowStackDocument.rootVisualElement;
            Label firstMenuLanguageLabel = null;
            Button firstEnglishButton = null;
            Button firstKoreanButton = null;
            yield return OpenMenuAndLanguageWindow(
                firstLaunch,
                label => firstMenuLanguageLabel = label,
                en => firstEnglishButton = en,
                ko => firstKoreanButton = ko);

            Label firstStartPromptLabel = firstLaunch.TitleView.GetComponent<UIDocument>().rootVisualElement.Q<Label>("start-prompt-label");
            Assert.That(firstStartPromptLabel, Is.Not.Null);
            yield return WaitForLocalizedUiTexts(firstWindowStack, expectedStartupLocale.Identifier.Code == KoreanLocaleCode);
            yield return WaitForLabelText(firstStartPromptLabel, expectedStartupLocale.Identifier.Code == KoreanLocaleCode ? "터치하여 시작" : "Touch to Start");
            Assert.That(
                firstEnglishButton.ClassListContains("language-option-button--selected"),
                Is.EqualTo(expectedStartupLocale.Identifier.Code == EnglishLocaleCode));
            Assert.That(
                firstKoreanButton.ClassListContains("language-option-button--selected"),
                Is.EqualTo(expectedStartupLocale.Identifier.Code == KoreanLocaleCode));

            SendPointerClick(firstKoreanButton, firstKoreanButton.worldBound.center);
            yield return null;
            Assert.That(firstWindowStack.Q<VisualElement>("language-window-root"), Is.Not.Null);
            Assert.That(LocalizationSettings.SelectedLocale.Identifier.Code, Is.EqualTo(KoreanLocaleCode));
            Assert.That(firstKoreanButton.ClassListContains("language-option-button--selected"), Is.True);
            Assert.That(firstEnglishButton.ClassListContains("language-option-button--selected"), Is.False);
            yield return WaitForLocalizedUiTexts(firstWindowStack, isKorean: true);
            yield return WaitForLabelText(firstStartPromptLabel, "터치하여 시작");
            yield return WaitForFontAsset(new[] { firstMenuLanguageLabel, firstStartPromptLabel }, KoreanFontAssetName);

            yield return DestroyActiveStarter();

            TitleSceneContext secondLaunch = null;
            yield return BootToTitle(result => secondLaunch = result);
            Assert.That(LocalizationSettings.SelectedLocale.Identifier.Code, Is.EqualTo(KoreanLocaleCode));

            VisualElement secondWindowStack = secondLaunch.WindowStackDocument.rootVisualElement;
            Label secondStartPromptLabel = secondLaunch.TitleView.GetComponent<UIDocument>().rootVisualElement.Q<Label>("start-prompt-label");
            Assert.That(secondStartPromptLabel, Is.Not.Null);
            Label secondMenuLanguageLabel = null;
            Button secondEnglishButton = null;
            Button secondKoreanButton = null;
            yield return OpenMenuAndLanguageWindow(
                secondLaunch,
                label => secondMenuLanguageLabel = label,
                en => secondEnglishButton = en,
                ko => secondKoreanButton = ko);
            yield return WaitForLocalizedUiTexts(secondWindowStack, isKorean: true);
            yield return WaitForLabelText(secondStartPromptLabel, "터치하여 시작");
            yield return WaitForFontAsset(new[] { secondMenuLanguageLabel, secondStartPromptLabel }, KoreanFontAssetName);
            Assert.That(secondKoreanButton.ClassListContains("language-option-button--selected"), Is.True);
            Assert.That(secondEnglishButton.ClassListContains("language-option-button--selected"), Is.False);

            SendPointerClick(secondEnglishButton, secondEnglishButton.worldBound.center);
            yield return null;
            Assert.That(LocalizationSettings.SelectedLocale.Identifier.Code, Is.EqualTo(EnglishLocaleCode));
            Assert.That(secondEnglishButton.ClassListContains("language-option-button--selected"), Is.True);
            Assert.That(secondKoreanButton.ClassListContains("language-option-button--selected"), Is.False);
            yield return WaitForLocalizedUiTexts(secondWindowStack, isKorean: false);
            yield return WaitForLabelText(secondStartPromptLabel, "Touch to Start");
            yield return WaitForFontAsset(new[] { secondMenuLanguageLabel, secondStartPromptLabel }, EnglishFontAssetName);

            yield return DestroyActiveStarter();

            TitleSceneContext thirdLaunch = null;
            yield return BootToTitle(result => thirdLaunch = result);
            Assert.That(LocalizationSettings.SelectedLocale.Identifier.Code, Is.EqualTo(EnglishLocaleCode));

            VisualElement thirdWindowStack = thirdLaunch.WindowStackDocument.rootVisualElement;
            Label thirdStartPromptLabel = thirdLaunch.TitleView.GetComponent<UIDocument>().rootVisualElement.Q<Label>("start-prompt-label");
            Assert.That(thirdStartPromptLabel, Is.Not.Null);
            Label thirdMenuLanguageLabel = null;
            Button thirdEnglishButton = null;
            Button thirdKoreanButton = null;
            yield return OpenMenuAndLanguageWindow(
                thirdLaunch,
                label => thirdMenuLanguageLabel = label,
                en => thirdEnglishButton = en,
                ko => thirdKoreanButton = ko);
            yield return WaitForLocalizedUiTexts(thirdWindowStack, isKorean: false);
            yield return WaitForLabelText(thirdStartPromptLabel, "Touch to Start");
            yield return WaitForFontAsset(new[] { thirdMenuLanguageLabel, thirdStartPromptLabel }, EnglishFontAssetName);
            Assert.That(thirdEnglishButton.ClassListContains("language-option-button--selected"), Is.True);
            Assert.That(thirdKoreanButton.ClassListContains("language-option-button--selected"), Is.False);
        }

        [UnityTest]
        public IEnumerator LocalizedFontAsset_SwitchesBetweenEnglishAndKoreanFontsAtRuntime()
        {
            TitleSceneContext context = null;
            yield return BootToTitle(result => context = result);

            Locale originalLocale = LocalizationSettings.SelectedLocale;
            Locale englishLocale = LocalizationSettings.AvailableLocales.GetLocale(new LocaleIdentifier(EnglishLocaleCode));
            Locale koreanLocale = LocalizationSettings.AvailableLocales.GetLocale(new LocaleIdentifier(KoreanLocaleCode));
            Assert.That(englishLocale, Is.Not.Null);
            Assert.That(koreanLocale, Is.Not.Null);

            try
            {
                Button menuButton = context.TitleView.GetComponent<UIDocument>().rootVisualElement.Q<Button>("menu-button");
                SendPointerClick(menuButton, menuButton.worldBound.center);
                yield return null;

                VisualElement windowStackRoot = context.WindowStackDocument.rootVisualElement;
                Button menuLanguageButton = windowStackRoot.Q<Button>("language-button");
                Assert.That(menuLanguageButton, Is.Not.Null);
                SendPointerClick(menuLanguageButton, menuLanguageButton.worldBound.center);
                yield return null;

                Label startPromptLabel = context.TitleView.GetComponent<UIDocument>().rootVisualElement.Q<Label>("start-prompt-label");
                Label versionLabel = context.TitleView.GetComponent<UIDocument>().rootVisualElement.Q<Label>("version-label");
                Label menuTitleLabel = windowStackRoot.Q<Label>("menu-window-title-label");
                Label languageTitleLabel = windowStackRoot.Q<Label>("language-window-title-label");
                TransitionCoverView transitionCover = Object.FindAnyObjectByType<TransitionCoverView>();
                Assert.That(transitionCover, Is.Not.Null);
                Label errorLabel = transitionCover.GetComponent<UIDocument>().rootVisualElement.Q<Label>("error-label");

                Label[] targets = { startPromptLabel, versionLabel, menuTitleLabel, languageTitleLabel, errorLabel };
                for (int i = 0; i < targets.Length; i++)
                {
                    Assert.That(targets[i], Is.Not.Null);
                }

                LocalizationSettings.SelectedLocale = englishLocale;
                yield return WaitForFontAsset(targets, EnglishFontAssetName);

                LocalizationSettings.SelectedLocale = koreanLocale;
                yield return WaitForFontAsset(targets, KoreanFontAssetName);
                yield return WaitForLabelText(languageTitleLabel, "언어");
                Assert.That(languageTitleLabel.resolvedStyle.unityFontDefinition.fontAsset.name, Is.EqualTo(KoreanFontAssetName));

                // Exercise rapid consecutive-frame locale toggling to ensure zero invalid-handle exceptions.
                LocalizationSettings.SelectedLocale = englishLocale;
                yield return null;
                LocalizationSettings.SelectedLocale = koreanLocale;
                yield return null;
                LocalizationSettings.SelectedLocale = englishLocale;
                yield return null;
                LocalizationSettings.SelectedLocale = koreanLocale;
                yield return null;
                LocalizationSettings.SelectedLocale = englishLocale;
                yield return WaitForFontAsset(targets, EnglishFontAssetName);
                yield return WaitForLabelText(languageTitleLabel, "Language");
            }
            finally
            {
                if (originalLocale != null)
                {
                    LocalizationSettings.SelectedLocale = originalLocale;
                }
            }
        }

        private static IEnumerator OpenMenuAndLanguageWindow(
            TitleSceneContext context,
            System.Action<Label> onMenuLanguageLabel,
            System.Action<Button> onEnglishButton,
            System.Action<Button> onKoreanButton)
        {
            Button menuButton = context.TitleView.GetComponent<UIDocument>().rootVisualElement.Q<Button>("menu-button");
            Assert.That(menuButton, Is.Not.Null);
            SendPointerClick(menuButton, menuButton.worldBound.center);
            yield return null;

            VisualElement windowStackRoot = context.WindowStackDocument.rootVisualElement;
            Button menuLanguageButton = windowStackRoot.Q<Button>("language-button");
            Label menuLanguageLabel = windowStackRoot.Q<Label>("language-button-label");
            Assert.That(menuLanguageButton, Is.Not.Null);
            Assert.That(menuLanguageLabel, Is.Not.Null);
            SendPointerClick(menuLanguageButton, menuLanguageButton.worldBound.center);
            yield return null;

            Button englishButton = windowStackRoot.Q<Button>("language-english-button");
            Button koreanButton = windowStackRoot.Q<Button>("language-korean-button");
            Assert.That(englishButton, Is.Not.Null);
            Assert.That(koreanButton, Is.Not.Null);

            onMenuLanguageLabel(menuLanguageLabel);
            onEnglishButton(englishButton);
            onKoreanButton(koreanButton);
        }

        private static IEnumerator WaitForLocalizedUiTexts(VisualElement windowStackRoot, bool isKorean)
        {
            var expected = new (string LabelName, string Text)[]
            {
                ("menu-window-title-label", isKorean ? "메뉴" : "Menu"),
                ("bgm-label", isKorean ? "배경음" : "BGM"),
                ("bgm-toggle-on-label", isKorean ? "켜짐" : "ON"),
                ("bgm-toggle-off-label", isKorean ? "꺼짐" : "OFF"),
                ("sfx-label", isKorean ? "효과음" : "SFX"),
                ("sfx-toggle-on-label", isKorean ? "켜짐" : "ON"),
                ("sfx-toggle-off-label", isKorean ? "꺼짐" : "OFF"),
                ("language-label", isKorean ? "언어" : "Language"),
                ("language-button-label", isKorean ? "한국어" : "English"),
                ("language-window-title-label", isKorean ? "언어" : "Language")
            };

            for (int i = 0; i < expected.Length; i++)
            {
                Label label = windowStackRoot.Q<Label>(expected[i].LabelName);
                Assert.That(label, Is.Not.Null, $"Missing label '{expected[i].LabelName}'.");
                yield return WaitForLabelText(label, expected[i].Text);
            }
        }

        private static IEnumerator WaitForLabelText(Label label, string expectedText)
        {
            float deadline = Time.realtimeSinceStartup + FontSwitchTimeoutSeconds;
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

        private static IEnumerator WaitForFontAsset(Label[] labels, string expectedFontAssetName)
        {
            float deadline = Time.realtimeSinceStartup + FontSwitchTimeoutSeconds;
            while (true)
            {
                bool allMatched = true;
                for (int i = 0; i < labels.Length; i++)
                {
                    var fontAsset = labels[i].resolvedStyle.unityFontDefinition.fontAsset;
                    if (fontAsset == null || fontAsset.name != expectedFontAssetName)
                    {
                        allMatched = false;
                        break;
                    }
                }

                if (allMatched)
                {
                    yield break;
                }

                if (Time.realtimeSinceStartup >= deadline)
                {
                    break;
                }

                yield return null;
            }

            string[] actualNames = new string[labels.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                var fontAsset = labels[i].resolvedStyle.unityFontDefinition.fontAsset;
                actualNames[i] = $"{labels[i].name}={(fontAsset != null ? fontAsset.name : "<null>")}";
            }

            Assert.Fail($"Timed out waiting for font '{expectedFontAssetName}'. Actual: {string.Join(", ", actualNames)}");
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

        private static IEnumerator BootToTitle(System.Action<TitleSceneContext> onLoaded)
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

            Scene titleScene = SceneManager.GetActiveScene();
            AudioSource bgmAudioSource = FindRootComponentByName<AudioSource>(titleScene, "BgmAudioSource");
            AudioSource sfxAudioSource = FindRootComponentByName<AudioSource>(titleScene, "SfxAudioSource");
            UIDocument windowStackDocument = FindRootComponentByName<UIDocument>(titleScene, "WindowStack");
            Assert.That(bgmAudioSource, Is.Not.Null);
            Assert.That(sfxAudioSource, Is.Not.Null);
            Assert.That(windowStackDocument, Is.Not.Null);

            onLoaded(new TitleSceneContext(titleView, bgmAudioSource, sfxAudioSource, windowStackDocument));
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

        private sealed class TitleSceneContext
        {
            public TitleView TitleView { get; }
            public AudioSource BgmAudioSource { get; }
            public AudioSource SfxAudioSource { get; }
            public UIDocument WindowStackDocument { get; }

            public TitleSceneContext(
                TitleView titleView,
                AudioSource bgmAudioSource,
                AudioSource sfxAudioSource,
                UIDocument windowStackDocument)
            {
                TitleView = titleView;
                BgmAudioSource = bgmAudioSource;
                SfxAudioSource = sfxAudioSource;
                WindowStackDocument = windowStackDocument;
            }
        }
    }
}
