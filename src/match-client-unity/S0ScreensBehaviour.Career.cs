// File:     src/match-client-unity/S0ScreensBehaviour.Career.cs
// Created:  2026-11-03
// Modified: 2026-12-30 (club badge colours; focus on the control that opened a page)
// Modified (prior): 2026-12-29 (New Career club sections, with placeholders)
// Modified (prior): 2026-12-29 (Main Menu green, highlight and more actions; New Career club details)
// Modified (prior): 2026-12-28 (card region helper shared with Match View)
// Modified (prior): 2026-12-28 (Main Menu names the save Continue loads)
// Modified (prior): 2026-12-27 (mockup layout: shell bars, card grid, Main Menu, New Career and Load Career)
// Modified (prior): 2026-12-21
// Modified (prior): 2026-11-20 (standings region Tab stop; focus revealed after a page change)
// Modified (prior): 2026-11-19
// Modified (prior): 2026-11-05 (AR-3 M1: reuse coordinator's admitted career formatter.)
// Author:   —
// Spec:     Interactive Unity client §5-P7; shared S0 focus/layout; Code Standards #20 §12 rule 1
// Purpose:  Career UGUI adapter over cached coordinator snapshots; no worker or domain-state reads. This part
//           holds the menu, New Career, Load Career and the shared refresh; the season pages are in .Season.cs.

using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using TacticalDirector.ClientApp;
using TacticalDirector.UiFramework;

namespace TacticalDirector.MatchClientUnity
{
    public sealed partial class S0ScreensBehaviour
    {
        private ClientCareerCoordinator _career;
        private CareerScreenText _careerText;
        private int _careerRevision = -1;
        private ScreenId _careerLastScreen;
        private bool _wasCareerSeason;
        private string _careerUiError;
        private Selectable _careerFocusReturn, _careerNewHeading, _careerLoadHeading;
        private readonly List<Text> _careerNotices = new List<Text>();
        private readonly List<Text> _careerStatuses = new List<Text>();
        private readonly List<Button> _careerIdleButtons = new List<Button>();
        private readonly List<Button> _careerClubButtons = new List<Button>();
        private readonly List<Text> _careerClubBadges = new List<Text>(), _careerClubNotes = new List<Text>();
        private readonly List<Button> _careerLoadButtons = new List<Button>();
        private Button _careerContinue, _careerNew, _careerStart, _careerRetry, _demoButton;
        private Text _careerContinueNote, _careerNewNote, _careerClubCount, _careerChoice, _careerClubEmpty;
        private Text _careerClubBadge, _careerClubName, _careerClubTarget, _careerClubStrength, _careerClubOutlook, _careerClubAge;
        private Text _careerClubBalance, _careerClubTransfers, _careerClubWages;
        private RectTransform _careerClubs, _careerClubDetail;
        private S0TextTable _careerClubEleven;
        private static readonly float[] ClubPlayerShares = { 3f, 2f, 1f };
        private ScrollRect _careerClubScroll;
        // A scroll area inside a page: focusing one of its controls brings the area itself into the page's view too.
        private readonly Dictionary<ScrollRect, ScrollRect> _outerScrolls = new Dictionary<ScrollRect, ScrollRect>();
        // The part of a focused card that arrow keys scroll while it scrolls on its own.
        private readonly Dictionary<Selectable, ScrollRect> _regionScrolls = new Dictionary<Selectable, ScrollRect>();

        private string C(string role) => _careerText.Label(role);

        private Button CareerControl(Transform parent, string text, Action action, ScrollRect scroll,
            S0UiFactory.ControlKind kind = S0UiFactory.ControlKind.Secondary) =>
            RegisterCareerControl(_ui.Button(parent, text, () => RunCareer(action), kind), scroll);

        private Button RegisterCareerControl(Button button, ScrollRect scroll)
        {
            Register(button, scroll, S0FocusNavigation.Role.Action);
            _careerIdleButtons.Add(button);
            return button;
        }

        // The screen's main action keeps its width while its label changes, with the label in the middle.
        private void WideAction(Button button)
        {
            button.gameObject.AddComponent<LayoutElement>().minWidth = _ui.Px(S0UiConstants.PROGRESS_MIN_WIDTH);
            button.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
        }

        private void RunCareer(Action action)
        {
            if (_career.IsBusy) return;
            Selectable selected = EventSystem.current?.currentSelectedGameObject?.GetComponent<Selectable>();
            try { action(); _careerUiError = null; }
            catch (InvalidOperationException exception) { _careerUiError = exception.Message; }
            // A save closes the career menu it was chosen in, so focus returns to where that left it.
            if (selected != null && !selected.gameObject.activeInHierarchy)
                selected = EventSystem.current?.currentSelectedGameObject?.GetComponent<Selectable>();
            if (_career.IsBusy)
                _careerFocusReturn = selected;
            _applyVisibility();
            RefreshCareer(true);
        }

