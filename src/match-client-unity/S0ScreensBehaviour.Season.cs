// File:     src/match-client-unity/S0ScreensBehaviour.Season.cs
// Created:  2026-12-27
// Modified: 2026-12-31 (places in the tactic; columns the player arranges)
// Modified (prior): 2026-12-31 (Squad: one table with filters, sorting and player details)
// Modified (prior): 2026-12-31 (month calendar; season years; places after the matchday)
// Modified (prior): 2026-12-31 (Fixtures: filters, past seasons and match details)
// Modified (prior): 2026-12-30 (scores of all played fixtures)
// Modified (prior): 2026-12-30 (Career Home and the tabs follow the mockup; dates)
// Modified (prior): 2026-12-29 (injuries and suspensions both from the squad snapshot)
// Modified (prior): 2026-12-28 (drop-down placement shared with Match View)
// Modified (prior): 2026-12-28 (no all-clear without squad data)
// Modified (prior): 2026-12-27
// Author:   —
// Spec:     Interactive Unity client §5-P7 (Career Home, Squad); docs/design/ui-mockups Career Home, Fixtures and Squad;
//           Code Standards #20 §12 rule 1
// Purpose:  The season shell of the mockups: one bar with tabs, date, menu and progress, and card pages for Home,
//           Fixtures and Squad. Reads cached coordinator snapshots only.

using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using TacticalDirector.ClientApp;
using TacticalDirector.SeasonSave;
using TacticalDirector.UiFramework;

namespace TacticalDirector.MatchClientUnity
{
    public sealed partial class S0ScreensBehaviour
    {
        /// <summary>
        /// The bar's tabs in the mockup's order. Fixtures, Transfers and Finances are binding-local states of Career Home,
        /// not catalogue screens.
        /// </summary>
        private enum SeasonPage
        {
            Home,
            Squad,
            Fixtures,
            Transfers,
            Finances
        }

        /// <summary>Which matches the fixture list shows by venue.</summary>
        private enum FixtureVenue
        {
            All,
            Home,
            Away
        }

        /// <summary>The two sides of one fixture: badge, name and a quiet line each, with a score or "v" between.</summary>
        private sealed class MatchPanel
        {
            internal GameObject Root;
            internal Text HomeBadge, HomeName, HomeNote, Centre, AwayBadge, AwayName, AwayNote, When, Venue;
            internal Text[] HomeForm, AwayForm;
        }

        /// <summary>A two-line card row: an optional badge, a title over a quiet note, and a word or tag on the right.</summary>
        private sealed class CareerLine
        {
            internal RectTransform Root;
            internal Text Badge, Title, Note, Aside;
        }

        /// <summary>What one row of the squad table draws besides text; null until its column is first shown.</summary>
        private sealed class SquadRow
        {
            internal Text Position;
            internal Image Ability, Potential;
        }

        /// <summary>One cell of the month calendar. A day without a listed match has no season.</summary>
        private sealed class CalendarDay
        {
            internal GameObject Match;
            internal Text Number, Badge, Name, Venue, Score;
            internal Image Today;
            internal Color Fill;
            internal int? Season;
            internal int Fixture;
        }

        private static readonly float[] ResultShares = { 5f, 2f, 5f };
        private static readonly float[] CompareShares = { 2f, 3f, 2f };
        private static readonly float[] PerformerShares = { 3f, 1f, 5f };
        private static readonly float[] FactShares = { 2f, 3f };
        private static readonly float[] AttributeShares = { 4f, 1f };

        private readonly Button[] _careerTabs = new Button[(int)SeasonPage.Finances + 1];
        private readonly S0PanelGrid[] _careerPages = new S0PanelGrid[(int)SeasonPage.Finances + 1];
        private SeasonPage _careerPage, _careerLocalPage;
        private Selectable _careerPageControl;
        private Button _careerDetailsLink;
        private bool _isCareerCalendarSelected;
        private int _careerSeasonNumber = -1;
        private RectTransform _careerShell;
        private Selectable _careerClubHeading;
        private Text _careerBarBadge, _careerDay, _careerSeasonPlayed, _careerOverview;
        private Button _careerMenuButton, _careerProgress;
        private RectTransform _careerMenu, _careerMenuFrame;
        private ScrollRect _careerMenuScroll;
        private readonly Button[] _careerSaves = new Button[ClientAppConstants.CAREER_MANUAL_SLOT_COUNT];
        private readonly Text[] _careerSaveContents = new Text[ClientAppConstants.CAREER_MANUAL_SLOT_COUNT];

        private MatchPanel _careerNext, _careerLast;
        private Text _careerNextWhen, _careerNextNone, _careerLastNone, _careerOutcome, _careerSoonNone, _careerResultsNone;
        private readonly CareerLine[] _careerAbsent = new CareerLine[S0UiConstants.ATTENTION_PLAYER_COUNT];
        private readonly CareerLine[] _careerSoon = new CareerLine[S0UiConstants.COMING_UP_COUNT];
        private CareerLine _careerObjective;
        private Text _careerMoreAbsent, _careerFit, _careerResultsHeading, _careerFinances;
        private S0TextTable _careerResults;
        private S0ColumnTable _careerTable;
        private string[] _careerTableCells;
        private readonly List<Text> _careerTableBadges = new List<Text>();
        private readonly List<Text[]> _careerTableForms = new List<Text[]>();
        private readonly Text[] _careerZones = new Text[S0UiConstants.ZONE_COLORS.Length];
        private S0FlowRow _careerTableLegend;
        private S0ScrollArea _careerTableArea;

        private Button _careerListView, _careerCalendarView, _careerOlder, _careerNewer, _careerToday;
        private Button _careerFixtureColumns;
        private RectTransform _careerFixtureList, _careerCalendarPanel;
        private readonly List<Button> _careerFixtureRows = new List<Button>();
        private S0ColumnTable _careerFixtureTable;
        private S0ScrollArea _careerFixtureArea;
        private Text _careerFixtureCount, _careerPeriod, _careerCalendarNone, _careerFixtureHeading, _careerFixtureTag, _careerFixtureNone;
        private readonly List<Text> _careerFixtureBadges = new List<Text>();
        private S0FlowRow _careerFixtureViews, _careerFixtureFilters;
        private readonly Button[] _careerVenues = new Button[(int)FixtureVenue.Away + 1];
        private FixtureVenue _careerVenue;
        private Button _careerLeagueFilter;
        private bool _hasLeagueMatches = true;
        private RectTransform _careerFixtureCard, _careerFixtureReport, _careerFixtureOutlook;
        private readonly CareerLine[] _careerHeadlines = new CareerLine[CareerMatchCoverage.HEADLINE_COUNT];
        private readonly string[] _careerHeadlineTexts = new string[CareerMatchCoverage.HEADLINE_COUNT];
        private MatchPanel _careerFixture;
        private S0TextTable _careerCompare;
        private int? _careerFixtureIndex;
        // The finished season on show, by its number; null is the current season.
        private int? _careerPastSeason;
        // Match details was chosen, so the details matter more than the list.
        private bool _isRevealingMatch;
        // The chosen match's day in the month on show, or today's, or null.
        private RectTransform _careerShownDay;
        private (CareerPastSeason past, FixtureVenue venue, bool hasLeague, bool isCalendar, uint month) _careerListed;
        // A day of the month on show; null follows the career's date.
        private uint? _careerCalendarDay;
        private CareerCalendarMonth _careerMonth;
        private readonly List<Button> _careerDayButtons = new List<Button>();
        private readonly List<CalendarDay> _careerDays = new List<CalendarDay>();
        private readonly RectTransform[] _careerWeeks = new RectTransform[CareerCalendarMonth.MAX_WEEKS];
        private S0ScrollArea _careerCalendarArea;

        private CareerSquadList _careerSquadList;
        // The chosen player; the first listed one is on show while this one is not listed.
        private int? _careerPlayerId;
        // Another order or filter starts at the top of the list.
        private bool _isSquadRelisted;
        private readonly List<int> _careerListedPlayers = new List<int>();
        private Button _careerSquadAll;
        private readonly Button[] _careerSquadFilters = new Button[(int)CareerSquadList.Filter.Suspended + 1];
        private readonly List<Button> _careerSquadRows = new List<Button>();
        private readonly List<SquadRow> _careerSquadMarks = new List<SquadRow>();
        private S0FlowRow _careerSquadFilterBar;
        private S0ColumnTable _careerSquadTable;
        private RectTransform _careerPlayerCard;
        private S0ScrollArea _careerSquadArea;
        private Text _careerLineupNote, _careerSquadSummary, _careerSquadNone, _careerPlayerName, _careerPlayerTag;
        private S0TextTable _careerPlayerFacts;
        private Image _careerPlayerAbility, _careerPlayerPotential;
        private readonly S0TextTable[] _careerPlayerAttributes = new S0TextTable[CareerAttributeGroup.All.Count];

        private bool IsCareerMenuOpen => _careerMenu != null && _careerMenu.gameObject.activeInHierarchy;

        private void BuildSeason(GameObject root)
        {
            _careerShell = CareerShell(root);
            BuildSeasonBar();
            AddCareerNotice(_careerShell);
            BuildCareerHome();
            BuildCareerSquad();
            BuildCareerFixtures();
            BuildTextPage(SeasonPage.Transfers, C("transfers"), C("transfers.pending"));
            _careerFinances = BuildTextPage(SeasonPage.Finances, C("finances"), "");
            _careerFinances.lineSpacing = 1.6f;
            _careerOverview = AddCareerFooter(_careerShell);
            BuildSeasonMenu();
            BuildColumnsWindow(_careerShell.parent);
        }

        private void BuildSeasonBar()
        {
            S0FlowRow bar = _ui.ShellBar("Top bar", _careerShell, S0UiConstants.BAR_HEIGHT, true);
            _careerBarBadge = _ui.Badge(bar.transform, S0UiConstants.BADGE_SMALL + S0UiConstants.GAP / 2);
            _careerClubHeading = Heading(bar.transform, "", null, S0UiFactory.TextStyle.Identity);
            Tab(bar.transform, SeasonPage.Home, C("nav.home"), GoHome);
            Tab(bar.transform, SeasonPage.Squad, C("squad"), OpenSquad);
            Tab(bar.transform, SeasonPage.Fixtures, C("schedule.list"), () => OpenLocal(SeasonPage.Fixtures));
            Tab(bar.transform, SeasonPage.Transfers, C("transfers"), () => OpenLocal(SeasonPage.Transfers));
            Tab(bar.transform, SeasonPage.Finances, C("nav.finances"), () => OpenLocal(SeasonPage.Finances));
            // The mockup opens its calendar from the date.
            Button dateButton = RegisterCareerControl(_ui.ContentButton(bar.transform, () => RunCareer(OpenCalendar), S0UiFactory.ControlKind.Secondary), null);
            var datePadding = dateButton.GetComponent<VerticalLayoutGroup>();
            datePadding.padding = new RectOffset(S0UiConstants.PADDING, S0UiConstants.PADDING, S0UiConstants.GAP / 2, S0UiConstants.GAP / 2);
            RectTransform date = _ui.Column("Date", dateButton.transform, 0);
            date.GetComponent<VerticalLayoutGroup>().spacing = 0;
            _careerDay = _ui.Label(date, "", S0UiFactory.TextStyle.Strong);
            _careerSeasonPlayed = _ui.Label(date, "", S0UiFactory.TextStyle.Small);
            _careerDay.alignment = _careerSeasonPlayed.alignment = TextAnchor.UpperRight;
            bar.RightGroup = (RectTransform)dateButton.transform;
            _careerMenuButton = CareerControl(bar.transform, C("menu"), () => _careerMenu.gameObject.SetActive(true), null);
            _careerProgress = CareerControl(bar.transform, "", () => { GoHome(); _career.Progress(); }, null, S0UiFactory.ControlKind.Primary);
            WideAction(_careerProgress);
            // The bar's line runs under the tabs, whose own background would cover it.
            bar.transform.Find("Strip").SetAsLastSibling();
        }

