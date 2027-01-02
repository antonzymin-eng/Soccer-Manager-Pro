// File:     src/match-client-unity/S0ScreensBehaviour.Match.cs
// Created:  2026-12-28
// Modified: 2026-12-29 (statistics notice on the team windows)
// Modified (prior): 2026-12-29 (every shirt number kept current; events notice)
// Modified (prior): 2026-12-29 (the ball drawn above the players)
// Modified (prior): 2026-12-28
// Author:   —
// Spec:     Interactive Unity client design §5-P5b (owner request December 28, 2026), S0 binding contracts §§3–4,
//           Code Standards #20
// Purpose:  Match View: a pitch that fills the window with drop-downs over it, or movable windows without a pitch.

using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using TacticalDirector.ClientApp;
using TacticalDirector.MatchClientCore;
using TacticalDirector.MatchEngine;
using TacticalDirector.UiFramework;

namespace TacticalDirector.MatchClientUnity
{
    public sealed partial class S0ScreensBehaviour
    {
        private const string WINDOW_LAYOUT_KEY = "SystemXI.MatchWindows";

        // What hangs under a control. The first three show windows over the pitch; the others arrange the windows.
        private enum MatchMenu
        {
            None,
            Changes,
            Lineups,
            Statistics,
            Windows,
            Arrange
        }

        /// <summary>A player's circle, on the match pitch or in a formation window.</summary>
        private sealed class PlayerMarker
        {
            internal RectTransform Root;
            internal Image Fill, Outline, Possession;
            internal Text Number;
        }

        private static readonly int WindowCount = Enum.GetValues(typeof(MatchWindow)).Length;
        private static readonly float[] PlayerShares = { 0.6f, 2.6f, 2f };
        private static readonly float[] EventShares = { 1f, 5f };
        private static readonly float[] StatisticShares = { 1f, 2f, 1f };
        private static readonly float[] TeamStatisticShares = { 3f, 1f };

        // Each drop-down's windows, by column.
        private static readonly MatchWindow[][][] MenuWindows =
        {
            Array.Empty<MatchWindow[]>(),
            new[] { new[] { MatchWindow.TeamChanges } },
            new[] { new[] { MatchWindow.HomeLineup, MatchWindow.HomeBench }, new[] { MatchWindow.AwayLineup, MatchWindow.AwayBench } },
            new[] { new[] { MatchWindow.MatchStatistics, MatchWindow.MatchEvents } },
            Array.Empty<MatchWindow[]>(),
            Array.Empty<MatchWindow[]>()
        };

        private readonly MatchWindowLayout _windowLayout = new MatchWindowLayout();
        private readonly RectTransform[] _windowCards = new RectTransform[WindowCount];
        private readonly Button[] _windowArrange = new Button[WindowCount];
        private readonly Button[] _windowShow = new Button[WindowCount];
        private readonly RectTransform[] _windowColumns = new RectTransform[(int)MatchWindowArea.Hidden];
        private readonly RectTransform[] _menuColumns = new RectTransform[2];
        private readonly Button[] _menuButtons = new Button[(int)MatchMenu.Arrange];
        private readonly string[] _menuLabels = new string[(int)MatchMenu.Arrange];
        private readonly PlayerMarker[] _players = new PlayerMarker[MatchEngineConstants.SQUAD_SIZE];
        private readonly PlayerMarker[][] _formationPlayers = new PlayerMarker[MatchEngineConstants.TEAM_COUNT][];
        private readonly Text[] _formationNames = new Text[MatchEngineConstants.TEAM_COUNT];
        private readonly S0TextTable[] _lineupTables = new S0TextTable[MatchEngineConstants.TEAM_COUNT];
        private readonly S0TextTable[] _benchTables = new S0TextTable[MatchEngineConstants.TEAM_COUNT];
        private readonly S0TextTable[] _teamStatistics = new S0TextTable[MatchEngineConstants.TEAM_COUNT];
        private readonly Text[] _teamStatisticsNotices = new Text[MatchEngineConstants.TEAM_COUNT];
        private RectTransform _matchShell, _matchBar, _matchStrip, _watchSpace, _windowStore, _playerLayer, _ballMarker;
        private RectTransform _matchMenuRoot, _matchMenuFrame, _matchMenuBlocker, _windowActions, _windowMoves, _windowList;
        private S0FlowRow _matchBarRow;
        private S0PanelGrid _windowGrid;
        private ScrollRect _windowScroll, _matchMenuScroll, _changesScroll;
        private S0TextTable _matchStatistics, _matchEvents;
        private Text _matchEventsNone, _eventsNotice, _windowsAllShown, _matchCaption;
        private Button _viewToggle, _moveUp, _moveDown, _moveLeft, _moveMiddle, _moveRight;
        private MatchMenu _matchMenu;
        private MatchWindow _arrangedWindow;
        private Button _menuOpener;
        private bool _isPlacedForWatching = true;
        private float _topCover, _bottomCover;

        private bool IsMatchMenuOpen => _matchMenu != MatchMenu.None;