        private RectTransform CareerShell(GameObject root)
        {
            RectTransform shell = _ui.Shell(root.transform);
            _owned.Add(shell.parent.gameObject);
            return shell;
        }

        /// <summary>The error line under a top bar; it takes no room while there is nothing to report.</summary>
        private void AddCareerNotice(RectTransform shell) => _careerNotices.Add(_ui.Reason(shell, true));

        /// <summary>The footer: context on the left, what the client is doing (or a key hint) on the right.</summary>
        private Text AddCareerFooter(RectTransform shell)
        {
            S0FlowRow footer = _ui.ShellBar("Footer", shell, S0UiConstants.FOOTER_HEIGHT, false);
            Text context = _ui.Label(footer.transform, "", S0UiFactory.TextStyle.Small);
            Text status = _ui.Label(footer.transform, "", S0UiFactory.TextStyle.Small);
            footer.RightGroup = status.rectTransform;
            _careerStatuses.Add(status);
            return context;
        }

        private S0ScrollArea CareerScroll(RectTransform card, S0PanelGrid grid, ScrollRect page, out RectTransform content)
        {
            S0ScrollArea area = _ui.ScrollArea(card, grid, out content);
            _outerScrolls.Add(area.Scroll, page);
            return area;
        }

        /// <summary>Makes a card one Tab stop whose scrolling part the arrow keys move.</summary>
        private void CardRegion(RectTransform card, ScrollRect page, S0ScrollArea area = null)
        {
            // Rows fill the card's width, so its outline is drawn after them.
            card.Find("Border")?.SetAsLastSibling();
            var anchor = card.gameObject.AddComponent<Selectable>();
            anchor.navigation = new Navigation { mode = Navigation.Mode.None };
            anchor.transition = Selectable.Transition.None;
            Register(anchor, page, S0FocusNavigation.Role.Region);
            if (area != null)
                _regionScrolls.Add(anchor, area.Scroll);
        }

        private void BuildCareer(ClientCareerCoordinator career, GameObject menu, GameObject home,
            GameObject setup, GameObject load, Func<ulong> seed)
        {
            _career = career;
            _careerText = career.ScreenText;
            BuildCareerMenu(menu, seed);
            BuildNewCareer(setup);
            BuildLoadCareer(load);
            BuildSeason(home);
        }

        // Main Menu mockup: wordmark bar, title and actions on the left, emblem panel on the right.
        private void BuildCareerMenu(GameObject root, Func<ulong> seed)
        {
            RectTransform shell = CareerShell(root);
            _ui.Label(_ui.ShellBar("Top bar", shell, S0UiConstants.BAR_HEIGHT, true).transform, C("brand.title"), S0UiFactory.TextStyle.Identity);
            AddCareerNotice(shell);
            S0PanelGrid grid = _ui.Grid("Main menu", shell, out _menuScroll);
            RectTransform entry = _ui.GridColumn(grid, "Menu entry", S0UiConstants.MENU_COLUMN_WIDTH, 2);
            entry.gameObject.AddComponent<S0MaxWidth>().MaxWidth = _ui.Px(S0UiConstants.MENU_COLUMN_WIDTH);
            var layout = entry.GetComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.spacing = S0UiConstants.GAP;
            _menuHeading = Heading(entry, L("heading.menu"), _menuScroll, S0UiFactory.TextStyle.Strong);
            _menuHeading.GetComponent<Text>().color = S0UiConstants.FOCUS_COLOR;
            _ui.Label(entry, C("brand.title"), S0UiFactory.TextStyle.Brand);
            _ui.Label(entry, C("brand.subtitle"), S0UiFactory.TextStyle.Secondary);
            RectTransform rule = _ui.Node("Title rule", entry);
            rule.gameObject.AddComponent<LayoutElement>().minHeight = S0UiConstants.PADDING * 2;
            _ui.Strip(rule, 1, S0UiConstants.BADGE_LARGE, S0UiConstants.RULE_COLOR).rectTransform.offsetMin = new Vector2(0, S0UiConstants.PADDING * 2 - S0UiConstants.ACCENT_BAR_WIDTH);
            _careerContinue = MenuControl(entry, C("continue"), _career.ContinueCareer, out _careerContinueNote);
            _careerNew = MenuControl(entry, C("new"), () => _career.OpenNewCareer(seed()), out _careerNewNote);
            S0UiFactory.Set(_careerNewNote, C("note.new"));
            MenuControl(entry, C("load"), _career.OpenLoadCareer, out Text loadNote);
            S0UiFactory.Set(loadNote, C("note.load"));
            _careerRetry = CareerControl(entry, C("retry"), _career.Initialize, _menuScroll);
            _demoButton = Control(entry, L("action.demo"), _view.OpenSetup, _menuScroll);
            S0UiFactory.Set(_ui.ButtonNote(_demoButton, S0UiConstants.BAR_HEIGHT * 2), C("note.demo"));
            _ui.Label(entry, L("context.menu"), S0UiFactory.TextStyle.Small);
            BuildSheetOpeners(entry);
            BuildMenuEmblem(grid);
            AddCareerFooter(shell);
            BuildSheets(shell.parent);
        }

