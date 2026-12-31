// File:     src/match-client-unity/S0ScreensBehaviour.Season.cs
// Created:  2026-12-27
// Modified: 2026-12-30 (scores of all played fixtures)
// Modified (prior): 2026-12-30 (Career Home and the tabs follow the mockup; dates)
// Modified (prior): 2026-12-29 (injuries and suspensions both from the squad snapshot)
// Modified (prior): 2026-12-28 (drop-down placement shared with Match View)
// Modified (prior): 2026-12-28 (no all-clear without squad data)
// Modified (prior): 2026-12-27
// Author:   —
// Spec:     Interactive Unity client §5-P7 (Career Home, Squad, Availability); docs/design/ui-mockups Career Home
//           and Fixtures; Code Standards #20 §12 rule 1
// Purpose:  The season shell of the mockups: one bar with tabs, date, menu and progress, and card pages for Home,
//           Fixtures, Squad and Availability. Reads cached coordinator snapshots only.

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
        /// The bar's tabs in the mockup's order, then Availability, which is a view of the Squad tab. Fixtures, Transfers
        /// and Finances are binding-local states of Career Home, not catalogue screens.
        /// </summary>
        private enum SeasonPage
        {
            Home,
            Squad,
            Fixtures,
            Transfers,
            Finances,
            Availability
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

        private static readonly float[] StandingsShares = { 1.5f, 4.6f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.95f, 0.95f, 2.75f };
        private static readonly float[] ResultShares = { 5f, 2f, 5f };
        private static readonly float[] FixtureShares = { 1.4f, 1.4f, 1.2f, 4f, 1.4f };
        private static readonly float[] CompareShares = { 2f, 3f, 2f };
        private static readonly float[] LineupShares = { 0.6f, 1.6f, 2.8f, 2.8f };
        private static readonly float[] RosterShares = { 1.6f, 2.8f, 2.8f };
        private const int CLUB_COLUMN = 1, POINTS_COLUMN = 9, FORM_COLUMN = 10;

        private readonly Button[] _careerTabs = new Button[(int)SeasonPage.Availability];
        private readonly S0PanelGrid[] _careerPages = new S0PanelGrid[(int)SeasonPage.Availability + 1];
        private SeasonPage _careerPage, _careerLocalPage;
        private Selectable _careerPageControl;
        private S0FlowRow _careerSquadViews;
        private Button _careerPlayersView, _careerAvailabilityView, _careerDetailsLink;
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
        private S0TextTable _careerResults, _careerTable;
        private string[] _careerTableCells;
        private readonly List<Text> _careerTableBadges = new List<Text>();
        private readonly List<Text[]> _careerTableForms = new List<Text[]>();
        private readonly Text[] _careerZones = new Text[S0UiConstants.ZONE_COLORS.Length];
        private S0FlowRow _careerTableLegend;
        private S0ScrollArea _careerTableArea;

        private Button _careerListView, _careerCalendarView, _careerPreviousWeek, _careerCurrentWeek, _careerNextWeek;
        private RectTransform _careerFixtureList, _careerCalendarPanel;
        private readonly List<Button> _careerFixtureRows = new List<Button>();
        private readonly List<Text[]> _careerFixtureCells = new List<Text[]>();
        private S0ScrollArea _careerFixtureArea;
        private Text _careerFixtureCount, _careerCalendarText, _careerFixtureHeading, _careerFixtureTag;
        private MatchPanel _careerFixture;
        private S0TextTable _careerCompare;
        private int? _careerFixtureIndex;
        private uint? _careerCalendarDay;
        private CareerCalendarWeek _careerWeek;

        private Text _careerLineupNote, _careerRosterTitle, _careerRosterNone, _careerInjuriesNone, _careerSuspensionsNone;
        private S0TextTable _careerLineup, _careerRoster, _careerInjuries, _careerSuspensions;
        private RectTransform _careerLineupColumns, _careerRosterColumns, _careerRosterCard, _careerInjuryColumns, _careerSuspensionColumns;

        private bool IsCareerMenuOpen => _careerMenu != null && _careerMenu.gameObject.activeInHierarchy;

        private void BuildSeason(GameObject root)
        {
            _careerShell = CareerShell(root);
            BuildSeasonBar();
            AddCareerNotice(_careerShell);
            BuildSquadViews();
            BuildCareerHome();
            BuildCareerSquad();
            BuildCareerFixtures();
            BuildTextPage(SeasonPage.Transfers, C("transfers"), C("transfers.pending"));
            _careerFinances = BuildTextPage(SeasonPage.Finances, C("finances"), "");
            _careerFinances.lineSpacing = 1.6f;
            BuildCareerAvailability();
            _careerOverview = AddCareerFooter(_careerShell);
            BuildSeasonMenu();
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
            RectTransform date = _ui.Column("Date", bar.transform, 0);
            date.GetComponent<VerticalLayoutGroup>().spacing = 0;
            _careerDay = _ui.Label(date, "", S0UiFactory.TextStyle.Strong);
            _careerSeasonPlayed = _ui.Label(date, "", S0UiFactory.TextStyle.Small);
            _careerDay.alignment = _careerSeasonPlayed.alignment = TextAnchor.UpperRight;
            bar.RightGroup = date;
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
            else if (_view.Screen == ClientScreens.CareerAvailability) _career.CloseCareerAvailability();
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

        // Shows the latest completed match in the fixture list.
        private void OpenLastMatch()
        {
            CareerHomeViewModel home = _career.Home;
            OpenLocal(SeasonPage.Fixtures);
            _isCareerCalendarSelected = false;
            _careerFixtureIndex = Mathf.Max(0, (home.NextFixtureIndex < 0 ? home.Fixtures.Count : home.NextFixtureIndex) - 1);
        }

        /// <summary>The Squad tab's two views. The mockup's bar has no Availability tab.</summary>
        private void BuildSquadViews()
        {
            _careerSquadViews = _ui.ShellBar("Squad views", _careerShell, S0UiConstants.BAR_HEIGHT, true);
            _careerPlayersView = CareerControl(_careerSquadViews.transform, C("squad.view"), OpenSquad, null);
            _careerAvailabilityView = CareerControl(_careerSquadViews.transform, C("availability"),
                () => { GoHome(); _career.OpenCareerAvailability(); }, null);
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
            _careerSoonNone = EmptyLine(soonRows, C("soon.none"));
            S0UiFactory.Fill((RectTransform)_careerSoonNone.transform.parent, S0UiConstants.SURFACE_COLOR);
            for (int i = 0; i < _careerSoon.Length; i++)
                _careerSoon[i] = BuildLine("Coming up row", soonRows, true, false);
            CardRegion(soon, page, soonArea);

            RectTransform centre = _ui.GridColumn(grid, "Table column", S0UiConstants.CENTRE_COLUMN_MIN, 2);
            RectTransform table = _ui.Card("League standings", centre, C("table"), out _, out _);
            _careerTableCells = new string[_careerText.TableHeaders.Count];
            Text[] titles = S0TextTable.Heading(_ui, table, StandingsShares);
            _careerTableArea = CareerScroll(table, grid, page, out RectTransform rows);
            rows.name = "Standings rows";
            _careerTableArea.FillsWithRows = true;
            _careerTable = new S0TextTable(_ui, rows, "Standings row", S0UiConstants.TABLE_ROW_HEIGHT, StandingsShares, true);
            for (int i = 0; i < titles.Length; i++)
            {
                S0UiFactory.Set(titles[i], i == FORM_COLUMN ? C("table.form") : _careerText.TableHeaders[i]);
                AlignStanding(titles[i], i);
            }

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
            _careerResultsNone = EmptyLine(resultRows, C("results.none"));
            S0UiFactory.Fill((RectTransform)_careerResultsNone.transform.parent, S0UiConstants.SURFACE_COLOR);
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

        private static void AlignStanding(Text cell, int column) =>
            cell.alignment = column <= CLUB_COLUMN ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter;

        private void BuildCareerFixtures()
        {
            S0PanelGrid grid = SeasonGrid(SeasonPage.Fixtures, "Fixtures", out ScrollRect page);
            RectTransform left = _ui.GridColumn(grid, "Fixture column", S0UiConstants.CENTRE_COLUMN_MIN, 2);
            RectTransform card = _ui.Card("Fixture list", left, C("schedule.list"), out _, out _careerFixtureCount);
            S0FlowRow views = _ui.ShellBar("Fixture views", card, S0UiConstants.BAR_HEIGHT, true);
            _careerListView = CareerControl(views.transform, C("schedule.view"), () => _isCareerCalendarSelected = false, page);
            _careerCalendarView = CareerControl(views.transform, C("schedule.calendar"), () => _isCareerCalendarSelected = true, page);
            _careerPreviousWeek = CareerControl(views.transform, C("schedule.previous"),
                () => _careerCalendarDay = _careerWeek.PreviousWeek, page);
            views.RightGroup = (RectTransform)_careerPreviousWeek.transform;
            _careerCurrentWeek = CareerControl(views.transform, C("schedule.current"), () => _careerCalendarDay = null, page);
            _careerNextWeek = CareerControl(views.transform, C("schedule.next"),
                () => _careerCalendarDay = _careerWeek.NextWeek, page);
            _careerFixtureList = _ui.Column("Fixture table", card, 0);
            _careerFixtureList.GetComponent<VerticalLayoutGroup>().spacing = 0;
            SetCells(S0TextTable.Heading(_ui, _careerFixtureList, FixtureShares), C("fixtures.matchday"), C("fixtures.date"), C("fixtures.venue"),
                C("fixtures.opponent"), C("fixtures.status"));
            _careerFixtureArea = CareerScroll(_careerFixtureList, grid, page, out _);
            _careerCalendarPanel = _ui.Column("Calendar", card);
            _careerCalendarText = _ui.Label(_careerCalendarPanel, "");
            _careerCalendarText.lineSpacing = 1.6f;
            var calendarSize = _careerCalendarPanel.gameObject.AddComponent<LayoutElement>();
            calendarSize.flexibleHeight = 1;
            CardRegion(_careerCalendarPanel, page);

            RectTransform right = _ui.GridColumn(grid, "Match column", S0UiConstants.SIDE_COLUMN_MIN + S0UiConstants.BAR_HEIGHT, 1);
            RectTransform detail = _ui.Card("Fixture detail", right, "", out _careerFixtureHeading, out _careerFixtureTag);
            _careerFixture = BuildMatchPanel(detail, S0UiFactory.TextStyle.Score);
            detail.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;
            _careerCompare = new S0TextTable(_ui, LinedColumn("Compare rows", detail), "Compare row", S0UiConstants.LIST_ROW_HEIGHT, CompareShares);
            CardRegion(detail, page);
        }

        private static void SetCells(Text[] cells, params string[] values)
        {
            for (int i = 0; i < values.Length; i++)
                S0UiFactory.Set(cells[i], values[i]);
        }

        private void BuildCareerSquad()
        {
            S0PanelGrid grid = SeasonGrid(SeasonPage.Squad, "Squad", out ScrollRect page);
            RectTransform left = _ui.GridColumn(grid, "Lineup column", S0UiConstants.MENU_COLUMN_WIDTH, 1);
            RectTransform lineup = _ui.Card("Starting XI", left, C("squad.lineup"), out _, out _);
            _careerLineupNote = EmptyLine(lineup, "");
            _careerLineup = SquadTable(lineup, grid, page, LineupShares, out _careerLineupColumns,
                C("squad.column.slot"), C("squad.column.position"), C("squad.column.name"), C("squad.column.status"));
            RectTransform right = _ui.GridColumn(grid, "Roster column", S0UiConstants.MENU_COLUMN_WIDTH, 1);
            _careerRosterCard = _ui.Card("Squad players", right, "", out _careerRosterTitle, out _);
            _careerRosterNone = EmptyLine(_careerRosterCard, C("squad.no_others"));
            _careerRoster = SquadTable(_careerRosterCard, grid, page, RosterShares, out _careerRosterColumns,
                C("squad.column.position"), C("squad.column.name"), C("squad.column.status"));
        }

        private void BuildCareerAvailability()
        {
            S0PanelGrid grid = SeasonGrid(SeasonPage.Availability, "Availability", out ScrollRect page);
            RectTransform left = _ui.GridColumn(grid, "Injury column", S0UiConstants.MENU_COLUMN_WIDTH, 1);
            RectTransform injuries = _ui.Card("Injuries", left, C("availability.injuries"), out _, out _);
            _careerInjuriesNone = EmptyLine(injuries, C("availability.no_injuries"));
            _careerInjuries = SquadTable(injuries, grid, page, RosterShares, out _careerInjuryColumns,
                C("squad.column.position"), C("squad.column.name"), C("squad.column.status"));
            RectTransform right = _ui.GridColumn(grid, "Suspension column", S0UiConstants.MENU_COLUMN_WIDTH, 1);
            RectTransform suspensions = _ui.Card("League suspensions", right, C("availability.suspensions"), out _, out _);
            _careerSuspensionsNone = EmptyLine(suspensions, C("availability.no_suspensions"));
            _careerSuspensions = SquadTable(suspensions, grid, page, RosterShares, out _careerSuspensionColumns,
                C("squad.column.position"), C("squad.column.name"), C("squad.column.status"));
        }

        private S0TextTable SquadTable(RectTransform card, S0PanelGrid grid, ScrollRect page, float[] shares,
            out RectTransform columns, params string[] titles)
        {
            columns = _ui.Column("Player table", card, 0);
            columns.GetComponent<VerticalLayoutGroup>().spacing = 0;
            SetCells(S0TextTable.Heading(_ui, columns, shares), titles);
            S0ScrollArea area = CareerScroll(columns, grid, page, out RectTransform rows);
            var table = new S0TextTable(_ui, rows, "Player row", S0UiConstants.LIST_ROW_HEIGHT - S0UiConstants.GAP, shares);
            CardRegion(card, page, area);
            return table;
        }

        /// <summary>Binds every season page and returns whether the visible page changed.</summary>
        private bool RefreshSeason(ScreenId screen, in CareerHomeViewModel home)
        {
            bool isSeason = IsCareerSeason(screen);
            if (!isSeason || !home.HasCareer)
            {
                _isCareerCalendarSelected = false;
                _careerLocalPage = SeasonPage.Home;
                _careerSeasonNumber = -1;
                _careerMenu.gameObject.SetActive(false);
                if (!isSeason) return false;
            }

            if (home.SeasonNumber != _careerSeasonNumber)
            {
                _careerSeasonNumber = home.SeasonNumber;
                _careerFixtureIndex = null;
                _careerCalendarDay = null;
            }

            SeasonPage page = screen == ClientScreens.CareerSquad ? SeasonPage.Squad :
                screen == ClientScreens.CareerAvailability ? SeasonPage.Availability :
                _careerLocalPage;
            bool changed = page != _careerPage || !_wasCareerSeason;
            bool isSquad = page == SeasonPage.Squad || page == SeasonPage.Availability;
            SeasonPage tab = isSquad ? SeasonPage.Squad : page;
            // Moving between the Squad tab's views keeps focus on the view buttons, not on the tab.
            if (changed)
                _careerPageControl = page == SeasonPage.Availability ? _careerAvailabilityView :
                    page == SeasonPage.Squad && _careerPage == SeasonPage.Availability ? _careerPlayersView : _careerTabs[(int)tab];
            _careerPage = page;
            _careerSquadViews.gameObject.SetActive(isSquad);
            _ui.SetSelected(_careerPlayersView, page == SeasonPage.Squad);
            _ui.SetSelected(_careerAvailabilityView, page == SeasonPage.Availability);
            for (int i = 0; i < _careerTabs.Length; i++)
                _ui.SetSelected(_careerTabs[i], i == (int)tab);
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
                case SeasonPage.Finances:
                    ClubFinancesViewModel finances = _career.Finances;
                    S0UiFactory.Set(_careerFinances, _careerText.Finances(in finances));
                    break;
                default:
                    RefreshCareerAvailability(in squad);
                    break;
            }

            return changed;
        }

        // Opening a page shows the row that matters when its list is longer than the card.
        private void RevealCareerRow()
        {
            if (_careerPage == SeasonPage.Home && _careerTableArea.Scroll.enabled && _career.Home.LeaguePosition > 0)
                Reveal(_careerTableArea.Scroll, _careerTable.RowRoot(_career.Home.LeaguePosition - 1));
            for (int i = 0; _careerPage == SeasonPage.Fixtures && _careerFixtureArea.Scroll.enabled && i < _careerFixtureRows.Count; i++)
                if (_focusRoles[_careerFixtureRows[i]] == S0FocusNavigation.Role.Action)
                    Reveal(_careerFixtureArea.Scroll, (RectTransform)_careerFixtureRows[i].transform);
        }

        private void SetFixture(MatchPanel panel, string cell, in CareerHomeViewModel home, in CareerFixtureView fixture, string centre,
            string when)
        {
            // Before the first round the table is in club order, so a place would mean nothing.
            bool hasPlaces = home.RoundsPlayed > 0;
            string own = hasPlaces ? _careerText.Place(cell + ".own", home.LeaguePosition) : "";
            string other = hasPlaces ? _careerText.Place(cell + ".other", home.PositionOf(fixture.OpponentId)) : "";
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
                SetFixture(_careerNext, "next", in home, in fixture, C("next.versus"), C(fixture.IsHome ? "next.home" : "next.away"));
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
                S0UiFactory.Set(line.Note, _careerText.AbsenceNote(in player));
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
            int difference = result.HomeGoals - result.AwayGoals;
            if (result.AwayClubId == clubId) difference = -difference;
            S0UiFactory.SetTag(tag, _careerText.Outcome(in result, clubId),
                difference > 0 ? S0UiConstants.SUCCESS_COLOR : difference < 0 ? S0UiConstants.FAILURE_COLOR : S0UiConstants.NEUTRAL_COLOR,
                difference > 0 ? S0UiConstants.POSITIVE_FILL_COLOR : difference < 0 ? S0UiConstants.NEGATIVE_FILL_COLOR : S0UiConstants.NEUTRAL_FILL_COLOR);
        }

        private void RefreshCareerTable(in CareerHomeViewModel home)
        {
            for (int i = 0; i < home.Table.Count; i++)
            {
                Text[] cells = _careerTable.Row(i);
                if (_careerTableBadges.Count <= i)
                {
                    // The badge hangs in the gap to the left of the club name, so a row still has one child per column.
                    Text badge = _ui.Badge(cells[CLUB_COLUMN].transform, S0UiConstants.BADGE_SMALL);
                    var square = (RectTransform)badge.transform.parent;
                    square.anchorMin = square.anchorMax = new Vector2(0, 0.5f);
                    square.pivot = new Vector2(1, 0.5f);
                    square.anchoredPosition = new Vector2(-S0UiConstants.GAP, 0);
                    _careerTableBadges.Add(badge);
                    for (int column = 0; column < cells.Length; column++)
                    {
                        AlignStanding(cells[column], column);
                        if (column != CLUB_COLUMN) cells[column].color = S0UiConstants.SECONDARY_COLOR;
                    }

                    cells[POINTS_COLUMN].color = S0UiConstants.TEXT_COLOR;
                    cells[POINTS_COLUMN].fontStyle = FontStyle.Bold;
                    _careerTableForms.Add(_ui.FormMarks(cells[FORM_COLUMN].transform, out RectTransform form));
                    form.anchorMin = form.anchorMax = form.pivot = new Vector2(0.5f, 0.5f);
                    form.anchoredPosition = Vector2.zero;
                }

                _careerText.WriteTableRow(in home, i, _careerTableCells);
                SetCells(cells, _careerTableCells);
                S0UiFactory.SetBadge(_careerTableBadges[i], home.TableClubNames[i], home.Table[i].ClubId);
                SetForm(_careerTableForms[i], home.TableForm[i]);
                bool isManaged = home.Table[i].ClubId == home.ManagedClubId;
                cells[CLUB_COLUMN].fontStyle = isManaged ? FontStyle.Bold : FontStyle.Normal;
                // The lighter row needs the stronger text colour, above all in a coloured place.
                for (int column = 0; column < POINTS_COLUMN; column++)
                    if (column != CLUB_COLUMN)
                        cells[column].color = isManaged ? S0UiConstants.TEXT_COLOR : S0UiConstants.SECONDARY_COLOR;
                int zone = (int)home.ZoneOf(i + 1);
                _careerTable.Mark(i, S0UiConstants.ZONE_ROW_COLORS[zone], S0UiConstants.ZONE_COLORS[zone], isManaged);
            }

            _careerTable.Trim(home.Table.Count);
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
            _careerCalendarPanel.gameObject.SetActive(_isCareerCalendarSelected);
            _careerPreviousWeek.gameObject.SetActive(_isCareerCalendarSelected);
            _careerCurrentWeek.gameObject.SetActive(_isCareerCalendarSelected);
            _careerNextWeek.gameObject.SetActive(_isCareerCalendarSelected);
            S0UiFactory.Set(_careerFixtureCount, _careerText.Text.Format("fixtures.count", "fixtures.count", home.RoundsPlayed, home.RoundCount));
            if (_isCareerCalendarSelected)
            {
                _careerWeek = CareerCalendarWeek.At(in home, _careerCalendarDay ?? home.WorldDay);
                S0UiFactory.Set(_careerCalendarText, _careerText.Calendar(in home, in _careerWeek));
                RefreshWeekPaging();
            }

            int next = home.NextFixtureIndex;
            int selected = _careerFixtureIndex ?? (next >= 0 ? next : home.Fixtures.Count - 1);
            for (int i = 0; i < home.Fixtures.Count; i++)
            {
                if (_careerFixtureRows.Count <= i)
                {
                    int index = i;
                    Button row = RegisterCareerControl(_ui.RowButton(_careerFixtureArea.Scroll.content, FixtureShares,
                        () => RunCareer(() => _careerFixtureIndex = index), out Text[] created), _careerFixtureArea.Scroll);
                    row.interactable = !_career.IsBusy;
                    row.gameObject.AddComponent<LayoutElement>().minHeight = _ui.Px(S0UiConstants.LIST_ROW_HEIGHT);
                    _careerFixtureRows.Add(row);
                    _careerFixtureCells.Add(created);
                    created[3].fontStyle = FontStyle.Bold;
                }

                CareerFixtureView fixture = home.Fixtures[i];
                Text[] cells = _careerFixtureCells[i];
                SetCells(cells, _careerText.Text.Format("fixture.round." + i, "fixtures.number", fixture.RoundIndex + 1),
                    _careerText.Date("fixture.date." + i, fixture.WorldDay), _careerText.Venue(fixture.IsHome), fixture.OpponentName,
                    i == next && fixture.WorldDay != home.WorldDay ? C("fixtures.next") :
                        _careerText.FixtureStatus("fixture.status." + i, in fixture, home.ManagedClubId, home.WorldDay));
                cells[4].color = i == next ? S0UiConstants.ACCENT_COLOR : S0UiConstants.SECONDARY_COLOR;
                cells[3].color = fixture.IsPlayed ? S0UiConstants.SECONDARY_COLOR : S0UiConstants.TEXT_COLOR;
                _careerFixtureRows[i].gameObject.SetActive(true);
                _ui.SetSelected(_careerFixtureRows[i], i == selected);
            }

            for (int i = home.Fixtures.Count; i < _careerFixtureRows.Count; i++)
                _careerFixtureRows[i].gameObject.SetActive(false);
            RovingTabStop(_careerFixtureRows, selected);
            if (selected >= 0) RefreshFixtureDetail(in home, home.Fixtures[selected]);
        }

        private void RefreshFixtureDetail(in CareerHomeViewModel home, in CareerFixtureView fixture)
        {
            MatchResult result = fixture.Result;
            SetFixture(_careerFixture, "fixture", in home, in fixture, fixture.IsPlayed ? _careerText.Score("fixture.score", in result) : C("next.versus"),
                _careerText.When("fixture.when", fixture.WorldDay, fixture.RoundIndex));
            S0UiFactory.Set(_careerFixtureHeading, _careerText.Text.Format("fixture.heading", "fixtures.heading", fixture.RoundIndex + 1));
            S0UiFactory.Set(_careerFixtureTag, fixture.IsPlayed ? _careerText.Outcome(in result, home.ManagedClubId) :
                _careerText.FixtureStatus("fixture.tag", in fixture, home.ManagedClubId, home.WorldDay));
            int own = home.PositionOf(home.ManagedClubId), other = home.PositionOf(fixture.OpponentId);
            if (own == 0 || other == 0)
            {
                _careerCompare.Trim(0);
                return;
            }

            LeagueTableRow left = home.Table[(fixture.IsHome ? own : other) - 1], right = home.Table[(fixture.IsHome ? other : own) - 1];
            Compare(0, C("compare.points"), left.Points, right.Points);
            Compare(1, C("compare.goals_for"), left.GoalsFor, right.GoalsFor);
            Compare(2, C("compare.goals_against"), left.GoalsAgainst, right.GoalsAgainst);
        }

        private void Compare(int row, string label, int left, int right)
        {
            Text[] cells = _careerCompare.Row(row);
            SetCells(cells, _careerText.Text.Format("compare.left." + row, "fixtures.number", left), label,
                _careerText.Text.Format("compare.right." + row, "fixtures.number", right));
            cells[0].alignment = cells[1].alignment = cells[2].alignment = TextAnchor.MiddleCenter;
            cells[0].fontStyle = cells[2].fontStyle = FontStyle.Bold;
            cells[1].color = S0UiConstants.SECONDARY_COLOR;
        }

        // A disabled end control passes focus to Current week, so a keyboard user is never left on it.
        private void RefreshWeekPaging()
        {
            bool canBrowse = _career.IsInitialized && !_career.IsBusy;
            bool hasPrevious = _careerWeek.PreviousWeek != _careerWeek.FirstDay, hasNext = _careerWeek.NextWeek != _careerWeek.FirstDay;
            GameObject selected = EventSystem.current?.currentSelectedGameObject;
            _careerPreviousWeek.interactable = canBrowse && hasPrevious;
            _careerNextWeek.interactable = canBrowse && hasNext;
            if (canBrowse && ((!hasPrevious && selected == _careerPreviousWeek.gameObject) || (!hasNext && selected == _careerNextWeek.gameObject)))
                Focus(_careerCurrentWeek);
        }

        private void RefreshCareerSquad(in CareerSquadViewModel squad)
        {
            S0UiFactory.Set(_careerLineupNote, _careerText.LineupNote(in squad));
            int starters = 0, others = 0;
            for (int i = 0; squad.HasSquad && i < squad.Players.Count; i++)
            {
                CareerSquadViewModel.Player player = squad.Players[i];
                bool isStarter = player.StartingSlot > 0;
                Text[] cells = isStarter ? _careerLineup.Row(starters++) : _careerRoster.Row(others++);
                if (isStarter)
                    SetCells(cells, _careerText.Text.Format("lineup." + i, "fixtures.number", player.StartingSlot),
                        _careerText.Position(in player), player.Name, _careerText.PlayerStatus(in player));
                else
                    SetCells(cells, _careerText.Position(in player), player.Name, _careerText.PlayerStatus(in player));
                StylePlayer(cells, player.HasAbsence);
            }

            _careerLineup.Trim(starters);
            _careerRoster.Trim(others);
            _careerRosterColumns.gameObject.SetActive(others > 0);
            _careerLineupColumns.gameObject.SetActive(starters > 0);
            _careerRosterCard.gameObject.SetActive(squad.HasSquad);
            ShowBox(_careerRosterNone, others == 0);
            S0UiFactory.Set(_careerRosterTitle, C(squad.HasStartingEleven ? "squad.others" : "squad.roster"));
        }

        private static void StylePlayer(Text[] cells, bool isAbsent)
        {
            for (int i = 0; i < cells.Length; i++)
                cells[i].color = S0UiConstants.SECONDARY_COLOR;
            cells[cells.Length - 2].color = S0UiConstants.TEXT_COLOR;
            if (isAbsent) cells[cells.Length - 1].color = S0UiConstants.FAILURE_COLOR;
        }

        private void RefreshCareerAvailability(in CareerSquadViewModel squad)
        {
            int injured = 0, suspended = 0;
            for (int i = 0; squad.HasSquad && i < squad.Players.Count; i++)
            {
                CareerSquadViewModel.Player player = squad.Players[i];
                if (player.IsInjured)
                {
                    Text[] cells = _careerInjuries.Row(injured++);
                    SetCells(cells, _careerText.Position(in player), player.Name, _careerText.InjuryText(in player));
                    StylePlayer(cells, true);
                }

                if (player.IsSuspended)
                {
                    Text[] cells = _careerSuspensions.Row(suspended++);
                    SetCells(cells, _careerText.Position(in player), player.Name, _careerText.BanText(in player));
                    StylePlayer(cells, true);
                }
            }

            _careerInjuries.Trim(injured);
            _careerInjuryColumns.gameObject.SetActive(injured > 0);
            _careerSuspensionColumns.gameObject.SetActive(suspended > 0);
            _careerSuspensions.Trim(suspended);
            S0UiFactory.Set(_careerInjuriesNone, C(squad.HasSquad ? "availability.no_injuries" : "squad.missing"));
            ShowBox(_careerInjuriesNone, injured == 0);
            ShowBox(_careerSuspensionsNone, suspended == 0 && squad.HasSquad);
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
#endregion
