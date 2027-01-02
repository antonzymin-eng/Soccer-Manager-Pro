// File:     src/match-client-unity/S0UiConstants.cs
// Created:  2026-10-08
// Modified: 2026-12-31 (column arrangement)
// Modified (prior): 2026-12-31 (squad table sizes)
// Modified (prior): 2026-12-31 (month calendar)
// Modified (prior): 2026-12-31 (Fixtures: filters, past seasons and match details)
// Modified (prior): 2026-12-30 (Career Home form, named absences and club badge colours)
// Modified (prior): 2026-12-29 (uniform placeholders)
// Modified (prior): 2026-12-29 (Main Menu green, emblem and pop-ups)
// Modified (prior): 2026-12-29 (ball size on the match pitch)
// Modified (prior): 2026-12-28 (Match View bar, menus and player circles)
// Modified (prior): 2026-12-27 (mockup shell sizes and colours)
// Modified (prior): 2026-11-20 (region arrow-key scroll share)
// Modified (prior): 2026-10-21 (Gate J J-04: H v0.2 touchline / retro-blue skin)
// Author:   —
// Spec:     S0 binding contracts §3, H v0.2 reference (docs/design/s0-high-fidelity/prototype.css),
//           art direction v1, Code Standards #20
// Purpose:  One tagged catalogue for the S0 Unity skin's visual dimensions and colours.

using UnityEngine;
using TacticalDirector.MatchClientCore;

namespace TacticalDirector.MatchClientUnity
{
    internal static class S0UiConstants
    {
        /// <summary>[FIXED] Base body text size, client pixels at 100%.</summary>
        internal const int TEXT_SIZE = 16;
        /// <summary>[FIXED] Base page heading size, client pixels at 100%.</summary>
        internal const int HEADING_SIZE = 28;
        /// <summary>[FIXED] Panel heading size, client pixels at 100% (H v0.2 h2, 1.05rem).</summary>
        internal const int SUBHEADING_SIZE = 17;
        /// <summary>[FIXED] Scoreline size, client pixels at 100% (H v0.2 .score, 2.5rem).</summary>
        internal const int SCORE_SIZE = 40;
        /// <summary>[FIXED] Pitch shirt chip and outcome badge text size, client pixels at 100% (H v0.2 .agent, .8rem).</summary>
        internal const int CHIP_SIZE = 13;
        /// <summary>[FIXED] Control/content padding in client pixels.</summary>
        internal const int PADDING = 16;
        /// <summary>[FIXED] Visual separation in client pixels.</summary>
        internal const int GAP = 8;
        /// <summary>[FIXED] Reason/outcome accent bar width in client pixels (H v0.2 3px left border).</summary>
        internal const int ACCENT_BAR_WIDTH = 3;
        /// <summary>[FIXED] Render-target depth-buffer bits.</summary>
        internal const int TEXTURE_DEPTH_BITS = 24;
        /// <summary>[DERIVED] White substitute annulus radius between the marker and possession annulus, metres.</summary>
        internal static float SubstituteOutlineRadiusM => (MatchClientConstants.AgentMarkerRadiusM + MatchClientConstants.PossessionRingRadiusM) * 0.5f;

        /// <summary>[FIXED] Share of the viewport height one arrow key scrolls a focused content region; half keeps
        /// context from the previous view on screen.</summary>
        internal const float REGION_SCROLL_SHARE = 0.5f;
        /// <summary>[FIXED] Focus outline thickness in client pixels.</summary>
        internal const int FOCUS_WIDTH = 3;
        /// <summary>[FIXED] Most recent three feedback rows remain expanded.</summary>
        internal const int EXPANDED_FEEDBACK = 3;
        /// <summary>[FIXED] Maximum render-target side in pixels; presentation only.</summary>
        internal const int MAX_TEXTURE_SIDE = 4096;
        /// <summary>[FIXED] Entry-page column limit at 100% text (H v0.2 .entry, 55rem).</summary>
        internal const int ENTRY_MAX_WIDTH = 880;
        /// <summary>[FIXED] Staging dialog width limit at 100% text (H v0.2 dialog, 46rem).</summary>
        internal const int DIALOG_MAX_WIDTH = 736;
        /// <summary>[FIXED] Dialog share of the screen width (H v0.2 95vw).</summary>
        internal const float DIALOG_WIDTH_SHARE = 0.95f;
        /// <summary>[FIXED] Dialog share of the screen height (H v0.2 90vh).</summary>
        internal const float DIALOG_HEIGHT_SHARE = 0.9f;

