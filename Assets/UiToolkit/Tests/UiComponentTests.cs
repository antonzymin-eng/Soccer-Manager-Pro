// File:     Assets/UiToolkit/Tests/UiComponentTests.cs
// Created:  2026-11-30
// Modified:  2026-11-30
// Author:   —
// Spec:     UI / Client Framework #38 §7.2, UI Toolkit presentation design T1
// Purpose:  Verify the gallery's serialized bindings and the components' focus and reflow contracts.

using System.Collections;
using System.Collections.Generic;
using System.Linq;

using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace TacticalDirector.UiToolkit.Tests
{
    /// <summary>Tests the imported gallery, the keyboard interaction path and the responsive text layout.</summary>
    public sealed class UiComponentTests
    {
        /// <summary>[FIXED] Directory of the runtime assets.</summary>
        private const string ASSET_ROOT = "Assets/UiToolkit/";

        /// <summary>The scene resolves its script, UXML and runtime theme.</summary>
        [Test]
        public void GallerySceneResolvesItsAssets()
        {
            var scene = EditorSceneManager.OpenPreviewScene(ASSET_ROOT + "Gallery/ComponentGallery.unity");
            try
            {
                var host = scene.GetRootGameObjects().Single(root => root.name == "UI Toolkit component gallery");
                var behaviour = host.GetComponent<MonoBehaviour>();
                Assert.That(behaviour, Is.Not.Null);
                var serialized = new SerializedObject(behaviour);
                var layout = serialized.FindProperty("_layout").objectReferenceValue as VisualTreeAsset;
                Assert.That(layout, Is.Not.Null);
                Assert.That(layout.Instantiate().Q<VisualElement>("gallery-screen"), Is.Not.Null);
                Assert.That(serialized.FindProperty("_runtimeTheme").objectReferenceValue, Is.InstanceOf<ThemeStyleSheet>());
                Assert.That(AssetDatabase.LoadAssetAtPath<StyleSheet>(ASSET_ROOT + "Components.uss"), Is.Not.Null);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        /// <summary>Arrow movement updates the roving stop without also triggering selection.</summary>
        [UnityTest]
        public IEnumerator TabArrowsMoveOnceAndSubmitSelectsOnce()
        {
            var window = ScriptableObject.CreateInstance<LayoutWindow>();
            try
            {
                VisualElement root = Show(window);
                int submits = 0;
                int selected = 0;
                UiTabs tabs = null;
                tabs = new UiTabs(new[] { "Squad", "Fixtures", "Club information" }, index =>
                {
                    submits++;
                    selected = index;
                    tabs.SetSelected(index);
                });
                tabs.SetSelected(selected);
                root.Add(tabs);
                yield return WaitForLayout(root);

                var first = (Button)tabs[0];
                var second = (Button)tabs[1];
                first.Focus();
                SendKey(first, KeyCode.RightArrow);
                // Runtime sends a separate navigation event for the same key.
                SendMove(first, NavigationMoveEvent.Direction.Right);
                AssertFocus(second);
                Assert.That(first.tabIndex, Is.EqualTo(-1));
                Assert.That(second.tabIndex, Is.EqualTo(0));
                Assert.That(submits, Is.Zero);

                using var submit = NavigationSubmitEvent.GetPooled(EventModifiers.None);
                submit.target = second;
                second.SendEvent(submit);
                Assert.That(submits, Is.EqualTo(1));
                Assert.That(selected, Is.EqualTo(1));
                Assert.That(second.ClassListContains("ui-tab-selected"), Is.True);
            }
            finally
            {
                window.Close();
            }
        }

        /// <summary>Keyboard focus is visible, survives reflow, and recovers after a focused element disappears.</summary>
        [UnityTest]
        public IEnumerator KeyboardFocusRecoversFromDisabledHiddenAndRemovedStops()
        {
            var window = ScriptableObject.CreateInstance<LayoutWindow>();
            try
            {
                VisualElement root = Show(window);
                Label heading = UiComponents.Text("Heading");
                UiComponents.SetReadingStop(heading);
                root.Add(heading);
                Button action = UiComponents.Action("Action", null);
                root.Add(action);
                using var keyboard = new UiKeyboardScope(root, heading);
                yield return WaitForLayout(root);

                action.Focus();
                Assert.That(action.ClassListContains("ui-keyboard-focus"), Is.False);
                SendKey(action, KeyCode.F8);
                Assert.That(action.ClassListContains("ui-keyboard-focus"), Is.True);
                action.SetEnabled(false);
                yield return WaitForFocus(heading);
                Assert.That(action.ClassListContains("ui-keyboard-focus"), Is.False);

                action.SetEnabled(true);
                action.Focus();
                action.style.display = DisplayStyle.None;
                yield return WaitForFocus(heading);

                action.style.display = DisplayStyle.Flex;
                yield return null;
                action.Focus();
                AssertFocus(action);
                action.RemoveFromHierarchy();
                yield return WaitForFocus(heading);
            }
            finally
            {
                window.Close();
            }
        }

        /// <summary>Tab wraps inside the dialog and Escape restores the original trigger.</summary>
        [UnityTest]
        public IEnumerator DialogTrapsFocusAndRestoresTheOpener()
        {
            var window = ScriptableObject.CreateInstance<LayoutWindow>();
            try
            {
                VisualElement root = Show(window);
                var background = new VisualElement();
                root.Add(background);
                Button opener = UiComponents.Action("Open", null);
                background.Add(opener);
                using var keyboard = new UiKeyboardScope(root, opener);
                var dialog = new UiDialog(root, background, keyboard, "Fixture details", "Close details");
                yield return WaitForLayout(root);

                opener.Focus();
                SendKey(opener, KeyCode.F8);
                dialog.Open(opener);
                var heading = root.Query<Label>().ToList().Single(label => label.text == "Fixture details");
                var close = root.Query<Button>().ToList().Single(button => button.text == "Close details");
                yield return WaitForFocus(heading);
                Assert.That(background.enabledInHierarchy, Is.False);

                SendKey(heading, KeyCode.Tab);
                SendMove(heading, NavigationMoveEvent.Direction.Next);
                AssertFocus(close);
                SendKey(close, KeyCode.Tab);
                SendMove(close, NavigationMoveEvent.Direction.Next);
                AssertFocus(heading);
                SendMove(heading, NavigationMoveEvent.Direction.Previous);
                AssertFocus(close);

                SendKey(close, KeyCode.Escape);
                Assert.That(dialog.IsOpen, Is.False);
                Assert.That(background.enabledInHierarchy, Is.True);
                AssertFocus(opener);
            }
            finally
            {
                window.Close();
            }
        }

        /// <summary>Large table text doubles, stacks its fields and scrolls the focused row into view.</summary>
        [UnityTest]
        public IEnumerator LargeTextStacksTableAndKeepsFocusedRowInView()
        {
            var window = ScriptableObject.CreateInstance<LayoutWindow>();
            try
            {
                VisualElement root = Show(window);
                var scroll = new UiScrollView();
                root.Add(scroll);
                IReadOnlyList<string>[] rows = Enumerable.Range(1, 12)
                    .Select(index => (IReadOnlyList<string>)new[]
                    {
                        "Northbridge International Railway Workers Football Club " + index, "24", "+17", "48"
                    })
                    .ToArray();
                var table = new UiDataTable(new[] { "Club", "Played", "Goal difference", "Points" }, rows, "No results");
                scroll.Add(table);
                yield return WaitForLayout(root);

                VisualElement lastRow = table[table.childCount - 1];
                Label field = lastRow.Q<Label>(className: "ui-table-field");
                Assert.That(field.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
                Assert.That(lastRow.resolvedStyle.flexDirection, Is.EqualTo(FlexDirection.Row));
                lastRow.Focus();
                yield return WaitForFocus(lastRow);
                UiTheme.SetLargeText(root, true);

                double deadline = EditorApplication.timeSinceStartup + 3;
                while (EditorApplication.timeSinceStartup < deadline &&
                    (field.resolvedStyle.fontSize != 28f || !scroll.contentViewport.worldBound.Overlaps(lastRow.worldBound)))
                    yield return null;

                Assert.That(field.resolvedStyle.fontSize, Is.EqualTo(28f));
                Assert.That(field.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
                Assert.That(lastRow.resolvedStyle.flexDirection, Is.EqualTo(FlexDirection.Column));
                Assert.That(lastRow.worldBound.xMax, Is.LessThanOrEqualTo(scroll.contentViewport.worldBound.xMax + 1f));
                Assert.That(scroll.contentViewport.worldBound.Overlaps(lastRow.worldBound), Is.True);
                AssertFocus(lastRow);
            }
            finally
            {
                window.Close();
            }
        }

        private static VisualElement Show(EditorWindow window)
        {
            window.ShowUtility();
            var root = new VisualElement();
            root.style.width = 380;
            root.style.height = 300;
            UiTheme.Apply(root, AssetDatabase.LoadAssetAtPath<StyleSheet>(ASSET_ROOT + "Components.uss"));
            window.rootVisualElement.Add(root);
            return root;
        }

        private static IEnumerator WaitForLayout(VisualElement root)
        {
            double deadline = EditorApplication.timeSinceStartup + 3;
            while (EditorApplication.timeSinceStartup < deadline && !(root.layout.width > 0))
                yield return null;

            if (!(root.layout.width > 0) && Application.isBatchMode)
                Assert.Inconclusive("The batch Editor did not lay out the test window. Run in the interactive Test Runner.");
            Assert.That(root.layout.width, Is.GreaterThan(0));
        }

        private static IEnumerator WaitForFocus(VisualElement element)
        {
            double deadline = EditorApplication.timeSinceStartup + 3;
            while (EditorApplication.timeSinceStartup < deadline &&
                element.focusController?.focusedElement != element)
                yield return null;

            AssertFocus(element);
        }

        private static void AssertFocus(VisualElement element) =>
            Assert.That(element.focusController?.focusedElement, Is.SameAs(element));

        private static void SendKey(VisualElement target, KeyCode key)
        {
            using var evt = KeyDownEvent.GetPooled('\0', key, EventModifiers.None);
            evt.target = target;
            target.SendEvent(evt);
        }

        private static void SendMove(VisualElement target, NavigationMoveEvent.Direction direction)
        {
            using var evt = NavigationMoveEvent.GetPooled(direction);
            evt.target = target;
            target.SendEvent(evt);
        }

        private sealed class LayoutWindow : EditorWindow { }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                       |
// | 1.0     | 2026-11-30 | —      | Initial import, focus and layout checks. |
#endregion