        private void Tab(Transform bar, SeasonPage page, string label, Action open)
        {
            Button tab = CareerControl(bar, label, open, null, S0UiFactory.ControlKind.Tab);
            tab.gameObject.AddComponent<LayoutElement>().minHeight = _ui.Px(S0UiConstants.BAR_HEIGHT);
            tab.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            _careerTabs[(int)page] = tab;
        }

        // The coordinator offers save, progress and quit from Career Home only, so the bar returns there first.
        private void GoHome()
        {
            _careerMenu.gameObject.SetActive(false);
            _careerLocalPage = SeasonPage.Home;
            if (_view.Screen == ClientScreens.CareerSquad) _career.CloseCareerSquad();
        }

        private void OpenLocal(SeasonPage page)
        {
            GoHome();
            _careerLocalPage = page;
        }

        private void OpenSquad()
        {
            GoHome();
            _career.OpenCareerSquad();
        }

        // Shows today and the next match in the month calendar.
        private void OpenCalendar()
        {
            OpenLocal(SeasonPage.Fixtures);
            _isCareerCalendarSelected = true;
            ClearFixtureFilters();
            _careerCalendarDay = null;
        }

        // Shows the latest completed match in the fixture list.
        private void OpenLastMatch()
        {
            CareerHomeViewModel home = _career.Home;
            OpenLocal(SeasonPage.Fixtures);
            _isCareerCalendarSelected = false;
            ClearFixtureFilters();
            _isRevealingMatch = true;
            _careerFixtureIndex = Mathf.Max(0, (home.NextFixtureIndex < 0 ? home.Fixtures.Count : home.NextFixtureIndex) - 1);
        }

        /// <summary>A season page with one card of text.</summary>
        private Text BuildTextPage(SeasonPage page, string title, string text)
        {
            S0PanelGrid grid = SeasonGrid(page, title, out ScrollRect scroll);
            RectTransform card = _ui.Card(title, _ui.GridColumn(grid, "Text column", S0UiConstants.CENTRE_COLUMN_MIN, 1), title, out _, out _);
            Text body = _ui.Label(_ui.Column("Body", card), text);
            CardRegion(card, scroll);
            return body;
        }

        /// <summary>A text link at the right end of a card's heading.</summary>
        private Button HeadingLink(Text aside, string text, Action open, ScrollRect page) =>
            CareerControl(aside.transform.parent, text, open, page, S0UiFactory.ControlKind.Link);

        private void BuildSeasonMenu()
        {
            _careerMenu = _ui.Overlay("Career menu", _careerShell.parent);
            S0UiFactory.Stretch(_careerMenu);
            var outside = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
            outside.callback.AddListener(_ => CloseCareerMenu());
            RectTransform blocker = _ui.Node("Outside", _careerMenu);
            S0UiFactory.Stretch(blocker);
            blocker.gameObject.AddComponent<Image>().color = Color.clear;
            blocker.gameObject.AddComponent<EventTrigger>().triggers.Add(outside);
            _careerMenuFrame = _ui.Node("Menu frame", _careerMenu);
            _careerMenuFrame.anchorMin = _careerMenuFrame.anchorMax = _careerMenuFrame.pivot = Vector2.one;
            _careerMenuFrame.gameObject.AddComponent<Image>().color = S0UiConstants.SURFACE_COLOR;
            RectTransform content = _ui.ScrollColumn(_careerMenuFrame, _careerMenuFrame, out _careerMenuScroll);
            content.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(S0UiConstants.GAP, S0UiConstants.GAP, S0UiConstants.PADDING, S0UiConstants.GAP);
            _ui.Label(content, C("menu.title"), S0UiFactory.TextStyle.Subheading);
            for (int i = 0; i < _careerSaves.Length; i++)
            {
                CareerSaveSlot slot = (CareerSaveSlot)(i + 1);
                _careerSaves[i] = CareerControl(content, _careerText.Text.Format("save." + i, "save", i + 1), () =>
                {
                    CloseCareerMenu();
                    GoHome();
                    _career.SaveTo(slot);
                }, _careerMenuScroll);
                _careerSaveContents[i] = _ui.Label(_careerSaves[i].transform, "", S0UiFactory.TextStyle.Small);
            }

            _ui.Label(content, C("warning"), S0UiFactory.TextStyle.Small);
            CareerControl(content, C("quit"), () => { GoHome(); _career.QuitToMainMenu(); }, _careerMenuScroll);
            _ui.Border(_careerMenuFrame, S0UiConstants.LINE_COLOR, false);
            _careerMenu.gameObject.SetActive(false);
        }

        private void CloseCareerMenu()
        {
            _careerMenu.gameObject.SetActive(false);
            Focus(_careerMenuButton);
        }

        private void LayoutCareerMenu()
        {
            if (IsCareerMenuOpen)
                HangUnder(_careerMenu, _careerMenuButton, _careerMenuFrame, _careerMenuScroll, S0UiConstants.MENU_WIDTH);
        }

        // Hangs a frame under its button, inside the window, and scrolls it when the window is too short. With more
        // room above the button than below, and not enough below, the frame goes above.
        private void HangUnder(RectTransform overlay, Selectable opener, RectTransform frame, ScrollRect scroll, float maximumWidth)
        {
            Rect window = overlay.rect;
            Bounds button = RectTransformUtility.CalculateRelativeRectTransformBounds(overlay, opener.transform);
            float width = Mathf.Min(_ui.Px(maximumWidth), window.width - S0UiConstants.GAP * 2);
            float right = Mathf.Min(Mathf.Max(button.max.x, window.xMin + width + S0UiConstants.GAP), window.xMax - S0UiConstants.GAP);
            float wanted = LayoutUtility.GetPreferredHeight(scroll.content);
            float top = button.min.y - S0UiConstants.GAP / 2;
            float below = top - window.yMin - S0UiConstants.GAP;
            float above = window.yMax - button.max.y - S0UiConstants.GAP - S0UiConstants.GAP / 2;
            bool isAbove = wanted > below && above > below;
            float height = Mathf.Min(wanted, isAbove ? above : below);
            if (isAbove)
                top = button.max.y + S0UiConstants.GAP / 2 + height;
            var size = new Vector2(Mathf.Round(width), Mathf.Round(height));
            var position = new Vector2(Mathf.Round(right - window.xMax), Mathf.Round(top - window.yMax));
            if (frame.sizeDelta != size) frame.sizeDelta = size;
            if (frame.anchoredPosition != position) frame.anchoredPosition = position;
        }

        private S0PanelGrid SeasonGrid(SeasonPage page, string name, out ScrollRect scroll)
        {
            S0PanelGrid grid = _ui.Grid(name, _careerShell, out scroll);
            _careerPages[(int)page] = grid;
            return grid;
        }

        private MatchPanel BuildMatchPanel(Transform card, S0UiFactory.TextStyle centre, bool hasForm = false)
        {
            var panel = new MatchPanel();
            RectTransform body = _ui.Column("Match", card);
            panel.Root = body.gameObject;
            RectTransform sides = _ui.Row("Sides", body, TextAnchor.UpperCenter);
            (panel.HomeBadge, panel.HomeName, panel.HomeNote) = MatchSide(sides, hasForm, out panel.HomeForm);
            panel.Centre = _ui.Label(sides, "", centre);
            panel.Centre.alignment = TextAnchor.MiddleCenter;
            panel.Centre.horizontalOverflow = HorizontalWrapMode.Overflow;
            panel.Centre.gameObject.AddComponent<LayoutElement>().minHeight = _ui.Px(S0UiConstants.BADGE_LARGE);
            (panel.AwayBadge, panel.AwayName, panel.AwayNote) = MatchSide(sides, hasForm, out panel.AwayForm);
            RectTransform foot = _ui.Row("Match facts", body);
            panel.When = _ui.Label(foot, "", S0UiFactory.TextStyle.Secondary);
            Flexible(panel.When, 1);
            panel.Venue = _ui.Label(foot, "", S0UiFactory.TextStyle.Secondary);
            return panel;
        }

        private (Text badge, Text name, Text note) MatchSide(Transform sides, bool hasForm, out Text[] form)
        {
            RectTransform side = _ui.Column("Side", sides, 0);
            var layout = side.GetComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childForceExpandWidth = false;
            var size = side.gameObject.AddComponent<LayoutElement>();
            size.minWidth = size.preferredWidth = 0;
            size.flexibleWidth = 1;
            Text badge = _ui.Badge(side, S0UiConstants.BADGE_LARGE);
            Text name = _ui.Label(side, "", S0UiFactory.TextStyle.Identity);
            Text note = _ui.Label(side, "", S0UiFactory.TextStyle.Small);
            name.alignment = note.alignment = TextAnchor.UpperCenter;
            form = hasForm ? _ui.FormMarks(side, out _) : null;
            return (badge, name, note);
        }

        private static void SetMatch(MatchPanel panel, int homeId, string home, string homeNote, string centre,
            int awayId, string away, string awayNote, string when, string venue)
        {
            S0UiFactory.SetBadge(panel.HomeBadge, home, homeId);
            S0UiFactory.Set(panel.HomeName, home);
            S0UiFactory.Set(panel.HomeNote, homeNote);
            S0UiFactory.Set(panel.Centre, centre);
            S0UiFactory.SetBadge(panel.AwayBadge, away, awayId);
            S0UiFactory.Set(panel.AwayName, away);
            S0UiFactory.Set(panel.AwayNote, awayNote);
            // An empty note would still hold a line's height under the name.
            panel.HomeNote.gameObject.SetActive(homeNote.Length > 0);
            panel.AwayNote.gameObject.SetActive(awayNote.Length > 0);
            S0UiFactory.Set(panel.When, when);
            S0UiFactory.Set(panel.Venue, venue);
        }

        private void SetForm(Text[] marks, IReadOnlyList<CareerFormMark> form)
        {
            for (int i = 0; i < marks.Length; i++)
            {
                GameObject square = marks[i].transform.parent.gameObject;
                square.SetActive(form != null && i < form.Count);
                if (!square.activeSelf) continue;
                CareerFormMark mark = form[i];
                S0UiFactory.Set(marks[i], _careerText.Form(mark));
                marks[i].color = mark == CareerFormMark.Won ? S0UiConstants.SUCCESS_COLOR : mark == CareerFormMark.Lost ? S0UiConstants.FAILURE_COLOR :
                    mark == CareerFormMark.Drawn ? S0UiConstants.NEUTRAL_COLOR : S0UiConstants.SECONDARY_COLOR;
                square.GetComponent<Image>().color = mark == CareerFormMark.Won ? S0UiConstants.POSITIVE_FILL_COLOR :
                    mark == CareerFormMark.Lost ? S0UiConstants.NEGATIVE_FILL_COLOR :
                    mark == CareerFormMark.Drawn ? S0UiConstants.NEUTRAL_FILL_COLOR : S0UiConstants.ROW_LINE_COLOR;
            }
        }

        private IReadOnlyList<CareerFormMark> FormOf(in CareerHomeViewModel home, int clubId)
        {
            int place = home.PositionOf(clubId);
            return place > 0 ? home.TableForm[place - 1] : null;
        }

