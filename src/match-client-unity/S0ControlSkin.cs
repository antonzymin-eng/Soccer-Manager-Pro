// File:     src/match-client-unity/S0ControlSkin.cs
// Created:  2026-10-21
// Modified: 2026-12-30 (text links on cards)
// Modified (prior): 2026-12-29 (a border colour that can change)
// Modified (prior): 2026-12-27 (flat tabs and list rows)
// Modified (prior): 2026-10-21
// Author:   —
// Spec:     S0 binding contracts §3, H v0.2 reference (prototype.css button rules), Code Standards #20
// Purpose:  Gate J J-04: keep one control's border and text in step with its availability and selection.

using UnityEngine;
using UnityEngine.UI;

namespace TacticalDirector.MatchClientUnity
{
    /// <summary>
    /// Presentation only. Available controls carry a solid border (blue for primary, gold when
    /// selected); unavailable controls switch to a dashed border and secondary text, as in H v0.2.
    /// Re-skins only when availability or selection changes.
    /// </summary>
    internal sealed class S0ControlSkin : MonoBehaviour
    {
        private Button _button;
        private Text _text;
        private Image _solid, _dashed;
        private bool _primary, _selected, _applied, _lastAvailable, _lastSelected;
        private Image _mark;
        private bool _isTab, _isLink;
        private Color? _line;

        internal bool Selected
        {
            get => _selected;
            set
            {
                _selected = value;
                Apply();
            }
        }

        /// <summary>Replaces the plain border of an available, unselected control; null restores it.</summary>
        internal Color? Line
        {
            set
            {
                _line = value;
                _applied = false;
                Apply();
            }
        }

        internal void Initialize(Button button, Text text, Image solid, Image dashed, bool primary)
        {
            _button = button;
            _text = text;
            _solid = solid;
            _dashed = dashed;
            _primary = primary;
            Apply();
        }

        /// <summary>A tab or list row: a gold bar marks the selection and there is no border, as in the mockups.</summary>
        internal void InitializeFlat(Button button, Text text, Image mark, bool isTab)
        {
            _isTab = isTab;
            _button = button;
            _text = text;
            _mark = mark;
            Apply();
        }

        /// <summary>A text link: underlined and without a box; the line takes the text's colour.</summary>
        internal void InitializeLink(Button button, Text text, Image underline)
        {
            _isLink = true;
            _button = button;
            _text = text;
            _mark = underline;
            Apply();
        }

        private void LateUpdate() => Apply();

        private void Apply()
        {
            if (_button == null)
                return;
            bool available = _button.IsInteractable();
            if (_applied && available == _lastAvailable && _selected == _lastSelected)
                return;
            _applied = true;
            _lastAvailable = available;
            _lastSelected = _selected;
            if (_isLink)
            {
                _text.color = _mark.color = available ? S0UiConstants.FOCUS_COLOR : S0UiConstants.SECONDARY_COLOR;
                return;
            }

            if (_mark != null)
            {
                _mark.enabled = _selected;
                _text.color = available && (_selected || !_isTab) ? S0UiConstants.TEXT_COLOR : S0UiConstants.SECONDARY_COLOR;
                return;
            }

            _solid.enabled = available;
            _dashed.enabled = !available;
            _solid.color = _selected ? S0UiConstants.ACCENT_COLOR : _line ?? (_primary ? S0UiConstants.FOCUS_COLOR : S0UiConstants.LINE_COLOR);
            _text.color = available ? S0UiConstants.TEXT_COLOR : S0UiConstants.SECONDARY_COLOR;
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-10-21 | —      | Gate J J-04: availability/selection-driven control border and text skin. |
// | 1.1     | 2026-12-27 | —      | Flat skin for navigation tabs and list rows: a gold selection bar instead of a border. |
// | 1.2     | 2026-12-29 | —      | A border colour that can change, for the highlighted Main Menu action. |
// | 1.3 | 2026-12-30 | — | Text link skin for card headings. |
#endregion
