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
        public IEnumerator BootScene_TransitionsToTitleScreenWithTransparentStartButtonAndVersion()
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
            Label versionLabel = root.Q<Label>("version-label");

            Assert.That(startButton, Is.Not.Null);
            Assert.That(versionLabel, Is.Not.Null);
            Assert.That(versionLabel.text, Is.EqualTo($"v{Application.version}"));
            Assert.That(versionLabel.resolvedStyle.display, Is.Not.EqualTo(DisplayStyle.None));
            Assert.That(versionLabel.resolvedStyle.visibility, Is.EqualTo(Visibility.Visible));

            Assert.That(startButton.text, Is.Empty);
            Assert.That(startButton.resolvedStyle.backgroundColor.a, Is.EqualTo(0f).Within(0.001f));
            Assert.That(startButton.layout.width, Is.EqualTo(root.layout.width).Within(1f));
            Assert.That(startButton.layout.height, Is.EqualTo(root.layout.height).Within(1f));

            int startClickCount = 0;
            void OnStartButtonClicked()
            {
                startClickCount++;
            }

            titleView.StartButtonClicked += OnStartButtonClicked;
            try
            {
                using (NavigationSubmitEvent submitEvent = NavigationSubmitEvent.GetPooled())
                {
                    submitEvent.target = startButton;
                    startButton.SendEvent(submitEvent);
                }

                yield return null;

                Assert.That(startClickCount, Is.EqualTo(1));
                Assert.That(versionLabel.text, Is.EqualTo($"v{Application.version}"));
            }
            finally
            {
                titleView.StartButtonClicked -= OnStartButtonClicked;
            }
        }
    }
}