        // H v0.2 palette (prototype.css :root and component rules). Meaning is carried by words;
        // colour and glyphs only reinforce it.
        /// <summary>[FIXED] Page background (#061320).</summary>
        internal static readonly Color PAGE_COLOR = Hex(0x061320);
        /// <summary>[FIXED] Panel surface (#0b2238).</summary>
        internal static readonly Color SURFACE_COLOR = Hex(0x0b2238);
        /// <summary>[FIXED] Raised control surface (#0d2e4c).</summary>
        internal static readonly Color RAISED_COLOR = Hex(0x0d2e4c);
        /// <summary>[FIXED] Hovered control surface (#113c62).</summary>
        internal static readonly Color HOVER_COLOR = Hex(0x113c62);
        /// <summary>[FIXED] Pressed control surface (#164d79).</summary>
        internal static readonly Color PRESSED_COLOR = Hex(0x164d79);
        /// <summary>[FIXED] Primary action surface (#125590).</summary>
        internal static readonly Color PRIMARY_COLOR = Hex(0x125590);
        /// <summary>[FIXED] Primary action hover surface (#0d416f); also the home shirt chip.</summary>
        internal static readonly Color PRIMARY_HOVER_COLOR = Hex(0x0d416f);
        /// <summary>[FIXED] Unavailable control, reason and outcome surface (#071a2b).</summary>
        internal static readonly Color SUNKEN_COLOR = Hex(0x071a2b);
        /// <summary>[FIXED] Alternate statistics row (#081c2e).</summary>
        internal static readonly Color ZEBRA_COLOR = Hex(0x081c2e);
        /// <summary>[FIXED] Borders and rules (#607995).</summary>
        internal static readonly Color LINE_COLOR = Hex(0x607995);
        /// <summary>[FIXED] Cream body text (#f2f6ee).</summary>
        internal static readonly Color TEXT_COLOR = Hex(0xf2f6ee);
        /// <summary>[FIXED] Secondary text, unavailable text and pitch leaders (#bdccdc).</summary>
        internal static readonly Color SECONDARY_COLOR = Hex(0xbdccdc);
        /// <summary>[FIXED] Gold selection and away shirt chip (#f0cc4a).</summary>
        internal static readonly Color ACCENT_COLOR = Hex(0xf0cc4a);
        /// <summary>[FIXED] Keyboard focus, pending outcome and reason accent (#9ed6ff).</summary>
        internal static readonly Color FOCUS_COLOR = Hex(0x9ed6ff);
        /// <summary>[FIXED] Dialog/menu top rule (#2d7dc3).</summary>
        internal static readonly Color RULE_COLOR = Hex(0x2d7dc3);
        /// <summary>[FIXED] Applied outcome (#2ee572).</summary>
        internal static readonly Color SUCCESS_COLOR = Hex(0x2ee572);
        /// <summary>[FIXED] Refused / send-failure outcome and warnings (#ff9a9e).</summary>
        internal static readonly Color FAILURE_COLOR = Hex(0xff9a9e);
        /// <summary>[FIXED] Dark ink on light fills (#061320).</summary>
        internal static readonly Color INK_COLOR = Hex(0x061320);
        /// <summary>[FIXED] Dialog backdrop (#020b14 at 85%).</summary>
        internal static readonly Color BACKDROP_COLOR = new Color(0x02 / 255f, 0x0b / 255f, 0x14 / 255f, 0.85f);

