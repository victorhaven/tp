using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace UnityWorld.UI
{
    public sealed class WindowStack
    {
        private const string StackRootElementName = "window-stack-root";
        private const string DimBackdropName = "window-stack-dim";
        private const string HasWindowsClassName = "window-stack--has-windows";
        private const string EntryClassName = "window-stack-entry";

        private readonly VisualElement _documentRoot;
        private readonly VisualElement _stackRoot;
        private readonly VisualElement _dimBackdrop;
        private readonly List<WindowEntry> _entries = new List<WindowEntry>();

        public int OpenWindowCount => _entries.Count;
        public bool IsDimBackdropActive => _documentRoot.ClassListContains(HasWindowsClassName);

        public WindowStack(VisualElement documentRoot)
        {
            _documentRoot = documentRoot ?? throw new ArgumentNullException(nameof(documentRoot));
            _stackRoot = _documentRoot.Q<VisualElement>(StackRootElementName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{StackRootElementName}'.");
            _dimBackdrop = _stackRoot.Q<VisualElement>(DimBackdropName)
                ?? throw new InvalidOperationException($"Missing required UXML element '{DimBackdropName}'.");
            UpdateDimBackdrop();
        }

        public void Push(VisualElement windowElement, Action onClosed)
        {
            if (windowElement == null)
            {
                throw new ArgumentNullException(nameof(windowElement));
            }

            if (onClosed == null)
            {
                throw new ArgumentNullException(nameof(onClosed));
            }

            if (FindEntryIndex(windowElement) >= 0)
            {
                throw new InvalidOperationException("The specified window element is already open in WindowStack.");
            }

            PickingMode previousPickingMode = windowElement.pickingMode;
            windowElement.AddToClassList(EntryClassName);
            windowElement.pickingMode = PickingMode.Ignore;
            _stackRoot.Add(windowElement);
            _entries.Add(new WindowEntry(windowElement, previousPickingMode, onClosed));
            UpdateDimBackdrop();

            FocusController focusController = _stackRoot.panel?.focusController;
            if (focusController != null && focusController.focusedElement != null)
            {
                focusController.focusedElement.Blur();
            }
        }

        public bool Close(VisualElement windowElement)
        {
            if (windowElement == null)
            {
                throw new ArgumentNullException(nameof(windowElement));
            }

            int index = FindEntryIndex(windowElement);
            if (index < 0)
            {
                return false;
            }

            WindowEntry entry = _entries[index];
            _entries.RemoveAt(index);
            DetachEntry(entry);
            return true;
        }

        public void CloseAll()
        {
            while (_entries.Count > 0)
            {
                int topIndex = _entries.Count - 1;
                WindowEntry entry = _entries[topIndex];
                _entries.RemoveAt(topIndex);
                DetachEntry(entry);
            }
        }

        private void DetachEntry(WindowEntry entry)
        {
            entry.WindowElement.RemoveFromHierarchy();
            entry.WindowElement.RemoveFromClassList(EntryClassName);
            entry.WindowElement.pickingMode = entry.PreviousPickingMode;
            UpdateDimBackdrop();
            entry.OnClosed();
        }

        private int FindEntryIndex(VisualElement windowElement)
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                if (_entries[i].WindowElement == windowElement)
                {
                    return i;
                }
            }

            return -1;
        }

        private void UpdateDimBackdrop()
        {
            if (_entries.Count == 0)
            {
                _documentRoot.RemoveFromClassList(HasWindowsClassName);
                return;
            }

            _dimBackdrop.PlaceBehind(_entries[_entries.Count - 1].WindowElement);
            _documentRoot.AddToClassList(HasWindowsClassName);
        }

        private readonly struct WindowEntry
        {
            public VisualElement WindowElement { get; }
            public PickingMode PreviousPickingMode { get; }
            public Action OnClosed { get; }

            public WindowEntry(VisualElement windowElement, PickingMode previousPickingMode, Action onClosed)
            {
                WindowElement = windowElement;
                PreviousPickingMode = previousPickingMode;
                OnClosed = onClosed;
            }
        }
    }
}