        private Button MenuControl(Transform parent, string text, Action action, out Text note)
        {
            Button button = CareerControl(parent, text, action, _menuScroll);
            note = _ui.ButtonNote(button, S0UiConstants.BAR_HEIGHT * 2);
            return button;
        }

        // The mockup's art-independent fallback: pitch lines and the XI mark. Decoration only.
        private void BuildMenuEmblem(S0PanelGrid grid)
        {
            RectTransform hero = _ui.GridColumn(grid, "Emblem", S0UiConstants.MENU_COLUMN_WIDTH, 3);
            RectTransform frame = _ui.Node("Emblem frame", hero);
            S0UiFactory.Fill(frame, S0UiConstants.EMBLEM_COLOR);
            var size = frame.gameObject.AddComponent<LayoutElement>();
            size.minHeight = _ui.Px(S0UiConstants.EMBLEM_SIZE + S0UiConstants.BAR_HEIGHT * 2);
            size.flexibleHeight = 1;
            RectTransform pitch = _ui.Node("Pitch lines", frame);
            S0UiFactory.Stretch(pitch);
            float inset = _ui.Px(S0UiConstants.BAR_HEIGHT);
            pitch.offsetMin = new Vector2(inset, inset);
            pitch.offsetMax = new Vector2(-inset, -inset);
            for (int i = 1; i < S0UiConstants.EMBLEM_STRIPES; i += 2)
            {
                RectTransform stripe = _ui.Node("Stripe", pitch);
                stripe.anchorMin = new Vector2((float)i / S0UiConstants.EMBLEM_STRIPES, 0);
                stripe.anchorMax = new Vector2((float)(i + 1) / S0UiConstants.EMBLEM_STRIPES, 1);
                stripe.sizeDelta = Vector2.zero;
                S0UiFactory.Fill(stripe, S0UiConstants.EMBLEM_STRIPE_COLOR);
            }

            _ui.Border(pitch, S0UiConstants.EMBLEM_LINE_COLOR, false);
            RectTransform halfway = _ui.Node("Halfway line", pitch);
            halfway.anchorMin = new Vector2(0.5f, 0);
            halfway.anchorMax = new Vector2(0.5f, 1);
            halfway.sizeDelta = new Vector2(1, 0);
            S0UiFactory.Fill(halfway, S0UiConstants.EMBLEM_LINE_COLOR);
            RectTransform ring = _ui.Node("Centre circle", pitch);
            float side = _ui.Px(S0UiConstants.EMBLEM_SIZE);
            ring.sizeDelta = new Vector2(side, side);
            _ui.Ring(ring, S0UiConstants.EMBLEM_RING_COLOR, Mathf.RoundToInt(side));
            RectTransform inner = _ui.Node("Inner circle", ring);
            inner.sizeDelta = ring.sizeDelta * S0UiConstants.EMBLEM_INNER_SHARE;
            _ui.Ring(inner, S0UiConstants.EMBLEM_LINE_COLOR, Mathf.RoundToInt(side));
            for (int axis = 0; axis < 2; axis++)
            {
                RectTransform line = _ui.Node("Cross line", ring);
                float length = Mathf.Round(side * S0UiConstants.EMBLEM_CROSS_SHARE);
                line.sizeDelta = axis == 0 ? new Vector2(length, 1) : new Vector2(1, length);
                S0UiFactory.Fill(line, S0UiConstants.EMBLEM_CROSS_COLOR);
            }

            Text mark = _ui.Label(ring, C("brand.badge"), S0UiFactory.TextStyle.Brand);
            mark.alignment = TextAnchor.MiddleCenter;
            S0UiFactory.Stretch(mark.rectTransform);
            _ui.Border(frame, S0UiConstants.CARD_LINE_COLOR, false);
        }