        private CareerLine BuildLine(string name, Transform list, bool hasBadge, bool hasTag)
        {
            var line = new CareerLine { Root = _ui.ListRow(name, list, S0UiConstants.BAR_HEIGHT) };
            if (hasBadge) line.Badge = _ui.Badge(line.Root, S0UiConstants.BADGE_SMALL + S0UiConstants.GAP / 2);
            RectTransform words = _ui.Column("Words", line.Root, 0);
            words.GetComponent<VerticalLayoutGroup>().spacing = 0;
            Flexible(words, 1);
            // The right-hand word keeps its width and these wrap.
            words.GetComponent<LayoutElement>().preferredWidth = 0;
            line.Title = _ui.Label(words, "", S0UiFactory.TextStyle.Strong);
            line.Note = _ui.Label(words, "", S0UiFactory.TextStyle.Small);
            line.Aside = hasTag ? _ui.Tag(line.Root) : _ui.Label(line.Root, "", S0UiFactory.TextStyle.Secondary);
            return line;
        }

        /// <summary>A card line for when there is nothing to list yet.</summary>
        private Text EmptyLine(Transform card, string text)
        {
            RectTransform box = _ui.Column("Empty", card);
            return _ui.Label(box, text, S0UiFactory.TextStyle.Secondary);
        }

        /// <summary>An <see cref="EmptyLine"/> among a list's rows, whose own background shows the hairlines.</summary>
        private Text RowLine(Transform rows, string text)
        {
            Text line = EmptyLine(rows, text);
            S0UiFactory.Fill((RectTransform)line.transform.parent, S0UiConstants.SURFACE_COLOR);
            return line;
        }

        // Rows on the card surface with a hairline between them.
        private RectTransform LinedColumn(string name, Transform card)
        {
            RectTransform column = _ui.Column(name, card, 0);
            column.GetComponent<VerticalLayoutGroup>().spacing = 1;
            S0UiFactory.Fill(column, S0UiConstants.ROW_LINE_COLOR);
            return column;
        }

        private static void ShowBox(Text label, bool isShown) => label.transform.parent.gameObject.SetActive(isShown);

        private void BuildCareerHome()
        {
            S0PanelGrid grid = SeasonGrid(SeasonPage.Home, "Career home", out ScrollRect page);
            RectTransform left = _ui.GridColumn(grid, "Next column", S0UiConstants.SIDE_COLUMN_MIN, 1);
            RectTransform next = _ui.Card("Next match", left, C("next"), out _, out _careerNextWhen);
            _careerNext = BuildMatchPanel(next, S0UiFactory.TextStyle.Identity, true);
            _careerNext.Venue.gameObject.SetActive(false);
            CareerControl(_careerNext.Venue.transform.parent, C("link.fixtures"), () => OpenLocal(SeasonPage.Fixtures), page, S0UiFactory.ControlKind.Link);
            _careerNextNone = EmptyLine(next, C("complete"));
            CardRegion(next, page);
            RectTransform attention = _ui.Card("Needs attention", left, C("attention"), out _, out Text attentionAside);
            HeadingLink(attentionAside, C("squad"), OpenSquad, page);
            RectTransform lines = LinedColumn("Attention lines", attention);
            for (int i = 0; i < _careerAbsent.Length; i++)
                _careerAbsent[i] = BuildLine("Absent player", lines, false, true);
            _careerMoreAbsent = AttentionLine(lines);
            _careerFit = AttentionLine(lines);
            _careerObjective = BuildLine("Board target", lines, false, true);
            CardRegion(attention, page);
            RectTransform soon = _ui.Card("Coming up", left, C("soon"), out _, out Text soonAside);
            S0UiFactory.Set(soonAside, _careerText.Text.Format("soon.count", "soon.count", S0UiConstants.COMING_UP_COUNT));
            S0ScrollArea soonArea = CareerScroll(soon, grid, page, out RectTransform soonRows);
            _careerSoonNone = RowLine(soonRows, C("soon.none"));
            for (int i = 0; i < _careerSoon.Length; i++)
                _careerSoon[i] = BuildLine("Coming up row", soonRows, true, false);
            CardRegion(soon, page, soonArea);

            RectTransform centre = _ui.GridColumn(grid, "Table column", S0UiConstants.CENTRE_COLUMN_MIN, 2);
            RectTransform table = _ui.Card("League standings", centre, C("table"), out _, out Text tableAside);
            _careerTableCells = new string[CareerTables.League.Count];
            _careerTable = ArrangeableTable("League", "table", CareerTables.League, table, tableAside, page,
                column => column > (int)CareerTables.LeagueColumn.Club, StyleStanding);
            _careerTableArea = TableRows(_careerTable, grid, page, out RectTransform rows);
            rows.name = "Standings rows";
            _careerTableArea.FillsWithRows = true;
            _careerTableLegend = _ui.ShellBar("Table legend", table, S0UiConstants.LEGEND_HEIGHT, false);
            _careerTableLegend.Gap = _ui.Px(S0UiConstants.PADDING);
            for (int zone = 1; zone < _careerZones.Length; zone++)
                _careerZones[zone] = _ui.LegendItem(_careerTableLegend.transform, S0UiConstants.ZONE_COLORS[zone]);
            _ui.Label(_careerTableLegend.transform, C("table.zone.pending"), S0UiFactory.TextStyle.Small);
            _ui.Label(_careerTableLegend.transform, C("table.form.order"), S0UiFactory.TextStyle.Small);
            CardRegion(table, page, _careerTableArea);

            RectTransform right = _ui.GridColumn(grid, "Results column", S0UiConstants.SIDE_COLUMN_MIN, 1);
            RectTransform last = _ui.Card("Last match", right, C("last"), out _, out Text lastAside);
            _careerLast = BuildMatchPanel(last, S0UiFactory.TextStyle.Score);
            _careerOutcome = _ui.Tag(lastAside.transform.parent);
            lastAside.transform.parent.GetComponent<S0FlowRow>().RightGroup = (RectTransform)_careerOutcome.transform.parent;
            _careerLastNone = EmptyLine(last, C("last.none"));
            CardRegion(last, page);
            RectTransform results = _ui.Card("Round results", right, C("results.title"), out _careerResultsHeading, out Text resultsAside);
            _careerDetailsLink = HeadingLink(resultsAside, C("link.details"), OpenLastMatch, page);
            S0ScrollArea resultsArea = CareerScroll(results, grid, page, out RectTransform resultRows);
            _careerResultsNone = RowLine(resultRows, C("results.none"));
            _careerResults = new S0TextTable(_ui, resultRows, "Result row", S0UiConstants.LIST_ROW_HEIGHT, ResultShares);
            CardRegion(results, page, resultsArea);
        }

        private Text AttentionLine(Transform card)
        {
            RectTransform row = _ui.ListRow("Attention line", card, S0UiConstants.LIST_ROW_HEIGHT);
            Text text = _ui.Label(row, "", S0UiFactory.TextStyle.Body);
            Flexible(text, 1);
            return text;
        }

        private void StyleStanding(int row, int column, Text cell)
        {
            cell.color = S0UiConstants.SECONDARY_COLOR;
            switch ((CareerTables.LeagueColumn)column)
            {
                case CareerTables.LeagueColumn.Club:
                    cell.color = S0UiConstants.TEXT_COLOR;
                    _careerTableBadges[row] = HangingBadge(cell);
                    break;
                case CareerTables.LeagueColumn.Points:
                    cell.color = S0UiConstants.TEXT_COLOR;
                    cell.fontStyle = FontStyle.Bold;
                    break;
                case CareerTables.LeagueColumn.Form:
                    _careerTableForms[row] = _ui.FormMarks(cell.transform, out RectTransform form);
                    form.anchorMin = form.anchorMax = form.pivot = new Vector2(0.5f, 0.5f);
                    form.anchoredPosition = Vector2.zero;
                    break;
            }
        }

        // The columns' names, with an arrow on the sorted one.
        private void SetHeadings(S0ColumnTable table, int sorted = -1, string arrow = "")
        {
            foreach (int column in table.Layout.Shown)
            {
                string name = C(table.Layout.Columns[column].HeadingRole);
                table.SetHeading(column, column == sorted ? name + " " + arrow : name, column == sorted);
            }
        }

        private void BuildCareerFixtures()
        {
            S0PanelGrid grid = SeasonGrid(SeasonPage.Fixtures, "Fixtures", out ScrollRect page);
            RectTransform left = _ui.GridColumn(grid, "Fixture column", S0UiConstants.FIXTURE_COLUMN_WIDTH, 0);
            RectTransform card = _ui.Card("Fixture list", left, C("schedule.list"), out _, out _careerFixtureCount);
            _careerFixtureViews = _ui.ShellBar("Fixture views", card, S0UiConstants.BAR_HEIGHT, true);
            Transform views = _careerFixtureViews.transform;
            _careerListView = CareerControl(views, C("schedule.view"), () => _isCareerCalendarSelected = false, page);
            _careerCalendarView = CareerControl(views, C("schedule.calendar"), ShowCalendar, page);
            // The arrows change the season in the list and the month in the calendar.
            _careerOlder = CareerControl(views, C("fixtures.older"), () => ShowPeriod(-1), page);
            _careerPeriod = _ui.Label(views, "", S0UiFactory.TextStyle.Strong);
            _careerPeriod.alignment = TextAnchor.MiddleCenter;
            _careerPeriod.gameObject.AddComponent<LayoutElement>().minWidth = _ui.Px(S0UiConstants.PERIOD_WIDTH);
            _careerNewer = CareerControl(views, C("fixtures.newer"), () => ShowPeriod(1), page);
            _careerToday = CareerControl(views, C("schedule.today"), ShowToday, page);
            _careerFixtureViews.RightGroup = (RectTransform)_careerOlder.transform;
            BuildFixtureFilters(card, page);
            _careerFixtureTable = ArrangeableTable("Fixtures", "schedule.list", CareerTables.Fixtures, card, _careerFixtureCount, page,
                column => column == (int)CareerTables.FixtureColumn.Score || column == (int)CareerTables.FixtureColumn.OpponentPlace, StyleFixture);
            _careerFixtureList = (RectTransform)_careerFixtureTable.View.transform;
            _careerFixtureColumns = _arrangedTables[_arrangedTables.Count - 1].Opener;
            _careerFixtureArea = TableRows(_careerFixtureTable, grid, page, out RectTransform rows);
            _careerFixtureNone = RowLine(rows, C("fixtures.none"));
            BuildCalendar(card, grid, page);

            RectTransform right = _ui.GridColumn(grid, "Match column", S0UiConstants.MATCH_COLUMN_MIN, 1);
            _careerFixtureCard = _ui.Card("Fixture detail", right, "", out _careerFixtureHeading, out Text aside);
            _careerFixtureTag = _ui.Tag(aside.transform.parent);
            aside.transform.parent.GetComponent<S0FlowRow>().RightGroup = (RectTransform)_careerFixtureTag.transform.parent;
            _careerFixture = BuildMatchPanel(_careerFixtureCard, S0UiFactory.TextStyle.Score, true);
            S0ScrollArea area = CareerScroll(_careerFixtureCard, grid, page, out RectTransform details);
            BuildFixtureReport(details);
            _careerFixtureOutlook = _ui.Column("Season so far", details, 0);
            _careerFixtureOutlook.GetComponent<VerticalLayoutGroup>().spacing = 0;
            SectionTitle(_careerFixtureOutlook, C("compare"));
            _careerCompare = new S0TextTable(_ui, LinedColumn("Compare rows", _careerFixtureOutlook), "Compare row",
                S0UiConstants.LIST_ROW_HEIGHT, CompareShares);
            CardRegion(_careerFixtureCard, page, area);
        }