        private void BuildMatch(GameObject root)
        {
            _matchShell = _ui.Shell(root.transform);
            var canvas = (RectTransform)_matchShell.parent;
            _owned.Add(canvas.gameObject);
            _windowLayout.TryLoad(PlayerPrefs.GetString(WINDOW_LAYOUT_KEY, ""));

            RectTransform pitch = _ui.Node("Pitch", canvas);
            S0UiFactory.Stretch(pitch);
            pitch.SetAsFirstSibling();
            _pitch = pitch.gameObject.AddComponent<RawImage>();
            _pitch.raycastTarget = false;

            BuildMatchBar();
            _windowGrid = _ui.Grid("Match windows", _matchShell, out _windowScroll);
            _windowColumns[(int)MatchWindowArea.Left] = _ui.GridColumn(_windowGrid, "Left windows", S0UiConstants.SIDE_COLUMN_MIN, 1);
            _windowColumns[(int)MatchWindowArea.Middle] = _ui.GridColumn(_windowGrid, "Middle windows", S0UiConstants.CENTRE_COLUMN_MIN, 2);
            _windowColumns[(int)MatchWindowArea.Right] = _ui.GridColumn(_windowGrid, "Right windows", S0UiConstants.SIDE_COLUMN_MIN, 1);
            _watchSpace = _ui.Column("Pitch space", _matchShell);
            _watchSpace.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;
            _pitchWaiting = _ui.Reason(_watchSpace);
            S0UiFactory.SetBoxed(_pitchWaiting, L("pitch.waiting"));
            BuildMatchStrip();

            _playerLayer = _ui.Node("Players", canvas);
            S0UiFactory.Stretch(_playerLayer);
            for (int i = 0; i < _players.Length; i++)
                BuildPitchPlayer(i);
            // Last in the layer, so that no player circle hides it.
            _ballMarker = _ui.Node("Ball", _playerLayer);
            _ballMarker.anchorMin = _ballMarker.anchorMax = Vector2.zero;
            // A solid dark rim, because the ball also lies on the white possession ring.
            _ui.Circle(_ballMarker, S0UiConstants.INK_COLOR, false);
            RectTransform ballFill = _ui.Node("Fill", _ballMarker);
            S0UiFactory.Stretch(ballFill);
            ballFill.localScale = Vector3.one * S0UiConstants.BALL_FILL_SCALE;
            _ui.Circle(ballFill, Color.white, false);
            _windowStore = _ui.Node("Hidden windows", canvas);
            _windowStore.gameObject.SetActive(false);
            BuildWindows();
            BuildMatchMenu(canvas);
            PlaceWindows();
        }

        private void BuildMatchBar()
        {
            _matchBarRow = _ui.ShellBar("Match bar", _matchShell, 0, true);
            _matchBarRow.MinimumHeight = _ui.Px(S0UiConstants.TEXT_SIZE) + S0UiConstants.MATCH_BAR_ROOM;
            _matchBar = (RectTransform)_matchBarRow.transform;
            RectTransform score = _ui.Row("Scoreline", _matchBar);
            score.GetComponent<HorizontalLayoutGroup>().padding = new RectOffset(S0UiConstants.GAP / 2, S0UiConstants.GAP / 2, S0UiConstants.GAP / 2, S0UiConstants.GAP / 2);
            TeamKey(score, S0UiConstants.PRIMARY_HOVER_COLOR, S0UiConstants.FOCUS_COLOR);
            _ui.Label(score, L("team.home"), S0UiFactory.TextStyle.Strong);
            _matchScore = _ui.Label(score, "", S0UiFactory.TextStyle.Identity);
            _ui.Label(score, L("team.away"), S0UiFactory.TextStyle.Strong);
            TeamKey(score, S0UiConstants.ACCENT_COLOR, S0UiConstants.INK_COLOR);
            _matchHeading = score.gameObject.AddComponent<Selectable>();
            _matchHeading.navigation = new Navigation { mode = Navigation.Mode.None };
            _matchHeading.transition = Selectable.Transition.None;
            Register(_matchHeading, null);
            _matchPeriod = _ui.Label(_matchBar, "", S0UiFactory.TextStyle.Secondary);
            _matchClock = _ui.Label(_matchBar, "", S0UiFactory.TextStyle.Strong);
            _slower = Control(_matchBar, L("action.slower"), () =>
            {
                _view.Slower();
                if (!_view.CanSlower)
                    Focus(_pause);
            }, null);
            _pause = Control(_matchBar, L("action.pause"), _view.TogglePause, null);
            _faster = Control(_matchBar, L("action.faster"), () =>
            {
                _view.Faster();
                if (!_view.CanFaster)
                    Focus(_pause);
            }, null);
            _speed = _ui.Label(_matchBar, "", S0UiFactory.TextStyle.Strong);
            MenuButton(MatchMenu.Changes, L("action.changes"));
            MenuButton(MatchMenu.Lineups, L("heading.lineups"));
            MenuButton(MatchMenu.Statistics, L("action.statistics"));
            MenuButton(MatchMenu.Windows, L("action.windows"));
            _viewToggle = Control(_matchBar, "", () =>
            {
                CloseMatchMenu(false);
                _view.SetWatching(!_view.IsWatching);
            }, null);
            _report = Control(_matchBar, L("action.report"), _view.ShowReport, null, S0UiFactory.ControlKind.Primary);
        }

        // The side's circle next to its name: the circles on the pitch carry no team letter.
        private void TeamKey(Transform row, Color fill, Color line)
        {
            RectTransform key = _ui.Node("Team colour", row);
            var size = key.gameObject.AddComponent<LayoutElement>();
            size.minWidth = size.preferredWidth = size.minHeight = size.preferredHeight = _ui.Px(S0UiConstants.TEAM_KEY_SIZE);
            _ui.Circle(key, fill, false);
            RectTransform outline = _ui.Overlay("Outline", key);
            S0UiFactory.Stretch(outline);
            _ui.Circle(outline, line, true);
        }

        private void MenuButton(MatchMenu menu, string label)
        {
            _menuLabels[(int)menu] = label;
            _menuButtons[(int)menu] = Control(_matchBar, Disclosure(false, label), () => ToggleMatchMenu(menu, _menuButtons[(int)menu]), null);
        }

