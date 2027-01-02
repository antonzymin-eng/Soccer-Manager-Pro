// File:     src/match-client-unity/S0UiFactory.cs
// Created:  2026-10-08
// Modified: 2026-12-31 (tables with columns that can be arranged)
// Modified (prior): 2026-12-31 (rating stars, cell tags and clickable table headings)
// Modified (prior): 2026-12-31 (month calendar)
// Modified (prior): 2026-12-31 (Fixtures: filters, past seasons and match details)
// Modified (prior): 2026-12-30 (text links, form marks, legend items and club badge colours)
// Modified (prior): 2026-12-29 (generated sprites are released with the view)
// Modified (prior): 2026-12-29 (highlighted Main Menu action)
// Modified (prior): 2026-12-29 (scroll views pass the wheel on at their end)
// Modified (prior): 2026-12-28 (player circles)
// Modified (prior): 2026-12-27 (mockup shell: bars, card grid, list rows, badges and tags)
// Modified (prior): 2026-12-27 (labels are S0Text: one width for layout and drawing)
// Modified (prior): 2026-10-29 (PR #518 owner report: fixed-height reason box for the playback reasons)
// Modified (prior): 2026-10-21 (Gate J J-04: H v0.2 panels, control chrome, reason boxes and borders)
// Author:   —
// Spec:     S0 binding contracts §3, H v0.2 reference (docs/design/s0-high-fidelity/prototype.css),
//           Code Standards #20
// Purpose:  Build persistent wrapped/scrolled UGUI views; layout owns measured sizes rather than truncation.

using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using TacticalDirector.ClientApp;

namespace TacticalDirector.MatchClientUnity
{
    /// <summary>Local UGUI construction helper; contains visual binding, never gameplay/navigation decisions.</summary>
    internal sealed class S0UiFactory
    {
        /// <summary>Text roles of the H v0.2 type scale.</summary>
        internal enum TextStyle
        {
            Body,
            Heading,
            Subheading,
            Score,
            Strong,
            Secondary,
            Chip,
            Small,
            Identity,
            Title,
            Brand
        }

        /// <summary>Control emphasis: primary progression is blue-filled; everything else is raised.</summary>
        internal enum ControlKind
        {
            Secondary,
            Primary,
            /// <summary>Navigation tab: flat, with a gold underline when current.</summary>
            Tab,
            /// <summary>List row: flat, full width, with a gold bar on the left when selected.</summary>
            Row,
            /// <summary>Text link in a card: underlined, without a box.</summary>
            Link
        }

        private readonly Dictionary<Button, Text> _buttonText = new Dictionary<Button, Text>();
        private readonly Dictionary<Button, S0ControlSkin> _skins = new Dictionary<Button, S0ControlSkin>();
        private readonly Dictionary<Button, GameObject> _checks = new Dictionary<Button, GameObject>();
        private readonly Font _font;
        private readonly float _scale;
        private readonly List<Sprite> _generated = new List<Sprite>();
        private Sprite _solidBorder, _dashedBorder, _ring, _disc, _outline, _stars;
        internal S0UiFactory(Font font, float scale)
        {
            _font = font;
            _scale = scale;
        }

        /// <summary>The text scale every size here is multiplied by.</summary>
        internal float Scale => _scale;

        /// <summary>
        /// Destroys the sprites drawn here, with their textures. They are marked DontSave, so Unity keeps them when the
        /// scene reloads, and a new text size reloads it. Call it once the views that use them are gone.
        /// </summary>
        internal void ReleaseSprites()
        {
            foreach (Sprite sprite in _generated)
            {
                if (sprite == null)
                    continue;
                Texture2D texture = sprite.texture;
                Release(sprite);
                Release(texture);
            }

            _generated.Clear();
            _solidBorder = _dashedBorder = _ring = _disc = _outline = null;
        }

        private static void Release(UnityEngine.Object item)
        {
            if (Application.isPlaying)
                UnityEngine.Object.Destroy(item);
            else
                UnityEngine.Object.DestroyImmediate(item);
        }

        private Sprite Keep(Sprite sprite)
        {
            _generated.Add(sprite);
            return sprite;
        }

