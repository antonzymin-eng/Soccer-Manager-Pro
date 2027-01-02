// File:     src/match-client-unity/S0DragHandle.cs
// Created:  2026-12-31
// Modified: 2026-12-31
// Author:   —
// Spec:     Interactive Unity client design §5-P7 (owner request December 31, 2026), Code Standards #20
// Purpose:  Reports mouse drags, right clicks and double clicks on a column heading or its edge.

using System;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TacticalDirector.MatchClientUnity
{
    /// <summary>A place that the left mouse button can drag. A drag never counts as a click on the same object.</summary>
    internal sealed class S0DragHandle : MonoBehaviour, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler,
        IEndDragHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        /// <summary>The drag's stages. The position comes with the event.</summary>
        internal Action<PointerEventData> Began, Moved, Ended;
        internal Action RightClicked, DoubleClicked;
        /// <summary>Lit while the pointer is over the handle or drags it; may be null.</summary>
        internal Graphic Highlight;
        /// <summary>Whether a drag starts with the first pixel instead of after a short distance.</summary>
        internal bool IsImmediate;
        private bool _isDragging, _isOver;

        /// <inheritdoc/>
        public void OnInitializePotentialDrag(PointerEventData data) => data.useDragThreshold = !IsImmediate;

        /// <inheritdoc/>
        public void OnBeginDrag(PointerEventData data)
        {
            if (data.button != PointerEventData.InputButton.Left)
                return;
            // Unity still sends the click when one object takes both the press and the drag.
            data.eligibleForClick = false;
            _isDragging = true;
            Show();
            Began(data);
        }

        /// <inheritdoc/>
        public void OnDrag(PointerEventData data)
        {
            if (_isDragging)
                Moved(data);
        }

        /// <inheritdoc/>
        public void OnEndDrag(PointerEventData data)
        {
            if (!_isDragging)
                return;
            _isDragging = false;
            Show();
            Ended(data);
        }

        /// <inheritdoc/>
        public void OnPointerClick(PointerEventData data)
        {
            if (data.button == PointerEventData.InputButton.Right)
                RightClicked?.Invoke();
            else if (data.button == PointerEventData.InputButton.Left && data.clickCount == 2)
                DoubleClicked?.Invoke();
        }

        /// <inheritdoc/>
        public void OnPointerEnter(PointerEventData data)
        {
            _isOver = true;
            Show();
        }

        /// <inheritdoc/>
        public void OnPointerExit(PointerEventData data)
        {
            _isOver = false;
            Show();
        }

        private void OnDisable()
        {
            _isDragging = _isOver = false;
            Show();
        }

        private void Show()
        {
            if (Highlight != null)
                Highlight.enabled = _isOver || _isDragging;
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-31 | —      | Drag, right-click and double-click for column headings. |
#endregion