        // New Career mockup: scrolling club list, detail of the chosen club, pinned action bar.
        private void BuildNewCareer(GameObject root)
        {
            RectTransform shell = CareerShell(root);
            S0FlowRow bar = _ui.ShellBar("Top bar", shell, S0UiConstants.BAR_HEIGHT, true);
            _careerNewHeading = Heading(bar.transform, C("new"), null, S0UiFactory.TextStyle.Identity);
            _careerClubCount = _ui.Label(bar.transform, "", S0UiFactory.TextStyle.Small);
            bar.RightGroup = _careerClubCount.rectTransform;
            AddCareerNotice(shell);
            S0PanelGrid grid = _ui.Grid("New career", shell, out ScrollRect page);
            RectTransform left = _ui.GridColumn(grid, "Clubs column", S0UiConstants.SIDE_COLUMN_MIN + S0UiConstants.BAR_HEIGHT, 1);
            RectTransform list = _ui.Card("Clubs card", left, C("choose.title"), out _, out _);
            _careerClubScroll = CareerScroll(list, grid, page, out _careerClubs).Scroll;
            _careerClubs.name = "Career clubs";
            RectTransform right = _ui.GridColumn(grid, "Club column", S0UiConstants.CENTRE_COLUMN_MIN, 2);
            RectTransform card = _ui.Column("Club card", right, 0);
            S0UiFactory.Fill(card, S0UiConstants.SURFACE_COLOR);
            card.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;
            S0ScrollArea area = CareerScroll(card, grid, page, out RectTransform content);
            RectTransform body = _ui.Column("Club body", content);
            S0UiFactory.Fill(body, S0UiConstants.SURFACE_COLOR);
            _careerClubEmpty = _ui.Label(body, "");
            _careerClubDetail = _ui.Column("Club detail", body, S0UiConstants.GAP);
            _careerClubDetail.GetComponent<VerticalLayoutGroup>().spacing = S0UiConstants.PADDING * 2;
            RectTransform identity = _ui.Row("Club identity", _careerClubDetail);
            identity.GetComponent<HorizontalLayoutGroup>().spacing = S0UiConstants.PADDING;
            _careerClubBadge = _ui.Badge(identity, S0UiConstants.BADGE_LARGE);
            RectTransform title = _ui.Column("Club title", identity, 0);
            Flexible(title, 1);
            _careerClubName = _ui.Label(title, "", S0UiFactory.TextStyle.Title);
            _ui.Label(title, C("club.origin"), S0UiFactory.TextStyle.Secondary);
            _careerClubOutlook = _ui.Label(title, "");
            BuildClubUniforms(identity);
            RectTransform facts = _ui.Row("Club facts", _careerClubDetail, TextAnchor.UpperLeft);
            _careerClubTarget = ClubFact(facts, C("club.target"));
            S0UiFactory.Set(ClubFact(facts, C("club.media"), S0UiFactory.TextStyle.Body), C("club.pending"));
            _careerClubStrength = ClubFact(facts, C("club.strength"));
            _careerClubAge = ClubFact(facts, C("club.average_age"));
            RectTransform sections = _ui.Row("Club sections", _careerClubDetail, TextAnchor.UpperLeft);
            sections.GetComponent<HorizontalLayoutGroup>().spacing = S0UiConstants.PADDING * 2;
            RectTransform first = ClubColumn(sections), second = ClubColumn(sections);
            RectTransform eleven = _ui.Column("Club eleven", first, 0);
            RectTransform heading = _ui.Row("Eleven heading", eleven);
            Flexible(_ui.Label(heading, C("club.eleven"), S0UiFactory.TextStyle.Strong), 1);
            _ui.Label(heading, C("club.eleven.order"), S0UiFactory.TextStyle.Small);
            Text[] titles = S0TextTable.Heading(_ui, eleven, ClubPlayerShares);
            S0UiFactory.Set(titles[0], C("squad.column.name"));
            S0UiFactory.Set(titles[1], C("squad.column.position"));
            S0UiFactory.Set(titles[2], C("club.column.age"));
            _careerClubEleven = new S0TextTable(_ui, LinedColumn("Eleven rows", eleven), "Player row", S0UiConstants.TABLE_ROW_HEIGHT, ClubPlayerShares);
            BuildClubSections(first, second);
            _ui.Border(card, S0UiConstants.CARD_LINE_COLOR, false);
            CardRegion(card, page, area);
            S0FlowRow actions = _ui.ShellBar("Action bar", shell, S0UiConstants.ACTION_BAR_HEIGHT, false);
            CareerControl(actions.transform, C("back"), _career.CancelNewCareer, null);
            _careerChoice = _ui.Label(actions.transform, "");
            actions.RightGroup = _careerChoice.rectTransform;
            _careerStart = CareerControl(actions.transform, C("start"), _career.StartCareer, null, S0UiFactory.ControlKind.Primary);
            WideAction(_careerStart);
            AddCareerFooter(shell);
        }