        internal RectTransform Node(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        internal RectTransform Column(string name, Transform parent, int padding = S0UiConstants.PADDING)
        {
            RectTransform node = Node(name, parent);
            var layout = node.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = S0UiConstants.GAP;
            layout.padding = new RectOffset(padding, padding, padding, padding);
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            return node;
        }

        /// <summary>A left-to-right group whose children keep their preferred widths (H v0.2 .row).</summary>
        internal RectTransform Row(string name, Transform parent, TextAnchor alignment = TextAnchor.MiddleLeft)
        {
            RectTransform node = Node(name, parent);
            var layout = node.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = S0UiConstants.GAP;
            layout.childAlignment = alignment;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            return node;
        }

        /// <summary>A full-screen canvas page whose content column is centred within <paramref name="maxWidth"/>.</summary>
        internal RectTransform Page(Transform parent, out ScrollRect scroll, int maxWidth, int sortingOrder = 0)
        {
            RectTransform canvasRoot = Canvas(parent, sortingOrder);
            var image = canvasRoot.gameObject.AddComponent<Image>();
            image.color = S0UiConstants.PAGE_COLOR;
            RectTransform content = ScrollColumn(canvasRoot, canvasRoot, out scroll);
            content.gameObject.AddComponent<S0MaxWidth>().MaxWidth = maxWidth * _scale;
            return content;
        }

        /// <summary>A screen-space canvas root stretched over <paramref name="parent"/>.</summary>
        internal RectTransform Canvas(Transform parent, int sortingOrder)
        {
            RectTransform canvasRoot = Node("S0 canvas", parent);
            Stretch(canvasRoot);
            var canvas = canvasRoot.gameObject.AddComponent<UnityEngine.Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            // One-pixel borders and rules must land on whole pixels.
            canvas.pixelPerfect = true;
            var scaler = canvasRoot.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            canvasRoot.gameObject.AddComponent<GraphicRaycaster>();
            return canvasRoot;
        }

        /// <summary>A vertically scrolling content column filling <paramref name="area"/>; the ScrollRect lives on <paramref name="host"/>.</summary>
        internal RectTransform ScrollColumn(RectTransform host, RectTransform area, out ScrollRect scroll)
        {
            RectTransform viewport = Node("Viewport", area);
            Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();
            scroll = host.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = S0UiConstants.TEXT_SIZE * 2 * _scale;
            RectTransform content = Column("Content", viewport);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = Vector2.one;
            content.pivot = new Vector2(0.5f, 1);
            content.sizeDelta = Vector2.zero;
            var fit = content.gameObject.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = content;
            return content;
        }

        /// <summary>A bordered surface column (H v0.2 .panel); <paramref name="rule"/> adds the blue top rule.</summary>
        internal RectTransform Panel(string name, Transform parent, bool rule = false, bool focusBorder = false)
        {
            RectTransform node = Column(name, parent);
            var fill = node.gameObject.AddComponent<Image>();
            fill.color = S0UiConstants.SURFACE_COLOR;
            fill.raycastTarget = false;
            Border(node, focusBorder ? S0UiConstants.FOCUS_COLOR : S0UiConstants.LINE_COLOR, false);
            if (rule)
            {
                RectTransform top = Overlay("Top rule", node);
                top.anchorMin = new Vector2(0, 1);
                top.anchorMax = Vector2.one;
                top.pivot = new Vector2(0.5f, 1);
                top.sizeDelta = new Vector2(0, S0UiConstants.ACCENT_BAR_WIDTH);
                top.anchoredPosition = Vector2.zero;
                var image = top.gameObject.AddComponent<Image>();
                image.color = S0UiConstants.RULE_COLOR;
                image.raycastTarget = false;
            }

            return node;
        }

        internal S0Text Label(Transform parent, string text, bool heading = false) => Label(parent, text, heading ? TextStyle.Heading : TextStyle.Body);

        internal S0Text Label(Transform parent, string text, TextStyle style)
        {
            RectTransform node = Node("Text", parent);
            var label = node.gameObject.AddComponent<S0Text>();
            label.font = _font;
            int size;
            switch (style)
            {
                case TextStyle.Heading:
                    size = S0UiConstants.HEADING_SIZE;
                    break;
                case TextStyle.Subheading:
                    size = S0UiConstants.SUBHEADING_SIZE;
                    break;
                case TextStyle.Score:
                    size = S0UiConstants.SCORE_SIZE;
                    break;
                case TextStyle.Chip:
                    size = S0UiConstants.CHIP_SIZE;
                    break;
                case TextStyle.Small:
                    size = S0UiConstants.SMALL_SIZE;
                    break;
                case TextStyle.Identity:
                    size = S0UiConstants.IDENTITY_SIZE;
                    break;
                case TextStyle.Title:
                    size = S0UiConstants.TITLE_SIZE;
                    break;
                case TextStyle.Brand:
                    size = S0UiConstants.BRAND_SIZE;
                    break;
                default:
                    size = S0UiConstants.TEXT_SIZE;
                    break;
            }

            label.fontSize = Mathf.RoundToInt(size * _scale);
            label.fontStyle = style == TextStyle.Body || style == TextStyle.Secondary || style == TextStyle.Small ? FontStyle.Normal : FontStyle.Bold;
            label.color = style == TextStyle.Secondary || style == TextStyle.Small ? S0UiConstants.SECONDARY_COLOR : S0UiConstants.TEXT_COLOR;
            label.lineSpacing = 1.1f;
            label.supportRichText = false;
            label.resizeTextForBestFit = false;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;
            label.text = text;
            return label;
        }

        /// <summary>
        /// A persistent reason/notice box (H v0.2 .reason / .warning): sunken fill, coloured left bar,
        /// wrapped text. <see cref="SetBoxed"/> hides the whole box while its text is empty.
        /// </summary>
        internal S0Text Reason(Transform parent, bool warning = false)
        {
            RectTransform box = Row("Reason", parent, TextAnchor.UpperLeft);
            var layout = box.GetComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(0, S0UiConstants.GAP + S0UiConstants.GAP / 2, S0UiConstants.GAP, S0UiConstants.GAP);
            var fill = box.gameObject.AddComponent<Image>();
            fill.color = S0UiConstants.SUNKEN_COLOR;
            fill.raycastTarget = false;
            if (warning)
                Border(box, S0UiConstants.FAILURE_COLOR, true);
            Bar(box, warning ? S0UiConstants.FAILURE_COLOR : S0UiConstants.FOCUS_COLOR);
            S0Text text = Label(box, "");
            text.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
            // The accent bar stretches to the text; without this the whole box would also take the window's spare height.
            box.gameObject.AddComponent<LayoutElement>().flexibleHeight = 0;
            box.gameObject.SetActive(false);
            return text;
        }

        /// <summary>
        /// A <see cref="Reason"/> box that is always laid out at the height of its tallest
        /// <paramref name="candidates"/> text and only blanks while empty (<see cref="S0ReservedReason"/>).
        /// </summary>
        internal S0ReservedReason ReservedReason(Transform parent, params string[] candidates)
        {
            S0Text text = Reason(parent);
            GameObject box = text.transform.parent.gameObject;
            var reserved = text.gameObject.AddComponent<S0ReservedReason>();
            reserved.Bind(text, candidates, box.GetComponentsInChildren<Image>(true));
            box.SetActive(true);
            reserved.Set("");
            return reserved;
        }

        /// <summary>A fixed-width accent bar as the first child of a row.</summary>
        internal Image Bar(Transform row, Color color)
        {
            RectTransform bar = Node("Accent bar", row);
            var size = bar.gameObject.AddComponent<LayoutElement>();
            size.minWidth = size.preferredWidth = S0UiConstants.ACCENT_BAR_WIDTH;
            size.flexibleHeight = 1;
            var image = bar.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        internal Button Button(Transform parent, string label, UnityAction action, ControlKind kind = ControlKind.Secondary)
        {
            RectTransform node = Node("Control", parent);
            var image = node.gameObject.AddComponent<Image>();
            image.color = Color.white;
            var button = node.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.navigation = new Navigation
            {
                mode = Navigation.Mode.None
            };
            var layout = node.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(S0UiConstants.PADDING, S0UiConstants.PADDING, S0UiConstants.GAP + S0UiConstants.GAP / 2, S0UiConstants.GAP + S0UiConstants.GAP / 2);
            layout.childControlHeight = layout.childControlWidth = true;
            // Not force-expanded: a forced child makes the control itself flexible, which would
            // stretch every button in a row (playback, dialog actions) across the whole width.
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            layout.spacing = S0UiConstants.GAP / 2;
            Text text = Label(node, label, TextStyle.Strong);
            _buttonText.Add(button, text);
            button.onClick.AddListener(action);
            bool primary = kind == ControlKind.Primary;
            ColorBlock colors = button.colors;
            colors.normalColor = colors.selectedColor = primary ? S0UiConstants.PRIMARY_COLOR : S0UiConstants.RAISED_COLOR;
            colors.highlightedColor = primary ? S0UiConstants.PRIMARY_HOVER_COLOR : S0UiConstants.HOVER_COLOR;
            colors.pressedColor = S0UiConstants.PRESSED_COLOR;
            colors.disabledColor = S0UiConstants.SUNKEN_COLOR;
            colors.colorMultiplier = 1;
            colors.fadeDuration = 0;
            button.colors = colors;
            var skin = node.gameObject.AddComponent<S0ControlSkin>();
            if (kind == ControlKind.Tab || kind == ControlKind.Row)
            {
                bool isTab = kind == ControlKind.Tab;
                colors.normalColor = colors.selectedColor = isTab ? S0UiConstants.BAR_COLOR : S0UiConstants.SURFACE_COLOR;
                colors.disabledColor = colors.normalColor;
                button.colors = colors;
                Image mark = Strip(node, isTab ? 0 : 1, S0UiConstants.ACCENT_BAR_WIDTH, S0UiConstants.ACCENT_COLOR);
                if (!isTab)
                    layout.childAlignment = TextAnchor.MiddleLeft;
                skin.InitializeFlat(button, text, mark, isTab);
                _skins.Add(button, skin);
                return button;
            }

            if (kind == ControlKind.Link)
            {
                colors.normalColor = colors.selectedColor = colors.disabledColor = S0UiConstants.SURFACE_COLOR;
                button.colors = colors;
                layout.padding = new RectOffset(S0UiConstants.GAP / 2, S0UiConstants.GAP / 2, S0UiConstants.GAP / 2, S0UiConstants.GAP / 2);
                text.fontStyle = FontStyle.Normal;
                skin.InitializeLink(button, text, Strip(node, 0, 1, S0UiConstants.FOCUS_COLOR));
                _skins.Add(button, skin);
                return button;
            }

            skin.Initialize(button, text, Border(node, S0UiConstants.LINE_COLOR, false), Border(node, S0UiConstants.LINE_COLOR, true), primary);
            _skins.Add(button, skin);
            return button;
        }

        /// <summary>A line of <paramref name="thickness"/> along the bottom (axis 0) or left edge (axis 1).</summary>
        internal Image Strip(RectTransform target, int axis, int thickness, Color color)
        {
            RectTransform node = Overlay("Strip", target);
            node.anchorMin = Vector2.zero;
            node.anchorMax = axis == 0 ? new Vector2(1, 0) : new Vector2(0, 1);
            node.pivot = Vector2.zero;
            node.sizeDelta = axis == 0 ? new Vector2(0, thickness) : new Vector2(thickness, 0);
            node.anchoredPosition = Vector2.zero;
            return Fill(node, color);
        }

        /// <summary>A flat, click-through colour behind <paramref name="node"/>'s children.</summary>
        internal static Image Fill(RectTransform node, Color color)
        {
            var image = node.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        /// <summary>The mockups' full-window shell: a column of bars around one flexible body.</summary>
        internal RectTransform Shell(Transform parent)
        {
            RectTransform root = Canvas(parent, 0);
            Fill(root, S0UiConstants.PAGE_COLOR);
            RectTransform column = Column("Shell", root, 0);
            Stretch(column);
            column.GetComponent<VerticalLayoutGroup>().spacing = 0;
            return column;
        }

        /// <summary>A bar of the shell. It wraps onto more lines when its items do not fit on one.</summary>
        internal S0FlowRow ShellBar(string name, Transform shell, int minimumHeight, bool isAtTop)
        {
            RectTransform node = Node(name, shell);
            var row = node.gameObject.AddComponent<S0FlowRow>();
            row.Gap = Px(S0UiConstants.GAP);
            row.MinimumHeight = Px(minimumHeight);
            int side = S0UiConstants.PADDING + S0UiConstants.GAP / 2;
            row.padding = new RectOffset(side, side, 0, 0);
            Fill(node, S0UiConstants.BAR_COLOR);
            Image line = Strip(node, 0, 1, S0UiConstants.CARD_LINE_COLOR);
            if (!isAtTop)
            {
                line.rectTransform.anchorMin = new Vector2(0, 1);
                line.rectTransform.anchorMax = Vector2.one;
                line.rectTransform.pivot = new Vector2(0, 1);
            }

            return row;
        }

        /// <summary>A group of controls that wraps onto more lines when they do not fit on one.</summary>
        internal S0FlowRow FlowRow(string name, Transform parent)
        {
            var row = Node(name, parent).gameObject.AddComponent<S0FlowRow>();
            row.Gap = row.LineGap = Px(S0UiConstants.GAP);
            return row;
        }

        /// <summary>The shell's body: card columns in a page that scrolls only when they stack or do not fit.</summary>
        internal S0PanelGrid Grid(string name, Transform shell, out ScrollRect scroll)
        {
            RectTransform host = Node(name, shell);
            host.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;
            RectTransform viewport = Viewport(host, out scroll);
            RectTransform content = Content(viewport, scroll);
            var grid = content.gameObject.AddComponent<S0PanelGrid>();
            grid.Viewport = viewport;
            grid.Gap = S0UiConstants.PADDING;
            grid.padding = new RectOffset(S0UiConstants.PADDING, S0UiConstants.PADDING, S0UiConstants.PADDING, S0UiConstants.PADDING);
            return grid;
        }

        /// <summary>A grid column: at least <paramref name="minimum"/> wide at 100% text, plus a share of the rest.</summary>
        internal RectTransform GridColumn(S0PanelGrid grid, string name, int minimum, float share)
        {
            RectTransform column = Column(name, grid.transform, 0);
            column.GetComponent<VerticalLayoutGroup>().spacing = S0UiConstants.PADDING;
            var size = column.gameObject.AddComponent<LayoutElement>();
            size.minWidth = Px(minimum);
            size.flexibleWidth = share;
            return column;
        }

        /// <summary>A titled card (mockup .card); <paramref name="aside"/> is the quiet text at the right of its heading.</summary>
        internal RectTransform Card(string name, Transform column, string title, out Text heading, out Text aside)
        {
            RectTransform card = Column(name, column, 0);
            card.GetComponent<VerticalLayoutGroup>().spacing = 0;
            Fill(card, S0UiConstants.SURFACE_COLOR);
            RectTransform header = Node("Card heading", card);
            var row = header.gameObject.AddComponent<S0FlowRow>();
            row.Gap = Px(S0UiConstants.GAP);
            row.MinimumHeight = Px(S0UiConstants.CARD_HEADER_HEIGHT);
            row.padding = new RectOffset(S0UiConstants.PADDING, S0UiConstants.PADDING, 0, 0);
            Strip(header, 0, 1, S0UiConstants.CARD_LINE_COLOR);
            heading = Label(header, title, TextStyle.Subheading);
            aside = Label(header, "", TextStyle.Small);
            row.RightGroup = aside.rectTransform;
            Border(card, S0UiConstants.CARD_LINE_COLOR, false);
            return card;
        }

        /// <summary>The scrolling part of a card. Rows added to <paramref name="content"/> are separated by hairlines.</summary>
        internal S0ScrollArea ScrollArea(Transform card, S0PanelGrid grid, out RectTransform content)
        {
            RectTransform host = Node("Scroll area", card);
            RectTransform viewport = Viewport(host, out ScrollRect scroll);
            content = Content(viewport, scroll);
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            layout.spacing = 1;
            Fill(content, S0UiConstants.ROW_LINE_COLOR);
            var area = host.gameObject.AddComponent<S0ScrollArea>();
            area.Bind(grid, scroll, Px(S0UiConstants.SCROLL_MIN_HEIGHT));
            return area;
        }

        /// <summary>
        /// A dimmed layer over <paramref name="canvas"/> with a bordered frame in its middle. A click outside the frame
        /// calls <paramref name="onOutside"/>. The caller sizes the frame to <paramref name="content"/>.
        /// </summary>
        internal RectTransform PopUp(string name, Transform canvas, Action onOutside, out RectTransform frame,
            out ScrollRect scroll, out RectTransform content)
        {
            RectTransform layer = Overlay(name, canvas);
            Stretch(layer);
            RectTransform backdrop = Node("Backdrop", layer);
            Stretch(backdrop);
            backdrop.gameObject.AddComponent<Image>().color = S0UiConstants.BACKDROP_COLOR;
            var outside = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
            outside.callback.AddListener(_ => onOutside());
            backdrop.gameObject.AddComponent<EventTrigger>().triggers.Add(outside);
            frame = Frame("Pop-up frame", layer);
            content = ScrollColumn(frame, frame, out scroll);
            Border(frame, S0UiConstants.LINE_COLOR, false);
            return layer;
        }

        /// <summary>
        /// A bordered window in the middle of <paramref name="area"/>, with a slim scroll thumb while its content does
        /// not fit. The caller sizes the frame to <paramref name="content"/>.
        /// </summary>
        internal RectTransform Window(string name, RectTransform area, out ScrollRect scroll, out RectTransform content)
        {
            RectTransform frame = Frame(name, area);
            RectTransform viewport = Viewport(frame, out scroll);
            content = Content(viewport, scroll);
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = S0UiConstants.PADDING;
            layout.padding = new RectOffset(S0UiConstants.PADDING, S0UiConstants.PADDING, S0UiConstants.PADDING, S0UiConstants.PADDING);
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            Border(frame, S0UiConstants.LINE_COLOR, false);
            return frame;
        }

        private RectTransform Frame(string name, Transform parent)
        {
            RectTransform frame = Node(name, parent);
            frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(0.5f, 0.5f);
            frame.gameObject.AddComponent<Image>().color = S0UiConstants.SURFACE_COLOR;
            return frame;
        }

        /// <summary>
        /// Sizes a centred frame to its content, up to <paramref name="maxWidth"/> client pixels at 100% text and never
        /// beyond <paramref name="area"/>.
        /// </summary>
        internal void FitFrame(RectTransform area, RectTransform frame, ScrollRect scroll, int maxWidth)
        {
            Vector2 room = area.rect.size;
            float width = Mathf.Min(Px(maxWidth), room.x - S0UiConstants.GAP * 2);
            float height = Mathf.Min(LayoutUtility.GetPreferredHeight(scroll.content), room.y - S0UiConstants.GAP * 2);
            var size = new Vector2(Mathf.Round(width), Mathf.Round(height));
            if (frame.sizeDelta != size)
                frame.sizeDelta = size;
        }

        // A scroll view with a slim thumb, shown only while there is more content than fits.
        private RectTransform Viewport(RectTransform host, out ScrollRect scroll)
        {
            RectTransform viewport = Node("Viewport", host);
            Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();
            // The wheel needs something to hit between the controls.
            var hit = viewport.gameObject.AddComponent<Image>();
            hit.color = Color.clear;
            RectTransform bar = Node("Scroll bar", host);
            bar.anchorMin = new Vector2(1, 0);
            bar.anchorMax = Vector2.one;
            bar.pivot = new Vector2(1, 0.5f);
            bar.sizeDelta = new Vector2(S0UiConstants.SCROLLBAR_WIDTH, -S0UiConstants.GAP);
            bar.anchoredPosition = new Vector2(-S0UiConstants.ACCENT_BAR_WIDTH, 0);
            Scrollbar scrollbar = Thumb(bar, Scrollbar.Direction.BottomToTop);
            scroll = host.gameObject.AddComponent<S0ScrollRect>();
            scroll.viewport = viewport;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = S0UiConstants.TEXT_SIZE * 2 * _scale;
            scroll.verticalScrollbar = scrollbar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            return viewport;
        }

        private RectTransform Content(RectTransform viewport, ScrollRect scroll)
        {
            RectTransform content = Node("Content", viewport);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = Vector2.one;
            content.pivot = new Vector2(0.5f, 1);
            content.sizeDelta = Vector2.zero;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = content;
            return content;
        }

        /// <summary>A list row: children side by side on the card's surface, at least one list row high.</summary>
        internal RectTransform ListRow(string name, Transform parent, int minimumHeight)
        {
            RectTransform row = Row(name, parent);
            var layout = row.GetComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(S0UiConstants.PADDING, S0UiConstants.PADDING, 2, 2);
            var size = row.gameObject.AddComponent<LayoutElement>();
            size.minHeight = Px(minimumHeight);
            // Same priority as the layout group, so the taller of the two applies and wrapped text is never cut.
            size.layoutPriority = 0;
            Fill(row, S0UiConstants.SURFACE_COLOR);
            return row;
        }

        /// <summary>
        /// Text cells for a table row. Each width is a share of the row, so a heading row and its body rows line up
        /// whatever their text.
        /// </summary>
        internal Text[] Cells(RectTransform row, float[] shares, TextStyle style)
        {
            var cells = new Text[shares.Length];
            for (int i = 0; i < cells.Length; i++)
            {
                Text cell = Label(row, "", style);
                cell.alignment = TextAnchor.MiddleLeft;
                var size = cell.gameObject.AddComponent<LayoutElement>();
                size.minWidth = size.preferredWidth = 0;
                size.flexibleWidth = shares[i];
                cells[i] = cell;
            }

            return cells;
        }

        /// <summary>A button whose content the caller builds instead of one label.</summary>
        internal Button ContentButton(Transform parent, UnityAction action, ControlKind kind)
        {
            Button button = Button(parent, "", action, kind);
            _buttonText[button].gameObject.SetActive(false);
            return button;
        }

        /// <summary>A list-row button whose content is a row of <paramref name="table"/>.</summary>
        internal Button ColumnRowButton(Transform parent, S0ColumnTable table, UnityAction action, out S0ColumnRow cells)
        {
            Button button = ContentButton(parent, action, ControlKind.Row);
            RectTransform row = Node("Cells", button.transform);
            row.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
            cells = row.gameObject.AddComponent<S0ColumnRow>();
            cells.Table = table;
            return button;
        }

        /// <summary>As <see cref="ListRow"/>, for a row of <paramref name="table"/>.</summary>
        internal S0ColumnRow ColumnListRow(string name, Transform parent, S0ColumnTable table, int minimumHeight, bool isStretching = false)
        {
            RectTransform node = Node(name, parent);
            var row = node.gameObject.AddComponent<S0ColumnRow>();
            row.Table = table;
            row.padding = new RectOffset(S0UiConstants.PADDING, S0UiConstants.PADDING, 2, 2);
            var size = node.gameObject.AddComponent<LayoutElement>();
            size.minHeight = Px(minimumHeight);
            // Same priority as the layout group, so the taller of the two applies and wrapped text is never cut.
            size.layoutPriority = 0;
            size.flexibleHeight = isStretching ? 1f : -1f;
            Fill(node, S0UiConstants.SURFACE_COLOR);
            return row;
        }

        /// <summary>
        /// The window for <paramref name="table"/> at the end of <paramref name="card"/>, with a thumb along its bottom
        /// and an empty heading row. Returns the column that holds the heading and takes the rows.
        /// </summary>
        internal RectTransform TableView(Transform card, S0ColumnTable table, out S0TableView view, out S0ColumnRow heading)
        {
            RectTransform node = Node("Table view", card);
            node.gameObject.AddComponent<RectMask2D>();
            view = node.gameObject.AddComponent<S0TableView>();
            view.Table = table;
            view.WheelStep = S0UiConstants.TEXT_SIZE * 4 * _scale;
            RectTransform body = Column("Table", node, 0);
            body.GetComponent<VerticalLayoutGroup>().spacing = 0;
            heading = ColumnListRow("Column headings", body, table, S0UiConstants.TABLE_ROW_HEIGHT + S0UiConstants.GAP);
            heading.padding = new RectOffset(S0UiConstants.PADDING, S0UiConstants.PADDING, 0, 0);
            heading.Inset = S0UiConstants.GAP / 2;
            heading.GetComponent<Image>().color = S0UiConstants.BAR_COLOR;
            RectTransform bar = Overlay("Sideways scroll bar", node);
            bar.anchorMin = Vector2.zero;
            bar.anchorMax = new Vector2(1, 0);
            bar.pivot = new Vector2(0.5f, 0);
            bar.sizeDelta = new Vector2(-S0UiConstants.GAP, S0UiConstants.SCROLLBAR_WIDTH);
            bar.anchoredPosition = new Vector2(0, S0UiConstants.GAP / 4);
            view.Bar = Thumb(bar, Scrollbar.Direction.LeftToRight);
            view.Bar.onValueChanged.AddListener(view.ScrollToShare);
            bar.gameObject.SetActive(false);
            return body;
        }

        /// <summary>Keeps a list's scroll thumb at the right edge of <paramref name="view"/> while the table moves sideways.</summary>
        internal void PinThumb(S0TableView view, ScrollRect scroll)
        {
            var bar = (RectTransform)scroll.verticalScrollbar.transform;
            bar.SetParent(view.transform, false);
            bar.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            float top = Px(S0UiConstants.TABLE_ROW_HEIGHT + S0UiConstants.GAP) + S0UiConstants.GAP / 2, bottom = S0UiConstants.GAP + S0UiConstants.GAP / 2;
            bar.offsetMin = new Vector2(bar.offsetMin.x, bottom);
            bar.offsetMax = new Vector2(bar.offsetMax.x, -top);
        }

        // A slim thumb without a visible track.
        private Scrollbar Thumb(RectTransform bar, Scrollbar.Direction direction)
        {
            RectTransform thumb = Node("Thumb", bar);
            Stretch(thumb);
            var image = thumb.gameObject.AddComponent<Image>();
            image.color = S0UiConstants.LINE_COLOR;
            var scrollbar = bar.gameObject.AddComponent<Scrollbar>();
            scrollbar.handleRect = thumb;
            scrollbar.targetGraphic = image;
            scrollbar.direction = direction;
            scrollbar.navigation = new Navigation { mode = Navigation.Mode.None };
            return scrollbar;
        }

        /// <summary>A neutral square with a club's initials, standing in for a crest. Returns the initials' label.</summary>
        internal Text Badge(Transform parent, int side)
        {
            RectTransform badge = Node("Badge", parent);
            var size = badge.gameObject.AddComponent<LayoutElement>();
            size.minWidth = size.preferredWidth = size.minHeight = size.preferredHeight = Px(side);
            badge.sizeDelta = new Vector2(Px(side), Px(side));
            Fill(badge, S0UiConstants.BADGE_COLOR);
            Text initials = Label(badge, "", TextStyle.Strong);
            initials.fontSize = Mathf.RoundToInt(side * _scale * 0.42f);
            initials.alignment = TextAnchor.MiddleCenter;
            initials.horizontalOverflow = HorizontalWrapMode.Overflow;
            Stretch(initials.rectTransform);
            return initials;
        }

        /// <summary>Gives a badge its club's initials and colour. The colour is decoration: the name is always beside it.</summary>
        internal static void SetBadge(Text badge, string clubName, int clubId)
        {
            Set(badge, CareerScreenText.Initials(clubName));
            int[] hues = S0UiConstants.BADGE_HUES;
            badge.transform.parent.GetComponent<Image>().color = Color.HSVToRGB(hues[clubId % hues.Length] / 360f,
                S0UiConstants.BADGE_SATURATION, S0UiConstants.BADGE_BRIGHTNESS);
        }

        /// <summary>The squares for a club's recent form, side by side.</summary>
        internal Text[] FormMarks(Transform parent, out RectTransform row)
        {
            // Centred, so that fewer marks still sit under a centred column heading.
            row = Row("Form", parent, TextAnchor.MiddleCenter);
            row.GetComponent<HorizontalLayoutGroup>().spacing = S0UiConstants.FORM_MARK_GAP;
            var marks = new Text[ClientAppConstants.FORM_MATCH_COUNT];
            for (int i = 0; i < marks.Length; i++)
            {
                marks[i] = Badge(row, S0UiConstants.FORM_MARK_SIZE);
                marks[i].fontSize = Mathf.RoundToInt(Px(S0UiConstants.FORM_MARK_SIZE) * S0UiConstants.FORM_TEXT_SHARE);
            }

            float side = Px(S0UiConstants.FORM_MARK_SIZE);
            row.sizeDelta = new Vector2(marks.Length * side + (marks.Length - 1) * S0UiConstants.FORM_MARK_GAP, side);
            return marks;
        }

        /// <summary>A colour sample with its meaning beside it, for a legend. Returns the label.</summary>
        internal Text LegendItem(Transform parent, Color color)
        {
            RectTransform item = Row("Legend item", parent);
            item.GetComponent<HorizontalLayoutGroup>().spacing = S0UiConstants.GAP / 2;
            RectTransform sample = Node("Sample", item);
            var size = sample.gameObject.AddComponent<LayoutElement>();
            size.minWidth = size.preferredWidth = size.minHeight = size.preferredHeight = Px(S0UiConstants.LEGEND_SAMPLE_SIZE);
            Fill(sample, color);
            return Label(item, "", TextStyle.Small);
        }

        /// <summary>A small filled word (mockup .tag). The word carries the meaning; the colour repeats it.</summary>
        internal Text Tag(Transform parent)
        {
            RectTransform tag = Row("Tag", parent);
            tag.GetComponent<HorizontalLayoutGroup>().padding = new RectOffset(S0UiConstants.GAP, S0UiConstants.GAP, S0UiConstants.GAP / 2, S0UiConstants.GAP / 2);
            Fill(tag, S0UiConstants.NEUTRAL_FILL_COLOR);
            Text text = Label(tag, "", TextStyle.Chip);
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            return text;
        }

        /// <summary>Sets a <see cref="Tag"/>'s word and tone; an empty word hides it.</summary>
        internal static void SetTag(Text tag, string text, Color ink, Color fill)
        {
            Set(tag, text);
            tag.color = ink;
            GameObject box = tag.transform.parent.gameObject;
            box.GetComponent<Image>().color = fill;
            if (box.activeSelf != text.Length > 0)
                box.SetActive(text.Length > 0);
        }

        /// <summary>
        /// Quiet text at the right end of a button or list row, outside its layout. The label keeps clear of it by
        /// <paramref name="room"/> client pixels at 100% text.
        /// </summary>
        internal Text ButtonNote(Button button, int room)
        {
            var layout = button.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(layout.padding.left, Mathf.RoundToInt(Px(room)), layout.padding.top, layout.padding.bottom);
            Text note = Label(button.transform, "", TextStyle.Small);
            note.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            note.alignment = TextAnchor.MiddleRight;
            note.horizontalOverflow = HorizontalWrapMode.Overflow;
            Stretch(note.rectTransform);
            note.rectTransform.offsetMax = new Vector2(-S0UiConstants.PADDING, 0);
            return note;
        }

        /// <summary>A badge at the left end of a list-row button, after the label in the hierarchy.</summary>
        internal Text ButtonBadge(Button button)
        {
            var layout = button.GetComponent<VerticalLayoutGroup>();
            float side = Px(S0UiConstants.BADGE_SMALL);
            layout.padding = new RectOffset(Mathf.RoundToInt(side) + S0UiConstants.PADDING * 2, layout.padding.right, layout.padding.top, layout.padding.bottom);
            Text initials = Badge(button.transform, S0UiConstants.BADGE_SMALL);
            var badge = (RectTransform)initials.transform.parent;
            badge.GetComponent<LayoutElement>().ignoreLayout = true;
            badge.anchorMin = badge.anchorMax = badge.pivot = new Vector2(0, 0.5f);
            badge.anchoredPosition = new Vector2(S0UiConstants.PADDING, 0);
            return initials;
        }

        /// <summary>A button that switches one choice on and off, with a box at its left end. <see cref="SetChecked"/> marks it.</summary>
        internal Button CheckBox(Transform parent, string label, UnityAction action)
        {
            Button button = Button(parent, label, action);
            var layout = button.GetComponent<VerticalLayoutGroup>();
            float side = Px(S0UiConstants.CHECK_SIZE);
            layout.padding = new RectOffset(Mathf.RoundToInt(side) + S0UiConstants.PADDING + S0UiConstants.GAP, layout.padding.right,
                layout.padding.top, layout.padding.bottom);
            RectTransform box = Node("Check box", button.transform);
            box.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            box.anchorMin = box.anchorMax = box.pivot = new Vector2(0, 0.5f);
            box.anchoredPosition = new Vector2(S0UiConstants.PADDING, 0);
            box.sizeDelta = new Vector2(side, side);
            Fill(box, S0UiConstants.PAGE_COLOR);
            Border(box, S0UiConstants.LINE_COLOR, false);
            RectTransform mark = Node("Mark", box);
            Fill(mark, S0UiConstants.ACCENT_COLOR);
            Stretch(mark);
            mark.offsetMin = Vector2.one * S0UiConstants.CHECK_INSET;
            mark.offsetMax = -mark.offsetMin;
            _checks.Add(button, mark.gameObject);
            return button;
        }

        /// <summary>Shows whether a <see cref="CheckBox"/> is on.</summary>
        internal void SetChecked(Button button, bool isChecked) => _checks[button].SetActive(isChecked);

        /// <summary>Marks a list row selected with its gold edge and a lighter background.</summary>
        internal void SetSelectedRow(Button row, bool isSelected)
        {
            // Weaker than the selection, so the row under the pointer does not look selected as well.
            SetSelectedFill(row, isSelected, S0UiConstants.SURFACE_COLOR, S0UiConstants.RAISED_COLOR);
        }

        /// <summary>As <see cref="SetSelectedRow"/>, for a control with its own colours while it is not selected.</summary>
        internal void SetSelectedFill(Button row, bool isSelected, Color fill, Color hover)
        {
            SetSelected(row, isSelected);
            ColorBlock colors = row.colors;
            colors.normalColor = colors.selectedColor = colors.disabledColor = isSelected ? S0UiConstants.HOVER_COLOR : fill;
            colors.highlightedColor = isSelected ? S0UiConstants.HOVER_COLOR : hover;
            if (row.colors != colors) row.colors = colors;
        }

        /// <summary>A circle outline of <paramref name="side"/> pixels for the Main Menu emblem.</summary>
        internal Image Ring(RectTransform node, Color color, int side)
        {
            if (_ring == null)
                _ring = Keep(RingSprite(side));
            Image image = Fill(node, color);
            image.sprite = _ring;
            return image;
        }

        private static Sprite RingSprite(int side)
        {
            var texture = new Texture2D(side, side, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave };
            var pixels = new Color32[side * side];
            float centre = (side - 1) * 0.5f;
            for (int y = 0; y < side; y++)
                for (int x = 0; x < side; x++)
                {
                    float distance = Mathf.Sqrt((x - centre) * (x - centre) + (y - centre) * (y - centre));
                    // A two-pixel line with one pixel of falloff on each side.
                    float cover = Mathf.Clamp01(2f - Mathf.Abs(distance - (centre - 2f)));
                    pixels[y * side + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(cover * 255f));
                }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, side, side), new Vector2(0.5f, 0.5f));
            sprite.hideFlags = HideFlags.DontSave;
            return sprite;
        }

        /// <summary>A filled circle, or an outline of one. It takes the node's size.</summary>
        internal Image Circle(RectTransform node, Color color, bool isOutline)
        {
            if (_disc == null)
            {
                _disc = Keep(CircleSprite(S0UiConstants.CIRCLE_SPRITE, S0UiConstants.CIRCLE_SPRITE));
                _outline = Keep(CircleSprite(S0UiConstants.CIRCLE_SPRITE, S0UiConstants.CIRCLE_LINE));
            }

            Image image = Fill(node, color);
            image.sprite = isOutline ? _outline : _disc;
            return image;
        }

        /// <summary>
        /// Five stars side by side, of which <see cref="SetStars"/> lights a part. The dim ones show the full scale. The
        /// caller places <paramref name="row"/>, which already has its size.
        /// </summary>
        internal Image Stars(Transform parent, out RectTransform row)
        {
            if (_stars == null)
                _stars = Keep(StarsSprite(S0UiConstants.STAR_SPRITE, S0UiConstants.STAR_COUNT));
            row = Node("Stars", parent);
            row.sizeDelta = new Vector2(Px(S0UiConstants.STAR_SIZE * S0UiConstants.STAR_COUNT), Px(S0UiConstants.STAR_SIZE));
            Fill(row, S0UiConstants.LINE_COLOR * new Color(1f, 1f, 1f, 0.45f)).sprite = _stars;
            RectTransform lit = Node("Lit", row);
            Stretch(lit);
            Image image = Fill(lit, S0UiConstants.ACCENT_COLOR);
            image.sprite = _stars;
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Horizontal;
            return image;
        }

        /// <summary>Lights <paramref name="halves"/> half stars.</summary>
        internal static void SetStars(Image stars, int halves) => stars.fillAmount = halves * 0.5f / S0UiConstants.STAR_COUNT;

        // Regular five-pointed stars in a row, with smooth edges from a grid of samples in every pixel.
        private static Sprite StarsSprite(int side, int count)
        {
            const int SAMPLES = 4;
            var texture = new Texture2D(side * count, side, TextureFormat.RGBA32, true)
            {
                filterMode = FilterMode.Trilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave
            };
            var pixels = new Color32[side * count * side];
            float centre = side * 0.5f, radius = centre - 1f;
            for (int y = 0; y < side; y++)
                for (int x = 0; x < side; x++)
                {
                    int inside = 0;
                    for (int sample = 0; sample < SAMPLES * SAMPLES; sample++)
                        if (IsInStar(x + (sample % SAMPLES + 0.5f) / SAMPLES - centre, y + (sample / SAMPLES + 0.5f) / SAMPLES - centre, radius))
                            inside++;
                    var pixel = new Color32(255, 255, 255, (byte)(inside * 255 / (SAMPLES * SAMPLES)));
                    for (int star = 0; star < count; star++)
                        pixels[y * side * count + star * side + x] = pixel;
                }

            texture.SetPixels32(pixels);
            texture.Apply(true, true);
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, side * count, side), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            sprite.hideFlags = HideFlags.DontSave;
            return sprite;
        }