        // The strip keeps the height of its longest text: the pitch is framed above it, so a player's description
        // or a playback reason must never move the pitch.
        private void BuildMatchStrip()
        {
            _matchStrip = _ui.Row("Match strip", _matchShell);
            var layout = _matchStrip.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = S0UiConstants.PADDING;
            layout.padding = new RectOffset(S0UiConstants.PADDING, S0UiConstants.PADDING, S0UiConstants.GAP, S0UiConstants.GAP);
            S0UiFactory.Fill(_matchStrip, S0UiConstants.BAR_COLOR);
            _pitchDescription = StripText(3f, TextAnchor.MiddleLeft, L("pitch.description"));
            _playbackReason = StripText(2f, TextAnchor.MiddleRight, L("reason.waiting"), L("reason.ended"), L("reason.slowest"), L("reason.fastest"));
            S0UiFactory.Set(_pitchDescription, L("pitch.description"));
        }

        private Text StripText(float share, TextAnchor alignment, params string[] candidates)
        {
            S0Text text = _ui.Label(_matchStrip, "", S0UiFactory.TextStyle.Secondary);
            text.alignment = alignment;
            text.gameObject.AddComponent<S0ReservedReason>().Bind(text, candidates, Array.Empty<Image>());
            Flexible(text, share);
            text.GetComponent<LayoutElement>().preferredWidth = 0;
            return text;
        }

        private PlayerMarker Marker(Transform parent)
        {
            var marker = new PlayerMarker { Root = _ui.Node("Player", parent) };
            marker.Root.sizeDelta = Vector2.one * _ui.Px(S0UiConstants.MARKER_SIZE);
            marker.Fill = _ui.Circle(marker.Root, Color.white, false);
            RectTransform possession = _ui.Node("Has the ball", marker.Root);
            S0UiFactory.Stretch(possession);
            possession.localScale = Vector3.one * S0UiConstants.POSSESSION_RING_SCALE;
            marker.Possession = _ui.Circle(possession, Color.white, true);
            RectTransform outline = _ui.Node("Outline", marker.Root);
            S0UiFactory.Stretch(outline);
            marker.Outline = _ui.Circle(outline, Color.white, true);
            marker.Number = _ui.Label(marker.Root, "", S0UiFactory.TextStyle.Chip);
            marker.Number.alignment = TextAnchor.MiddleCenter;
            marker.Number.horizontalOverflow = HorizontalWrapMode.Overflow;
            S0UiFactory.Stretch(marker.Number.rectTransform);
            return marker;
        }

        // Navy with a white number against gold with a dark one: the sides differ in lightness, not only in hue.
        private static void StyleMarker(PlayerMarker marker, bool isHome, bool isSubstitute, bool hasBall)
        {
            marker.Fill.color = isHome ? S0UiConstants.PRIMARY_HOVER_COLOR : S0UiConstants.ACCENT_COLOR;
            marker.Number.color = isHome ? Color.white : S0UiConstants.INK_COLOR;
            marker.Outline.color = isSubstitute ? Color.white : isHome ? S0UiConstants.FOCUS_COLOR : S0UiConstants.INK_COLOR;
            marker.Possession.enabled = hasBall;
        }

        private void BuildPitchPlayer(int index)
        {
            PlayerMarker marker = _players[index] = Marker(_playerLayer);
            marker.Root.anchorMin = marker.Root.anchorMax = Vector2.zero;
            marker.Fill.raycastTarget = true;
            var control = marker.Root.gameObject.AddComponent<Selectable>();
            control.transition = Selectable.Transition.None;
            control.navigation = new Navigation { mode = Navigation.Mode.None };
            _pitchControls[index] = control;
            Register(control, null, S0FocusNavigation.Role.PitchMarker);
            var triggers = marker.Root.gameObject.AddComponent<EventTrigger>().triggers;
            void On(EventTriggerType type, Action action)
            {
                var entry = new EventTrigger.Entry { eventID = type };
                entry.callback.AddListener(_ => action());
                triggers.Add(entry);
            }

            void Describe() => S0UiFactory.Set(_pitchDescription, _view.PitchPlayerDescription(index));
            On(EventTriggerType.PointerEnter, Describe);
            On(EventTriggerType.Select, Describe);
            On(EventTriggerType.PointerClick, () => FocusPitch(index));
            void Leave() => S0UiFactory.Set(_pitchDescription, L("pitch.description"));
            On(EventTriggerType.PointerExit, Leave);
            On(EventTriggerType.Deselect, Leave);
        }