        // Mockup shell (docs/design/ui-mockups/assets/career.css and tokens.css, touchline direction).
        /// <summary>[FIXED] Small labels, column headings and tags, client pixels at 100% (mockup 13px).</summary>
        internal const int SMALL_SIZE = 13;
        /// <summary>[FIXED] Club name in the top bar and on club badges' cards, client pixels at 100% (mockup 20-22px).</summary>
        internal const int IDENTITY_SIZE = 20;
        /// <summary>[FIXED] Selected club name on New Career, client pixels at 100% (mockup 52px).</summary>
        internal const int TITLE_SIZE = 44;
        /// <summary>[FIXED] Game title on the Main Menu, client pixels at 100% (mockup 124px condensed face; the
        /// built-in font is wider).</summary>
        internal const int BRAND_SIZE = 84;
        /// <summary>[FIXED] Top bar minimum height at 100% text (mockup 60px).</summary>
        internal const int BAR_HEIGHT = 60;
        /// <summary>[FIXED] Footer minimum height at 100% text (mockup 36px).</summary>
        internal const int FOOTER_HEIGHT = 36;
        /// <summary>[FIXED] Pinned action bar minimum height at 100% text (mockup 84px).</summary>
        internal const int ACTION_BAR_HEIGHT = 84;
        /// <summary>[FIXED] Card heading strip minimum height at 100% text (mockup 46px).</summary>
        internal const int CARD_HEADER_HEIGHT = 46;
        /// <summary>[FIXED] Minimum width of the progress button at 100% text (mockup 220px).</summary>
        internal const int PROGRESS_MIN_WIDTH = 220;
        /// <summary>[FIXED] Career menu width at 100% text (mockup 340px; the built-in font is wider).</summary>
        internal const int MENU_WIDTH = 420;
        /// <summary>[FIXED] List row minimum height at 100% text (mockup 48-56px).</summary>
        internal const int LIST_ROW_HEIGHT = 48;
        /// <summary>[FIXED] League row minimum height at 100% text; 20 rows share any taller area (mockup 43px).</summary>
        internal const int TABLE_ROW_HEIGHT = 26;
        /// <summary>[FIXED] Smallest scrolling part of a card at 100% text; below it the page itself scrolls.</summary>
        internal const int SCROLL_MIN_HEIGHT = 110;
        /// <summary>[FIXED] Badge side in a list row at 100% text (mockup 28px).</summary>
        internal const int BADGE_SMALL = 24;
        /// <summary>[FIXED] Badge side on a match card at 100% text (mockup 76px).</summary>
        internal const int BADGE_LARGE = 72;
        /// <summary>[FIXED] Scroll thumb width in client pixels.</summary>
        internal const int SCROLLBAR_WIDTH = 6;
        /// <summary>[FIXED] Side column minimum width at 100% text; three columns fit a 1366-pixel window.</summary>
        internal const int SIDE_COLUMN_MIN = 320;
        /// <summary>[FIXED] Centre column minimum width at 100% text.</summary>
        internal const int CENTRE_COLUMN_MIN = 600;
        /// <summary>[FIXED] Main Menu action column width at 100% text (mockup 428px).</summary>
        internal const int MENU_COLUMN_WIDTH = 480;
        /// <summary>[FIXED] Main Menu emblem diameter in client pixels at 100% text (mockup 270px).</summary>
        internal const int EMBLEM_SIZE = 270;
        /// <summary>[FIXED] Inner circle of the emblem, against the outer one (mockup 148px of 270px).</summary>
        internal const float EMBLEM_INNER_SHARE = 148f / 270f;
        /// <summary>[FIXED] Length of the emblem's cross lines, against the outer circle (mockup 330px of 270px).</summary>
        internal const float EMBLEM_CROSS_SHARE = 330f / 270f;
        /// <summary>[FIXED] Mowing stripes across the emblem's pitch; every second one is tinted (mockup 11% each).</summary>
        internal const int EMBLEM_STRIPES = 9;
        /// <summary>[FIXED] Widest Main Menu pop-up, pixels at 100% text (mockup 520px).</summary>
        internal const int SHEET_WIDTH = 520;
        /// <summary>[FIXED] Widest Load career window, pixels at 100% text.</summary>
        internal const int LOAD_WINDOW_WIDTH = 760;
        /// <summary>[FIXED] Club badge side on a save's card at 100% text.</summary>
        internal const int BADGE_MEDIUM = 56;
        /// <summary>[FIXED] Width of one uniform on New Career, pixels at 100% text.</summary>
        internal const int UNIFORM_WIDTH = 58;
        /// <summary>[FIXED] Height of one uniform on New Career, pixels at 100% text.</summary>
        internal const int UNIFORM_HEIGHT = 40;
        /// <summary>[FIXED] Window size after leaving full screen, share of the display's width and height.</summary>
        internal const float WINDOWED_SHARE = 0.75f;
        /// <summary>[FIXED] Highlighted Main Menu action: the mockup's green (#00ff88) at 18% over the page.</summary>
        internal static readonly Color MENU_GREEN_COLOR = Hex(0x053d33);
        /// <summary>[FIXED] The same under the pointer: 28%.</summary>
        internal static readonly Color MENU_GREEN_HOVER_COLOR = Hex(0x04553d);
        /// <summary>[FIXED] Border of the highlighted Main Menu action: the mockup's green at 46% over its fill.</summary>
        internal static readonly Color MENU_GREEN_LINE_COLOR = Hex(0x03965a);
        /// <summary>[FIXED] Emblem panel (#0b0e13, mockup .hero-frame).</summary>
        internal static readonly Color EMBLEM_COLOR = Hex(0x0b0e13);
        // The emblem's faint colours are stored already mixed with the panel: the project blends in linear space, where
        // the mockup's low opacities come out several times too bright.
        /// <summary>[FIXED] Emblem circle: green at 24% (mockup .system-mark).</summary>
        internal static readonly Color EMBLEM_RING_COLOR = Hex(0x08482f);
        /// <summary>[FIXED] Emblem cross lines: green at 34%.</summary>
        internal static readonly Color EMBLEM_CROSS_COLOR = Hex(0x07603b);
        /// <summary>[FIXED] Emblem mowing stripes: green at 2.5%.</summary>
        internal static readonly Color EMBLEM_STRIPE_COLOR = Hex(0x0b1416);
        /// <summary>[FIXED] Emblem pitch lines and inner circle: white at 7%.</summary>
        internal static readonly Color EMBLEM_LINE_COLOR = Hex(0x1c1f24);
        /// <summary>[FIXED] Absent players named on Career Home; any others are counted on one line.</summary>
        internal const int ATTENTION_PLAYER_COUNT = 3;
        /// <summary>[FIXED] Side of one form letter's square at 100% text (mockup 20px).</summary>
        internal const int FORM_MARK_SIZE = 18;
        /// <summary>[FIXED] Space between two form letters in client pixels (mockup 3px).</summary>
        internal const int FORM_MARK_GAP = 2;
        /// <summary>[FIXED] Text size of a form letter, share of its square.</summary>
        internal const float FORM_TEXT_SHARE = 0.62f;
        /// <summary>[FIXED] Side of a colour sample in the league table's legend at 100% text.</summary>
        internal const int LEGEND_SAMPLE_SIZE = 12;
        /// <summary>[FIXED] Height of the league table's legend bar at 100% text, for each line it wraps to.</summary>
        internal const int LEGEND_HEIGHT = 24;
        /// <summary>[FIXED] Legend and row bar colours in <see cref="ClientApp.CareerTableZone"/> order: none, blue, teal, orange, red.
        /// They keep their meaning whatever colours a club has.</summary>
        internal static readonly Color[] ZONE_COLORS =
            { Color.clear, Hex(0x4c9bff), Hex(0x2fd4c4), Hex(0xff9447), Hex(0xf0525c) };
        /// <summary>[FIXED] Row fills in the same order: the colour at about 22% over the card surface.</summary>
        internal static readonly Color[] ZONE_ROW_COLORS =
            { Hex(0x0b2238), Hex(0x193d64), Hex(0x134957), Hex(0x413b3b), Hex(0x422e41) };
        /// <summary>[FIXED] Hues of the club badges in club-id order (mockup career.js); a stand-in until clubs have colours.</summary>
        internal static readonly int[] BADGE_HUES =
            { 206, 12, 140, 350, 42, 268, 176, 24, 220, 96, 320, 190, 358, 56, 250, 128, 30, 300, 210, 8 };
        /// <summary>[FIXED] Saturation of a club badge (mockup hsl 48% at 32% lightness, as HSV).</summary>
        internal const float BADGE_SATURATION = 0.649f;
        /// <summary>[FIXED] Brightness of a club badge (mockup hsl 48% at 32% lightness, as HSV).</summary>
        internal const float BADGE_BRIGHTNESS = 0.474f;
        /// <summary>[FIXED] Upcoming fixtures listed on Career Home after the next match (mockup 5).</summary>
        internal const int COMING_UP_COUNT = 5;
        /// <summary>[EST] Side of a check box at 100% text.</summary>
        internal const int CHECK_SIZE = 18;
        /// <summary>[EST] Space between a check box's outline and its mark.</summary>
        internal const int CHECK_INSET = 4;
        /// <summary>[EST] Minimum width of the match details on Fixtures.</summary>
        internal const int MATCH_COLUMN_MIN = 480;
        /// <summary>[EST] Width of the fixture list at 100% text: its filters fit on one line, and the details get the rest.</summary>
        internal const int FIXTURE_COLUMN_WIDTH = 728;
        /// <summary>[GT] Lowest height of a week in the calendar: a day, a two-line name and a score, in client pixels.</summary>
        internal const int CALENDAR_ROW_HEIGHT = 88;

