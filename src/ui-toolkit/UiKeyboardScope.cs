// File:     src/ui-toolkit/UiKeyboardScope.cs
// Created:  2026-11-30
// Modified: 2026-12-21
// Author:   —
// Spec:     UI / Client Framework #38 §7.2, UI Toolkit presentation design T1
// Purpose:  Track keyboard modality and recover a screen's focus when its focused stop disappears.

using System;

using UnityEngine.UIElements;

namespace TacticalDirector.UiToolkit
{
    /// <summary>Owns focus cues and recovery within a single UI Toolkit screen.</summary>
    public sealed class UiKeyboardScope : IDisposable
    {
        private readonly VisualElement _root;
        private readonly IVisualElementScheduledItem _recovery;
        private readonly IVisualElementScheduledItem _removeIndicator;
        private readonly VisualElement _ringHost = new() { pickingMode = PickingMode.Ignore };
        private VisualElement _panelRoot;
        private VisualElement _lastFocused;
        private VisualElement _indicatorTarget;
        private bool _isKeyboard;

        /// <summary>Observes input and uses a reading stop as the screen's focus recovery target.</summary>
        public UiKeyboardScope(VisualElement root, VisualElement recoveryTarget)
        {
            _root = root;
            _ringHost.style.position = Position.Absolute;
            var ring = new VisualElement { pickingMode = PickingMode.Ignore };
            ring.AddToClassList("ui-focus-ring");
            _ringHost.Add(ring);
            _removeIndicator = _root.schedule.Execute(_ringHost.RemoveFromHierarchy);
            _removeIndicator.Pause();
            RecoveryTarget = recoveryTarget;
            _root.RegisterCallback<AttachToPanelEvent>(OnAttach);
            _root.RegisterCallback<DetachFromPanelEvent>(OnDetach);
            _root.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            _root.RegisterCallback<FocusInEvent>(OnFocusIn);
            _root.RegisterCallback<FocusOutEvent>(OnFocusOut);

            // Display, visibility and enabled changes do not share a notification.
            // Check only while a screen control owns focus.
            _recovery = _root.schedule.Execute(RecoverFocus).Every(0);
            _recovery.Pause();
            ObservePanel(_root.panel?.visualTree);
        }

        /// <summary>Releases callbacks and removes any visible indicator.</summary>
        public void Dispose()
        {
            _recovery.Pause();
            _removeIndicator.Pause();
            _indicatorTarget?.UnregisterCallback<GeometryChangedEvent>(OnIndicatorGeometryChanged);
            _indicatorTarget = null;
            _ringHost.RemoveFromHierarchy();
            ObservePanel(null);
            _root.UnregisterCallback<AttachToPanelEvent>(OnAttach);
            _root.UnregisterCallback<DetachFromPanelEvent>(OnDetach);
            _root.UnregisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            _root.UnregisterCallback<FocusInEvent>(OnFocusIn);
            _root.UnregisterCallback<FocusOutEvent>(OnFocusOut);
        }

        internal VisualElement RecoveryTarget { get; set; }

        internal static bool CanFocus(VisualElement element, VisualElement scope)
        {
            if (element == null || scope.panel == null || element.panel != scope.panel ||
                !element.canGrabFocus ||
                (element != scope && !scope.Contains(element)))
                return false;

            for (VisualElement current = element; current != null; current = current.hierarchy.parent)
            {
                if (!current.visible || current.resolvedStyle.display == DisplayStyle.None ||
                    current.style.display.value == DisplayStyle.None)
                    return false;
            }

            return true;
        }

        private void OnAttach(AttachToPanelEvent evt) => ObservePanel(evt.destinationPanel.visualTree);

        private void OnDetach(DetachFromPanelEvent evt)
        {
            ObservePanel(null);
            TrackFocus(null);
        }