        // Every "-" and "Not available yet" below waits for data that docs/tracking/club-profile-design.md describes.
        private void BuildClubSections(RectTransform first, RectTransform second)
        {
            ClubLine(ClubSection(first, C("club.rivals"), true), C("club.rivals.main"));
            RectTransform last = ClubSection(second, C("club.last"), true);
            ClubLine(last, C("club.last.finish"));
            ClubLine(last, C("club.last.record"));
            ClubLine(last, C("club.last.goals"));
            ClubLine(ClubSection(second, C("club.trophies"), true), C("club.trophies.league"));
            RectTransform facilities = ClubSection(second, C("club.facilities"), true);
            ClubLine(facilities, C("club.stadium"));
            ClubLine(facilities, C("club.stadium.seats"));
            ClubLine(facilities, C("club.facility.training"));
            ClubLine(facilities, C("club.facility.youth"));
            ClubLine(facilities, C("club.facility.medical"));
            RectTransform finances = ClubSection(second, C("club.finances"), false);
            S0UiFactory.Set(ClubLine(finances, C("club.finance.status")), C("club.pending"));
            _careerClubBalance = ClubLine(finances, C("club.finance.balance"));
            _careerClubTransfers = ClubLine(finances, C("club.finance.transfer"));
            _careerClubWages = ClubLine(finances, C("club.finance.wage"));
        }

        private void BuildClubUniforms(RectTransform identity)
        {
            RectTransform uniforms = _ui.Column("Club uniforms", identity, 0);
            // A column takes spare width unless told otherwise; the club's name needs it.
            uniforms.gameObject.AddComponent<LayoutElement>().flexibleWidth = 0;
            _ui.Label(uniforms, C("club.uniforms"), S0UiFactory.TextStyle.Secondary);
            RectTransform kits = _ui.Row("Uniform placeholders", uniforms, TextAnchor.UpperLeft);
            foreach (string role in new[] { "home.label", "away.label", "club.uniform.alternate" })
            {
                RectTransform kit = _ui.Column("Uniform", kits, 0);
                kit.gameObject.AddComponent<LayoutElement>().flexibleWidth = 0;
                RectTransform shirt = _ui.Node("Placeholder", kit);
                var size = shirt.gameObject.AddComponent<LayoutElement>();
                size.minHeight = size.preferredHeight = _ui.Px(S0UiConstants.UNIFORM_HEIGHT);
                size.minWidth = _ui.Px(S0UiConstants.UNIFORM_WIDTH);
                _ui.Border(shirt, S0UiConstants.LINE_COLOR, true);
                _ui.Label(kit, C(role), S0UiFactory.TextStyle.Small).alignment = TextAnchor.UpperCenter;
            }

            _ui.Label(uniforms, C("club.pending"), S0UiFactory.TextStyle.Small);
        }

        private RectTransform ClubColumn(Transform sections)
        {
            RectTransform column = _ui.Column("Club column", sections, 0);
            column.GetComponent<VerticalLayoutGroup>().spacing = S0UiConstants.PADDING;
            Flexible(column, 1);
            // Both columns take the same width whatever their text needs.
            column.GetComponent<LayoutElement>().preferredWidth = 0;
            return column;
        }

        private RectTransform ClubSection(Transform column, string title, bool isPending)
        {
            RectTransform section = _ui.Column("Club section", column, 0);
            RectTransform heading = _ui.Row("Section heading", section);
            Flexible(_ui.Label(heading, title, S0UiFactory.TextStyle.Strong), 1);
            if (isPending)
                _ui.Label(heading, C("club.pending"), S0UiFactory.TextStyle.Small);
            return LinedColumn("Section lines", section);
        }

        private Text ClubLine(Transform section, string label)
        {
            RectTransform row = _ui.ListRow("Club line", section, S0UiConstants.TABLE_ROW_HEIGHT);
            Flexible(_ui.Label(row, label, S0UiFactory.TextStyle.Secondary), 1);
            Text value = _ui.Label(row, C("club.blank"));
            value.alignment = TextAnchor.MiddleRight;
            return value;
        }

        private Text ClubFact(Transform facts, string label, S0UiFactory.TextStyle style = S0UiFactory.TextStyle.Identity)
        {
            RectTransform fact = _ui.Column("Club fact", facts, 0);
            Flexible(fact, 1);
            _ui.Label(fact, label, S0UiFactory.TextStyle.Secondary);
            // Equal columns, so a longer value wraps instead of narrowing its neighbours.
            fact.GetComponent<LayoutElement>().preferredWidth = 0;
            return _ui.Label(fact, "", style);
        }