        private void BuildCalendar(RectTransform card, S0PanelGrid grid, ScrollRect page)
        {
            _careerCalendarPanel = _ui.Column("Calendar", card, 0);
            _careerCalendarPanel.GetComponent<VerticalLayoutGroup>().spacing = 0;
            RectTransform titles = _ui.ListRow("Weekdays", _careerCalendarPanel, S0UiConstants.TABLE_ROW_HEIGHT);
            var titleRow = titles.GetComponent<HorizontalLayoutGroup>();
            titleRow.padding = new RectOffset();
            titleRow.spacing = 1;
            var shares = new float[CareerCalendarMonth.DAYS_PER_WEEK];
            for (int i = 0; i < shares.Length; i++) shares[i] = 1f;
            Text[] weekdays = _ui.Cells(titles, shares, S0UiFactory.TextStyle.Small);
            _careerCalendarArea = CareerScroll(_careerCalendarPanel, grid, page, out RectTransform weeks);
            _careerCalendarArea.FillsWithRows = true;
            for (int i = 0; i < _careerWeeks.Length; i++)
            {
                RectTransform week = _ui.Row("Week", weeks, TextAnchor.UpperLeft);
                var layout = week.GetComponent<HorizontalLayoutGroup>();
                layout.spacing = 1;
                layout.childForceExpandHeight = true;
                var size = week.gameObject.AddComponent<LayoutElement>();
                size.minHeight = _ui.Px(S0UiConstants.CALENDAR_ROW_HEIGHT);
                // As in ListRow: the taller of this and the content applies.
                size.layoutPriority = 0;
                _careerWeeks[i] = week;
                for (int day = 0; day < weekdays.Length; day++) AddCalendarDay(week);
            }

            for (int i = 0; i < weekdays.Length; i++)
            {
                weekdays[i].alignment = TextAnchor.MiddleCenter;
                S0UiFactory.Set(weekdays[i], C("weekday." + i));
            }

            _careerCalendarNone = RowLine(_careerCalendarPanel, C("fixtures.none"));
        }

        private void AddCalendarDay(RectTransform week)
        {
            var day = new CalendarDay();
            Button button = RegisterCareerControl(_ui.ContentButton(week, () => RunCareer(() =>
            {
                _careerPastSeason = day.Season == _career.Home.SeasonNumber ? null : day.Season;
                _careerFixtureIndex = day.Fixture;
            }), S0UiFactory.ControlKind.Row), _careerCalendarArea.Scroll);
            button.name = "Day";
            var width = button.gameObject.AddComponent<LayoutElement>();
            width.minWidth = width.preferredWidth = 0;
            width.flexibleWidth = 1;
            int side = S0UiConstants.CALENDAR_DAY_PADDING;
            var layout = button.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(side, side, side, side);
            layout.childAlignment = TextAnchor.UpperLeft;
            layout.childForceExpandWidth = true;
            RectTransform head = _ui.Row("Day heading", button.transform, TextAnchor.UpperLeft);
            head.gameObject.AddComponent<LayoutElement>().minHeight = _ui.Px(S0UiConstants.BADGE_SMALL);
            day.Number = _ui.Label(head, "", S0UiFactory.TextStyle.Small);
            Flexible(day.Number, 1);
            day.Badge = _ui.Badge(head, S0UiConstants.BADGE_SMALL);
            RectTransform match = _ui.Column("Day match", button.transform, 0);
            match.GetComponent<VerticalLayoutGroup>().spacing = 0;
            day.Match = match.gameObject;
            day.Name = _ui.Label(match, "", S0UiFactory.TextStyle.Small);
            day.Name.color = S0UiConstants.TEXT_COLOR;
            day.Name.fontStyle = FontStyle.Bold;
            day.Name.gameObject.AddComponent<LayoutElement>().minHeight = _ui.Px(S0UiConstants.CALENDAR_NAME_HEIGHT);
            RectTransform foot = _ui.Row("Day result", match);
            day.Venue = _ui.Label(foot, "", S0UiFactory.TextStyle.Small);
            Flexible(day.Venue, 1);
            day.Score = _ui.Label(foot, "", S0UiFactory.TextStyle.Small);
            day.Score.fontStyle = FontStyle.Bold;
            day.Today = _ui.Border((RectTransform)button.transform, S0UiConstants.FOCUS_COLOR, false);
            _careerDayButtons.Add(button);
            _careerDays.Add(day);
        }

        private void BuildFixtureFilters(RectTransform card, ScrollRect page)
        {
            _careerFixtureFilters = _ui.ShellBar("Fixture filters", card, S0UiConstants.BAR_HEIGHT, true);
            Transform bar = _careerFixtureFilters.transform;
            for (int i = 0; i < _careerVenues.Length; i++)
            {
                var venue = (FixtureVenue)i;
                _careerVenues[i] = CareerControl(bar, C(venue == FixtureVenue.All ? "fixtures.all" :
                    venue == FixtureVenue.Home ? "home.label" : "away.label"), () => _careerVenue = venue, page);
            }

            _careerLeagueFilter = RegisterCareerControl(_ui.CheckBox(bar, C("fixtures.league"),
                () => RunCareer(() => _hasLeagueMatches = !_hasLeagueMatches)), page);
            // Placeholders until #43 schedules cups: always off, and no keyboard stop.
            foreach (string cup in new[] { "fixtures.cup", "fixtures.europe" })
            {
                Button placeholder = _ui.CheckBox(bar, C(cup), () => { });
                placeholder.interactable = false;
                _ui.SetChecked(placeholder, false);
            }
        }

        // What is known about a played match. Career matches do not record players or statistics yet.
        private void BuildFixtureReport(RectTransform details)
        {
            _careerFixtureReport = _ui.Column("Match report", details, 0);
            _careerFixtureReport.GetComponent<VerticalLayoutGroup>().spacing = 0;
            SectionTitle(_careerFixtureReport, C("fixtures.scorers"));
            RowLine(_careerFixtureReport, C("club.pending"));
            SectionTitle(_careerFixtureReport, C("fixtures.performers"));
            Text[] titles = _ui.Cells(_ui.ListRow("Performer headings", _careerFixtureReport, S0UiConstants.TABLE_ROW_HEIGHT),
                PerformerShares, S0UiFactory.TextStyle.Small);
            SetCells(titles, C("performer.player"), C("performer.rating"), C("performer.highlights"));
            RowLine(_careerFixtureReport, C("club.pending"));
            SectionTitle(_careerFixtureReport, C("fixtures.media"));
            RectTransform lines = LinedColumn("Headlines", _careerFixtureReport);
            string[] outlets = { "media.national", "media.local", "media.club" };
            for (int i = 0; i < _careerHeadlines.Length; i++)
            {
                _careerHeadlines[i] = BuildLine("Headline", lines, false, false);
                S0UiFactory.Set(_careerHeadlines[i].Note, C(outlets[i]));
            }

            SectionTitle(_careerFixtureReport, C("fixtures.statistics"));
            RowLine(_careerFixtureReport, C("club.pending"));
        }

        /// <summary>A quiet bar that names one part of a card.</summary>
        private void SectionTitle(Transform card, string title)
        {
            RectTransform bar = _ui.ListRow("Section title", card, S0UiConstants.TABLE_ROW_HEIGHT + S0UiConstants.GAP);
            bar.GetComponent<Image>().color = S0UiConstants.BAR_COLOR;
            _ui.Label(bar, title, S0UiFactory.TextStyle.Strong);
        }

        private void ClearFixtureFilters()
        {
            _careerFixtureIndex = null;
            _careerPastSeason = null;
            _careerVenue = FixtureVenue.All;
            _hasLeagueMatches = true;
        }

        // The calendar opens on the match that the user chose in the list, or on today.
        private void ShowCalendar()
        {
            if (_isCareerCalendarSelected) return;
            _isCareerCalendarSelected = true;
            CareerHomeViewModel home = _career.Home;
            int shown = ShownSeason(in home);
            bool isPast = shown < home.PastSeasons.Count;
            IReadOnlyList<CareerFixtureView> fixtures = isPast ? home.PastSeasons[shown].Fixtures : home.Fixtures;
            int selected = isPast || _careerFixtureIndex != null ? SelectedFixture(fixtures, isPast ? -1 : home.NextFixtureIndex) : -1;
            _careerCalendarDay = selected < 0 ? (uint?)null : fixtures[selected].WorldDay;
        }

        private void ShowToday()
        {
            _careerCalendarDay = null;
            _careerPastSeason = null;
            _careerFixtureIndex = null;
        }

        private void ShowPeriod(int step)
        {
            if (_isCareerCalendarSelected)
                _careerCalendarDay = step < 0 ? _careerMonth.PreviousMonth : _careerMonth.NextMonth;
            else
                ShowSeason(step);
        }

        // Moves through the finished seasons, oldest first, and then the current one.
        private void ShowSeason(int step)
        {
            CareerHomeViewModel home = _career.Home;
            int season = ShownSeason(in home) + step;
            if (season < 0 || season > home.PastSeasons.Count) return;
            _careerPastSeason = season == home.PastSeasons.Count ? (int?)null : home.PastSeasons[season].SeasonNumber;
            _careerFixtureIndex = null;
        }

        // The index of the season on show in PastSeasons, or its count for the current season.
        private int ShownSeason(in CareerHomeViewModel home)
        {
            for (int i = 0; i < home.PastSeasons.Count; i++)
                if (home.PastSeasons[i].SeasonNumber == _careerPastSeason) return i;
            return home.PastSeasons.Count;
        }

        // Every match of a career is a league match until #43 schedules cups.
        private bool IsListed(in CareerFixtureView fixture) => _hasLeagueMatches &&
            (_careerVenue == FixtureVenue.All || fixture.IsHome == (_careerVenue == FixtureVenue.Home));

        private static void SetCells(Text[] cells, params string[] values)
        {
            for (int i = 0; i < values.Length; i++)
                S0UiFactory.Set(cells[i], values[i]);
        }

        private void BuildCareerSquad()
        {
            S0PanelGrid grid = SeasonGrid(SeasonPage.Squad, "Squad", out ScrollRect page);
            RectTransform left = _ui.GridColumn(grid, "Squad column", S0UiConstants.SQUAD_COLUMN_MIN, 1);
            RectTransform card = _ui.Card("Squad players", left, C("squad.players"), out _, out _careerLineupNote);
            BuildSquadFilters(card, page);
            _careerSquadTable = ArrangeableTable("Squad", "squad.players", CareerTables.Squad, card, _careerLineupNote, page,
                IsCentredInSquad, StylePlayer, column => () => RunCareer(() => ListSquad(_careerSquadList.SortBy((CareerSquadList.Column)column))), "player.pending");
            _careerSquadArea = TableRows(_careerSquadTable, grid, page, out RectTransform rows);
            _careerSquadNone = RowLine(rows, "");
            S0FlowRow foot = _ui.ShellBar("Squad summary", card, S0UiConstants.LEGEND_HEIGHT, false);
            _careerSquadSummary = _ui.Label(foot.transform, "", S0UiFactory.TextStyle.Small);
            CardRegion(card, page, _careerSquadArea);

            RectTransform right = _ui.GridColumn(grid, "Player column", S0UiConstants.MATCH_COLUMN_MIN, 0);
            _careerPlayerCard = _ui.Card("Player detail", right, "", out _careerPlayerName, out Text aside);
            _careerPlayerTag = _ui.Tag(aside.transform.parent);
            aside.transform.parent.GetComponent<S0FlowRow>().RightGroup = (RectTransform)_careerPlayerTag.transform.parent;
            S0ScrollArea area = CareerScroll(_careerPlayerCard, grid, page, out RectTransform details);
            BuildPlayerDetails(details);
            CardRegion(_careerPlayerCard, page, area);
        }

