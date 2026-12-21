// File:     src/ui-toolkit/tests/UiComponentTests.cs
// Created:  2026-11-30
// Modified:  2026-12-21
// Author:   —
// Spec:     UI / Client Framework #38 §7.2, UI Toolkit presentation design T1
// Purpose:  Verify the gallery's serialized bindings and the components' focus and reflow contracts.

using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build.Player;
using UnityEditor.Compilation;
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
        private const string ASSET_ROOT = "Assets/Scripts/ui-toolkit/";

        /// <summary>[FIXED] Standalone gallery scene path.</summary>
        private const string GALLERY_SCENE = "Assets/Scenes/ComponentGallery.unity";

        /// <summary>[FIXED] Style class of the independent keyboard outline.</summary>
        private const string FOCUS_RING = "ui-focus-ring";

        /// <summary>The scene resolves its script, UXML and runtime theme.</summary>
        [Test]
        public void GallerySceneResolvesItsAssets()
        {
            var scene = EditorSceneManager.OpenPreviewScene(GALLERY_SCENE);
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

        /// <summary>The configured player assemblies and enabled scenes exclude the gallery.</summary>
        [Test]
        public void PlayerConfigurationExcludesTheGallery()
        {
            var configuredAssemblies = CompilationPipeline.GetAssemblies(AssembliesType.PlayerWithoutTestAssemblies)
                .Select(assembly => assembly.name).ToArray();
            Assert.That(configuredAssemblies, Has.Member("TacticalDirector.UiToolkit"));
            Assert.That(configuredAssemblies, Has.No.Member("TacticalDirector.UiToolkit.Gallery"));
            Assert.That(EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path),
                Has.No.Member(GALLERY_SCENE));
        }

        /// <summary>Compiles Windows player scripts and inspects the emitted assembly list.</summary>
        [Test, Explicit("Run the player script compilation separately on the pinned Windows host.")]
        public void PlayerCompilationExcludesTheGallery()
        {
            string output = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(output);
            try
            {
                var settings = new ScriptCompilationSettings
                {
                    target = BuildTarget.StandaloneWindows64,
                    group = BuildTargetGroup.Standalone,
                    subtarget = (int)StandaloneBuildSubtarget.Player
                };
                var playerAssemblies = PlayerBuildInterface.CompilePlayerScripts(settings, output).assemblies
                    .Select(Path.GetFileNameWithoutExtension).ToArray();
                Assert.That(playerAssemblies, Has.Member("TacticalDirector.UiToolkit"));
                Assert.That(playerAssemblies, Has.No.Member("TacticalDirector.UiToolkit.Gallery"));
            }
            finally
            {
                Directory.Delete(output, recursive: true);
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
                Button outside = UiComponents.Action("Continue", null);
                root.Add(outside);
                yield return WaitForLayout(root);

                var first = (Button)tabs[0];
                var second = (Button)tabs[1];
                first.Focus();
                SendKey(first, KeyCode.RightArrow);
                AssertFocus(second);
                // Exercise the spatial event on the new focus, where it could skip another tab.
                Assert.That(SendMove(second, NavigationMoveEvent.Direction.Right), Is.True);
                AssertFocus(second);
                Assert.That(first.tabIndex, Is.EqualTo(-1));
                Assert.That(second.tabIndex, Is.EqualTo(0));
                Assert.That(submits, Is.Zero);

                outside.Focus();
                Assert.That(first.tabIndex, Is.EqualTo(0));
                Assert.That(second.tabIndex, Is.EqualTo(-1));
                first.Focus();
                SendKey(first, KeyCode.RightArrow);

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

        /// <summary>Keyboard focus draws a separate outline without changing the selected tab border.</summary>
        [UnityTest]
        public IEnumerator SelectedTabKeepsItsBorderWhenKeyboardOutlineAppears()
        {
            var window = ScriptableObject.CreateInstance<LayoutWindow>();
            try
            {
                VisualElement root = Show(window);
                var tabs = new UiTabs(new[] { "Squad", "Fixtures" }, null);
                tabs.SetSelected(0);
                root.Add(tabs);
                var selected = (Button)tabs[0];
                using var keyboard = new UiKeyboardScope(root, selected);
                yield return WaitForLayout(selected);

                Rect initialLayout = selected.layout;
                Color selectedBorder = selected.resolvedStyle.borderBottomColor;
                float selectedWidth = selected.resolvedStyle.borderBottomWidth;
                selected.Focus();
                Assert.That(root.Q<VisualElement>(className: FOCUS_RING), Is.Null);
                SendKey(selected, KeyCode.F8);
                VisualElement ring = root.Q<VisualElement>(className: FOCUS_RING);
                Assert.That(ring, Is.Not.Null);
                yield return WaitForLayout(ring);
                Assert.That(selected.layout, Is.EqualTo(initialLayout));
                Assert.That(selected.Q<VisualElement>(className: FOCUS_RING), Is.Null);
                Assert.That(ring.resolvedStyle.position, Is.EqualTo(Position.Absolute));
                Assert.That(ring.resolvedStyle.borderBottomWidth, Is.GreaterThan(0f));
                Assert.That(ring.pickingMode, Is.EqualTo(PickingMode.Ignore));
                Assert.That(ring.worldBound.xMin,
                    Is.GreaterThan(selected.worldBound.xMin + selected.resolvedStyle.borderLeftWidth));
                Assert.That(ring.worldBound.yMax, Is.LessThan(selected.worldBound.yMax - selectedWidth));
                Assert.That(selected.resolvedStyle.borderBottomColor, Is.EqualTo(selectedBorder));
                Assert.That(selected.resolvedStyle.borderBottomWidth, Is.EqualTo(selectedWidth));
                Assert.That(root.Query<VisualElement>(className: FOCUS_RING).ToList().Count, Is.EqualTo(1));

                UiTheme.SetLargeText(root, true);
                var ringHost = ring.hierarchy.parent;
                double deadline = EditorApplication.timeSinceStartup + 3;
                while (EditorApplication.timeSinceStartup < deadline &&
                    (selected.layout.height <= initialLayout.height || ringHost.layout.size != selected.layout.size))
                    yield return null;

                Assert.That(selected.layout.height, Is.GreaterThan(initialLayout.height));
                Assert.That(ringHost.worldBound, Is.EqualTo(selected.worldBound));
                AssertFocus(selected);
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
                yield return WaitForLayout(heading);
                Rect headingLayout = heading.layout;

                action.Focus();
                Assert.That(root.Q<VisualElement>(className: FOCUS_RING), Is.Null);
                SendKey(action, KeyCode.F8);
                var ring = root.Q<VisualElement>(className: FOCUS_RING);
                Assert.That(ring, Is.Not.Null);
                action.SetEnabled(false);
                yield return WaitForFocus(heading);
                double deadline = EditorApplication.timeSinceStartup + 3;
                while (EditorApplication.timeSinceStartup < deadline &&
                    ring.hierarchy.parent.worldBound != heading.worldBound)
                    yield return null;

                Assert.That(heading.layout, Is.EqualTo(headingLayout));
                Assert.That(ring.hierarchy.parent.worldBound, Is.EqualTo(heading.worldBound));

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
                opener.clicked += () => dialog.Open(opener);
                int backgroundBackActions = 0;
                background.RegisterCallback<NavigationCancelEvent>(_ => backgroundBackActions++);
                background.RegisterCallback<KeyDownEvent>(evt =>
                {
                    if (evt.keyCode == KeyCode.Escape)
                        backgroundBackActions++;
                });
                yield return WaitForLayout(root);

                opener.Focus();
                SendKey(opener, KeyCode.F8);
                var ring = root.Q<VisualElement>(className: FOCUS_RING);
                Assert.That(ring, Is.Not.Null);
                var ringHost = ring.hierarchy.parent;
                Assert.That(ringHost.hierarchy.parent, Is.SameAs(background));
                dialog.Open(opener);
                var heading = root.Query<Label>().ToList().Single(label => label.text == "Fixture details");
                var close = root.Query<Button>().ToList().Single(button => button.text == "Close details");
                yield return WaitForFocus(heading);
                yield return WaitForPanelUpdate(root);
                yield return WaitForLayout(heading);
                Assert.That(background.enabledInHierarchy, Is.False);
                Assert.That(ringHost.hierarchy.parent, Is.SameAs(heading.hierarchy.parent));
                Assert.That(ringHost.style.display.value, Is.EqualTo(DisplayStyle.Flex));

                SendKey(heading, KeyCode.Tab);
                AssertFocus(close);
                SendKey(close, KeyCode.Tab);
                AssertFocus(heading);
                SendMove(heading, NavigationMoveEvent.Direction.Previous);
                AssertFocus(close);

                EventCallback<KeyDownEvent> consumeEscape = evt =>
                {
                    if (evt.keyCode == KeyCode.Escape)
                        evt.StopPropagation();
                };
                close.RegisterCallback(consumeEscape);
                // The Editor panel generates the matching Cancel from this KeyDown.
                SendKey(close, KeyCode.Escape);
                yield return WaitForPanelUpdate(root);
                Assert.That(dialog.IsOpen, Is.True);
                AssertFocus(close);

                SendCancel(close);
                SendEscapeWithoutEditorCancel(close);
                yield return WaitForPanelUpdate(root);
                Assert.That(dialog.IsOpen, Is.True);
                AssertFocus(close);

                close.UnregisterCallback(consumeEscape);
                SendEscapeWithoutEditorCancel(close);
                Assert.That(dialog.IsOpen, Is.False);
                Assert.That(background.enabledInHierarchy, Is.True);
                AssertFocus(opener);
                Assert.That(ringHost.hierarchy.parent, Is.SameAs(background));
                using (var keyUp = KeyUpEvent.GetPooled('\0', KeyCode.Escape, EventModifiers.None))
                {
                    keyUp.target = opener;
                    opener.SendEvent(keyUp);
                }

                SendCancel(opener);
                Assert.That(backgroundBackActions, Is.Zero);
                SendCancel(opener);
                Assert.That(backgroundBackActions, Is.EqualTo(1));

                using (var submit = NavigationSubmitEvent.GetPooled(EventModifiers.None))
                {
                    submit.target = opener;
                    opener.SendEvent(submit);
                }
                yield return WaitForPanelUpdate(root);
                Assert.That(dialog.IsOpen, Is.True, "The EditMode opener did not respond to keyboard submit.");
                yield return WaitForFocus(heading);
                SendCancel(heading);
                yield return WaitForFocus(opener);
                Assert.That(dialog.IsOpen, Is.False);
                Assert.That(background.enabledInHierarchy, Is.True);
                AssertFocus(opener);
                Assert.That(backgroundBackActions, Is.EqualTo(1));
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
                var header = table.Q<VisualElement>(className: "ui-table-header");
                Assert.That(header.resolvedStyle.paddingLeft, Is.EqualTo(lastRow.resolvedStyle.paddingLeft));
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
                Assert.That(header.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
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

        private static IEnumerator WaitForPanelUpdate(VisualElement element)
        {
            bool updated = false;
            element.schedule.Execute(() => updated = true);
            double deadline = EditorApplication.timeSinceStartup + 3;
            while (!updated && EditorApplication.timeSinceStartup < deadline)
                yield return null;

            Assert.That(updated, Is.True);
        }

        private static void AssertFocus(VisualElement element) =>
            Assert.That(element.focusController?.focusedElement, Is.SameAs(element));

        private static void SendKey(VisualElement target, KeyCode key)
        {
            using var evt = KeyDownEvent.GetPooled('\0', key, EventModifiers.None);
            evt.target = target;
            target.SendEvent(evt);
        }

        private static void SendEscapeWithoutEditorCancel(VisualElement target)
        {
            var source = new Event { type = EventType.KeyDown, keyCode = KeyCode.Escape };
            using var evt = KeyDownEvent.GetPooled(source);
            // An IMGUI event marked Used suppresses the Editor's automatic navigation event.
            // The actual KeyDown still reaches the dialog, with Cancel supplied explicitly by the test.
            evt.imguiEvent.Use();
            evt.target = target;
            target.SendEvent(evt);
        }

        private static void SendCancel(VisualElement target)
        {
            using var cancel = NavigationCancelEvent.GetPooled(EventModifiers.None);
            cancel.target = target;
            target.SendEvent(cancel);
        }

        private static bool SendMove(VisualElement target, NavigationMoveEvent.Direction direction)
        {
            using var evt = NavigationMoveEvent.GetPooled(direction);
            evt.target = target;
            target.SendEvent(evt);
            return evt.isPropagationStopped;
        }

        private sealed class LayoutWindow : EditorWindow { }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                   |
// | 1.0     | 2026-11-30 | —      | Initial import, focus and layout checks.                |
// | 1.1     | 2026-11-30 | —      | Check the moved scene, selected focus and Escape.       |
// | 1.2     | 2026-11-30 | —      | Exercise controller Cancel and compile player scripts.  |
// | 1.3     | 2026-12-01 | —      | Cover configuration, Cancel order and Back routing.    |
// | 1.4     | 2026-12-20 | —      | Check focus geometry and isolate paired Escape events. |
// | 1.5     | 2026-12-21 | —      | Check dialog submit and keyboard outline transfer.      |
#endregion
