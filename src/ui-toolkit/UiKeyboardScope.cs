// File:     src/ui-toolkit/UiKeyboardScope.cs
// Created:  2026-11-30
// Modified: 2026-11-30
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
        private VisualElement _panelRoot;
        private VisualElement _lastFocused;
        private readonly VisualElement _focusRing = new() { pickingMode = PickingMode.Ignore };
        private bool _isKeyboard;

        /// <summary>Observes input and uses a reading stop as the screen's focus recovery target.</summary>
        public UiKeyboardScope(VisualElement root, VisualElement recoveryTarget)
        {
            _root = root;
            _focusRing.AddToClassList("ui-focus-ring");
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
            SetIndicator(null);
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
        }

        private void SetIndicator(VisualElement focus)
        {
            if (_focusRing.hierarchy.parent == focus)
                return;

            if (_focusRing.hierarchy.parent != null)
                _focusRing.RemoveFromHierarchy();
            if (focus != null)
                focus.hierarchy.Add(_focusRing);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                   |
// | 1.0     | 2026-11-30 | —      | Initial keyboard scope and focus recovery.              |
// | 1.1     | 2026-11-30 | —      | Render an independent keyboard focus outline.           |
#endregion