        /// <summary>Two lines of small text, so the score sits at one height whether or not an opponent's name wraps.</summary>
        internal const int CALENDAR_NAME_HEIGHT = 34;
        /// <summary>[GT] Room around a calendar day's content, in client pixels.</summary>
        internal const int CALENDAR_DAY_PADDING = 4;
        /// <summary>[GT] Width of the month or season name between its arrows, so that the arrows stay in place.</summary>
        internal const int PERIOD_WIDTH = 140;
        /// <summary>[GT] Smallest width of the squad table's card beside the player details.</summary>
        internal const int SQUAD_COLUMN_MIN = 800;

        /// <summary>[GT] Height of a squad table row, so that a full squad fits a 1080-pixel window.</summary>
        internal const int SQUAD_ROW_HEIGHT = 30;

        /// <summary>[GT] Padding above and below a squad table row's text.</summary>
        internal const int SQUAD_ROW_PADDING = 2;

        /// <summary>[GT] Width of a position tag.</summary>
        internal const int POSITION_TAG_WIDTH = 34;

        /// <summary>[GT] Height of a position tag.</summary>
        internal const int POSITION_TAG_HEIGHT = 20;

        /// <summary>[FIXED] Stars in a full rating.</summary>
        internal const int STAR_COUNT = 5;