        // Folds the point into the half point beside the top one, then compares it with that half's straight edge.
        private static bool IsInStar(float x, float y, float radius)
        {
            const float POINT = 2f * Mathf.PI / S0UiConstants.STAR_COUNT;
            float angle = Mathf.Abs(Mathf.Repeat(Mathf.Atan2(x, y) + POINT * 0.5f, POINT) - POINT * 0.5f);
            float distance = Mathf.Sqrt(x * x + y * y);
            var point = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * distance;
            var tip = new Vector2(0f, radius);
            Vector2 notch = new Vector2(Mathf.Sin(POINT * 0.5f), Mathf.Cos(POINT * 0.5f)) * (radius * S0UiConstants.STAR_INNER_SHARE);
            Vector2 edge = notch - tip, offset = point - tip;
            return edge.x * offset.y - edge.y * offset.x <= 0f;
        }

        /// <summary>A small filled box of fixed size with a short word, for a table cell. Returns the word's label.</summary>
        internal Text CellTag(Transform cell, int width, int height)
        {
            RectTransform tag = Node("Cell tag", cell);
            tag.anchorMin = tag.anchorMax = tag.pivot = new Vector2(0, 0.5f);
            tag.sizeDelta = new Vector2(Px(width), Px(height));
            Fill(tag, S0UiConstants.BADGE_COLOR);
            Text text = Label(tag, "", TextStyle.Chip);
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            Stretch(text.rectTransform);
            return text;
        }

