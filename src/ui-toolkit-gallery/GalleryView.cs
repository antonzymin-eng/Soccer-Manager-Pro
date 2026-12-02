// File:     src/ui-toolkit-gallery/GalleryView.cs
// Created:  2026-11-30
// Modified:  2026-12-01
// Author:   —
// Spec:     UI / Client Framework #38 §7.2, UI Toolkit presentation design T1
// Purpose:  Compose the gallery with fixed display fixtures and observable keyboard interactions.

using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UIElements;

namespace TacticalDirector.UiToolkit
{
    internal static class GalleryView
    {
        internal static UiKeyboardScope Build(VisualElement root)
        {
            var screen = root.Q<VisualElement>("gallery-screen");
            var scroll = new UiScrollView();
            screen.Add(scroll);
            var content = new VisualElement();
            content.AddToClassList("ui-gallery-content");
            scroll.Add(content);

            var heading = UiComponents.Text("UI Toolkit component gallery");
            heading.AddToClassList("ui-display");
            heading.AddToClassList("ui-gallery-heading");
            UiComponents.SetReadingStop(heading);
            content.Add(heading);

            var keyboard = new UiKeyboardScope(root, heading);
            var dialog = new UiDialog(root, screen, keyboard, "Fixture details", "Close details");
            AddActions(content, root, dialog);
            AddStats(content);
            AddTable(content);
            return keyboard;
        }

        private static void AddActions(VisualElement content, VisualElement root, UiDialog dialog)
        {
            var actions = UiComponents.Card("Actions and selection");
            content.Add(actions);
            var scale = UiComponents.Action("Text size: 100%", null);
            scale.clicked += () =>
            {
                bool isLarge = !root.ClassListContains("ui-text-large");
                UiTheme.SetLargeText(root, isLarge);
                scale.text = isLarge ? "Text size: 200%" : "Text size: 100%";
            };

            var opener = UiComponents.Action("Open fixture details", null, isPrimary: true);
            opener.clicked += () => dialog.Open(opener);
            var disabled = UiComponents.Action("Submit squad · unavailable", null);
            disabled.SetEnabled(false);
            var probe = UiComponents.Action("Make this action unavailable", null);
            probe.clicked += () =>
            {
                probe.text = "Action unavailable";
                probe.SetEnabled(false);
            };
            var toolbar = new VisualElement();
            toolbar.AddToClassList("ui-wrap");
            toolbar.AddToClassList("ui-gallery-actions");
            toolbar.Add(scale);
            toolbar.Add(opener);
            toolbar.Add(disabled);
            toolbar.Add(probe);
            actions.Add(toolbar);

            var dialogCopy = UiComponents.Text(
                "Saturday 26 September, 15:00 · Saint-Étienne Municipal Stadium. " +
                "Northbridge Athletic and International Railway Workers Football Club travel to play Ålesund.");
            UiComponents.SetReadingStop(dialogCopy);
            dialog.Content.Add(dialogCopy);
            var dialogStatus = UiComponents.Text("Escapes handled here: 0");
            var escapeProbe = UiComponents.Action("Handle Escape here", null);
            int handledEscapes = 0;
            escapeProbe.RegisterCallback<KeyDownEvent>(evt =>
            {
                if (evt.keyCode != KeyCode.Escape)
                    return;

                dialogStatus.text = $"Escapes handled here: {++handledEscapes}";
                evt.StopPropagation();
            });
            opener.clicked += () =>
            {
                handledEscapes = 0;
                dialogStatus.text = "Escapes handled here: 0";
            };
            dialog.Content.Add(escapeProbe);
            dialog.Content.Add(dialogStatus);

            int backActions = 0;
            var backStatus = UiComponents.Text("Background Back actions: 0");
            root.RegisterCallback<NavigationCancelEvent>(_ =>
                backStatus.text = $"Background Back actions: {++backActions}");
            root.RegisterCallback<KeyDownEvent>(evt =>
            {
                if (evt.keyCode == KeyCode.Escape)
                    backStatus.text = $"Background Back actions: {++backActions}";
            });
            actions.Add(backStatus);

            var currentTab = UiComponents.Text("Showing: Squad");
            currentTab.AddToClassList("ui-muted");
            string[] tabs = { "Squad", "Fixtures", "Club information" };
            UiTabs tabStrip = null;
            tabStrip = new UiTabs(tabs, index =>
            {
                tabStrip.SetSelected(index);
                currentTab.text = "Showing: " + tabs[index];
            });
            tabStrip.SetSelected(0);
            actions.Add(tabStrip);
            actions.Add(currentTab);

            var chips = new VisualElement();
            chips.AddToClassList("ui-wrap");
            chips.Add(UiComponents.Chip("Scheduled"));
            chips.Add(UiComponents.Chip("Squad confirmed", UiComponents.ChipTone.Success));
            chips.Add(UiComponents.Chip("Registration incomplete", UiComponents.ChipTone.Error));
            actions.Add(chips);
        }

        private static void AddStats(VisualElement content)
        {
            var stats = UiComponents.Card("Season summary");
            content.Add(stats);
            var statsRow = new VisualElement();
            statsRow.AddToClassList("ui-wrap");
            statsRow.Add(UiComponents.StatTile("Points", "48"));
            statsRow.Add(UiComponents.StatTile("Goal difference", "+17"));
            statsRow.Add(UiComponents.StatTile("Matches played", "24"));
            stats.Add(statsRow);
            stats.Add(UiComponents.AttributeBar("Match readiness", "68 / 100", 0.68f));
        }

        private static void AddTable(VisualElement content)
        {
            var card = UiComponents.Card("League table");
            content.Add(card);
            string[] columns = { "Club", "Played", "Goal difference", "Points" };
            IReadOnlyList<string>[] rows =
            {
                new[] { "Northbridge Athletic and International Railway Workers Football Club", "24", "+17", "48" },
                new[] { "Łódź Sporting Association", "24", "+9", "44" },
                new[] { "São Paulo City", "24", "+8", "43" },
                new[] { "Žilina and District Football Association", "24", "+4", "41" },
                new[] { "Ålesund Harbour", "24", "−3", "33" }
            };
            card.Add(new UiDataTable(columns, rows, "No league results yet."));
            content.Add(UiComponents.Action("Back to gallery heading", () =>
                content.Q<Label>(className: "ui-gallery-heading").Focus()));
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                   |
// | 1.0     | 2026-11-30 | —      | Initial T1 component gallery fixtures.                  |
// | 1.1     | 2026-11-30 | —      | Move to the Unity source tree.                          |
// | 1.2     | 2026-12-01 | —      | Expose Escape and background Back in Play Mode.         |
#endregion