        private void BuildSquadFilters(RectTransform card, ScrollRect page)
        {
            _careerSquadFilterBar = _ui.ShellBar("Squad filters", card, S0UiConstants.BAR_HEIGHT, true);
            Transform bar = _careerSquadFilterBar.transform;
            _careerSquadAll = CareerControl(bar, "", () => ListSquad(_careerSquadList.Everyone()), page);
            for (int i = 0; i < _careerSquadFilters.Length; i++)
            {
                var filter = (CareerSquadList.Filter)i;
                _careerSquadFilters[i] = CareerControl(bar, "", () => ListSquad(_careerSquadList.Toggle(filter)), page);
            }

            _careerSquadFilterBar.RightGroup = (RectTransform)_careerSquadFilters[(int)CareerSquadList.Filter.Available].transform;
        }

        private void ListSquad(CareerSquadList list)
        {
            _careerSquadList = list;
            _isSquadRelisted = true;
        }

        private void BuildPlayerDetails(RectTransform details)
        {
            _careerPlayerFacts = new S0TextTable(_ui, LinedColumn("Player facts", details), "Player fact", S0UiConstants.SQUAD_ROW_HEIGHT, FactShares);
            for (int pair = 0; pair < _careerPlayerAttributes.Length; pair += 2)
            {
                RectTransform row = _ui.Row("Attributes", details, TextAnchor.UpperLeft);
                row.GetComponent<HorizontalLayoutGroup>().spacing = 0;
                S0UiFactory.Fill(row, S0UiConstants.SURFACE_COLOR);
                for (int i = pair; i < pair + 2; i++)
                {
                    RectTransform column = _ui.Column("Attribute group", row, 0);
                    column.GetComponent<VerticalLayoutGroup>().spacing = 0;
                    var width = column.gameObject.AddComponent<LayoutElement>();
                    width.minWidth = width.preferredWidth = 0;
                    width.flexibleWidth = 1;
                    CareerAttributeGroup group = CareerAttributeGroup.All[i];
                    SectionTitle(column, C(group.TitleRole));
                    _careerPlayerAttributes[i] = new S0TextTable(_ui, column, "Attribute", S0UiConstants.ATTRIBUTE_ROW_HEIGHT, AttributeShares);
                    for (int line = 0; line < group.Attributes.Count; line++)
                    {
                        Text[] cells = _careerPlayerAttributes[i].Row(line);
                        S0UiFactory.Set(cells[0], C(group.Attributes[line].role));
                        cells[0].color = S0UiConstants.SECONDARY_COLOR;
                        cells[1].alignment = TextAnchor.MiddleRight;
                        cells[1].fontStyle = FontStyle.Bold;
                    }
                }
            }

            SectionTitle(details, C("club.pending"));
            RowLine(details, C("player.pending"));
        }

        /// <summary>Binds every season page and returns whether the visible page changed.</summary>
        private bool RefreshSeason(ScreenId screen, in CareerHomeViewModel home)
        {
            bool isSeason = IsCareerSeason(screen);
            if (!isSeason || !home.HasCareer)
            {
                _isCareerCalendarSelected = false;
                _careerLocalPage = SeasonPage.Home;
                _careerSquadList = default;
                _careerPlayerId = null;
                _careerSeasonNumber = -1;
                _careerMenu.gameObject.SetActive(false);
                _columnsPopUp.gameObject.SetActive(false);
                if (!isSeason) return false;
            }

            if (home.SeasonNumber != _careerSeasonNumber)
            {
                _careerSeasonNumber = home.SeasonNumber;
                ClearFixtureFilters();
                _careerCalendarDay = null;
            }

            SeasonPage page = screen == ClientScreens.CareerSquad ? SeasonPage.Squad : _careerLocalPage;
            bool changed = page != _careerPage || !_wasCareerSeason;
            if (changed) _careerPageControl = _careerTabs[(int)page];
            _careerPage = page;
            for (int i = 0; i < _careerTabs.Length; i++)
                _ui.SetSelected(_careerTabs[i], i == (int)page);
            for (int i = 0; i < _careerPages.Length; i++)
            {
                // The grid is the scroll content: its page is the host two levels up.
                _careerPages[i].Viewport.parent.gameObject.SetActive(i == (int)page);
            }

            S0UiFactory.Set(_careerClubHeading.GetComponent<Text>(), home.ManagedClubName ?? "");
            S0UiFactory.SetBadge(_careerBarBadge, home.ManagedClubName, home.ManagedClubId);
            _ui.SetButton(_careerProgress, _careerText.Progress(in home));
            _careerProgress.interactable = home.HasCareer && !home.IsProgressBlocked && !_career.IsBusy &&
                home.NextAction != CareerProgressAction.None;
            S0UiFactory.Set(_careerOverview, _careerText.Overview(in home));
            if (!home.HasCareer) return changed;
            S0UiFactory.Set(_careerDay, _careerText.Date("bar.date", home.WorldDay));
            S0UiFactory.Set(_careerSeasonPlayed, _careerText.SeasonPlayed(in home));
            var slots = _career.Load.Slots;
            for (int i = 0; i < _careerSaveContents.Length; i++)
                S0UiFactory.Set(_careerSaveContents[i], slots == null ? "" : _careerText.SlotContents(slots[i + 1]));
            CareerSquadViewModel squad = _career.Squad;
            switch (page)
            {
                case SeasonPage.Home:
                    RefreshCareerHome(in home, in squad);
                    break;
                case SeasonPage.Fixtures:
                    RefreshCareerFixtures(in home);
                    break;
                case SeasonPage.Squad:
                    RefreshCareerSquad(in squad);
                    break;
                case SeasonPage.Transfers:
                    break;
                default:
                    ClubFinancesViewModel finances = _career.Finances;
                    S0UiFactory.Set(_careerFinances, _careerText.Finances(in finances));
                    break;
            }

            return changed;
        }

        // Opening a page shows the row that matters when its list is longer than the card.
        private void RevealCareerRow()
        {
            if (_careerPage == SeasonPage.Home && _careerTableArea.Scroll.enabled && _career.Home.LeaguePosition > 0)
                Reveal(_careerTableArea.Scroll, _careerTable.RowRoot(_career.Home.LeaguePosition - 1));
            if (_careerPage != SeasonPage.Fixtures) return;
            // An earlier Match details may have left the stacked page at the details.
            if (!_isRevealingMatch && !IsFixturesInColumns)
                _outerScrolls[_careerFixtureArea.Scroll].verticalNormalizedPosition = 1f;
            RevealFixture();
            _isRevealingMatch = false;
        }

        private bool IsFixturesInColumns => _careerPages[(int)SeasonPage.Fixtures].IsColumns;

        private void RevealFixture()
        {
            // Stacked columns put the details below the whole list, and only the page scrolls.
            if (_isRevealingMatch && !IsFixturesInColumns)
                Reveal(_outerScrolls[_careerFixtureArea.Scroll], _careerFixtureCard, true);
            if (!IsFixturesInColumns) return;
            if (_isCareerCalendarSelected)
            {
                // A month starts at its first week, unless the chosen match or today is further down.
                _careerCalendarArea.Scroll.verticalNormalizedPosition = 1f;
                Reveal(_careerCalendarArea.Scroll, _careerShownDay);
                return;
            }

            foreach (Button row in _careerFixtureRows)
                if (_focusRoles[row] == S0FocusNavigation.Role.Action && row.gameObject.activeInHierarchy)
                    Reveal(_careerFixtureArea.Scroll, (RectTransform)row.transform);
        }

        // The places are the clubs' league places, or 0 when they mean nothing yet.
        private void SetFixture(MatchPanel panel, string cell, in CareerHomeViewModel home, in CareerFixtureView fixture, string centre,
            string when, int ownPlace, int otherPlace)
        {
            string own = ownPlace > 0 ? _careerText.Place(cell + ".own", ownPlace) : "";
            string other = otherPlace > 0 ? _careerText.Place(cell + ".other", otherPlace) : "";
            if (fixture.IsHome)
                SetMatch(panel, home.ManagedClubId, home.ManagedClubName, own, centre, fixture.OpponentId, fixture.OpponentName, other,
                    when, _careerText.Venue(true));
            else
                SetMatch(panel, fixture.OpponentId, fixture.OpponentName, other, centre, home.ManagedClubId, home.ManagedClubName, own,
                    when, _careerText.Venue(false));
        }

        private void RefreshCareerHome(in CareerHomeViewModel home, in CareerSquadViewModel squad)
        {
            int next = home.NextFixtureIndex;
            _careerNext.Root.SetActive(next >= 0);
            ShowBox(_careerNextNone, next < 0);
            S0UiFactory.Set(_careerNextWhen, next < 0 ? "" :
                _careerText.When("next.when", home.Fixtures[next].WorldDay, home.Fixtures[next].RoundIndex));
            if (next >= 0)
            {
                CareerFixtureView fixture = home.Fixtures[next];
                // Before the first round the table is in club order, so a place would mean nothing.
                bool hasPlaces = home.RoundsPlayed > 0;
                SetFixture(_careerNext, "next", in home, in fixture, C("next.versus"), C(fixture.IsHome ? "next.home" : "next.away"),
                    hasPlaces ? home.LeaguePosition : 0, hasPlaces ? home.PositionOf(fixture.OpponentId) : 0);
                SetForm(_careerNext.HomeForm, FormOf(in home, fixture.IsHome ? home.ManagedClubId : fixture.OpponentId));
                SetForm(_careerNext.AwayForm, FormOf(in home, fixture.IsHome ? fixture.OpponentId : home.ManagedClubId));
            }

            S0UiFactory.Set(_careerObjective.Title, _careerText.BoardTarget(in home));
            S0UiFactory.Set(_careerObjective.Note, _careerText.BoardProgress(in home));
            // Before the first round every club is level, so a verdict would mean nothing.
            S0UiFactory.SetTag(_careerObjective.Aside, home.RoundsPlayed == 0 ? "" : C(home.IsObjectiveOnTrack ? "ontrack" : "offtrack"),
                home.IsObjectiveOnTrack ? S0UiConstants.SUCCESS_COLOR : S0UiConstants.NEUTRAL_COLOR,
                home.IsObjectiveOnTrack ? S0UiConstants.POSITIVE_FILL_COLOR : S0UiConstants.NEUTRAL_FILL_COLOR);
            // Home may be an older snapshot than the squad, so absences come from the squad.
            int absent = 0;
            for (int i = 0; squad.HasSquad && i < squad.Players.Count; i++)
            {
                CareerSquadViewModel.Player player = squad.Players[i];
                if (!player.HasAbsence || absent++ >= _careerAbsent.Length) continue;
                CareerLine line = _careerAbsent[absent - 1];
                S0UiFactory.Set(line.Title, player.Name);
                S0UiFactory.Set(line.Note, _careerText.AbsenceNote(in squad, in player));
                S0UiFactory.SetTag(line.Aside, C(player.IsInjured ? "attention.injured" : "attention.suspended"),
                    S0UiConstants.FAILURE_COLOR, S0UiConstants.NEGATIVE_FILL_COLOR);
            }

            for (int i = 0; i < _careerAbsent.Length; i++)
                _careerAbsent[i].Root.gameObject.SetActive(i < absent);
            int more = Mathf.Max(0, absent - _careerAbsent.Length);
            ShowBox(_careerMoreAbsent, more > 0);
            S0UiFactory.Set(_careerMoreAbsent, _careerText.Text.Format("attention.more", "attention.more", more));
            string availability = _careerText.AvailabilityNote(in squad);
            ShowBox(_careerFit, availability.Length > 0);
            S0UiFactory.Set(_careerFit, availability);

            int soon = 0;
            for (int i = next + 1; next >= 0 && i < home.Fixtures.Count && soon < S0UiConstants.COMING_UP_COUNT; i++, soon++)
            {
                CareerFixtureView fixture = home.Fixtures[i];
                CareerLine line = _careerSoon[soon];
                S0UiFactory.SetBadge(line.Badge, fixture.OpponentName, fixture.OpponentId);
                S0UiFactory.Set(line.Title, fixture.OpponentName);
                S0UiFactory.Set(line.Note, _careerText.When("soon." + soon, fixture.WorldDay, fixture.RoundIndex));
                S0UiFactory.Set(line.Aside, _careerText.Venue(fixture.IsHome));
            }

            for (int i = 0; i < _careerSoon.Length; i++)
                _careerSoon[i].Root.gameObject.SetActive(i < soon);
            ShowBox(_careerSoonNone, soon == 0);
            RefreshCareerTable(in home);

            bool hasLast = home.TryGetLastMatch(out CareerFixtureResult last);
            _careerLast.Root.SetActive(hasLast);
            ShowBox(_careerLastNone, !hasLast);
            if (hasLast)
            {
                MatchResult result = last.Result;
                // Quick results record no scorers yet, so their line is a placeholder.
                SetMatch(_careerLast, result.HomeClubId, last.HomeClubName, "", _careerText.Score("last", in result),
                    result.AwayClubId, last.AwayClubName, "", C("last.scorers"), C("club.pending"));
                SetOutcome(_careerOutcome, in result, home.ManagedClubId);
            }
            else
                S0UiFactory.SetTag(_careerOutcome, "", S0UiConstants.NEUTRAL_COLOR, S0UiConstants.NEUTRAL_FILL_COLOR);

            S0UiFactory.Set(_careerResultsHeading, _careerText.ResultsHeading(in home));
            for (int i = 0; i < home.LatestRoundResults.Count; i++)
            {
                CareerFixtureResult row = home.LatestRoundResults[i];
                MatchResult result = row.Result;
                Text[] cells = _careerResults.Row(i);
                bool isOwn = result.HomeClubId == home.ManagedClubId || result.AwayClubId == home.ManagedClubId;
                SetCells(cells, row.HomeClubName, _careerText.Score("result." + i, in result), row.AwayClubName);
                cells[0].fontStyle = cells[2].fontStyle = isOwn ? FontStyle.Bold : FontStyle.Normal;
                cells[1].alignment = TextAnchor.MiddleCenter;
                cells[1].fontStyle = FontStyle.Bold;
                cells[2].alignment = TextAnchor.MiddleRight;
                _careerResults.Highlight(i, isOwn);
            }

            _careerResults.Trim(home.LatestRoundResults.Count);
            ShowBox(_careerResultsNone, home.LatestRoundResults.Count == 0);
            _careerDetailsLink.gameObject.SetActive(home.LatestRoundResults.Count > 0);
        }

