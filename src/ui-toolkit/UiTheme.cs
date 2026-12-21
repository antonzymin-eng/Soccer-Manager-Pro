// File:     src/ui-toolkit/UiTheme.cs
// Created:  2026-11-30
// Modified: 2026-11-30
// Author:   —
// Spec:     UI / Client Framework #38 §7.2, UI Toolkit presentation design T1
// Purpose:  Apply the shared renderer theme and the selected text scale to a visual tree.

using UnityEngine.UIElements;

namespace TacticalDirector.UiToolkit
{
    /// <summary>Applies the shared theme to a single-renderer surface.</summary>
    public static class UiTheme
    {
        /// <summary>Attaches the component stylesheet and sets the initial text scale.</summary>
        public static void Apply(VisualElement root, StyleSheet components, bool useLargeText = false)
        {
            if (!root.styleSheets.Contains(components))
                root.styleSheets.Add(components);

            root.AddToClassList("ui-theme");
            SetLargeText(root, useLargeText);
        }

        /// <summary>Switches the themed surface between 100% and 200% text.</summary>
        public static void SetLargeText(VisualElement root, bool useLargeText)
        {
            root.EnableInClassList("ui-text-large", useLargeText);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                   |
// | 1.0     | 2026-11-30 | —      | Initial T1 theme scope.                                 |
// | 1.1     | 2026-11-30 | —      | Move to the Unity source tree.                          |
#endregion
