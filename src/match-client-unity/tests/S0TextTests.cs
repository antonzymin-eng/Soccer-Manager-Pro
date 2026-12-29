// File:     src/match-client-unity/tests/S0TextTests.cs
// Created:  2026-12-28
// Modified: 2026-12-29 (minimum height)
// Modified (prior): 2026-12-28
// Author:   —
// Spec:     S0 binding contracts §3, Code Standards #20
// Purpose:  Lock the wrapped-label fix: at a width that is a fraction of a pixel short of a whole one, every drawn
//           line stays in the label's row and a one-word label stays on one line (PR #605 review).

using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using NUnit.Framework;
using TacticalDirector.ClientApp;
using UnityEngine;
using UnityEngine.UI;

namespace TacticalDirector.MatchClientUnity.Tests
{
    /// <summary>
    /// Compares the glyphs a label draws with the row its own layout gives it, on the pixel-perfect S0 canvas. Each
    /// test first shows that a plain <see cref="Text"/> fails in the same row, so a fixture that no longer reaches the
    /// fault cannot pass silently.
    /// </summary>
    public sealed class S0TextTests
    {
        /// <summary>[FIXED] How far a row is short of a whole pixel when the canvas rounds its width up, and when it rounds it down.</summary>
        private const float ROUNDS_UP = 0.25f, ROUNDS_DOWN = 0.75f;

        /// <summary>[FIXED] A glyph quad's own margin in pixels, as in the host audit; one line is at least 14 px.</summary>
        private const float GLYPH_MARGIN = 3f;

        /// <summary>[FIXED] Row widths in whole pixels: the narrowest and widest feedback columns of the client.</summary>
        private const int MIN_WIDTH = 240, MAX_WIDTH = 720;

        private GameObject _root;
        private RectTransform _canvas;
        private Font _font;

        /// <summary>Removes the canvas built by a test.</summary>
        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_root);

        /// <summary>The full-time substitution message, the one that spilled at 200%, keeps its last line in its row.</summary>
        [Test]
        public void FullTimeMessageStaysInItsRowAtFractionalWidths([Values(1f, 1.5f, 2f)] float scale)
        {
            S0UiFactory ui = Build(scale);
            string message = FullTimeMessage();
            Sample label = Row(ui, message, S0UiFactory.TextStyle.Body, false);
            Sample plain = Row(ui, message, S0UiFactory.TextStyle.Body, true);
            var spilled = new List<string>();
            int plainSpills = 0;
            for (int width = MIN_WIDTH; width <= MAX_WIDTH; width++)
            {
                float outside = label.Draw(width - ROUNDS_UP);
                if (outside > GLYPH_MARGIN)
                    spilled.Add(width + " px: " + outside.ToString("F1", CultureInfo.InvariantCulture));
                if (plain.Draw(width - ROUNDS_UP) > GLYPH_MARGIN)
                    plainSpills++;
            }

            Assert.That(plainSpills, Is.GreaterThan(0), "No width here reaches the fault, so this test would prove nothing.");
            Assert.That(spilled, Is.Empty, "Glyphs outside the row");
        }

        /// <summary>The outcome badge and the points heading keep one line, and one line's height, in a squeezed column.</summary>
        [Test]
        public void ShortLabelStaysOnOneLineInASqueezedColumn(
            [Values("✓", "Pts")] string text, [Values(1f, 1.5f, 2f)] float scale, [Values(ROUNDS_UP, ROUNDS_DOWN)] float shortBy)
        {
            S0UiFactory ui = Build(scale);
            // The client's own substitute for a font without the tick.
            if (text == "✓" && !_font.HasCharacter('✓'))
                text = "√";
            Sample label = Row(ui, text, S0UiFactory.TextStyle.Strong, false);
            Sample plain = Row(ui, text, S0UiFactory.TextStyle.Strong, true);
            float natural = label.Text.preferredWidth;
            Assert.That(natural, Is.GreaterThan(1f), "The label has a drawable text.");
            label.Draw(natural * 2);
            float oneLine = label.Text.rectTransform.rect.height;

            plain.Draw(natural - shortBy);
            Assert.That(plain.Lines, Is.GreaterThan(1), "This width does not reach the fault, so this test would prove nothing.");
            float outside = label.Draw(natural - shortBy);
            Assert.That(label.Lines, Is.EqualTo(1), "Drawn lines");
            Assert.That(label.Text.rectTransform.rect.height, Is.EqualTo(oneLine).Within(0.01f), "Row height");
            Assert.That(outside, Is.LessThanOrEqualTo(GLYPH_MARGIN), "Glyphs outside the row");
        }

        /// <summary>A row with too little height keeps its words: the label does not shrink below its wrapped text.</summary>
        [Test]
        public void LabelKeepsItsWrappedHeightInAShortRow([Values(1f, 2f)] float scale)
        {
            S0UiFactory ui = Build(scale);
            Assert.That(ShortRowHeight(ui, true, out float needed), Is.LessThan(needed), "This row does not squeeze a plain Text, so this test would prove nothing.");
            Assert.That(ShortRowHeight(ui, false, out needed), Is.EqualTo(needed).Within(0.01f));
        }