        private void SetOutcome(Text tag, in MatchResult result, int clubId)
        {
            int difference = OwnDifference(in result, clubId);
            S0UiFactory.SetTag(tag, _careerText.Outcome(in result, clubId), OutcomeColor(difference), OutcomeFill(difference));
        }

        private static Color OutcomeFill(int difference) => difference > 0 ? S0UiConstants.POSITIVE_FILL_COLOR :
            difference < 0 ? S0UiConstants.NEGATIVE_FILL_COLOR : S0UiConstants.NEUTRAL_FILL_COLOR;

        // The badge hangs in the gap to the left of a name, so a row still has one child per column.
        private Text HangingBadge(Text name)
        {
            Text badge = _ui.Badge(name.transform, S0UiConstants.BADGE_SMALL);
            var square = (RectTransform)badge.transform.parent;
            square.anchorMin = square.anchorMax = new Vector2(0, 0.5f);
            square.pivot = new Vector2(1, 0.5f);
            square.anchoredPosition = new Vector2(-S0UiConstants.GAP, 0);
            return badge;
        }

        private void RefreshCareerTable(in CareerHomeViewModel home)
        {
            while (_careerTable.RowCount < home.Table.Count)
            {
                _careerTableBadges.Add(null);
                _careerTableForms.Add(null);
                _careerTable.AddRow(_ui.ColumnListRow("Standings row", _careerTableArea.Scroll.content, _careerTable, S0UiConstants.TABLE_ROW_HEIGHT, true));
            }

            _careerTable.Arrange(home.Table.Count);
            SetHeadings(_careerTable);
            for (int i = 0; i < home.Table.Count; i++)
            {
                _careerText.WriteTableRow(in home, i, _careerTableCells);
                S0UiFactory.SetBadge(_careerTableBadges[i], home.TableClubNames[i], home.Table[i].ClubId);
                bool isManaged = home.Table[i].ClubId == home.ManagedClubId;
                foreach (int column in _careerTable.Layout.Shown)
                {
                    if (column == (int)CareerTables.LeagueColumn.Form)
                    {
                        SetForm(_careerTableForms[i], home.TableForm[i]);
                        continue;
                    }

                    Text cell = _careerTable.Cell(i, column);
                    S0UiFactory.Set(cell, _careerTableCells[column]);
                    // The lighter row needs the stronger text colour, above all in a coloured place.
                    if (column == (int)CareerTables.LeagueColumn.Club)
                        cell.fontStyle = isManaged ? FontStyle.Bold : FontStyle.Normal;
                    else if (column != (int)CareerTables.LeagueColumn.Points)
                        cell.color = isManaged ? S0UiConstants.TEXT_COLOR : S0UiConstants.SECONDARY_COLOR;
                }

                int zone = (int)home.ZoneOf(i + 1);
                _careerTable.Mark(i, S0UiConstants.ZONE_ROW_COLORS[zone], S0UiConstants.ZONE_COLORS[zone], isManaged);
            }

            for (int i = 0; i < _careerTable.RowCount; i++)
                _careerTable.RowRoot(i).gameObject.SetActive(i < home.Table.Count);
            for (int zone = 1; zone < _careerZones.Length; zone++)
            {
                var kind = (CareerTableZone)zone;
                if (home.TryGetZone(kind, out int first, out int last))
                    S0UiFactory.Set(_careerZones[zone], _careerText.Zone(kind, first, last));
            }

            // A league too short for the coloured places has nothing to explain.
            _careerTableLegend.gameObject.SetActive(home.TryGetZone(CareerTableZone.Relegation, out _, out _));
        }

        private void RefreshCareerFixtures(in CareerHomeViewModel home)
        {
            _ui.SetSelected(_careerListView, !_isCareerCalendarSelected);
            _ui.SetSelected(_careerCalendarView, _isCareerCalendarSelected);
            _careerFixtureList.gameObject.SetActive(!_isCareerCalendarSelected);
            _careerFixtureColumns.gameObject.SetActive(!_isCareerCalendarSelected);
            _careerCalendarPanel.gameObject.SetActive(_isCareerCalendarSelected);
            _careerToday.gameObject.SetActive(_isCareerCalendarSelected);
            int shown = ShownSeason(in home);
            CareerPastSeason past = shown < home.PastSeasons.Count ? home.PastSeasons[shown] : null;
            IReadOnlyList<CareerFixtureView> fixtures = past?.Fixtures ?? home.Fixtures;
            // A month can lie in another season than the selected match, so the calendar has no season summary.
            S0UiFactory.Set(_careerFixtureCount, _isCareerCalendarSelected ? "" : past == null
                ? _careerText.Text.Format("fixtures.count", "fixtures.count", home.RoundsPlayed, home.RoundCount)
                : _careerText.Text.Format("fixtures.finished", "fixtures.finished", _careerText.Place("fixtures.place", past.FinalPlaceOf(home.ManagedClubId))));
            _careerMonth = CareerCalendarMonth.At(in home, _careerCalendarDay ?? home.WorldDay);
            if (_isCareerCalendarSelected)
            {
                S0UiFactory.Set(_careerPeriod, _careerText.Month(in _careerMonth));
                RefreshPaging(_careerOlder, _careerMonth.HasPrevious, _careerNewer, _careerMonth.HasNext, _careerToday);
            }
            else
            {
                S0UiFactory.Set(_careerPeriod, past == null ? _careerText.SeasonName("fixtures.season", in home) :
                    _careerText.SeasonName("fixtures.season", past.FirstDay, past.LastDay));
                RefreshPaging(_careerOlder, shown > 0, _careerNewer, shown < home.PastSeasons.Count, _careerListView);
            }

            for (int i = 0; i < _careerVenues.Length; i++)
                _ui.SetSelected(_careerVenues[i], i == (int)_careerVenue);
            _ui.SetChecked(_careerLeagueFilter, _hasLeagueMatches);
            int next = past == null ? home.NextFixtureIndex : -1;
            int selected = SelectedFixture(fixtures, next);
            while (_careerFixtureRows.Count < fixtures.Count) AddFixtureRow(_careerFixtureRows.Count);
            _careerFixtureTable.Arrange(fixtures.Count);
            SetHeadings(_careerFixtureTable);
            for (int i = 0; i < fixtures.Count; i++)
            {
                CareerFixtureView fixture = fixtures[i];
                SetFixtureRow(i, in fixture, in home, i == next);
                _careerFixtureRows[i].gameObject.SetActive(IsListed(in fixture));
                _ui.SetSelectedRow(_careerFixtureRows[i], i == selected);
            }

            for (int i = fixtures.Count; i < _careerFixtureRows.Count; i++)
                _careerFixtureRows[i].gameObject.SetActive(false);
            RovingTabStop(_careerFixtureRows, selected);
            ShowBox(_careerFixtureNone, selected < 0);
            _careerFixtureCard.gameObject.SetActive(selected >= 0);
            if (selected >= 0) RefreshFixtureDetail(in home, fixtures, selected);
            if (_isCareerCalendarSelected)
            {
                RefreshCalendar(in home, past?.SeasonNumber ?? home.SeasonNumber, selected);
                ShowBox(_careerCalendarNone, selected < 0);
            }

            // Another season or filter is another list, so it opens on its own selected match.
            var list = (past, _careerVenue, _hasLeagueMatches, _isCareerCalendarSelected, _isCareerCalendarSelected ? _careerMonth.FirstDay : 0U);
            if (_careerListed == list) return;
            _careerListed = list;
            SettleCareerLayout();
            RevealFixture();
        }

        private void RefreshCalendar(in CareerHomeViewModel home, int selectedSeason, int selectedFixture)
        {
            for (int i = 0; i < _careerDays.Count; i++)
            {
                CalendarDay day = _careerDays[i];
                int number = _careerMonth.DayOfMonthAt(i);
                day.Season = null;
                bool isToday = number > 0 && _careerMonth.CellOf(home.WorldDay) == i;
                S0UiFactory.Set(day.Number, number == 0 ? "" : _careerText.Text.Format("day." + i, "fixtures.number", number));
                day.Number.color = isToday ? S0UiConstants.FOCUS_COLOR : S0UiConstants.SECONDARY_COLOR;
                day.Number.fontStyle = isToday ? FontStyle.Bold : FontStyle.Normal;
                day.Today.enabled = isToday;
            }

            for (int i = 0; i < _careerWeeks.Length; i++)
                _careerWeeks[i].gameObject.SetActive(i < _careerMonth.WeekCount);
            // A month between two seasons may hold matches of both.
            foreach (CareerPastSeason past in home.PastSeasons)
                if (past.LastDay >= _careerMonth.FirstDay && past.FirstDay <= _careerMonth.LastDay)
                    SetCalendarMatches(in home, past.SeasonNumber, past.Fixtures, -1);
            SetCalendarMatches(in home, home.SeasonNumber, home.Fixtures, home.NextFixtureIndex);
            int stop = -1, shown = _careerMonth.CellOf(home.WorldDay);
            for (int i = 0; i < _careerDays.Count; i++)
            {
                CalendarDay day = _careerDays[i];
                bool hasMatch = day.Season != null;
                bool isSelected = hasMatch && day.Season == selectedSeason && day.Fixture == selectedFixture;
                if (isSelected) shown = i;
                if (isSelected || (hasMatch && stop < 0)) stop = i;
                day.Match.SetActive(hasMatch);
                day.Badge.transform.parent.gameObject.SetActive(hasMatch);
                _careerDayButtons[i].interactable = hasMatch && !_career.IsBusy;
                if (hasMatch)
                {
                    _ui.SetSelectedFill(_careerDayButtons[i], isSelected, day.Fill, S0UiConstants.PRESSED_COLOR);
                    continue;
                }

                Color fill = _careerMonth.DayOfMonthAt(i) == 0 ? S0UiConstants.SUNKEN_COLOR : S0UiConstants.SURFACE_COLOR;
                _ui.SetSelectedFill(_careerDayButtons[i], false, fill, fill);
            }

            _careerShownDay = shown < 0 ? null : (RectTransform)_careerDayButtons[shown].transform;
            RovingTabStop(_careerDayButtons, stop);
        }