        private void BuildWindows()
        {
            BuildTeamWindows(0, MatchWindow.HomeFormation, MatchWindow.HomeLineup, MatchWindow.HomeStatistics, MatchWindow.HomeBench);
            BuildTeamWindows(1, MatchWindow.AwayFormation, MatchWindow.AwayLineup, MatchWindow.AwayStatistics, MatchWindow.AwayBench);

            RectTransform card = Window(MatchWindow.MatchStatistics, out _matchCaption);
            Text[] titles = S0TextTable.Heading(_ui, card, StatisticShares);
            S0UiFactory.Set(titles[0], L("team.home"));
            S0UiFactory.Set(titles[1], L("statistics.column"));
            S0UiFactory.Set(titles[2], L("team.away"));
            AlignStatistics(titles);
            _matchStatistics = new S0TextTable(_ui, LinedColumn("Statistics", card), "Statistic row", S0UiConstants.STATISTIC_ROW_HEIGHT, StatisticShares);
            RectTransform notes = NoticeColumn(card);
            _notice = _ui.Reason(notes, true);
            _ui.Label(notes, L("statistics.loose_ball"), S0UiFactory.TextStyle.Small);
            CardRegion(card, null);

            card = Window(MatchWindow.MatchEvents, out _);
            titles = S0TextTable.Heading(_ui, card, EventShares);
            S0UiFactory.Set(titles[0], L("event.minute"));
            S0UiFactory.Set(titles[1], L("event.text"));
            _matchEvents = new S0TextTable(_ui, LinedColumn("Events", card), "Event row", S0UiConstants.TABLE_ROW_HEIGHT, EventShares);
            _matchEventsNone = EmptyLine(card, L("event.none"));
            _eventsNotice = WindowNotice(card);
            CardRegion(card, null);

            card = Window(MatchWindow.TeamChanges, out _);
            RectTransform changes = _ui.Column("Changes", card);
            _current = _ui.Label(changes, "");
            _mentality = Control(changes, L("action.mentality"), () => OpenDialog(_mentality, _view.OpenMentality), null);
            _mentalityReason = _ui.Reason(changes);
            _substitution = Control(changes, L("action.substitution"), () => OpenDialog(_substitution, _view.OpenSubstitution), null);
            _used = _ui.Label(changes, "");
            _substitutionReason = _ui.Reason(changes);
            _matchFeedback = _ui.Column("Feedback region", changes, 0);
            Heading(_matchFeedback, L("heading.feedback"), null, S0UiFactory.TextStyle.Subheading);
            _earlierToggle = Control(_matchFeedback, "", _view.ToggleEarlierFeedback, null);
            _earlierRoot = _ui.Column("Earlier feedback", _matchFeedback, 0);
            _feedbackRoot = _ui.Column("Latest feedback", _matchFeedback, 0);
            CardRegion(card, null);
        }

        private void BuildTeamWindows(int team, MatchWindow formation, MatchWindow lineup, MatchWindow statistics, MatchWindow bench)
        {
            RectTransform card = Window(formation, out _formationNames[team]);
            RectTransform body = _ui.Column("Formation", card, S0UiConstants.GAP);
            body.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.UpperCenter;
            body.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = false;
            RectTransform pitch = _ui.Node("Formation pitch", body);
            pitch.gameObject.AddComponent<S0PitchLayout>().MaximumWidth = _ui.Px(S0UiConstants.FORMATION_MAX_WIDTH);
            S0UiFactory.Fill(pitch, S0UiConstants.SURROUND_COLOR);
            RectTransform halfway = _ui.Node("Halfway line", pitch);
            halfway.anchorMin = new Vector2(0.5f, 0);
            halfway.anchorMax = new Vector2(0.5f, 1);
            halfway.sizeDelta = new Vector2(1, 0);
            S0UiFactory.Fill(halfway, S0UiConstants.LINE_COLOR);
            _ui.Border(pitch, S0UiConstants.LINE_COLOR, false);
            _formationPlayers[team] = new PlayerMarker[MatchEngineConstants.PLAYERS_PER_TEAM];
            for (int i = 0; i < _formationPlayers[team].Length; i++)
                _formationPlayers[team][i] = Marker(pitch);
            CardRegion(card, null);

            _lineupTables[team] = PlayerTable(lineup, "Line-up");
            _benchTables[team] = PlayerTable(bench, "Bench");
            card = Window(statistics, out _);
            _teamStatistics[team] = new S0TextTable(_ui, LinedColumn("Team statistics", card), "Team statistic row", S0UiConstants.TABLE_ROW_HEIGHT, TeamStatisticShares);
            _teamStatisticsNotices[team] = WindowNotice(card);
            CardRegion(card, null);
        }

        private S0TextTable PlayerTable(MatchWindow window, string name)
        {
            RectTransform card = Window(window, out _);
            Text[] titles = S0TextTable.Heading(_ui, card, PlayerShares);
            S0UiFactory.Set(titles[0], L("lineup.shirt"));
            S0UiFactory.Set(titles[1], L("lineup.player"));
            S0UiFactory.Set(titles[2], L("lineup.status"));
            var table = new S0TextTable(_ui, LinedColumn(name, card), "Player row", S0UiConstants.TABLE_ROW_HEIGHT, PlayerShares);
            CardRegion(card, null);
            return table;
        }

        private string WindowTitle(MatchWindow window)
        {
            switch (window)
            {
                case MatchWindow.HomeFormation: return L("window.home_formation");
                case MatchWindow.HomeLineup: return L("window.home_lineup");
                case MatchWindow.HomeStatistics: return L("window.home_statistics");
                case MatchWindow.HomeBench: return L("window.home_bench");
                case MatchWindow.AwayFormation: return L("window.away_formation");
                case MatchWindow.AwayLineup: return L("window.away_lineup");
                case MatchWindow.AwayStatistics: return L("window.away_statistics");
                case MatchWindow.AwayBench: return L("window.away_bench");
                case MatchWindow.MatchStatistics: return L("heading.statistics");
                case MatchWindow.MatchEvents: return L("window.events");
                case MatchWindow.TeamChanges: return L("heading.changes");
                default: throw new ArgumentOutOfRangeException(nameof(window));
            }
        }

        // A notice's accent bar would otherwise stretch the box into a short column's spare height.
        private RectTransform NoticeColumn(RectTransform card)
        {
            RectTransform column = _ui.Column("Notes", card);
            column.gameObject.AddComponent<LayoutElement>().flexibleHeight = 0;
            return column;
        }

        private Text WindowNotice(RectTransform card) => _ui.Reason(NoticeColumn(card), true);

        // The column goes with its notice; its padding would otherwise stay behind.
        private static void SetWindowNotice(Text notice, string text)
        {
            S0UiFactory.SetBoxed(notice, text);
            notice.transform.parent.parent.gameObject.SetActive(text.Length > 0);
        }

