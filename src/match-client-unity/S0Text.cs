// File:     src/match-client-unity/S0Text.cs
// Created:  2026-12-27
// Modified: 2026-12-29 (minimum height equals the wrapped height)
// Modified (prior): 2026-12-27
// Author:   —
// Spec:     S0 binding contracts §3, Code Standards #20
// Purpose:  A UGUI label that is measured and drawn at one wrapping width, so its last line never falls
//           outside its row (substitution text-size check, December 27, 2026).

using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

namespace TacticalDirector.MatchClientUnity
{
    /// <summary>
    /// Every S0 label. On a <see cref="Canvas.pixelPerfect"/> canvas <see cref="Text"/> measures its height at the
    /// pixel-rounded rect width but wraps its glyphs at the exact one, so a line that fits only the rounded width is
    /// drawn below a row with no room for it. Both use <see cref="WrapWidth"/> here.
    /// </summary>
    internal sealed class S0Text : Text
    {
        private const int QUAD_VERTICES = 4;
        private readonly UIVertex[] _quad = new UIVertex[QUAD_VERTICES];

        /// <summary>
        /// The rect width rounded up to a whole pixel. Glyph advances are whole pixels, so a label whose column was
        /// squeezed by a fraction of a pixel keeps its line; the text passes its rect by less than one pixel.
        /// </summary>
        private float WrapWidth => Mathf.Ceil(rectTransform.rect.width);

        /// <inheritdoc/>
        public override float preferredHeight => MeasureHeight(text);

        /// <summary>
        /// Never less than the wrapped text. <see cref="Text"/> reports zero, which lets a layout group squeeze it; a card
        /// that must shrink takes the space from its scroll area instead of its words.
        /// </summary>
        public override float minHeight => preferredHeight;

        /// <summary>The height <paramref name="value"/> needs at this label's current width, style and scale.</summary>
        internal float MeasureHeight(string value)
        {
            TextGenerationSettings settings = GetGenerationSettings(new Vector2(WrapWidth, 0f));
            return cachedTextGeneratorForLayout.GetPreferredHeight(value, settings) / pixelsPerUnit;
        }

        /// <summary><see cref="Text"/>'s own mesh, wrapped at <see cref="WrapWidth"/>.</summary>
        protected override void OnPopulateMesh(VertexHelper toFill)
        {
            if (font == null)
                return;

            // As in Text: a font texture rebuilt by this call is already reflected in the generator.
            m_DisableFontTextureRebuiltCallback = true;
            Rect rect = rectTransform.rect;
            float width = WrapWidth;
            cachedTextGenerator.PopulateWithErrors(text, GetGenerationSettings(new Vector2(width, rect.height)), gameObject);
            IList<UIVertex> vertices = cachedTextGenerator.verts;
            toFill.Clear();
            if (vertices.Count > 0)
            {
                float unitsPerPixel = 1 / pixelsPerUnit;
                // Keep the aligned edge (or centre) on the rect's own, not on the wider wrapping box's.
                var shift = new Vector2((GetTextAnchorPivot(alignment).x - rectTransform.pivot.x) * (rect.width - width), 0f);
                Vector2 first = (Vector2)vertices[0].position * unitsPerPixel + shift;
                Vector3 offset = shift + PixelAdjustPoint(first) - first;
                for (int i = 0; i < vertices.Count; i++)
                {
                    int corner = i % QUAD_VERTICES;
                    _quad[corner] = vertices[i];
                    _quad[corner].position = _quad[corner].position * unitsPerPixel + offset;
                    if (corner == QUAD_VERTICES - 1)
                        toFill.AddUIVertexQuad(_quad);
                }
            }

            m_DisableFontTextureRebuiltCallback = false;
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-27 | —      | One wrapping width for layout and drawing; the two differed by a fraction of a pixel, which let a last line spill below its row. |
// | 1.1     | 2026-12-29 | —      | PR #606 merge with main: also keeps its wrapped height as its minimum, as the career cards need (was S0Label). |
#endregion