        private void SetCalendarMatches(in CareerHomeViewModel home, int season, IReadOnlyList<CareerFixtureView> fixtures, int next)
        {
            for (int i = 0; i < fixtures.Count; i++)
            {
                CareerFixtureView fixture = fixtures[i];
                int cell = _careerMonth.CellOf(fixture.WorldDay);
                if (cell < 0 || !IsListed(in fixture)) continue;
                CalendarDay day = _careerDays[cell];
                day.Season = season;
                day.Fixture = i;
                MatchResult result = fixture.Result;
                int difference = OwnDifference(in result, home.ManagedClubId);
                S0UiFactory.SetBadge(day.Badge, fixture.OpponentName, fixture.OpponentId);
                S0UiFactory.Set(day.Name, fixture.OpponentName);
                S0UiFactory.Set(day.Venue, _careerText.Venue(fixture.IsHome));
                S0UiFactory.Set(day.Score, ScoreCell("day.score." + cell, in fixture, in home, i == next));
                day.Score.color = ScoreColor(in fixture, in home, i == next);
                day.Fill = fixture.IsPlayed ? OutcomeFill(difference) : S0UiConstants.RAISED_COLOR;
            }
        }

        // The user's choice if the filters show it; otherwise the next match, or the last one shown when none is left.
        private int SelectedFixture(IReadOnlyList<CareerFixtureView> fixtures, int next)
        {
            if (_careerFixtureIndex is int chosen && chosen < fixtures.Count)
            {
                CareerFixtureView choice = fixtures[chosen];
                if (IsListed(in choice)) return chosen;
            }

            int last = -1;
            for (int i = 0; i < fixtures.Count; i++)
            {
                CareerFixtureView fixture = fixtures[i];
                if (!IsListed(in fixture)) continue;
                last = i;
                if (next >= 0 && i >= next) break;
            }

            return last;
        }

        private void AddFixtureRow(int index)
        {
            Button row = RegisterCareerControl(_ui.ColumnRowButton(_careerFixtureArea.Scroll.content, _careerFixtureTable,
                () => RunCareer(() => _careerFixtureIndex = index), out S0ColumnRow cells), _careerFixtureArea.Scroll);
            row.interactable = !_career.IsBusy;
            row.gameObject.AddComponent<LayoutElement>().minHeight = _ui.Px(S0UiConstants.LIST_ROW_HEIGHT);
            _careerFixtureRows.Add(row);
            _careerFixtureBadges.Add(null);
            _careerFixtureTable.AddRow(cells);
        }

        private void StyleFixture(int row, int column, Text cell)
        {
            bool isOpponent = column == (int)CareerTables.FixtureColumn.Opponent;
            if (isOpponent) _careerFixtureBadges[row] = HangingBadge(cell);
            if (isOpponent || column == (int)CareerTables.FixtureColumn.Score)
                cell.fontStyle = FontStyle.Bold;
            else
                cell.color = S0UiConstants.SECONDARY_COLOR;
        }

        private void SetFixtureRow(int index, in CareerFixtureView fixture, in CareerHomeViewModel home, bool isNext)
        {
            foreach (int column in _careerFixtureTable.Layout.Shown)
                _careerFixtureTable.Set(index, column, FixtureCell(index, (CareerTables.FixtureColumn)column, in fixture, in home, isNext));
            S0UiFactory.SetBadge(_careerFixtureBadges[index], fixture.OpponentName, fixture.OpponentId);
            const int SCORE = (int)CareerTables.FixtureColumn.Score;
            if (_careerFixtureTable.Layout.IsShown(SCORE))
                _careerFixtureTable.Cell(index, SCORE).color = ScoreColor(in fixture, in home, isNext);
        }

        private string FixtureCell(int index, CareerTables.FixtureColumn column, in CareerFixtureView fixture, in CareerHomeViewModel home, bool isNext)
        {
            switch (column)
            {
                case CareerTables.FixtureColumn.Score: return ScoreCell("fixture.score." + index, in fixture, in home, isNext);
                case CareerTables.FixtureColumn.Opponent: return fixture.OpponentName;
                case CareerTables.FixtureColumn.Venue: return _careerText.Venue(fixture.IsHome);
                case CareerTables.FixtureColumn.Matchday: return _careerText.Text.Format("fixture.round." + index, "fixtures.number", fixture.RoundIndex + 1);
                case CareerTables.FixtureColumn.Date: return _careerText.Date("fixture.date." + index, fixture.WorldDay);
                case CareerTables.FixtureColumn.Weekday: return C("weekday." + CareerDate.FromWorldDay(fixture.WorldDay).Weekday);
                case CareerTables.FixtureColumn.Competition: return C("fixtures.league");
                default:
                    int place = OpponentPlace(in fixture, in home);
                    return place > 0 ? _careerText.Text.Format("fixture.place." + index, "fixtures.number", place) : C("club.blank");
            }
        }

        // A played match shows the place it left the club in; an upcoming one shows today's. Before the first round the
        // table is in club order, so a place would mean nothing.
        private static int OpponentPlace(in CareerFixtureView fixture, in CareerHomeViewModel home) =>
            fixture.IsPlayed ? fixture.OpponentPlaceAfter : home.RoundsPlayed > 0 ? home.PositionOf(fixture.OpponentId) : 0;

        // The score, or what stands in its place before the match.
        private string ScoreCell(string cell, in CareerFixtureView fixture, in CareerHomeViewModel home, bool isNext)
        {
            MatchResult result = fixture.Result;
            return fixture.IsPlayed ? _careerText.Score(cell, in result) :
                C(!isNext ? "club.blank" : fixture.WorldDay == home.WorldDay ? "schedule.matchday" : "fixtures.next");
        }

        private static Color ScoreColor(in CareerFixtureView fixture, in CareerHomeViewModel home, bool isNext)
        {
            MatchResult result = fixture.Result;
            return fixture.IsPlayed ? OutcomeColor(OwnDifference(in result, home.ManagedClubId)) :
                isNext ? S0UiConstants.ACCENT_COLOR : S0UiConstants.SECONDARY_COLOR;
        }

        private static int OwnDifference(in MatchResult result, int clubId) =>
            result.AwayClubId == clubId ? result.AwayGoals - result.HomeGoals : result.HomeGoals - result.AwayGoals;

        private static Color OutcomeColor(int difference) => difference > 0 ? S0UiConstants.SUCCESS_COLOR :
            difference < 0 ? S0UiConstants.FAILURE_COLOR : S0UiConstants.NEUTRAL_COLOR;

        private void RefreshFixtureDetail(in CareerHomeViewModel home, IReadOnlyList<CareerFixtureView> fixtures, int index)
        {
            CareerFixtureView fixture = fixtures[index];
            MatchResult result = fixture.Result;
            SetFixture(_careerFixture, "fixture", in home, in fixture, fixture.IsPlayed ? _careerText.Score("fixture.score", in result) : C("next.versus"),
                _careerText.Date("fixture.when", fixture.WorldDay),
                fixture.IsPlayed ? fixture.PlaceAfter : home.RoundsPlayed > 0 ? home.LeaguePosition : 0, OpponentPlace(in fixture, in home));
            _careerFixture.Centre.color = fixture.IsPlayed ? OutcomeColor(OwnDifference(in result, home.ManagedClubId)) : S0UiConstants.TEXT_COLOR;
            S0UiFactory.Set(_careerFixtureHeading, _careerText.Text.Format("fixture.heading", "fixtures.heading", fixture.RoundIndex + 1));
            if (fixture.IsPlayed)
                SetOutcome(_careerFixtureTag, in result, home.ManagedClubId);
            else
                S0UiFactory.SetTag(_careerFixtureTag, fixture.WorldDay != home.WorldDay && index == home.NextFixtureIndex ? C("fixtures.next") :
                    _careerText.FixtureStatus("fixture.tag", in fixture, home.ManagedClubId, home.WorldDay),
                    S0UiConstants.TEXT_COLOR, S0UiConstants.NEUTRAL_FILL_COLOR);
            _careerFixtureReport.gameObject.SetActive(fixture.IsPlayed);
            _careerFixtureOutlook.gameObject.SetActive(!fixture.IsPlayed);
            // Form is what the clubs bring into a match that is still to be played.
            int homeId = fixture.IsHome ? home.ManagedClubId : fixture.OpponentId, awayId = fixture.IsHome ? fixture.OpponentId : home.ManagedClubId;
            SetForm(_careerFixture.HomeForm, fixture.IsPlayed ? null : FormOf(in home, homeId));
            SetForm(_careerFixture.AwayForm, fixture.IsPlayed ? null : FormOf(in home, awayId));
            if (fixture.IsPlayed)
            {
                CareerMatchCoverage.Write(_careerText, home.ManagedClubName, fixtures, index, _careerHeadlineTexts);
                for (int i = 0; i < _careerHeadlines.Length; i++)
                    S0UiFactory.Set(_careerHeadlines[i].Title, _careerHeadlineTexts[i]);
                return;
            }

            int left = home.PositionOf(homeId), right = home.PositionOf(awayId);
            if (left == 0 || right == 0)
            {
                _careerFixtureOutlook.gameObject.SetActive(false);
                return;
            }

            LeagueTableRow first = home.Table[left - 1], second = home.Table[right - 1];
            Compare(0, _careerText.Text.Format("compare.left", "fixtures.number", first.Points), C("compare.points"),
                _careerText.Text.Format("compare.right", "fixtures.number", second.Points));
            Compare(1, _careerText.PerMatch("compare.left.for", first.GoalsFor, first.Played), C("compare.goals_for"),
                _careerText.PerMatch("compare.right.for", second.GoalsFor, second.Played));
            Compare(2, _careerText.PerMatch("compare.left.against", first.GoalsAgainst, first.Played), C("compare.goals_against"),
                _careerText.PerMatch("compare.right.against", second.GoalsAgainst, second.Played));
        }

        private void Compare(int row, string left, string label, string right)
        {
            Text[] cells = _careerCompare.Row(row);
            SetCells(cells, left, label, right);
            cells[0].alignment = cells[1].alignment = cells[2].alignment = TextAnchor.MiddleCenter;
            cells[0].fontStyle = cells[2].fontStyle = FontStyle.Bold;
            cells[1].color = S0UiConstants.SECONDARY_COLOR;
        }

        // A disabled end control passes focus to its fallback, so a keyboard user is never left on it.
        private void RefreshPaging(Button previous, bool hasPrevious, Button next, bool hasNext, Button fallback)
        {
            bool canBrowse = _career.IsInitialized && !_career.IsBusy;
            GameObject selected = EventSystem.current?.currentSelectedGameObject;
            previous.interactable = canBrowse && hasPrevious;
            next.interactable = canBrowse && hasNext;
            if (canBrowse && ((!hasPrevious && selected == previous.gameObject) || (!hasNext && selected == next.gameObject)))
                Focus(fallback);
        }