        /// <summary>[GT] Side of one rating star.</summary>
        internal const int STAR_SIZE = 14;

        /// <summary>[GT] Texture side of one generated star; larger than any drawn star.</summary>
        internal const int STAR_SPRITE = 32;

        /// <summary>[DERIVED] Inner radius of a regular five-pointed star as a share of the outer radius.</summary>
        internal const float STAR_INNER_SHARE = 0.382f;

        /// <summary>[GT] Room for the words before the stars in the player details.</summary>
        internal const int STAR_TEXT_WIDTH = 76;

        /// <summary>[GT] Height of an attribute row in the player details.</summary>
        internal const int ATTRIBUTE_ROW_HEIGHT = 24;

        /// <summary>[FIXED] Width of the strip at a column's right edge that the mouse can drag, client pixels.</summary>
        internal const int COLUMN_EDGE_WIDTH = 10;
        /// <summary>[FIXED] How much Narrower and Wider change a column, client pixels at 100% text.</summary>
        internal const int COLUMN_WIDTH_STEP = 16;
        /// <summary>[FIXED] Width of the window that arranges columns, client pixels at 100% text.</summary>
        internal const int COLUMNS_WINDOW_WIDTH = 920;

        /// <summary>[FIXED] Bar, footer and column heading surface (#071a2b, mockup --bg-1).</summary>
        internal static readonly Color BAR_COLOR = Hex(0x071a2b);
        /// <summary>[FIXED] Card and bar borders: white at 10% (mockup --line-2) over the card surface.</summary>
        internal static readonly Color CARD_LINE_COLOR = Hex(0x23384c);
        /// <summary>[FIXED] Row separators: white at 6% (mockup --line-1) over the card surface.</summary>
        internal static readonly Color ROW_LINE_COLOR = Hex(0x1a2f44);
        /// <summary>[FIXED] How far the managed club's row is lightened towards white. The mockup's gold would read as a zone.</summary>
        internal const float OWN_ROW_SHARE = 0.16f;
        /// <summary>[FIXED] Neutral club badge fill (#125590); real crests have no owner yet.</summary>
        internal static readonly Color BADGE_COLOR = Hex(0x125590);
        /// <summary>[FIXED] Positive tag fill: green at 12% (mockup --pos-tint) over the card surface.</summary>
        internal static readonly Color POSITIVE_FILL_COLOR = Hex(0x0f3a3f);
        /// <summary>[FIXED] Negative tag fill: red at 12% (mockup --neg-tint) over the card surface.</summary>
        internal static readonly Color NEGATIVE_FILL_COLOR = Hex(0x28273c);
        /// <summary>[FIXED] Neutral tag text (#f5b942, mockup --neu-400).</summary>
        internal static readonly Color NEUTRAL_COLOR = Hex(0xf5b942);
        /// <summary>[FIXED] Neutral tag fill: amber at 12% (mockup --neu-tint) over the card surface.</summary>
        internal static readonly Color NEUTRAL_FILL_COLOR = Hex(0x273439);

