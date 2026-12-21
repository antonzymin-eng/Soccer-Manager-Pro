// File:     src/ui-toolkit/UiDialog.cs
// Created:  2026-11-30
// Modified:  2026-12-01
// Author:   —
// Spec:     UI / Client Framework #38 §7.2, UI Toolkit presentation design T1
// Purpose:  Provide a scrollable modal surface with local focus containment and restoration.

using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UIElements;

namespace TacticalDirector.UiToolkit
{
    /// <summary>A single-screen modal with a keyboard loop and in-place close.</summary>
    public sealed class UiDialog
    {
        private readonly UiKeyboardScope _keyboard;
        private readonly VisualElement _background;
        private readonly VisualElement _overlay;
        private readonly Label _heading;
        private readonly List<VisualElement> _stops = new();
        private VisualElement _opener;
        private VisualElement _previousRecovery;
        private bool _wasBackgroundEnabled;
        private readonly IVisualElementScheduledItem _cancelNavigation;
        private readonly IVisualElementScheduledItem _releaseEscape;
        private bool _waitingForEscapeCancel;

        /// <summary>Creates a dialog alongside the background it will suspend while open.</summary>
        public UiDialog(VisualElement host, VisualElement background, UiKeyboardScope keyboard, string title,
            string closeText)
        {
            _background = background;
            _keyboard = keyboard;
            _overlay = new VisualElement();
            _overlay.AddToClassList("ui-dialog-overlay");
            _overlay.style.display = DisplayStyle.None;

            var dialog = new VisualElement();
            dialog.AddToClassList("ui-card");
            dialog.AddToClassList("ui-dialog");
            _overlay.Add(dialog);

            _heading = UiComponents.Text(title);
            _heading.AddToClassList("ui-heading");
            UiComponents.SetReadingStop(_heading);
            dialog.Add(_heading);

            var scroll = new UiScrollView();
            scroll.AddToClassList("ui-dialog-body");
            dialog.Add(scroll);
            Content = scroll.contentContainer;
            dialog.Add(UiComponents.Action(closeText, Close, isPrimary: true));

            _overlay.RegisterCallback<KeyDownEvent>(RememberEscape, TrickleDown.TrickleDown);
            _overlay.RegisterCallback<KeyDownEvent>(OnKeyDown);
            _overlay.RegisterCallback<NavigationMoveEvent>(OnNavigationMove);
            _overlay.RegisterCallback<PointerDownEvent>(OnBackdropPointerDown, TrickleDown.TrickleDown);
            host.Add(_overlay);

            _cancelNavigation = host.schedule.Execute(Close);
            _cancelNavigation.Pause();
            _releaseEscape = host.schedule.Execute(() => _waitingForEscapeCancel = false);
            _releaseEscape.Pause();
            host.RegisterCallback<NavigationCancelEvent>(OnNavigationCancel, TrickleDown.TrickleDown);
            host.RegisterCallback<KeyUpEvent>(OnKeyUp, TrickleDown.TrickleDown);
        }

        /// <summary>The scrollable body to which callers add dialog copy and controls.</summary>
        public VisualElement Content { get; }

        /// <summary>Whether the dialog currently owns the screen's input.</summary>
        public bool IsOpen { get; private set; }

        /// <summary>Shows the dialog, suspends background input and focuses its heading.</summary>
        public void Open(VisualElement opener)
        {
            if (IsOpen)
                return;

            IsOpen = true;
            _opener = opener;
            _previousRecovery = _keyboard.RecoveryTarget;
            _keyboard.RecoveryTarget = _heading;
            _wasBackgroundEnabled = _background.enabledSelf;
            _background.SetEnabled(false);
            _overlay.style.display = DisplayStyle.Flex;
            // Resolved display and the focus ring are current after the panel updates.
            _overlay.schedule.Execute(() =>
            {
                if (IsOpen)
                    _heading.Focus();
            });
        }