        private RectTransform Window(MatchWindow window, out Text aside)
        {
            RectTransform card = _ui.Card(window.ToString(), _windowStore, WindowTitle(window), out _, out aside);
            Button arrange = Control(card.Find("Card heading"), Disclosure(false, L("action.arrange")),
                () => ToggleMatchMenu(MatchMenu.Arrange, _windowArrange[(int)window], window), null);
            _windowArrange[(int)window] = arrange;
            return _windowCards[(int)window] = card;
        }

        private void BuildMatchMenu(RectTransform canvas)
        {
            _matchMenuRoot = _ui.Overlay("Match menu", canvas);
            S0UiFactory.Stretch(_matchMenuRoot);
            _matchMenuBlocker = _ui.Node("Outside", _matchMenuRoot);
            S0UiFactory.Stretch(_matchMenuBlocker);
            _matchMenuBlocker.gameObject.AddComponent<Image>().color = Color.clear;
            var outside = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
            outside.callback.AddListener(_ => CloseMatchMenu(true));
            _matchMenuBlocker.gameObject.AddComponent<EventTrigger>().triggers.Add(outside);
            _matchMenuFrame = _ui.Node("Menu frame", _matchMenuRoot);
            _matchMenuFrame.anchorMin = _matchMenuFrame.anchorMax = _matchMenuFrame.pivot = Vector2.one;
            _matchMenuFrame.gameObject.AddComponent<Image>().color = S0UiConstants.PAGE_COLOR;
            RectTransform content = _ui.ScrollColumn(_matchMenuFrame, _matchMenuFrame, out _matchMenuScroll);
            content.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(S0UiConstants.GAP, S0UiConstants.GAP, S0UiConstants.GAP, S0UiConstants.GAP);
            RectTransform columns = _ui.Row("Menu windows", content, TextAnchor.UpperLeft);
            for (int i = 0; i < _menuColumns.Length; i++)
            {
                _menuColumns[i] = _ui.Column("Menu column", columns, 0);
                Flexible(_menuColumns[i], 1);
                _menuColumns[i].GetComponent<LayoutElement>().preferredWidth = 0;
            }

            _windowActions = _ui.Column("Window actions", content, 0);
            _windowMoves = _ui.Column("Moves", _windowActions, 0);
            _moveUp = MoveAction("action.move_up", () => _windowLayout.Shift(_arrangedWindow, -1));
            _moveDown = MoveAction("action.move_down", () => _windowLayout.Shift(_arrangedWindow, 1));
            _moveLeft = MoveAction("action.move_left", () => _windowLayout.MoveTo(_arrangedWindow, MatchWindowArea.Left));
            _moveMiddle = MoveAction("action.move_middle", () => _windowLayout.MoveTo(_arrangedWindow, MatchWindowArea.Middle));
            _moveRight = MoveAction("action.move_right", () => _windowLayout.MoveTo(_arrangedWindow, MatchWindowArea.Right));
            MoveAction("action.hide_window", () => _windowLayout.MoveTo(_arrangedWindow, MatchWindowArea.Hidden));
            _windowList = _ui.Column("Window list", _windowActions, 0);
            _windowsAllShown = _ui.Label(_windowList, L("context.windows_all"), S0UiFactory.TextStyle.Secondary);
            for (int i = 0; i < WindowCount; i++)
            {
                var window = (MatchWindow)i;
                _windowShow[i] = Control(_windowList, _view.Text.Format("window.show." + i, "window.show", WindowTitle(window)), () =>
                    Arrange(() => _windowLayout.MoveTo(window, MatchWindowLayout.HomeAreaOf(window)), window), _matchMenuScroll);
            }

            Control(_windowList, L("action.reset_windows"), () => Arrange(_windowLayout.Reset, null), _matchMenuScroll);
            _ui.Border(_matchMenuFrame, S0UiConstants.LINE_COLOR, false);
            _matchMenuRoot.gameObject.SetActive(false);
        }

        private Button MoveAction(string role, Action action) =>
            Control(_windowMoves, L(role), () => Arrange(action, _arrangedWindow), _matchMenuScroll);

        // Applies one layout change, keeps it for the next match and puts focus where the player can go on.
        private void Arrange(Action change, MatchWindow? window)
        {
            change();
            PlayerPrefs.SetString(WINDOW_LAYOUT_KEY, _windowLayout.Save());
            CloseMatchMenu(false);
            bool isShown = window.HasValue && _windowLayout.AreaOf(window.Value) != MatchWindowArea.Hidden;
            Focus(isShown ? _windowArrange[(int)window.Value] : _menuButtons[(int)MatchMenu.Windows]);
        }

        private void ToggleMatchMenu(MatchMenu menu, Button opener, MatchWindow window = default)
        {
            bool isSame = _menuOpener == opener && IsMatchMenuOpen;
            CloseMatchMenu(isSame);
            if (isSame)
                return;
            // A window's button may have scrolled out of view; its menu hangs under it.
            Focus(opener);
            _matchMenu = menu;
            _menuOpener = opener;
            _arrangedWindow = window;
            LabelOpener(true);
            bool showsWindows = MenuWindows[(int)menu].Length > 0;
            _menuColumns[0].parent.gameObject.SetActive(showsWindows);
            _windowActions.gameObject.SetActive(!showsWindows);
            _windowMoves.gameObject.SetActive(menu == MatchMenu.Arrange);
            _windowList.gameObject.SetActive(menu == MatchMenu.Windows);
            if (menu == MatchMenu.Arrange)
            {
                MatchWindowArea area = _windowLayout.AreaOf(window);
                _moveUp.gameObject.SetActive(_windowLayout.CanShift(window, -1));
                _moveDown.gameObject.SetActive(_windowLayout.CanShift(window, 1));
                _moveLeft.gameObject.SetActive(area != MatchWindowArea.Left);
                _moveMiddle.gameObject.SetActive(area != MatchWindowArea.Middle);
                _moveRight.gameObject.SetActive(area != MatchWindowArea.Right);
            }

            for (int i = 0; i < WindowCount; i++)
                _windowShow[i].gameObject.SetActive(_windowLayout.AreaOf((MatchWindow)i) == MatchWindowArea.Hidden);
            _windowsAllShown.gameObject.SetActive(_windowLayout.In(MatchWindowArea.Hidden).Count == 0);
            _matchMenuRoot.gameObject.SetActive(true);
            PlaceWindows();
            _matchMenuScroll.content.anchoredPosition = Vector2.zero;
            // Twice: the frame's height follows its content, whose text wraps at the width the first pass sets.
            for (int pass = 0; pass < 2; pass++)
            {
                LayoutMatchMenu();
                Canvas.ForceUpdateCanvases();
            }

            Selectable[] items = _matchMenuFrame.GetComponentsInChildren<Selectable>(false);
            int first = S0FocusNavigation.FirstAvailable(items, _isTabStop);
            if (first >= 0)
                Focus(items[first]);
        }

