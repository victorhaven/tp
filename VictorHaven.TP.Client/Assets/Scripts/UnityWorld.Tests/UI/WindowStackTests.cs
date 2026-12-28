using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.UIElements;
using UnityWorld.UI;

namespace UnityWorld.Tests.UI
{
    public sealed class WindowStackTests
    {
        private const string WindowStackUxmlPath = "Assets/UI/WindowStack/WindowStack.uxml";

        [Test]
        public void Constructor_NullRoot_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new WindowStack(null));
        }

        [Test]
        public void Constructor_MissingContainer_ThrowsInvalidOperationException()
        {
            var root = new VisualElement();

            Assert.Throws<InvalidOperationException>(() => new WindowStack(root));
        }

        [Test]
        public void Constructor_MissingDimBackdrop_ThrowsInvalidOperationException()
        {
            var root = new VisualElement();
            var container = new VisualElement { name = "window-stack-root" };
            root.Add(container);

            Assert.Throws<InvalidOperationException>(() => new WindowStack(root));
        }

        [Test]
        public void InitialState_HasNoOpenWindowsAndInactiveDimBackdrop()
        {
            VisualElement root = InstantiateWindowStackRoot();
            var windowStack = new WindowStack(root);

            Assert.That(windowStack.OpenWindowCount, Is.EqualTo(0));
            Assert.That(windowStack.IsDimBackdropActive, Is.False);
            Assert.That(root.ClassListContains("window-stack--has-windows"), Is.False);
        }

        [Test]
        public void Push_NullArgumentsOrDuplicateWindow_Throws()
        {
            VisualElement root = InstantiateWindowStackRoot();
            var windowStack = new WindowStack(root);
            var window = new VisualElement();

            Assert.Throws<ArgumentNullException>(() => windowStack.Push(null, () => { }));
            Assert.Throws<ArgumentNullException>(() => windowStack.Push(window, null));

            windowStack.Push(window, () => { });

            Assert.Throws<InvalidOperationException>(() => windowStack.Push(window, () => { }));
        }

        [Test]
        public void Push_FirstWindow_ActivatesDimBackdropBehindWindowAndConfiguresEntry()
        {
            VisualElement root = InstantiateWindowStackRoot();
            VisualElement container = root.Q<VisualElement>("window-stack-root");
            VisualElement dimBackdrop = container.Q<VisualElement>("window-stack-dim");
            var windowStack = new WindowStack(root);
            var window = new VisualElement();

            windowStack.Push(window, () => { });

            Assert.That(windowStack.OpenWindowCount, Is.EqualTo(1));
            Assert.That(windowStack.IsDimBackdropActive, Is.True);
            Assert.That(window.ClassListContains("window-stack-entry"), Is.True);
            Assert.That(window.pickingMode, Is.EqualTo(PickingMode.Ignore));
            Assert.That(container.IndexOf(dimBackdrop), Is.EqualTo(0));
            Assert.That(container.IndexOf(window), Is.EqualTo(1));
        }

        [Test]
        public void Push_SecondWindow_MovesDimBackdropImmediatelyBehindTopWindow()
        {
            VisualElement root = InstantiateWindowStackRoot();
            VisualElement container = root.Q<VisualElement>("window-stack-root");
            VisualElement dimBackdrop = container.Q<VisualElement>("window-stack-dim");
            var windowStack = new WindowStack(root);
            var firstWindow = new VisualElement();
            var secondWindow = new VisualElement();

            windowStack.Push(firstWindow, () => { });
            windowStack.Push(secondWindow, () => { });

            Assert.That(windowStack.OpenWindowCount, Is.EqualTo(2));
            Assert.That(windowStack.IsDimBackdropActive, Is.True);
            Assert.That(container.IndexOf(firstWindow), Is.EqualTo(0));
            Assert.That(container.IndexOf(dimBackdrop), Is.EqualTo(1));
            Assert.That(container.IndexOf(secondWindow), Is.EqualTo(2));
        }

        [Test]
        public void Close_TopWindowWhenAnotherRemains_KeepsDimActiveBehindRemainingTop()
        {
            VisualElement root = InstantiateWindowStackRoot();
            VisualElement container = root.Q<VisualElement>("window-stack-root");
            VisualElement dimBackdrop = container.Q<VisualElement>("window-stack-dim");
            var windowStack = new WindowStack(root);
            var firstWindow = new VisualElement();
            var secondWindow = new VisualElement();
            int firstClosedCount = 0;
            int secondClosedCount = 0;

            windowStack.Push(firstWindow, () => firstClosedCount++);
            windowStack.Push(secondWindow, () => secondClosedCount++);

            bool closed = windowStack.Close(secondWindow);

            Assert.That(closed, Is.True);
            Assert.That(windowStack.OpenWindowCount, Is.EqualTo(1));
            Assert.That(windowStack.IsDimBackdropActive, Is.True);
            Assert.That(firstClosedCount, Is.EqualTo(0));
            Assert.That(secondClosedCount, Is.EqualTo(1));
            Assert.That(secondWindow.parent, Is.Null);
            Assert.That(container.IndexOf(dimBackdrop), Is.EqualTo(0));
            Assert.That(container.IndexOf(firstWindow), Is.EqualTo(1));
        }

        [Test]
        public void Close_NonTopWindowWhenTopRemains_KeepsDimActiveBehindTopWindow()
        {
            VisualElement root = InstantiateWindowStackRoot();
            VisualElement container = root.Q<VisualElement>("window-stack-root");
            VisualElement dimBackdrop = container.Q<VisualElement>("window-stack-dim");
            var windowStack = new WindowStack(root);
            var firstWindow = new VisualElement();
            var secondWindow = new VisualElement();
            int firstClosedCount = 0;
            int secondClosedCount = 0;

            windowStack.Push(firstWindow, () => firstClosedCount++);
            windowStack.Push(secondWindow, () => secondClosedCount++);

            bool closed = windowStack.Close(firstWindow);

            Assert.That(closed, Is.True);
            Assert.That(windowStack.OpenWindowCount, Is.EqualTo(1));
            Assert.That(windowStack.IsDimBackdropActive, Is.True);
            Assert.That(firstClosedCount, Is.EqualTo(1));
            Assert.That(secondClosedCount, Is.EqualTo(0));
            Assert.That(firstWindow.parent, Is.Null);
            Assert.That(container.IndexOf(dimBackdrop), Is.EqualTo(0));
            Assert.That(container.IndexOf(secondWindow), Is.EqualTo(1));
        }

        [Test]
        public void Close_LastWindow_DeactivatesDimBackdropAndRemovesWindow()
        {
            VisualElement root = InstantiateWindowStackRoot();
            var windowStack = new WindowStack(root);
            var window = new VisualElement { pickingMode = PickingMode.Position };
            int closedCount = 0;

            windowStack.Push(window, () => closedCount++);

            bool closed = windowStack.Close(window);
            bool closedAgain = windowStack.Close(window);

            Assert.That(closed, Is.True);
            Assert.That(closedAgain, Is.False);
            Assert.That(windowStack.OpenWindowCount, Is.EqualTo(0));
            Assert.That(windowStack.IsDimBackdropActive, Is.False);
            Assert.That(window.parent, Is.Null);
            Assert.That(window.ClassListContains("window-stack-entry"), Is.False);
            Assert.That(window.pickingMode, Is.EqualTo(PickingMode.Position));
            Assert.That(closedCount, Is.EqualTo(1));
        }

        [Test]
        public void Close_NullOrUnknownWindow_HandlesExpectedContracts()
        {
            VisualElement root = InstantiateWindowStackRoot();
            var windowStack = new WindowStack(root);
            var unknownWindow = new VisualElement();

            Assert.Throws<ArgumentNullException>(() => windowStack.Close(null));
            Assert.That(windowStack.Close(unknownWindow), Is.False);
        }

        [Test]
        public void CloseAll_ClosesWindowsInLifoOrderAndDeactivatesDimBackdrop()
        {
            VisualElement root = InstantiateWindowStackRoot();
            var windowStack = new WindowStack(root);
            var firstWindow = new VisualElement();
            var secondWindow = new VisualElement();
            var closedOrder = new List<string>();

            windowStack.Push(firstWindow, () => closedOrder.Add("first"));
            windowStack.Push(secondWindow, () => closedOrder.Add("second"));

            windowStack.CloseAll();

            Assert.That(closedOrder, Is.EqualTo(new[] { "second", "first" }));
            Assert.That(windowStack.OpenWindowCount, Is.EqualTo(0));
            Assert.That(windowStack.IsDimBackdropActive, Is.False);
            Assert.That(firstWindow.parent, Is.Null);
            Assert.That(secondWindow.parent, Is.Null);
        }

        private static VisualElement InstantiateWindowStackRoot()
        {
            VisualTreeAsset uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(WindowStackUxmlPath);
            Assert.That(uxml, Is.Not.Null);
            return uxml.Instantiate();
        }
    }
}
