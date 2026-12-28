using NUnit.Framework;
using UnityEngine;
using UnityWorld.UI;

namespace UnityWorld.Tests.UI
{
    public sealed class SafeAreaContainerTests
    {
        [TestCase(0f, 0f, 1080f, 1920f, 1080f, 1920f, 1080f, 1920f, 0f, 0f, 0f, 0f)]
        [TestCase(0f, 68f, 1080f, 1752f, 1080f, 1920f, 1080f, 1920f, 100f, 0f, 68f, 0f)]
        [TestCase(0f, 100f, 1080f, 1700f, 1080f, 1920f, 540f, 960f, 60f, 0f, 50f, 0f)]
        [TestCase(40f, 0f, 1000f, 1920f, 1080f, 1920f, 1080f, 1920f, 0f, 40f, 0f, 40f)]
        [TestCase(0f, 0f, 1080f, 1920f, 0f, 1920f, 1080f, 1920f, 0f, 0f, 0f, 0f)]
        [TestCase(0f, 0f, 1080f, 1920f, 1080f, 0f, 1080f, 1920f, 0f, 0f, 0f, 0f)]
        [TestCase(0f, 0f, 1080f, 1920f, 1080f, 1920f, 0f, 1920f, 0f, 0f, 0f, 0f)]
        [TestCase(0f, 0f, 1080f, 1920f, 1080f, 1920f, 1080f, 0f, 0f, 0f, 0f, 0f)]
        [TestCase(0f, 0f, 1080f, 1920f, float.NaN, 1920f, 1080f, 1920f, 0f, 0f, 0f, 0f)]
        [TestCase(0f, 0f, 1080f, 1920f, 1080f, 1920f, float.NaN, 1920f, 0f, 0f, 0f, 0f)]
        [TestCase(0f, 0f, 1080f, 1920f, 1080f, 1920f, 1080f, float.NaN, 0f, 0f, 0f, 0f)]
        public void ComputeInsets_ReturnsExpectedProportionalInsets(
            float safeX,
            float safeY,
            float safeWidth,
            float safeHeight,
            float screenWidth,
            float screenHeight,
            float panelWidth,
            float panelHeight,
            float expectedTop,
            float expectedRight,
            float expectedBottom,
            float expectedLeft)
        {
            var safeArea = new Rect(safeX, safeY, safeWidth, safeHeight);

            SafeAreaInsets insets = SafeAreaContainer.ComputeInsets(
                safeArea,
                screenWidth,
                screenHeight,
                panelWidth,
                panelHeight);

            Assert.That(insets.Top, Is.EqualTo(expectedTop).Within(0.001f));
            Assert.That(insets.Right, Is.EqualTo(expectedRight).Within(0.001f));
            Assert.That(insets.Bottom, Is.EqualTo(expectedBottom).Within(0.001f));
            Assert.That(insets.Left, Is.EqualTo(expectedLeft).Within(0.001f));
        }
    }
}