        private void CloseMatchMenu(bool returnsFocus)
        {
            if (!IsMatchMenuOpen)
                return;
            LabelOpener(false);
            _matchMenu = MatchMenu.None;
            _matchMenuRoot.gameObject.SetActive(false);
            PlaceWindows();
            if (returnsFocus)
                Focus(_menuOpener);
        }

        private void LabelOpener(bool isOpen) => _ui.SetButton(_menuOpener,
            Disclosure(isOpen, _matchMenu == MatchMenu.Arrange ? L("action.arrange") : _menuLabels[(int)_matchMenu]));

        // The bar stays usable while a drop-down is open, so the match can be paused or another one opened.
        private void LayoutMatchMenu()
        {
            if (!IsMatchMenuOpen)
                return;
            var cover = new Vector2(0, -_matchBar.rect.height);
            if (_matchMenuBlocker.offsetMax != cover)
                _matchMenuBlocker.offsetMax = cover;
            float width = _matchMenu == MatchMenu.Lineups ? S0UiConstants.LINEUP_MENU_WIDTH
                : MenuWindows[(int)_matchMenu].Length > 0 ? S0UiConstants.MENU_WIDTH : S0UiConstants.ACTION_MENU_WIDTH;
            HangUnder(_matchMenuRoot, _menuOpener, _matchMenuFrame, _matchMenuScroll, width);
        }

        // Every window has one card. It sits in its area, in an open drop-down, or in the store while neither shows it.
        private void PlaceWindows()
        {
            for (int a = 0; a <= (int)MatchWindowArea.Hidden; a++)
            {
                IReadOnlyList<MatchWindow> windows = _windowLayout.In((MatchWindowArea)a);
                bool isShown = !_view.IsWatching && a < _windowColumns.Length;
                for (int i = 0; i < windows.Count; i++)
                    PlaceWindow(windows[i], isShown ? _windowColumns[a] : _windowStore, i, _windowScroll);
                if (a < _windowColumns.Length)
                    _windowColumns[a].gameObject.SetActive(windows.Count > 0);
            }

            MatchWindow[][] columns = MenuWindows[(int)_matchMenu];
            for (int c = 0; c < _menuColumns.Length; c++)
            {
                _menuColumns[c].gameObject.SetActive(c < columns.Length);
                for (int i = 0; c < columns.Length && i < columns[c].Length; i++)
                    PlaceWindow(columns[c][i], _menuColumns[c], i, _matchMenuScroll);
            }

            _isPlacedForWatching = _view.IsWatching;
        }

        private void PlaceWindow(MatchWindow window, RectTransform host, int index, ScrollRect scroll)
        {
            RectTransform card = _windowCards[(int)window];
            if (card.parent != host)
                card.SetParent(host, false);
            card.SetSiblingIndex(index);
            _windowArrange[(int)window].gameObject.SetActive(!_view.IsWatching);
            foreach (Selectable item in card.GetComponentsInChildren<Selectable>(true))
                _scrolls[item] = scroll;
            if (window == MatchWindow.TeamChanges)
                _changesScroll = scroll;
        }

        private void BindMatch()
        {
            if (_view.Screen != ClientScreens.MatchView)
                CloseMatchMenu(false);
            if (_isPlacedForWatching != _view.IsWatching)
                PlaceWindows();
            bool isWatching = _view.IsWatching;
            S0UiFactory.Set(_matchScore, _view.Score);
            S0UiFactory.Set(_matchClock, _view.Clock);
            S0UiFactory.Set(_matchPeriod, _view.Period);
            S0UiFactory.Set(_speed, _view.Speed);
            _slower.interactable = _view.CanSlower;
            _faster.interactable = _view.CanFaster;
            _pause.interactable = _view.CanPause;
            _ui.SetButton(_pause, L(_view.IsPaused ? "action.resume" : "action.pause"));
            for (MatchMenu menu = MatchMenu.Changes; menu <= MatchMenu.Windows; menu++)
                _menuButtons[(int)menu].gameObject.SetActive(isWatching == (menu != MatchMenu.Windows));
            _matchBarRow.RightGroup = (RectTransform)_menuButtons[(int)(isWatching ? MatchMenu.Changes : MatchMenu.Windows)].transform;
            _ui.SetButton(_viewToggle, L(isWatching ? "action.simulate" : "action.watch"));
            _report.gameObject.SetActive(_view.CanReport);

            string reason = _view.ControlReason.Length > 0 ? _view.ControlReason : _view.SlowerReason.Length > 0 ? _view.SlowerReason : _view.FasterReason;
            S0UiFactory.Set(_playbackReason, reason);
            _matchStrip.gameObject.SetActive(isWatching || reason.Length > 0);
            _pitchDescription.gameObject.SetActive(isWatching);
            _windowGrid.Viewport.parent.gameObject.SetActive(!isWatching);
            _watchSpace.gameObject.SetActive(isWatching);
            S0UiFactory.SetBoxed(_pitchWaiting, _view.Frame.IsEmpty ? L("pitch.waiting") : "");
            bool showsPitch = isWatching && !_view.Frame.IsEmpty;
            _pitch.enabled = showsPitch;
            _playerLayer.gameObject.SetActive(showsPitch);
            _matchCamera.enabled = showsPitch && _view.Screen == ClientScreens.MatchView;

            S0UiFactory.Set(_current, _view.Text.Format("current", "mentality.current", _view.MentalityLabel(_view.CurrentMentality)));
            S0UiFactory.Set(_used, _view.SubstitutionsUsed);
            S0UiFactory.SetBoxed(_mentalityReason, _view.MentalityReason);
            S0UiFactory.SetBoxed(_substitutionReason, _view.SubstitutionReasonText);
            _mentality.interactable = _view.CanChangeMentality;
            _substitution.interactable = _view.CanSubstitute;
            S0UiFactory.SetBoxed(_notice, _view.StatisticsNotice);
            // The window title already names complete statistics; only a partial cutoff caption adds to it.
            S0UiFactory.Set(_matchCaption, _view.IsStatisticsIncomplete ? _view.StatisticsCaption : "");
            BindMatchTables();
            if (_view.Screen == ClientScreens.MainMenu)
            {
                _pitchEntryIndex = -1;
                S0UiFactory.Set(_pitchDescription, L("pitch.description"));
            }
        }