        private void BuildLoadCareer(GameObject root)
        {
            RectTransform shell = CareerShell(root);
            _careerLoadHeading = Heading(_ui.ShellBar("Top bar", shell, S0UiConstants.BAR_HEIGHT, true).transform, C("load"), null,
                S0UiFactory.TextStyle.Identity);
            AddCareerNotice(shell);
            S0PanelGrid grid = _ui.Grid("Load career", shell, out ScrollRect page);
            RectTransform column = _ui.GridColumn(grid, "Saves column", S0UiConstants.SIDE_COLUMN_MIN, 1);
            RectTransform card = _ui.Card("Saves card", column, C("load.saves"), out _, out _);
            S0ScrollArea area = CareerScroll(card, grid, page, out RectTransform slots);
            for (int i = 0; i < CareerSaveSlots.SlotCount; i++)
            {
                CareerSaveSlot slot = (CareerSaveSlot)i;
                Button button = CareerControl(slots, "", () => _career.LoadCareer(slot), area.Scroll, S0UiFactory.ControlKind.Row);
                button.gameObject.AddComponent<LayoutElement>().minHeight = _ui.Px(S0UiConstants.BAR_HEIGHT);
                _careerLoadButtons.Add(button);
            }

            CareerControl(_ui.ShellBar("Action bar", shell, S0UiConstants.ACTION_BAR_HEIGHT, false).transform, C("back"),
                _career.CancelLoadCareer, null);
            AddCareerFooter(shell);
        }

        private Selectable CareerHeading(ScreenId screen) => IsCareerSeason(screen) ? _careerClubHeading :
            screen == ClientScreens.NewCareer ? _careerNewHeading : screen == ClientScreens.LoadCareer ? _careerLoadHeading : null;

        private bool IsCareerSeason(ScreenId screen) => _career != null && ClientScreenVisibility.From(screen).CareerSeasonRoot;

        private void RefreshCareer(bool force = false)
        {
            if (_career == null) return;
            ScreenId screen = _view.Screen;
            if (!force && _careerRevision == _career.Revision && _careerLastScreen == screen) return;
            bool changedScreen = _careerRevision < 0 || _careerLastScreen != screen;
            _careerRevision = _career.Revision;
            _careerLastScreen = screen;
            bool canAct = _career.IsInitialized && !_career.IsBusy;
            foreach (Button button in _careerIdleButtons) button.interactable = canAct;
            CareerHomeViewModel home = _career.Home;
            RefreshCareerMenu();
            RefreshNewCareer(canAct);
            RefreshLoadCareer(canAct);
            bool isSeason = IsCareerSeason(screen);
            bool changedPage = RefreshSeason(screen, in home);
            string notice = _careerUiError ?? _career.LastError ?? _career.LastProjectionError ??
                (home.AutosaveError != null ? _careerText.Text.Format("autosave", "autosave.error", home.AutosaveError) :
                screen == ClientScreens.MainMenu && canAct ? _careerText.SavesNote(_career.Load) : "");
            foreach (Text label in _careerNotices) S0UiFactory.SetBoxed(label, notice);
            string status = _career.IsBusy ? C("busy") : isSeason ? _careerText.LastAction(in home) : C("hint");
            foreach (Text label in _careerStatuses) S0UiFactory.Set(label, status);
            if (changedScreen || changedPage)
                SettleCareerLayout();
            if (changedPage)
                RevealCareerRow();

            Selectable heading = screen == ClientScreens.MainMenu ? _menuHeading : CareerHeading(screen);
            bool isWithinSeason = isSeason && _wasCareerSeason;
            if (_career.IsBusy || (changedScreen && !isWithinSeason))
                Focus(heading);
            else if (changedPage)
                Focus(_careerPageControl);
            // The season pages own their focus: a later presenter revision must not send it back to the heading.
            if (changedScreen && isWithinSeason)
                _lastScreen = screen;
            _wasCareerSeason = isSeason;
            if (!_career.IsBusy && _careerFocusReturn != null)
            {
                if (!changedScreen && string.IsNullOrEmpty(notice) && heading != null &&
                    EventSystem.current?.currentSelectedGameObject == heading.gameObject)
                    Focus(_careerFocusReturn);
                _careerFocusReturn = null;
            }
            RecoverFocus();
        }

        private void RefreshCareerMenu()
        {
            _demoButton.interactable = !_career.IsBusy;
            _careerRetry.gameObject.SetActive(!_career.IsInitialized);
            _careerRetry.interactable = !_career.IsInitialized && !_career.IsBusy;
            _careerContinue.interactable = _career.CanContinue;
            S0UiFactory.Set(_careerContinueNote, _careerText.ContinueNote(_career.Load));
            // Until the saves are read, nothing is suggested, so the highlight never jumps.
            bool isRead = _career.Load.Slots != null;
            Suggest(_careerContinue, _careerContinueNote, isRead && _career.Load.CanContinue);
            Suggest(_careerNew, _careerNewNote, isRead && !_career.Load.CanContinue);
            foreach (Button opener in _sheetOpeners)
                opener.interactable = !_career.IsBusy;
        }