        /// <summary>
        /// One column heading: a button that sorts when there is an <paramref name="action"/>, and a plain label
        /// otherwise. Dragging it moves the column (<paramref name="mover"/>) and dragging its right edge resizes the
        /// column (<paramref name="edge"/>). Returns the button or the label.
        /// </summary>
        internal Component ColumnHeading(Transform row, UnityAction action, bool isCentred, out S0DragHandle mover, out S0DragHandle edge)
        {
            // Each heading starts a little before its column, so that the focus ring stays clear of the word.
            const int LEAD = S0UiConstants.GAP / 2;
            TextAnchor alignment = isCentred ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            Component heading;
            Text text;
            if (action != null)
            {
                Button button = Button(row, "", action, ControlKind.Tab);
                var layout = button.GetComponent<VerticalLayoutGroup>();
                layout.padding = new RectOffset(LEAD, 0, 0, 0);
                layout.childAlignment = alignment;
                text = _buttonText[button];
                text.fontSize = Mathf.RoundToInt(S0UiConstants.SMALL_SIZE * _scale);
                text.fontStyle = FontStyle.Normal;
                heading = button;
            }
            else
            {
                RectTransform box = Node("Heading", row);
                box.gameObject.AddComponent<Image>().color = Color.clear;
                heading = text = Label(box, "", TextStyle.Small);
                text.alignment = alignment;
                Stretch(text.rectTransform);
                text.rectTransform.offsetMin = new Vector2(LEAD, 0);
            }

            // A word with an arrow may use the gap to the next column, but never breaks.
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            GameObject target = action != null ? heading.gameObject : heading.transform.parent.gameObject;
            mover = target.AddComponent<S0DragHandle>();
            RectTransform grip = Overlay("Column edge", target.transform);
            grip.anchorMin = new Vector2(1, 0);
            grip.anchorMax = Vector2.one;
            // It ends where the next heading begins, because that one is drawn, and hit, on top.
            grip.pivot = new Vector2(1, 0.5f);
            grip.sizeDelta = new Vector2(S0UiConstants.COLUMN_EDGE_WIDTH, 0);
            grip.anchoredPosition = new Vector2(S0UiConstants.GAP / 2, 0);
            grip.gameObject.AddComponent<Image>().color = Color.clear;
            RectTransform divider = Node("Divider", grip);
            divider.anchorMin = new Vector2(0.5f, 0.25f);
            divider.anchorMax = new Vector2(0.5f, 0.75f);
            divider.sizeDelta = new Vector2(1, 0);
            Fill(divider, S0UiConstants.LINE_COLOR);
            RectTransform lit = Node("Lit", grip);
            lit.anchorMin = new Vector2(0.5f, 0);
            lit.anchorMax = new Vector2(0.5f, 1);
            lit.sizeDelta = new Vector2(S0UiConstants.ACCENT_BAR_WIDTH, 0);
            Image light = Fill(lit, S0UiConstants.FOCUS_COLOR);
            light.enabled = false;
            edge = grip.gameObject.AddComponent<S0DragHandle>();
            edge.Highlight = light;
            edge.IsImmediate = true;
            return heading;
        }

