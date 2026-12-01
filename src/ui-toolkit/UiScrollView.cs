// File:     src/ui-toolkit/UiScrollView.cs
// Created:  2026-11-30
// Modified: 2026-11-30
// Author:   —
// Spec:     UI / Client Framework #38 §7.2, UI Toolkit presentation design T1
// Purpose:  Keep focused controls in view as the UI reflows and make reading regions scroll by keyboard.

using UnityEngine;
using UnityEngine.UIElements;

namespace TacticalDirector.UiToolkit
{
    /// <summary>Vertical scroll surface that reveals keyboard stops after focus or geometry changes.</summary>
    public sealed class UiScrollView : ScrollView
    {
        /// <summary>[FIXED] Fraction of the viewport scrolled by an arrow on a reading stop.</summary>
        private const float READING_STEP_FRACTION = 0.1f;

        private readonly IVisualElementScheduledItem _reveal;
        private VisualElement _focused;

        /// <summary>Creates a vertical reading and control surface.</summary>
        public UiScrollView() : base(ScrollViewMode.Vertical)
        {
            AddToClassList("ui-scroll");
            horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            verticalScrollerVisibility = ScrollerVisibility.Auto;
            // Reading stops and Page Up/Down provide the keyboard path for scrolling.
            verticalScroller.slider.focusable = false;
            verticalScroller.lowButton.focusable = false;
            verticalScroller.highButton.focusable = false;
            _reveal = schedule.Execute(RevealFocus);
            _reveal.Pause();
            RegisterCallback<FocusInEvent>(OnFocusIn);
            RegisterCallback<FocusOutEvent>(OnFocusOut);
            RegisterCallback<KeyDownEvent>(OnKeyDown);
            RegisterCallback<NavigationMoveEvent>(OnNavigationMove);
            RegisterCallback<DetachFromPanelEvent>(_ => Track(null));
            contentViewport.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            contentContainer.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        }

        private void OnFocusIn(FocusInEvent evt)
        {
            if (evt.target is VisualElement element && contentContainer.Contains(element))
                Track(element);
        }

        private void OnFocusOut(FocusOutEvent evt)
        {
            if (evt.relatedTarget is not VisualElement next || !contentContainer.Contains(next))
                Track(null);
        }

        private void Track(VisualElement element)
        {
            if (ReferenceEquals(_focused, element))
                return;

            _focused?.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            _focused = element;
            if (_focused == null)
            {
                _reveal.Pause();
                return;
            }

            _focused.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            _reveal.ExecuteLater(0);
        }

        private void OnGeometryChanged(GeometryChangedEvent evt)
        {
            if (_focused != null)
                _reveal.ExecuteLater(0);
        }

        private void RevealFocus()
        {
            if (_focused != null && ReferenceEquals(focusController?.focusedElement, _focused) &&
                UiKeyboardScope.CanFocus(_focused, this))
                ScrollTo(_focused);
        }

        private void OnKeyDown(KeyDownEvent evt)
        {
            bool isReading = IsReadingStop(evt.target);
            switch (evt.keyCode)
            {
                case KeyCode.UpArrow when isReading:
                    verticalScroller.value -= contentViewport.layout.height * READING_STEP_FRACTION;
                    break;
                case KeyCode.DownArrow when isReading:
                    verticalScroller.value += contentViewport.layout.height * READING_STEP_FRACTION;
                    break;
                case KeyCode.PageUp:
                    verticalScroller.value -= contentViewport.layout.height;
                    break;
                case KeyCode.PageDown:
                    verticalScroller.value += contentViewport.layout.height;
                    break;
                default:
                    return;
            }

            evt.StopPropagation();
            focusController?.IgnoreEvent(evt);
        }

        private void OnNavigationMove(NavigationMoveEvent evt)
        {
            if (IsReadingStop(evt.target) &&
                evt.direction is NavigationMoveEvent.Direction.Up or NavigationMoveEvent.Direction.Down)
            {
                focusController?.IgnoreEvent(evt);
                evt.StopPropagation();
            }
        }

        private static bool IsReadingStop(IEventHandler target) =>
            target is VisualElement element && element.ClassListContains("ui-reading-stop");
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                   |
// | 1.0     | 2026-11-30 | —      | Initial focus-following vertical scroll view.           |
// | 1.1     | 2026-11-30 | —      | Move to the Unity source tree.                          |
#endregion