        private void Suggest(Button button, Text note, bool isSuggested)
        {
            _ui.SetSuggested(button, isSuggested);
            note.color = isSuggested ? S0UiConstants.TEXT_COLOR : S0UiConstants.SECONDARY_COLOR;
        }

        private void RefreshNewCareer(bool canAct)
        {
            NewCareerViewModel preview = _career.NewCareer;
            int clubs = preview.Clubs == null ? 0 : preview.Clubs.Count;
            while (_careerClubButtons.Count < clubs)
            {
                int index = _careerClubButtons.Count;
                Button button = CareerControl(_careerClubs, "", () => _career.SelectClub(_career.NewCareer.Clubs[index].ClubId),
                    _careerClubScroll, S0UiFactory.ControlKind.Row);
                button.interactable = canAct;
                _careerClubBadges.Add(_ui.ButtonBadge(button));
                _careerClubNotes.Add(_ui.ButtonNote(button, S0UiConstants.BAR_HEIGHT * 2));
                button.gameObject.AddComponent<LayoutElement>().minHeight = _ui.Px(S0UiConstants.LIST_ROW_HEIGHT);
                _careerClubButtons.Add(button);
            }

            int chosen = -1;
            for (int i = 0; i < _careerClubButtons.Count; i++)
            {
                Button button = _careerClubButtons[i];
                button.gameObject.SetActive(i < clubs);
                if (i >= clubs) continue;
                bool isSelected = preview.HasSelection && preview.SelectedClubId == preview.Clubs[i].ClubId;
                if (isSelected) chosen = i;
                _ui.SetSelected(button, isSelected);
                _ui.SetButton(button, preview.Clubs[i].Name);
                S0UiFactory.SetBadge(_careerClubBadges[i], preview.Clubs[i].Name, preview.Clubs[i].ClubId);
                S0UiFactory.Set(_careerClubNotes[i], isSelected ? C("selected") : "");
            }

            RovingTabStop(_careerClubButtons, Mathf.Max(0, chosen));
            S0UiFactory.Set(_careerClubCount, clubs > 0 ? _careerText.Text.Format("choose.count", "choose.count", clubs) : "");
            S0UiFactory.Set(_careerClubEmpty, clubs > 0 ? C("choose.none") : "");
            _careerClubEmpty.gameObject.SetActive(chosen < 0);
            _careerClubDetail.gameObject.SetActive(chosen >= 0);
            _careerStart.interactable = _career.CanStart;
            S0UiFactory.Set(_careerChoice, clubs == 0 ? "" : chosen < 0 ? C("choose") : C("selection.ready"));
            if (chosen < 0) return;
            S0UiFactory.SetBadge(_careerClubBadge, preview.Clubs[chosen].Name, preview.Clubs[chosen].ClubId);
            S0UiFactory.Set(_careerClubName, preview.Clubs[chosen].Name);
            S0UiFactory.Set(_careerClubTarget, _careerText.Text.Format("club.target", "position.target", preview.DefaultObjectivePosition));
            int rank = preview.StrengthRank(chosen);
            S0UiFactory.Set(_careerClubStrength, _careerText.Text.Format("club.strength", "club.rank", rank, clubs));
            S0UiFactory.Set(_careerClubOutlook, _careerText.ClubOutlook(rank, clubs));
            S0UiFactory.Set(_careerClubAge, _careerText.AverageAge(preview.SelectedClub));
            S0UiFactory.Set(_careerClubBalance, _careerText.Amount("club.finance.balance", preview.SelectedClub.StartingBalance));
            S0UiFactory.Set(_careerClubTransfers, _careerText.Amount("club.finance.transfer", preview.SelectedClub.TransferBudget));
            S0UiFactory.Set(_careerClubWages, _careerText.Amount("club.finance.wage", preview.SelectedClub.WageBudget));
            IReadOnlyList<NewCareerClubDetail.Player> eleven = preview.SelectedClub.StartingEleven;
            for (int i = 0; i < eleven.Count; i++)
            {
                Text[] cells = _careerClubEleven.Row(i);
                S0UiFactory.Set(cells[0], _careerText.Text.Format("club.player.name." + i, "club.player", eleven[i].FirstName, eleven[i].LastName));
                S0UiFactory.Set(cells[1], _careerText.Position(eleven[i]));
                S0UiFactory.Set(cells[2], _careerText.Text.Format("club.player.age." + i, "club.player.age", eleven[i].Age));
            }

            _careerClubEleven.Trim(eleven.Count);
        }

