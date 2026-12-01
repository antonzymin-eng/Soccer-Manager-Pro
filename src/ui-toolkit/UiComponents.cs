// File:     src/ui-toolkit/UiComponents.cs
// Created:  2026-11-30
// Modified: 2026-11-30
// Author:   —
// Spec:     UI / Client Framework #38 §7.2, UI Toolkit presentation design T1
// Purpose:  Construct stateless visual components from caller-provided display values and actions.

using System;

using UnityEngine;
using UnityEngine.UIElements;

namespace TacticalDirector.UiToolkit
{
    /// <summary>Creates reusable presentation elements for a themed UI Toolkit surface.</summary>
    public static class UiComponents
    {
        /// <summary>Creates a wrap-capable label for the supplied copy.</summary>
        public static Label Text(string text)
        {
            var label = new Label(text) { enableRichText = false };
            label.AddToClassList("ui-text");
            return label;
        }

        /// <summary>Creates a native button with a primary or secondary visual role.</summary>
        public static Button Action(string text, Action onClick, bool isPrimary = false)
        {
            var button = new Button(onClick) { text = text, enableRichText = false };
            button.AddToClassList("ui-button");
            button.EnableInClassList("ui-primary", isPrimary);
            return button;
        }

        /// <summary>Creates a status label with a restrained treatment for its semantic tone.</summary>
        public static Label Chip(string text, ChipTone tone = ChipTone.Neutral)
        {
            var chip = Text(text);
            chip.AddToClassList("ui-chip");
            chip.EnableInClassList("ui-success", tone == ChipTone.Success);
            chip.EnableInClassList("ui-error", tone == ChipTone.Error);
            return chip;
        }

        /// <summary>Creates a surface with a heading. Add the card body to the returned element.</summary>
        public static VisualElement Card(string title)
        {
            var card = new VisualElement();
            card.AddToClassList("ui-card");
            var heading = Text(title);
            heading.AddToClassList("ui-heading");
            card.Add(heading);
            return card;
        }

        /// <summary>Displays a formatted statistic supplied by the caller.</summary>
        public static VisualElement StatTile(string caption, string value)
        {
            var tile = new VisualElement();
            tile.AddToClassList("ui-stat");
            var label = Text(caption);
            label.AddToClassList("ui-muted");
            var valueLabel = Text(value);
            valueLabel.AddToClassList("ui-stat-value");
            tile.Add(label);
            tile.Add(valueLabel);
            return tile;
        }

        /// <summary>Displays the supplied attribute label, formatted value and normalized fill.</summary>
        public static VisualElement AttributeBar(string caption, string value, float fill)
        {
            var bar = new VisualElement();
            bar.AddToClassList("ui-attribute");
            var label = Text(caption);
            label.AddToClassList("ui-attribute-caption");
            bar.Add(label);
            var track = new VisualElement();
            track.AddToClassList("ui-attribute-track");
            var indicator = new VisualElement();
            indicator.AddToClassList("ui-attribute-fill");
            indicator.style.width = Length.Percent(float.IsNaN(fill) ? 0f : Mathf.Clamp01(fill) * 100f);
            track.Add(indicator);
            bar.Add(track);
            bar.Add(Text(value));
            return bar;
        }

        /// <summary>Makes a reading region reachable and visibly focusable by keyboard.</summary>
        public static void SetReadingStop(VisualElement element)
        {
            element.focusable = true;
            element.tabIndex = 0;
            element.AddToClassList("ui-reading-stop");
        }

        /// <summary>Visual roles for a status chip whose text also names the state.</summary>
        public enum ChipTone
        {
            /// <summary>Informational status.</summary>
            Neutral,

            /// <summary>Successful outcome.</summary>
            Success,

            /// <summary>Error or failed outcome.</summary>
            Error
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                   |
// | 1.0     | 2026-11-30 | —      | Initial themed component factory.                       |
// | 1.1     | 2026-11-30 | —      | Move to the Unity source tree.                          |
#endregion