        private void ObservePanel(VisualElement panelRoot)
        {
            _panelRoot?.UnregisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);
            _panelRoot?.UnregisterCallback<NavigationMoveEvent>(OnNavigationMove, TrickleDown.TrickleDown);
            _panelRoot = panelRoot;
            _panelRoot?.RegisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);
            _panelRoot?.RegisterCallback<NavigationMoveEvent>(OnNavigationMove, TrickleDown.TrickleDown);
        }

        private void OnKeyDown(KeyDownEvent evt) => OnKeyboardInput(evt);

        private void OnNavigationMove(NavigationMoveEvent evt) => OnKeyboardInput(evt);

        private void OnKeyboardInput(EventBase evt)
        {
            // The first Tab targets the panel itself when no element has focus.
            if (evt.target is VisualElement target && (target == _panelRoot || target == _root || _root.Contains(target)))
                SetKeyboard(true);
        }

        private void OnPointerDown(PointerDownEvent evt) => SetKeyboard(false);

        private void SetKeyboard(bool value)
        {
            if (_isKeyboard == value)
                return;

            _isKeyboard = value;
            TrackFocus(_root.focusController?.focusedElement as VisualElement);
        }

        private void OnFocusIn(FocusInEvent evt) => TrackFocus(evt.target as VisualElement);

        private void OnFocusOut(FocusOutEvent evt)
        {
            SetIndicator(null);
            if (evt.relatedTarget is VisualElement next && next != _root && !_root.Contains(next))
                TrackFocus(null);
        }

        private void TrackFocus(VisualElement focus)
        {
            _lastFocused = CanFocus(focus, _root) ? focus : null;
            SetIndicator(_isKeyboard ? _lastFocused : null);
            if (_lastFocused == null)
                _recovery.Pause();
            else
                _recovery.Resume();
        }

        private void RecoverFocus()
        {
            var current = _root.focusController?.focusedElement as VisualElement;
            if (!CanFocus(_lastFocused, _root))
            {
                if (current != null && current != _lastFocused)
                {
                    TrackFocus(current);
                    return;
                }

                TrackFocus(null);
                if (CanFocus(RecoveryTarget, _root))
                    RecoveryTarget.Focus();
                return;
            }

            // Losing focus to another panel or window is intentional when the old stop is still usable.
            if (!ReferenceEquals(current, _lastFocused))
                TrackFocus(current);
            else if (_indicatorTarget != null && _ringHost.hierarchy.parent != IndicatorParent)
                AttachIndicator();
        }

        private void SetIndicator(VisualElement focus)
        {
            if (_indicatorTarget == focus)
                return;

            _indicatorTarget?.UnregisterCallback<GeometryChangedEvent>(OnIndicatorGeometryChanged);
            _indicatorTarget = focus;
            if (focus == null)
            {
                // Disabling a subtree can blur its focused control during Unity's child traversal.
                _ringHost.style.display = DisplayStyle.None;
                _removeIndicator.ExecuteLater(0);
                return;
            }

            // Focus acquisition still reparents synchronously. Move focus outside hierarchy traversals.
            _removeIndicator.Pause();
            _ringHost.RemoveFromHierarchy();
            focus.RegisterCallback<GeometryChangedEvent>(OnIndicatorGeometryChanged);
            AttachIndicator();
        }

        private VisualElement IndicatorParent => _indicatorTarget == _root ? _root : _indicatorTarget.hierarchy.parent;

        private void AttachIndicator()
        {
            // Share the target's scroll and clipping hierarchy, leaving its text measurement untouched.
            VisualElement parent = IndicatorParent;
            if (parent != null)
                parent.hierarchy.Add(_ringHost);
            PositionIndicator();
        }

        private void OnIndicatorGeometryChanged(GeometryChangedEvent evt) => PositionIndicator();

        private void PositionIndicator()
        {
            VisualElement parent = _ringHost.hierarchy.parent;
            if (parent == null || _indicatorTarget == null)
                return;

            var bounds = _indicatorTarget.layout;
            bool hasLayout = bounds.width > 0f && bounds.height > 0f;
            _ringHost.style.display = hasLayout ? DisplayStyle.Flex : DisplayStyle.None;
            if (!hasLayout)
                return;

            if (_indicatorTarget == _root)
                bounds.position = default;
            _ringHost.style.left = bounds.x - parent.resolvedStyle.borderLeftWidth;
            _ringHost.style.top = bounds.y - parent.resolvedStyle.borderTopWidth;
            _ringHost.style.width = bounds.width;
            _ringHost.style.height = bounds.height;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                   |
// | 1.0     | 2026-11-30 | —      | Initial keyboard scope and focus recovery.              |
// | 1.1     | 2026-11-30 | —      | Render an independent keyboard focus outline.           |
// | 1.2     | 2026-12-20 | —      | Keep the focus outline outside measured text controls.  |
// | 1.3     | 2026-12-21 | —      | Defer outline removal after focus loss.                 |
#endregion