        private void RefreshLoadCareer(bool canAct)
        {
            var slots = _career.Load.Slots;
            for (int i = 0; i < _careerLoadButtons.Count; i++)
            {
                Button button = _careerLoadButtons[i];
                button.gameObject.SetActive(slots != null);
                button.interactable = slots != null && canAct && slots[i].IsLoadable;
                if (slots != null) _ui.SetButton(button, _careerText.Slot(slots[i]));
            }
        }

        // A long list is one Tab stop; arrow keys move within it (see ChoiceArrow).
        private void RovingTabStop(List<Button> rows, int stop)
        {
            for (int i = 0; i < rows.Count; i++)
                _focusRoles[rows[i]] = i == stop ? S0FocusNavigation.Role.Action : S0FocusNavigation.Role.Anchor;
        }

        // A page that has just become visible measures its cards before the frame is drawn, so it never appears
        // in one arrangement and jumps to another.
        private void SettleCareerLayout()
        {
            for (int pass = 0; pass < 3; pass++)
            {
                Canvas.ForceUpdateCanvases();
                bool changed = false;
                foreach (S0ScrollArea area in GetComponentsInChildren<S0ScrollArea>(false))
                    changed |= area.Sync();
                if (!changed && pass > 0) break;
            }

            Canvas.ForceUpdateCanvases();
        }
    }
}
#region VersionHistory
// | Version | Date | Author | Notes |
// | 1.0 | 2026-11-03 | — | Persistent career pages, menu entries, cached binding and shared keyboard focus. |
// | 1.1 | 2026-11-04 | — | Separate selected-club status from the Start action and cache club rows independently. |
// | 1.2 | 2026-11-05 | — | T2: visible projection errors and consistent failed-entry rollback. |
// | 1.3 | 2026-11-05 | — | AR-3 M1: display labels use the same admitted CareerScreenText instance as coordinator failure copy. |
// | 1.4 | 2026-11-18 | — | Keep career feedback and recovery controls near the heading and hide unpopulated slot rows. |
// | 1.5 | 2026-11-18 | — | Follow the club list with Start, retain the pending Retry control and restore focus after same-screen work. |
// | 1.6 | 2026-11-19 | — | Bind a schedule disclosure to cached Career Home fixtures and calendar. |
// | 1.7 | 2026-11-19 | — | Keep keyboard focus in the calendar at the first and last week. |
// | 1.8 | 2026-11-19 | — | Page the fixture list (Earlier / Upcoming / Later fixtures) so every row is reachable by keyboard at 200% text scale; share the boundary focus rule with week paging. |
// | 1.9 | 2026-11-19 | — | Render round scores and aligned league standings from the cached snapshot. |
// | 1.10 | 2026-11-20 | — | Page the standings (eight rows under a position heading) with Higher / Your / Lower position controls after the rows, sharing the fixture paging focus rule, so every row is reachable by keyboard at 200% text scale. |
// | 1.11 | 2026-11-20 | — | PR #557 review: the page heading and rows are one Region Tab stop (top shown on focus, arrow keys scroll it), the paging controls reveal the whole standings block when it fits, and a page change reveals the focused control after the new rows are laid out. |
// | 1.12 | 2026-12-21 | — | Bind Squad and Availability pages with scroll regions and Back focus restoration. |
// | 1.13 | 2026-12-21 | — | Keep opener focus on the inspection routes without changing earlier career entry routes. |
// | 1.14 | 2026-12-27 | — | Rebuild Main Menu, New Career and Load Career on the mockup shell (fixed bars, card grid, own-scrolling lists); move the season pages to S0ScreensBehaviour.Season.cs. |
// | 1.15 | 2026-12-28 | — | PR #606 review: the Continue note names the save it loads, also while the career is busy. |
// | 1.16 | 2026-12-28 | — | CareerRegion is now CardRegion, because the Match View windows use it too. |
// | 1.17 | 2026-12-29 | — | Owner review: Main Menu in the mockup's green with Continue highlighted when a save can be loaded, and Options, Credits and Exit game; New Career shows the club's outlook, average age and starting eleven. A first start shows no save warning. |
// | 1.18 | 2026-12-29 | — | Owner request: the club panel gains uniforms, media prediction, rivals, last season, trophies, facilities and finances, with placeholders where no data is built; the panel scrolls on its own. |
// | 1.19 | 2026-12-30 | — | Club badges take their own colour; a season page change focuses the tab or view button that opened it. |
#endregion