        private float ShortRowHeight(S0UiFactory ui, bool plain, out float needed)
        {
            Text label = Row(ui, FullTimeMessage(), S0UiFactory.TextStyle.Body, plain).Text;
            var row = (RectTransform)label.transform.parent;
            Object.DestroyImmediate(row.GetComponent<ContentSizeFitter>());
            row.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, MIN_WIDTH);
            LayoutRebuilder.ForceRebuildLayoutImmediate(row);
            needed = label.preferredHeight;
            row.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, needed / 2);
            LayoutRebuilder.ForceRebuildLayoutImmediate(row);
            return label.rectTransform.rect.height;
        }

        private S0UiFactory Build(float scale)
        {
            _root = new GameObject("S0Text test");
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var ui = new S0UiFactory(_font, scale);
            _canvas = ui.Canvas(_root.transform, 0);
            return ui;
        }

        private static string FullTimeMessage()
        {
            string pattern = S0ScreenContent.All.Single(role => role.Key.Value == "ui.s0.feedback.substitution_not_applied_ended").BasePattern;
            return string.Format(CultureInfo.InvariantCulture, pattern, "Chris", "Vale", 3, "Miles", "West", 13, 2);
        }

        /// <summary>One label in a row of its own, laid out as in the client: the row gives the width, the label the height.</summary>
        private Sample Row(S0UiFactory ui, string text, S0UiFactory.TextStyle style, bool plain)
        {
            RectTransform row = ui.Column("Row", _canvas, 0);
            row.anchorMin = row.anchorMax = row.pivot = new Vector2(0, 1);
            row.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            Text label = ui.Label(row, text, style);
            if (plain)
                label = PlainCopy(ui.Node("Plain text", row), label);
            return new Sample(row, label);
        }

        private static Text PlainCopy(RectTransform node, Text source)
        {
            var copy = node.gameObject.AddComponent<Text>();
            copy.font = source.font;
            copy.fontSize = source.fontSize;
            copy.fontStyle = source.fontStyle;
            copy.lineSpacing = source.lineSpacing;
            copy.supportRichText = source.supportRichText;
            copy.horizontalOverflow = source.horizontalOverflow;
            copy.verticalOverflow = source.verticalOverflow;
            copy.text = source.text;
            Object.DestroyImmediate(source.gameObject);
            return copy;
        }

        /// <summary>A label with the mesh it last drew.</summary>
        private sealed class Sample
        {
            private readonly RectTransform _row;
            private readonly MeshProbe _mesh;

            internal Sample(RectTransform row, Text text)
            {
                _row = row;
                Text = text;
                _mesh = text.gameObject.AddComponent<MeshProbe>();
            }

            internal Text Text { get; }

            internal int Lines => Text.cachedTextGenerator.lineCount;

            /// <summary>Lays the row out at <paramref name="width"/>, draws it, and returns how far a glyph passes above or below the label.</summary>
            internal float Draw(float width)
            {
                _row.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
                LayoutRebuilder.ForceRebuildLayoutImmediate(_row);
                _mesh.Drawn = false;
                Text.SetVerticesDirty();
                Text.Rebuild(CanvasUpdate.PreRender);
                Assert.That(_mesh.Drawn, Is.True, "The label drew its text.");
                Rect rect = Text.rectTransform.rect;
                Assert.That(rect.width, Is.EqualTo(width).Within(0.01f), "The label has its row's width.");
                return Mathf.Max(rect.yMin - _mesh.Bottom, _mesh.Top - rect.yMax);
            }
        }

        /// <summary>Reads the glyph quads after the label's own drawing code produced them.</summary>
        private sealed class MeshProbe : BaseMeshEffect
        {
            private const int QUAD = 4;

            internal bool Drawn { get; set; }

            internal float Bottom { get; private set; }

            internal float Top { get; private set; }

            public override void ModifyMesh(VertexHelper mesh)
            {
                Drawn = false;
                Bottom = float.MaxValue;
                Top = float.MinValue;
                var vertex = new UIVertex();
                for (int i = 0; i + QUAD <= mesh.currentVertCount; i += QUAD)
                {
                    mesh.PopulateUIVertex(ref vertex, i);
                    Vector3 a = vertex.position;
                    mesh.PopulateUIVertex(ref vertex, i + QUAD / 2);
                    Vector3 b = vertex.position;
                    // Spaces and line breaks are empty quads.
                    if (Mathf.Approximately(a.x, b.x) || Mathf.Approximately(a.y, b.y))
                        continue;
                    Drawn = true;
                    Bottom = Mathf.Min(Bottom, a.y, b.y);
                    Top = Mathf.Max(Top, a.y, b.y);
                }
            }
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-28 | —      | Regression tests for S0Text, with a plain Text control in each (PR #605 review). |
// | 1.1     | 2026-12-29 | —      | A label keeps its wrapped height in a row that is too short (PR #606 merge). |
#endregion
