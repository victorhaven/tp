using UnityEngine;
using UnityEngine.UIElements;

namespace UnityWorld.UI
{
    [UxmlElement]
    public sealed partial class SafeAreaContainer : VisualElement
    {
        public SafeAreaContainer()
        {
            RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
            RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
        }

        public static SafeAreaInsets ComputeInsets(
            Rect safeArea,
            float screenWidth,
            float screenHeight,
            float panelWidth,
            float panelHeight)
        {
            if (!(screenWidth > 0f) || !(screenHeight > 0f) || !(panelWidth > 0f) || !(panelHeight > 0f))
            {
                return new SafeAreaInsets(0f, 0f, 0f, 0f);
            }

            float left = Mathf.Max(0f, safeArea.xMin / screenWidth * panelWidth);
            float right = Mathf.Max(0f, (screenWidth - safeArea.xMax) / screenWidth * panelWidth);
            float top = Mathf.Max(0f, (screenHeight - safeArea.yMax) / screenHeight * panelHeight);
            float bottom = Mathf.Max(0f, safeArea.yMin / screenHeight * panelHeight);
            return new SafeAreaInsets(top, right, bottom, left);
        }

        private void OnAttachToPanel(AttachToPanelEvent evt)
        {
            RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            ApplySafeArea();
        }

        private void OnDetachFromPanel(DetachFromPanelEvent evt)
        {
            UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        }

        private void OnGeometryChanged(GeometryChangedEvent evt)
        {
            ApplySafeArea();
        }

        private void ApplySafeArea()
        {
            if (panel == null)
            {
                return;
            }

            Rect panelLayout = panel.visualTree.layout;
            float panelWidth = float.IsNaN(resolvedStyle.width) || resolvedStyle.width <= 0f
                ? panelLayout.width
                : resolvedStyle.width;
            float panelHeight = float.IsNaN(resolvedStyle.height) || resolvedStyle.height <= 0f
                ? panelLayout.height
                : resolvedStyle.height;

            SafeAreaInsets insets = ComputeInsets(
                Screen.safeArea,
                Screen.width,
                Screen.height,
                panelWidth,
                panelHeight);

            style.paddingTop = insets.Top;
            style.paddingRight = insets.Right;
            style.paddingBottom = insets.Bottom;
            style.paddingLeft = insets.Left;
        }
    }
}