        // White inside a circle, down to a line of the given width, with one pixel of falloff. Mipmaps keep the edge
        // smooth when a marker is much smaller than the sprite.
        private static Sprite CircleSprite(int side, float line)
        {
            var texture = new Texture2D(side, side, TextureFormat.RGBA32, true)
            {
                filterMode = FilterMode.Trilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave
            };
            var pixels = new Color32[side * side];
            float centre = (side - 1) * 0.5f, radius = side * 0.5f - 1f;
            for (int y = 0; y < side; y++)
                for (int x = 0; x < side; x++)
                {
                    float distance = Mathf.Sqrt((x - centre) * (x - centre) + (y - centre) * (y - centre));
                    float cover = Mathf.Clamp01(radius - distance + 0.5f) * Mathf.Clamp01(distance - (radius - line) + 0.5f);
                    pixels[y * side + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(cover * 255f));
                }

            texture.SetPixels32(pixels);
            texture.Apply(true, true);
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, side, side), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            sprite.hideFlags = HideFlags.DontSave;
            return sprite;
        }

        /// <summary>A length in client pixels at 100% text, at the current text scale.</summary>
        internal float Px(float length) => Mathf.Round(length * _scale);

        /// <summary>Marks a choice selected with the gold outline (H v0.2 checked choice).</summary>
        internal void SetSelected(Button button, bool selected) => _skins[button].Selected = selected;