        private void RefreshCareerSquad(in CareerSquadViewModel squad)
        {
            // A list cannot stay sorted by a column that nobody sees.
            if (!_careerSquadTable.Layout.IsShown((int)_careerSquadList.SortedBy) && _careerSquadList.SortedBy != CareerSquadList.Column.Lineup)
                ListSquad(_careerSquadList.SortBy(CareerSquadList.Column.Lineup));
            _careerSquadList.Write(in squad, _careerListedPlayers);
            S0UiFactory.Set(_careerLineupNote, _careerText.LineupNote(in squad));
            S0UiFactory.Set(_careerSquadSummary, _careerText.SquadSummary(in squad));
            int shown = 0;
            for (int i = 0; i < _careerListedPlayers.Count; i++)
                if (squad.Players[_careerListedPlayers[i]].Id == _careerPlayerId)
                    shown = i;
            while (_careerSquadRows.Count < _careerListedPlayers.Count) AddSquadRow(_careerSquadRows.Count);
            _careerSquadTable.Arrange(_careerListedPlayers.Count);
            RefreshSquadControls(in squad);
            for (int i = 0; i < _careerListedPlayers.Count; i++)
            {
                CareerSquadViewModel.Player player = squad.Players[_careerListedPlayers[i]];
                SetSquadRow(i, in squad, in player);
                _careerSquadRows[i].gameObject.SetActive(true);
                _ui.SetSelectedRow(_careerSquadRows[i], i == shown);
            }

            for (int i = _careerListedPlayers.Count; i < _careerSquadRows.Count; i++)
                _careerSquadRows[i].gameObject.SetActive(false);
            RovingTabStop(_careerSquadRows, shown);
            bool hasPlayers = _careerListedPlayers.Count > 0;
            ShowBox(_careerSquadNone, !hasPlayers);
            S0UiFactory.Set(_careerSquadNone, C(squad.HasSquad ? "squad.none" : "squad.missing"));
            _careerPlayerCard.gameObject.SetActive(hasPlayers);
            if (hasPlayers)
            {
                CareerSquadViewModel.Player player = squad.Players[_careerListedPlayers[shown]];
                RefreshPlayerDetails(in squad, in player);
            }

            if (!_isSquadRelisted) return;
            _isSquadRelisted = false;
            SettleCareerLayout();
            if (_careerSquadArea.Scroll.enabled) _careerSquadArea.Scroll.verticalNormalizedPosition = 1f;
        }

        private void RefreshSquadControls(in CareerSquadViewModel squad)
        {
            _careerSquadFilterBar.gameObject.SetActive(squad.HasSquad);
            _ui.SetButton(_careerSquadAll, _careerText.SquadFilter("squad.all", squad.HasSquad ? squad.Players.Count : 0));
            _ui.SetSelected(_careerSquadAll, _careerSquadList.IsEveryone);
            for (int i = 0; i < _careerSquadFilters.Length; i++)
            {
                var filter = (CareerSquadList.Filter)i;
                _ui.SetButton(_careerSquadFilters[i], _careerText.SquadFilter(CareerScreenText.FilterRole(filter), CareerSquadList.Count(in squad, filter)));
                _ui.SetSelected(_careerSquadFilters[i], _careerSquadList.IsOn(filter));
            }

            int sorted = (int)_careerSquadList.SortedBy;
            string arrow = _careerSquadList.IsAscending ? Glyph('▲', '^') : Glyph('▼', 'v');
            SetHeadings(_careerSquadTable, sorted, arrow);
            int stop = 0;
            for (int i = 0; i < _careerSquadTable.Layout.Shown.Count; i++)
                if (_careerSquadTable.Layout.Shown[i] == sorted)
                    stop = i;
            RovingTabStop(_careerSquadTable.Headings, stop);
        }

        private void AddSquadRow(int index)
        {
            Button button = RegisterCareerControl(_ui.ColumnRowButton(_careerSquadArea.Scroll.content, _careerSquadTable,
                () => RunCareer(() => _careerPlayerId = _career.Squad.Players[_careerListedPlayers[index]].Id), out S0ColumnRow cells), _careerSquadArea.Scroll);
            button.interactable = !_career.IsBusy;
            button.gameObject.AddComponent<LayoutElement>().minHeight = _ui.Px(S0UiConstants.SQUAD_ROW_HEIGHT);
            button.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(S0UiConstants.PADDING, S0UiConstants.PADDING,
                S0UiConstants.SQUAD_ROW_PADDING, S0UiConstants.SQUAD_ROW_PADDING);
            _careerSquadRows.Add(button);
            _careerSquadMarks.Add(new SquadRow());
            _careerSquadTable.AddRow(cells);
        }

        // Short numbers stand under the middle of their heading.
        private static bool IsCentredInSquad(int column) => column >= (int)CareerSquadList.Column.Injuries ||
            column == (int)CareerSquadList.Column.Fatigue;

        private void StylePlayer(int row, int column, Text cell)
        {
            cell.color = S0UiConstants.SECONDARY_COLOR;
            switch ((CareerSquadList.Column)column)
            {
                case CareerSquadList.Column.Lineup:
                    cell.fontStyle = FontStyle.Bold;
                    cell.color = S0UiConstants.SUCCESS_COLOR;
                    break;
                case CareerSquadList.Column.Position:
                    _careerSquadMarks[row].Position = _ui.CellTag(cell.transform, S0UiConstants.POSITION_TAG_WIDTH, S0UiConstants.POSITION_TAG_HEIGHT);
                    break;
                case CareerSquadList.Column.Name:
                    cell.color = S0UiConstants.TEXT_COLOR;
                    break;
                case CareerSquadList.Column.Ability:
                    _careerSquadMarks[row].Ability = CellStars(cell, 0);
                    break;
                case CareerSquadList.Column.Potential:
                    _careerSquadMarks[row].Potential = CellStars(cell, 0);
                    break;
                case CareerSquadList.Column.Status:
                    cell.color = S0UiConstants.FAILURE_COLOR;
                    break;
            }
        }

        private Image CellStars(Text cell, int indent)
        {
            Image stars = _ui.Stars(cell.transform, out RectTransform row);
            row.anchorMin = row.anchorMax = row.pivot = new Vector2(0, 0.5f);
            row.anchoredPosition = new Vector2(_ui.Px(indent), 0);
            return stars;
        }

        private void SetSquadRow(int index, in CareerSquadViewModel squad, in CareerSquadViewModel.Player player)
        {
            string cell = "squad.row." + index;
            foreach (int column in _careerSquadTable.Layout.Shown)
                _careerSquadTable.Set(index, column, _careerText.SquadCell(cell, in squad, in player, (CareerSquadList.Column)column));
            SquadRow row = _careerSquadMarks[index];
            if (row.Position != null) S0UiFactory.Set(row.Position, _careerText.ShortPosition(in player));
            if (row.Ability != null) S0UiFactory.SetStars(row.Ability, CareerSquadViewModel.HalfStars(player.CurrentAbility));
            if (row.Potential != null) S0UiFactory.SetStars(row.Potential, CareerSquadViewModel.HalfStars(player.PotentialAbility));
        }

        private void RefreshPlayerDetails(in CareerSquadViewModel squad, in CareerSquadViewModel.Player player)
        {
            S0UiFactory.Set(_careerPlayerName, player.Name);
            S0UiFactory.SetTag(_careerPlayerTag,
                C(player.IsInjured ? "attention.injured" : player.IsSuspended ? "attention.suspended" : "squad.available"),
                player.HasAbsence ? S0UiConstants.FAILURE_COLOR : S0UiConstants.SUCCESS_COLOR,
                player.HasAbsence ? S0UiConstants.NEGATIVE_FILL_COLOR : S0UiConstants.POSITIVE_FILL_COLOR);
            int row = 0;
            Fact(row++, "player.position", _careerText.Position(in player));
            Fact(row++, "player.lineup", _careerText.PickedDetail(in player));
            Fact(row++, "player.age", _careerText.Text.Format("player.age.value", "fixtures.number", player.Age));
            Text ability = Fact(row++, "player.ability", _careerText.Stars("player.ability.value", player.CurrentAbility));
            Text potential = Fact(row++, "player.potential", _careerText.Stars("player.potential.value", player.PotentialAbility));
            Fact(row++, "player.condition", _careerText.Condition("player.condition.value", in player));
            Fact(row++, "player.contract", _careerText.ContractLength("player.contract.value", in player, true));
            Fact(row++, "player.wage", _careerText.Wage("player.wage.value", in player));
            Fact(row++, "player.value", _careerText.Amount("player.value.amount", player.Value));
            Fact(row, "player.status", _careerText.StatusDetail(in squad, in player));
            if (_careerPlayerAbility == null)
            {
                _careerPlayerAbility = CellStars(ability, S0UiConstants.STAR_TEXT_WIDTH);
                _careerPlayerPotential = CellStars(potential, S0UiConstants.STAR_TEXT_WIDTH);
            }

            S0UiFactory.SetStars(_careerPlayerAbility, CareerSquadViewModel.HalfStars(player.CurrentAbility));
            S0UiFactory.SetStars(_careerPlayerPotential, CareerSquadViewModel.HalfStars(player.PotentialAbility));
            for (int i = 0; i < _careerPlayerAttributes.Length; i++)
            {
                CareerAttributeGroup group = CareerAttributeGroup.All[i];
                // Outfield players' goalkeeping values say nothing useful. The empty column keeps its half of the card.
                if (group.IsGoalkeeping)
                    foreach (Transform item in _careerPlayerAttributes[i].Content) item.gameObject.SetActive(player.IsGoalkeeper);
                if (group.IsGoalkeeping && !player.IsGoalkeeper) continue;
                for (int attribute = 0; attribute < group.Attributes.Count; attribute++)
                    S0UiFactory.Set(_careerPlayerAttributes[i].Row(attribute)[1], _careerText.Attribute(in player, group.Attributes[attribute].index));
            }
        }

        private Text Fact(int row, string role, string value)
        {
            Text[] cells = _careerPlayerFacts.Row(row);
            SetCells(cells, C(role), value);
            cells[0].color = S0UiConstants.SECONDARY_COLOR;
            return cells[1];
        }
    }
}
#region VersionHistory
// | Version | Date | Author | Notes |
// | 1.0 | 2026-12-27 | — | Mockup season shell: tab bar, career menu, Career Home cards, Fixtures, Squad and Availability. |
// | 1.1 | 2026-12-28 | — | PR #606 review: Needs attention says that squad data is unavailable instead of an all-clear. |
// | 1.2 | 2026-12-28 | — | Menu placement is shared with the Match View drop-downs and may go above its button. |
// | 1.3 | 2026-12-29 | — | PR #606 second review: Needs attention counts injuries from the squad snapshot, like suspensions. |
// | 1.4 | 2026-12-30 | — | Owner review: the mockup's five tabs with Availability as a view of Squad, Transfers and Finances pages, form, named absences, badges, links, and coloured table places with a legend; dates replace day numbers. |
// | 1.5 | 2026-12-30 | — | Every played fixture shows its score, in the list and in the detail. |
// | 1.6 | 2026-12-31 | — | Fixtures, owner review: score first and coloured, badges, venue and competition filters, past seasons, a wider detail card with headlines, and placeholders for data that career matches do not record. |
// | 1.7 | 2026-12-31 | — | Owner request: a month calendar with match days, filters and finished seasons replaces the week list; the date in the bar opens it; seasons are named by their years. |
// | 1.8 | 2026-12-31 | — | PR #607 review: a played match shows both clubs' places after that matchday. |
// | 1.9 | 2026-12-31 | — | Squad: one sortable table with filters, stars and a status column beside the player details; the Availability view is gone. |
// | 1.10 | 2026-12-31 | — | Squad names each starter's place in the tactic; the squad, league and fixture tables take the player's own columns. |
#endregion