        /// <summary>[FIXED] Height of one line of the match bar beyond its text, pixels at any text size.</summary>
        internal const int MATCH_BAR_ROOM = 36;
        /// <summary>[FIXED] Height of a row of the match statistics window, pixels at 100% text.</summary>
        internal const int STATISTIC_ROW_HEIGHT = 30;
        /// <summary>[FIXED] Widest drop-down that holds actions only, pixels at 100% text.</summary>
        internal const int ACTION_MENU_WIDTH = 300;
        /// <summary>[FIXED] Widest line-up drop-down, both sides next to each other, pixels at 100% text.</summary>
        internal const int LINEUP_MENU_WIDTH = 880;
        /// <summary>[FIXED] Side of the colour key next to a team name, pixels at 100% text.</summary>
        internal const int TEAM_KEY_SIZE = 14;
        /// <summary>[FIXED] Widest formation pitch, pixels at 100% text.</summary>
        internal const int FORMATION_MAX_WIDTH = 440;
        /// <summary>[FIXED] Distance on the pitch that a circle covers at least, so circles grow with a large window, metres.</summary>
        internal const float MARKER_LARGE_PITCH_M = 2.4f;
        /// <summary>[FIXED] Diameter of a player circle, pixels at 100% text.</summary>
        internal const int MARKER_SIZE = 26;
        /// <summary>[FIXED] Smallest circle that still shows its shirt number, pixels.</summary>
        internal const float MARKER_NUMBER_MIN = 22f;
        /// <summary>[FIXED] Largest distance on the pitch that one circle may cover, metres.</summary>
        internal const float MARKER_MAX_M = 3.5f;
        /// <summary>[FIXED] Shirt number font size as a share of the circle.</summary>
        internal const float MARKER_TEXT_SHARE = 0.5f;
        /// <summary>[FIXED] Smallest diameter of the ball on the match pitch, share of a player circle.</summary>
        internal const float BALL_SHARE = 0.46f;
        /// <summary>[FIXED] White part of the ball, against its whole size; the rest is the dark rim.</summary>
        internal const float BALL_FILL_SCALE = 0.68f;
        /// <summary>[FIXED] How far right and down of its player a held ball is drawn, share of the circle's diameter.</summary>
        internal const float HELD_BALL_OFFSET = 0.36f;
        /// <summary>[FIXED] Size of the ring around the player with the ball, against the circle.</summary>
        internal const float POSSESSION_RING_SCALE = 1.4f;
        /// <summary>[FIXED] Size of the keyboard-focus ring around a player, against the circle.</summary>
        internal const float FOCUS_RING_SCALE = 1.65f;
        /// <summary>[FIXED] Nearest a formation circle comes to the edge of its pitch, share of the side.</summary>
        internal const float FORMATION_EDGE = 0.07f;
        /// <summary>[FIXED] Largest share of the window height that the bar and the strip may take from the pitch.</summary>
        internal const float PITCH_COVER_MAX = 0.6f;
        /// <summary>[FIXED] Side of the generated circle sprites, pixels.</summary>
        internal const int CIRCLE_SPRITE = 64;
        /// <summary>[FIXED] Line width of the outlined circle sprite, pixels of the sprite.</summary>
        internal const float CIRCLE_LINE = 6f;
        /// <summary>[FIXED] The grass as rendered: it continues the match pitch to the window edges and fills the formation windows.</summary>
        internal static readonly Color SURROUND_COLOR = Hex(0x356c41);
        private static Color Hex(int rgb) => new Color(((rgb >> 16) & 0xff) / 255f, ((rgb >> 8) & 0xff) / 255f, (rgb & 0xff) / 255f, 1f);
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-10-08 | —      | Tagged visual-only skin catalogue. |
// | 1.1     | 2026-10-21 | —      | Gate J J-04: H v0.2 touchline / retro-blue palette, panel/rail/dialog widths and text sizes replace the neutral white skin. |
// | 1.2     | 2026-11-20 | —      | REGION_SCROLL_SHARE for arrow-key scrolling of a focused content region. |
// | 1.3     | 2026-12-27 | —      | Mockup shell: bar, card, list, badge and tag sizes and colours. |
// | 1.4     | 2026-12-28 | —      | Match View bar, drop-downs, movable windows and player circles; the pitch and rail column widths are gone. |
// | 1.5     | 2026-12-29 | —      | PR #607 review: ball size on the match pitch. |
// | 1.6     | 2026-12-29 | —      | Owner review: Main Menu green highlight and emblem colours from the mockup; pop-up sizes. |
// | 1.7     | 2026-12-29 | —      | Uniform size on New Career. |
// | 1.8 | 2026-12-30 | — | Career Home: form marks, named absences, the league table's zone colours and legend, and club badge hues. |
// | 1.9 | 2026-12-31 | — | Load career window width and save card badge. |
// | 1.19 | 2026-12-31 | — | Check boxes and the Fixtures column widths. |
// | 1.20 | 2026-12-31 | — | Month calendar sizes. |
// | 1.21 | 2026-12-31 | — | Squad table, position tag, rating star and attribute row sizes. |
// | 1.22 | 2026-12-31 | — | Column edge, width step and the window that arranges columns. |
#endregion