        private void BindMatchTables()
        {
            S0MatchSheets sheets = _view.Sheets;
            for (int team = 0; team < MatchEngineConstants.TEAM_COUNT; team++)
            {
                S0UiFactory.Set(_formationNames[team], sheets.Formation(team));
                BindPlayers(_lineupTables[team], sheets.Lineup(team));
                BindPlayers(_benchTables[team], sheets.Bench(team));
                for (int i = 0; i < _formationPlayers[team].Length; i++)
                {
                    PlayerMarker marker = _formationPlayers[team][i];
                    S0MatchSheets.PlayerRow player = sheets.Lineup(team)[i];
                    marker.Root.gameObject.SetActive(sheets.IsReady && !player.IsSentOff);
                    if (!sheets.IsReady)
                        continue;
                    // The goalkeeper's circle stays inside the frame.
                    Vector2 place = Vector2.Max(Vector2.Min(sheets.Shape(team)[i], Vector2.one * (1f - S0UiConstants.FORMATION_EDGE)), Vector2.one * S0UiConstants.FORMATION_EDGE);
                    marker.Root.anchorMin = marker.Root.anchorMax = place;
                    S0UiFactory.Set(marker.Number, player.Shirt);
                    StyleMarker(marker, team == 0, false, false);
                }
            }

            int rows = _view.HasStatistics ? _view.Statistics.Count : 0;
            for (int i = 0; i < rows; i++)
            {
                S0ScreenPresenter.StatisticRow statistic = _view.Statistics[i];
                Text[] cells = _matchStatistics.Row(i);
                AlignStatistics(cells);
                S0UiFactory.Set(cells[0], statistic.Home);
                S0UiFactory.Set(cells[1], statistic.Label);
                S0UiFactory.Set(cells[2], statistic.Away);
                for (int team = 0; team < MatchEngineConstants.TEAM_COUNT; team++)
                {
                    cells = _teamStatistics[team].Row(i);
                    cells[1].alignment = TextAnchor.MiddleRight;
                    S0UiFactory.Set(cells[0], statistic.Label);
                    S0UiFactory.Set(cells[1], team == 0 ? statistic.Home : statistic.Away);
                }
            }

            _matchStatistics.Trim(rows);
            for (int team = 0; team < MatchEngineConstants.TEAM_COUNT; team++)
            {
                _teamStatistics[team].Trim(rows);
                // Any window can be hidden, so each one with figures says when they stopped.
                SetWindowNotice(_teamStatisticsNotices[team], _view.StatisticsNotice);
            }

            for (int i = 0; i < sheets.Events.Count; i++)
            {
                Text[] cells = _matchEvents.Row(i);
                S0UiFactory.Set(cells[0], sheets.Events[i].Minute);
                S0UiFactory.Set(cells[1], sheets.Events[i].Text);
            }

            _matchEvents.Trim(sheets.Events.Count);
            ShowBox(_matchEventsNone, sheets.Events.Count == 0 && _view.EventsNotice.Length == 0);
            SetWindowNotice(_eventsNotice, _view.EventsNotice);
        }

        private void BindPlayers(S0TextTable table, IReadOnlyList<S0MatchSheets.PlayerRow> players)
        {
            int count = _view.Sheets.IsReady ? players.Count : 0;
            for (int i = 0; i < count; i++)
            {
                Text[] cells = table.Row(i);
                S0UiFactory.Set(cells[0], players[i].Shirt);
                S0UiFactory.Set(cells[1], players[i].Name);
                S0UiFactory.Set(cells[2], players[i].Status);
            }

            table.Trim(count);
        }

        private static void AlignStatistics(Text[] cells)
        {
            cells[0].alignment = cells[2].alignment = cells[1].alignment = TextAnchor.MiddleCenter;
        }

