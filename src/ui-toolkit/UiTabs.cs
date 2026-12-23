// File:     src/ui-toolkit/UiTabs.cs
// Created:  2026-11-30
// Modified: 2026-11-30
// Author:   —
// Spec:     UI / Client Framework #38 §7.2, UI Toolkit presentation design T1
// Purpose:  Give a row of native tab buttons one Tab stop and explicit arrow-key movement.

using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UIElements;

namespace TacticalDirector.UiToolkit
{
    /// <summary>A horizontal choice group with a single sequential keyboard stop.</summary>
    public sealed class UiTabs : VisualElement
    {
        private readonly Button[] _tabs;
        private int _focusedIndex;
        private int _selectedIndex;

        /// <summary>Creates the group. Click or keyboard activation reports the requested index.</summary>
        public UiTabs(IReadOnlyList<string> labels, Action<int> onSelected)
        {
            _tabs = new Button[labels.Count];
            AddToClassList("ui-wrap");
            for (int i = 0; i < labels.Count; i++)
            {
                int index = i;
                Button tab = UiComponents.Action(labels[i], () => onSelected?.Invoke(index));
                tab.tabIndex = i == 0 ? 0 : -1;
                tab.RegisterCallback<FocusInEvent>(_ => SetKeyboardStop(index));
                _tabs[i] = tab;
                Add(tab);
            }

            RegisterCallback<FocusOutEvent>(OnFocusOut);
            RegisterCallback<KeyDownEvent>(OnKeyDown);
            RegisterCallback<NavigationMoveEvent>(OnNavigationMove);
        }

        /// <summary>Displays the selected tab from the caller's current view state.</summary>
        public void SetSelected(int index)
        {
            _selectedIndex = index;
            for (int i = 0; i < _tabs.Length; i++)
                _tabs[i].EnableInClassList("ui-tab-selected", i == index);

            if (index >= 0 && index < _tabs.Length &&
                (focusController?.focusedElement is not VisualElement current || !Contains(current)))
                SetKeyboardStop(index);
        }

        private void OnFocusOut(FocusOutEvent evt)
        {
            if (_selectedIndex >= 0 && _selectedIndex < _tabs.Length &&
                (evt.relatedTarget is not VisualElement next || !Contains(next)))
                SetKeyboardStop(_selectedIndex);
        }

        private void OnKeyDown(KeyDownEvent evt)
        {
            if (_tabs.Length == 0 || !ReferenceEquals(_tabs[_focusedIndex], evt.target))
                return;

            int next;
            switch (evt.keyCode)
            {
                case KeyCode.LeftArrow:
                case KeyCode.UpArrow:
                    next = (_focusedIndex + _tabs.Length - 1) % _tabs.Length;
                    break;
                case KeyCode.RightArrow:
                case KeyCode.DownArrow:
                    next = (_focusedIndex + 1) % _tabs.Length;
                    break;
                case KeyCode.Home:
                    next = 0;
                    break;
                case KeyCode.End:
                    next = _tabs.Length - 1;
                    break;
                default:
                    return;
            }

            _tabs[next].Focus();
            evt.StopPropagation();
            focusController?.IgnoreEvent(evt);
        }

        private void OnNavigationMove(NavigationMoveEvent evt)
        {
            if (evt.direction is NavigationMoveEvent.Direction.Left or NavigationMoveEvent.Direction.Right
                or NavigationMoveEvent.Direction.Up or NavigationMoveEvent.Direction.Down)
            {
                // The keyboard handler already implements the choice-group movement.
                focusController?.IgnoreEvent(evt);
                evt.StopPropagation();
            }
        }

        private void SetKeyboardStop(int index)
        {
            if (_focusedIndex == index)
                return;

            _tabs[_focusedIndex].tabIndex = -1;
            _focusedIndex = index;
            _tabs[_focusedIndex].tabIndex = 0;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                   |
// | 1.0     | 2026-11-30 | —      | Initial T1 tab group navigation.                        |
// | 1.1     | 2026-11-30 | —      | Restore the selected keyboard stop when leaving.        |
#endregion