        /// <summary>Hides the dialog and returns focus to its opener, or the screen heading.</summary>
        public void Close()
        {
            if (!IsOpen)
                return;

            _cancelNavigation.Pause();
            IsOpen = false;
            _overlay.style.display = DisplayStyle.None;
            _background.SetEnabled(_wasBackgroundEnabled);
            _keyboard.RecoveryTarget = _previousRecovery;
            VisualElement target = UiKeyboardScope.CanFocus(_opener, _background) ? _opener : _previousRecovery;
            target?.Focus();
            _opener = null;
        }

        private void RememberEscape(KeyDownEvent evt)
        {
            if (evt.keyCode != KeyCode.Escape)
                return;

            // A Cancel that arrived first is already queued. Otherwise reserve the
            // matching Cancel even if Escape restores focus to the background first.
            _releaseEscape.Pause();
            _waitingForEscapeCancel = !_cancelNavigation.isActive;
            _cancelNavigation.Pause();
        }

        private void OnKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode == KeyCode.Escape)
                Close();
            else if (evt.keyCode != KeyCode.Tab)
                return;

            StopFocusEvent(evt);
        }

        private void OnNavigationCancel(NavigationCancelEvent evt)
        {
            if (!IsOpen && !_waitingForEscapeCancel)
                return;

            if (_waitingForEscapeCancel)
                _waitingForEscapeCancel = false;
            else
                // Let the rest of the input dispatch deliver a raw Escape, if any.
                _cancelNavigation.ExecuteLater(0);

            _overlay.focusController?.IgnoreEvent(evt);
            evt.StopImmediatePropagation();
        }

        private void OnKeyUp(KeyUpEvent evt)
        {
            // A quick press can deliver KeyUp before Unity dispatches its Cancel.
            if (evt.keyCode == KeyCode.Escape && _waitingForEscapeCancel)
                _releaseEscape.ExecuteLater(0);
        }

        private void OnNavigationMove(NavigationMoveEvent evt)
        {
            // Runtime sends both KeyDown and NavigationMove for Tab. Move here once.
            switch (evt.direction)
            {
                case NavigationMoveEvent.Direction.Next:
                    MoveFocus(evt.target as VisualElement, 1);
                    break;
                case NavigationMoveEvent.Direction.Previous:
                    MoveFocus(evt.target as VisualElement, -1);
                    break;
                default:
                    // Contain the platform's fallback spatial navigation. Arrow keys
                    // within a choice group are handled by that group's KeyDown callback.
                    break;
            }

            StopFocusEvent(evt);
        }

        private void MoveFocus(VisualElement current, int step)
        {
            _stops.Clear();
            CollectStops(_overlay);
            if (_stops.Count == 0)
                return;

            int index = _stops.IndexOf(current);
            if (index < 0)
                index = step > 0 ? -1 : 0;

            _stops[(index + step + _stops.Count) % _stops.Count].Focus();
        }

        private void CollectStops(VisualElement node)
        {
            if (node.tabIndex >= 0 && UiKeyboardScope.CanFocus(node, _overlay))
                _stops.Add(node);

            foreach (VisualElement child in node.hierarchy.Children())
                CollectStops(child);
        }

        private void OnBackdropPointerDown(PointerDownEvent evt)
        {
            // Clicking the scrim or non-interactive copy should leave modal focus intact.
            for (var element = evt.target as VisualElement; element != null && element != _overlay;
                element = element.hierarchy.parent)
            {
                if (element.focusable)
                    return;
            }

            _overlay.focusController?.IgnoreEvent(evt);
        }

        private void StopFocusEvent(EventBase evt)
        {
            _overlay.focusController?.IgnoreEvent(evt);
            evt.StopPropagation();
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                   |
// | 1.0     | 2026-11-30 | —      | Initial modal focus and scroll surface.                 |
// | 1.1     | 2026-11-30 | —      | Let child controls handle Escape first.                 |
// | 1.2     | 2026-11-30 | —      | Handle controller Cancel and coalesce paired Escape.    |
// | 1.3     | 2026-12-01 | —      | Route paired Cancel across focus changes.              |
#endregion