        private void BindPitch()
        {
            if (_view.Screen != ClientScreens.MatchView || _view.Frame.IsEmpty || !_view.IsWatching)
                return;
            if (_screenWidth != Screen.width || _screenHeight != Screen.height)
            {
                _screenWidth = Screen.width;
                _screenHeight = Screen.height;
                _topCover = _bottomCover = 0f;
                _isPitchDirty = true;
            }

            // UGUI normally lays out at render, after LateUpdate, so a rect read before that is out of date.
            if (_isPitchDirty)
                Canvas.ForceUpdateCanvases();
            _isPitchDirty = false;
            Vector2 size = _pitch.rectTransform.rect.size;
            if (size.x < 1f || size.y < 1f)
                return;
            ResizePitchTexture(size);
            // The larger cover seen at this window size stays, so the pitch does not move when the bar loses a line.
            _topCover = Mathf.Max(_topCover, _matchBar.rect.height / size.y);
            _bottomCover = Mathf.Max(_bottomCover, _matchStrip.rect.height / size.y);
            float over = Mathf.Max(1f, (_topCover + _bottomCover) / S0UiConstants.PITCH_COVER_MAX);
            _renderer.WholePitchCover = new Vector2(_topCover, _bottomCover) / over;

            float pixelsPerMetre = size.y / (2f * _matchCamera.orthographicSize);
            float wanted = Mathf.Max(_ui.Px(S0UiConstants.MARKER_SIZE), pixelsPerMetre * S0UiConstants.MARKER_LARGE_PITCH_M);
            float diameter = S0ScreenLayout.MarkerDiameter(pixelsPerMetre, wanted,
                S0UiConstants.MARKER_NUMBER_MIN, S0UiConstants.MARKER_MAX_M, out bool showsNumbers);
            diameter = Mathf.Round(diameter);
            int fontSize = Mathf.RoundToInt(diameter * S0UiConstants.MARKER_TEXT_SHARE);
            MatchFrameView frame = _view.Frame;
            Vector2 carrier = Vector2.negativeInfinity;
            for (int i = 0; i < _players.Length; i++)
            {
                var cue = frame.AgentCues[i];
                PlayerMarker marker = _players[i];
                Vector3 world = default;
                bool isVisible = !cue.IsSentOff && _renderer.TryGetRenderedAgentPosition(i, cue.PlayerId, out world);
                Vector3 point = isVisible ? _matchCamera.WorldToViewportPoint(world) : default;
                isVisible &= point.z > 0 && point.x >= 0 && point.x <= 1 && point.y >= 0 && point.y <= 1;
                if (marker.Root.gameObject.activeSelf != isVisible)
                    marker.Root.gameObject.SetActive(isVisible);
                if (!isVisible)
                    continue;
                StyleMarker(marker, _view.PitchMarkerIsHome(i), cue.IsSubstitute, frame.PossessingAgentId == i);
                marker.Root.sizeDelta = new Vector2(diameter, diameter);
                marker.Root.anchoredPosition = new Vector2(point.x * size.x, point.y * size.y);
                marker.Number.enabled = showsNumbers;
                marker.Number.fontSize = fontSize;
                S0UiFactory.Set(marker.Number, _view.PitchMarker(i));
                if (frame.PossessingAgentId != i)
                    continue;
                carrier = marker.Root.anchoredPosition;
                // Above the other players, just below the ball.
                if (marker.Root.GetSiblingIndex() != _playerLayer.childCount - 2)
                    marker.Root.SetSiblingIndex(_playerLayer.childCount - 2);
            }

            bool hasBall = _renderer.TryGetRenderedBallPosition(out Vector3 ball);
            Vector3 spot = hasBall ? _matchCamera.WorldToViewportPoint(ball) : default;
            hasBall &= spot.z > 0 && spot.x >= 0 && spot.x <= 1 && spot.y >= 0 && spot.y <= 1;
            if (_ballMarker.gameObject.activeSelf != hasBall)
                _ballMarker.gameObject.SetActive(hasBall);
            _ballMarker.sizeDelta = Vector2.one * Mathf.Round(Mathf.Max(diameter * S0UiConstants.BALL_SHARE, pixelsPerMetre * 2f * MatchClientConstants.BallMarkerRadiusM));
            var ballAt = new Vector2(spot.x * size.x, spot.y * size.y);
            // A held ball is at the player's own position, where it would cover the shirt number.
            if (Vector2.Distance(ballAt, carrier) < diameter * 0.5f)
                ballAt = carrier + new Vector2(diameter, -diameter) * S0UiConstants.HELD_BALL_OFFSET;
            _ballMarker.anchoredPosition = ballAt;
        }

        private void ResizePitchTexture(Vector2 size)
        {
            float scale = Mathf.Min(1f, S0UiConstants.MAX_TEXTURE_SIDE / Mathf.Max(size.x, size.y));
            int width = Mathf.Max(1, Mathf.RoundToInt(size.x * scale));
            int height = Mathf.Max(1, Mathf.RoundToInt(size.y * scale));
            if (_pitchTexture != null && _pitchTexture.width == width && _pitchTexture.height == height)
                return;
            _matchCamera.targetTexture = null;
            if (_pitchTexture != null)
            {
                _pitchTexture.Release();
                Destroy(_pitchTexture);
            }

            _pitchTexture = new RenderTexture(width, height, S0UiConstants.TEXTURE_DEPTH_BITS);
            _pitchTexture.Create();
            _pitch.texture = _pitchTexture;
            _matchCamera.targetTexture = _pitchTexture;
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-28 | —      | Owner request: full-window pitch with round players and drop-downs; movable windows when the match is simulated without watching. |
// | 1.1     | 2026-12-29 | —      | PR #607 review: the ball is drawn above the player circles, at the edge of the circle of the player who has it; that player is drawn above the others. |
// | 1.2     | 2026-12-29 | —      | PR #607 second review: every visible player's number is set each frame, not only the ball carrier's; the events window says when its list stopped. |
// | 1.3     | 2026-12-29 | —      | PR #607 third review: the home and away statistics windows show the statistics cutoff notice too. |
#endregion