        /// <summary>The Main Menu's suggested action is green, as in the mockup; the others keep the secondary look.</summary>
        internal void SetSuggested(Button button, bool isSuggested)
        {
            ColorBlock colors = button.colors;
            colors.normalColor = colors.selectedColor = isSuggested ? S0UiConstants.MENU_GREEN_COLOR : S0UiConstants.RAISED_COLOR;
            colors.highlightedColor = isSuggested ? S0UiConstants.MENU_GREEN_HOVER_COLOR : S0UiConstants.HOVER_COLOR;
            button.colors = colors;
            _skins[button].Line = isSuggested ? S0UiConstants.MENU_GREEN_LINE_COLOR : (Color?)null;
        }

        /// <summary>A one-pixel border overlay; dashed borders mark unavailable controls (H v0.2).</summary>
        internal Image Border(RectTransform target, Color color, bool dashed)
        {
            RectTransform node = Overlay(dashed ? "Dashed border" : "Border", target);
            Stretch(node);
            var image = node.gameObject.AddComponent<Image>();
            image.sprite = dashed ? DashedBorder() : SolidBorder();
            image.type = dashed ? Image.Type.Tiled : Image.Type.Sliced;
            image.fillCenter = false;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        /// <summary>A child excluded from its parent's layout group (borders, rules, focus rings).</summary>
        internal RectTransform Overlay(string name, Transform parent)
        {
            RectTransform node = Node(name, parent);
            node.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            return node;
        }

        private Sprite SolidBorder()
        {
            if (_solidBorder == null)
                _solidBorder = Keep(BorderSprite(3, _ => true));
            return _solidBorder;
        }

        // A 2-on/2-off dash along every edge. The inner 8 pixels tile, so dashes stay regular at any size.
        private Sprite DashedBorder()
        {
            if (_dashedBorder == null)
                _dashedBorder = Keep(BorderSprite(10, i => i == 0 || i == 9 || (i - 1) % 4 < 2));
            return _dashedBorder;
        }

        private static Sprite BorderSprite(int side, Func<int, bool> on)
        {
            var texture = new Texture2D(side, side, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave
            };
            var pixels = new Color32[side * side];
            for (int y = 0; y < side; y++)
                for (int x = 0; x < side; x++)
                {
                    bool edge = x == 0 || y == 0 || x == side - 1 || y == side - 1;
                    bool lit = edge && on(x == 0 || x == side - 1 ? y : x);
                    pixels[y * side + x] = lit ? new Color32(255, 255, 255, 255) : new Color32(255, 255, 255, 0);
                }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, side, side), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(1, 1, 1, 1));
            sprite.hideFlags = HideFlags.DontSave;
            return sprite;
        }

        internal static void Stretch(RectTransform node)
        {
            node.anchorMin = Vector2.zero;
            node.anchorMax = Vector2.one;
            node.offsetMin = node.offsetMax = Vector2.zero;
        }

        internal static void Set(Text label, string text)
        {
            if (label.text != text)
                label.text = text;
        }

        /// <summary>Sets a <see cref="Reason"/> text and shows its box only while it has text.</summary>
        internal static void SetBoxed(Text label, string text)
        {
            Set(label, text);
            GameObject box = label.transform.parent.gameObject;
            bool show = !string.IsNullOrEmpty(text);
            if (box.activeSelf != show)
                box.SetActive(show);
        }

        internal void SetButton(Button button, string text) => Set(_buttonText[button], text);
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-10-08 | —      | Persistent wrapped/scrolled neutral UGUI construction. |
// | 1.1     | 2026-10-08 | —      | Retain button text references at construction instead of repeated component searches. |
// | 1.2     | 2026-10-21 | —      | Gate J J-04: H v0.2 skin — navy page with centred max-width column, bordered panels with optional blue rule, raised/primary control chrome with dashed unavailable borders and gold selection (S0ControlSkin), reason/warning boxes hidden while empty, text style scale, generated pixel-perfect border sprites. |
// | 1.3     | 2026-10-29 | —      | PR #518 owner report: `ReservedReason` builds a reason box that keeps the height of its tallest candidate text and blanks while empty, so a reason appearing never moves the content below it. |
// | 1.4     | 2026-12-27 | —      | `Label` builds `S0Text`, so a wrapped last line always has room in its row. |
// | 1.5     | 2026-12-27 | —      | Mockup shell builders: wrapping bars, card grid and scroll areas, list/table rows, neutral club badges, tags, tab and row buttons. Labels never shrink below their wrapped height. |
// | 1.6     | 2026-12-29 | —      | PR #606 second review: shell scroll views are S0ScrollRect, which hands the wheel to the page at its end. |
// | 1.7     | 2026-12-28 | —      | Filled and outlined circles for the players. |
// | 1.8     | 2026-12-29 | —      | `SetSuggested` for the highlighted Main Menu action; a reason box is only as high as its text. |
// | 1.9     | 2026-12-29 | —      | PR #607 fourth review: `ReleaseSprites` destroys the generated sprites and their textures. |
// | 1.10 | 2026-12-30 | — | Text links, form marks, legend items and club badge colours for Career Home. |
// | 1.11 | 2026-12-31 | — | Pop-ups and centred windows sized to their content, shared by the Main Menu and Load career. |
// | 1.21 | 2026-12-31 | — | Check boxes, and a list row whose selection also tints it. |
// | 1.22 | 2026-12-31 | — | Buttons with their own content, and selection for a control with its own fill (month calendar). |
// | 1.23 | 2026-12-31 | — | Rating stars, cell tags and clickable table headings for the squad table. |
// | 1.24 | 2026-12-31 | — | Tables whose columns can be arranged: their window, rows and draggable headings replace the fixed-share row button and heading buttons. |
#endregion
