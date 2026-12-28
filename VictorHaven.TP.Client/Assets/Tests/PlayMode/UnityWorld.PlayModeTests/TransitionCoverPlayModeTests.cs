using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using UnityWorld.Bootstrap;

namespace UnityWorld.PlayModeTests
{
    public sealed class TransitionCoverPlayModeTests
    {
        private const float LoadTimeoutSeconds = 10f;
        private const float AnimationWaitSeconds = 0.25f;

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;
            Starter starter = Object.FindAnyObjectByType<Starter>();
            if (starter != null)
            {
                Object.Destroy(starter.gameObject);
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator TransitionCover_AnimatesBottomRightLoadingIndicatorUsingUnscaledTime()
        {
            SceneManager.LoadScene("Boot", LoadSceneMode.Single);

            float deadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            TransitionCoverView transitionCover = null;

            while (Time.realtimeSinceStartup < deadline)
            {
                transitionCover = Object.FindAnyObjectByType<TransitionCoverView>();
                if (SceneManager.GetActiveScene().name == "Title"
                    && transitionCover != null
                    && !transitionCover.IsVisible)
                {
                    break;
                }

                yield return null;
            }

            Assert.That(transitionCover, Is.Not.Null);
            Assert.That(transitionCover.IsVisible, Is.False);

            UIDocument uiDocument = transitionCover.GetComponent<UIDocument>();
            Assert.That(uiDocument, Is.Not.Null);

            VisualElement root = uiDocument.rootVisualElement;
            VisualElement loadingIndicator = root.Q<VisualElement>("loading-indicator");
            Label errorLabel = root.Q<Label>("error-label");
            Assert.That(loadingIndicator, Is.Not.Null);
            Assert.That(errorLabel, Is.Not.Null);

            transitionCover.Show();
            yield return null;
            yield return null;

            Assert.That(loadingIndicator.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
            Assert.That(loadingIndicator.resolvedStyle.visibility, Is.EqualTo(Visibility.Visible));
            Assert.That(errorLabel.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
            Assert.That(loadingIndicator.layout.width, Is.EqualTo(104f).Within(1f));
            Assert.That(loadingIndicator.layout.height, Is.EqualTo(105f).Within(1f));

            Rect rootBounds = root.worldBound;
            Rect indicatorBounds = loadingIndicator.worldBound;
            Assert.That(indicatorBounds.xMin, Is.GreaterThan(rootBounds.center.x));
            Assert.That(indicatorBounds.yMin, Is.GreaterThan(rootBounds.center.y));
            Assert.That(indicatorBounds.xMax, Is.LessThanOrEqualTo(rootBounds.xMax + 1f));
            Assert.That(indicatorBounds.yMax, Is.LessThanOrEqualTo(rootBounds.yMax + 1f));

            Sprite initialSprite = loadingIndicator.resolvedStyle.backgroundImage.sprite;
            Assert.That(initialSprite, Is.Not.Null);
            Assert.That(initialSprite.name, Does.StartWith("Loading_01_"));

            Sprite advancedSprite;
            Time.timeScale = 0f;
            try
            {
                float waitUntil = Time.realtimeSinceStartup + AnimationWaitSeconds;
                do
                {
                    yield return null;
                }
                while (Time.realtimeSinceStartup < waitUntil);

                advancedSprite = loadingIndicator.resolvedStyle.backgroundImage.sprite;
            }
            finally
            {
                Time.timeScale = 1f;
            }

            Assert.That(advancedSprite, Is.Not.Null);
            Assert.That(advancedSprite.name, Is.Not.EqualTo(initialSprite.name));

            transitionCover.ShowError("Test error");
            yield return null;

            Assert.That(transitionCover.IsVisible, Is.True);
            Assert.That(errorLabel.text, Is.EqualTo("Test error"));
            Assert.That(errorLabel.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
            Assert.That(loadingIndicator.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));

            transitionCover.Hide();
            yield return null;

            Assert.That(transitionCover.IsVisible, Is.False);
            Assert.That(root.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
        }
    }
}
