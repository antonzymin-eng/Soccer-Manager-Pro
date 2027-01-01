// File:     src/match-client-unity/S0ScreensBehaviour.Columns.cs
// Created:  2026-12-31
// Modified: 2026-12-31
// Author:   —
// Spec:     docs/tracking/interactive-unity-client-design.md §5-P7 (owner request December 31, 2026), Code Standards #20
// Purpose:  Tables whose columns the player arranges, and the window that arranges them without a mouse.

using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using TacticalDirector.ClientApp;

namespace TacticalDirector.MatchClientUnity
{
    public sealed partial class S0ScreensBehaviour
    {
        // The saved text of a table's columns, followed by the table's own word.
        private const string COLUMNS_KEY = "SystemXI.Columns.";

        /// <summary>One table with its place in the Columns window.</summary>
        private sealed class ArrangedTable
        {
            internal S0ColumnTable Table;
            internal string Key, TitleRole, NoteRole;
            internal Button Opener;
            /// <summary>The controls that add a column, by column, and the group each one stands in.</summary>
            internal Button[] Adders;
            internal GameObject[] Groups;
            internal GameObject Choices;
        }

        /// <summary>What the Columns window does to the chosen column.</summary>
        private enum ColumnAction
        {
            MoveLeft,
            MoveRight,
            Narrower,
            Wider,
            Automatic,
            Remove
        }

        private static readonly string[] ColumnActionRoles =
        {
            "columns.move_left", "columns.move_right", "columns.narrower", "columns.wider", "columns.automatic", "columns.remove"
        };

        private readonly List<ArrangedTable> _arrangedTables = new List<ArrangedTable>();
        private readonly List<Button> _columnChips = new List<Button>();
        private readonly Button[] _columnActions = new Button[ColumnActionRoles.Length];
        private RectTransform _columnsPopUp, _columnsFrame;
        private ScrollRect _columnsScroll;
        private S0FlowRow _columnsShown;
        private Text _columnsTitle, _columnsAll, _columnsNote;
        private Button _columnsDone;
        private ArrangedTable _arranged;
        private int _arrangedColumn;

        private bool IsColumnsOpen => _columnsPopUp != null && _columnsPopUp.gameObject.activeInHierarchy;

        /// <summary>
        /// A table at the end of <paramref name="card"/> with the player's saved columns, and a link in the card's
        /// heading that opens the Columns window for it. The other arguments are those of <see cref="S0ColumnTable"/>.
        /// </summary>
        private S0ColumnTable ArrangeableTable(string key, string titleRole, IReadOnlyList<TableColumn> columns, RectTransform card, Text aside,
            ScrollRect page, Predicate<int> isCentred, Action<int, int, Text> onCell, Func<int, UnityAction> sort = null, string noteRole = null)
        {
            var layout = new ColumnLayout(columns);
            layout.TryLoad(PlayerPrefs.GetString(COLUMNS_KEY + key, ""));
            var table = new S0ColumnTable(_ui, layout, card, isCentred, onCell, sort);
            var arranged = new ArrangedTable { Table = table, Key = key, TitleRole = titleRole, NoteRole = noteRole };
            arranged.Opener = HeadingLink(aside, C("columns"), () => OpenColumns(arranged, layout.Shown[0]), page);
            table.OnHeading = heading => RegisterCareerControl(heading, page).interactable = !_career.IsBusy;
            table.OnArrange = change => RunCareer(() => ArrangeColumns(arranged, change));
            table.OnMenu = column => RunCareer(() => OpenColumns(arranged, column));
            _arrangedTables.Add(arranged);
            return table;
        }

        /// <summary>The scrolling rows of <paramref name="table"/>.</summary>
        private S0ScrollArea TableRows(S0ColumnTable table, S0PanelGrid grid, ScrollRect page, out RectTransform rows)
        {
            S0ScrollArea area = CareerScroll(table.Body, grid, page, out rows);
            ((S0ScrollRect)area.Scroll).Table = table.View;
            _ui.PinThumb(table.View, area.Scroll);
            return area;
        }

        // Applies one change and keeps it for this computer's player.
        private static void ArrangeColumns(ArrangedTable arranged, Action change)
        {
            change();
            PlayerPrefs.SetString(COLUMNS_KEY + arranged.Key, arranged.Table.Layout.Save());
            PlayerPrefs.Save();
        }

        private void BuildColumnsWindow(Transform canvas)
        {
            _columnsPopUp = _ui.PopUp("Columns pop-up", canvas, CloseColumns, out _columnsFrame, out _columnsScroll, out RectTransform content);
            _columnsTitle = _ui.Label(content, "", S0UiFactory.TextStyle.Subheading);
            _ui.Label(content, C("columns.hint"), S0UiFactory.TextStyle.Small);
            _ui.Label(content, C("columns.shown"), S0UiFactory.TextStyle.Strong);
            _columnsShown = _ui.FlowRow("Shown columns", content);
            S0FlowRow actions = _ui.FlowRow("Column actions", content);
            for (int i = 0; i < _columnActions.Length; i++)
            {
                var action = (ColumnAction)i;
                _columnActions[i] = CareerControl(actions.transform, C(ColumnActionRoles[i]), () => ChangeColumn(action), _columnsScroll);
            }

            _ui.Label(content, C("columns.add"), S0UiFactory.TextStyle.Strong);
            _columnsAll = _ui.Label(content, C("columns.all"), S0UiFactory.TextStyle.Secondary);
            foreach (ArrangedTable arranged in _arrangedTables) BuildColumnChoices(content, arranged);
            _columnsNote = _ui.Label(content, "", S0UiFactory.TextStyle.Small);
            S0FlowRow end = _ui.FlowRow("Pop-up actions", content);
            CareerControl(end.transform, C("columns.reset"), () =>
            {
                ArrangeColumns(_arranged, _arranged.Table.Layout.Reset);
                _arrangedColumn = _arranged.Table.Layout.Shown[0];
            }, _columnsScroll);
            _columnsDone = CareerControl(end.transform, C("columns.done"), CloseColumns, _columnsScroll, S0UiFactory.ControlKind.Primary);
            end.RightGroup = (RectTransform)_columnsDone.transform;
            _columnsPopUp.gameObject.SetActive(false);
        }

        // One line of controls for each group of columns, in the order the groups first appear.
        private void BuildColumnChoices(Transform content, ArrangedTable arranged)
        {
            IReadOnlyList<TableColumn> columns = arranged.Table.Layout.Columns;
            RectTransform choices = _ui.Column("Columns to add", content, 0);
            arranged.Choices = choices.gameObject;
            arranged.Adders = new Button[columns.Count];
            arranged.Groups = new GameObject[columns.Count];
            var groups = new Dictionary<string, (GameObject root, S0FlowRow row)>(StringComparer.Ordinal);
            for (int i = 0; i < columns.Count; i++)
            {
                int column = i;
                if (!groups.TryGetValue(columns[i].GroupRole, out (GameObject root, S0FlowRow row) group))
                {
                    RectTransform root = _ui.Column("Column group", choices, 0);
                    root.GetComponent<VerticalLayoutGroup>().spacing = S0UiConstants.GAP / 2;
                    _ui.Label(root, C(columns[i].GroupRole), S0UiFactory.TextStyle.Small);
                    group = (root.gameObject, _ui.FlowRow("Group columns", root));
                    groups.Add(columns[i].GroupRole, group);
                }

                arranged.Groups[i] = group.root;
                arranged.Adders[i] = CareerControl(group.row.transform, C(columns[i].NameRole), () =>
                {
                    ArrangeColumns(arranged, () => arranged.Table.Layout.Show(column));
                    _arrangedColumn = column;
                }, _columnsScroll);
            }
        }

        private void OpenColumns(ArrangedTable arranged, int column)
        {
            _arranged = arranged;
            _arrangedColumn = column;
            _columnsPopUp.gameObject.SetActive(true);
            RefreshColumns();
            _columnsScroll.verticalNormalizedPosition = 1f;
            // The first pass gives the lines their width and the second their wrapped height.
            for (int pass = 0; pass < 2; pass++)
            {
                Canvas.ForceUpdateCanvases();
                LayoutColumns();
            }

            Focus(_columnChips[PlaceOfArranged()]);
        }

        private void CloseColumns()
        {
            _columnsPopUp.gameObject.SetActive(false);
            Focus(_arranged.Opener);
        }

        private void LayoutColumns()
        {
            if (IsColumnsOpen)
                _ui.FitFrame(_columnsPopUp, _columnsFrame, _columnsScroll, S0UiConstants.COLUMNS_WINDOW_WIDTH);
        }

        private int PlaceOfArranged()
        {
            IReadOnlyList<int> shown = _arranged.Table.Layout.Shown;
            for (int i = 0; i < shown.Count; i++)
                if (shown[i] == _arrangedColumn)
                    return i;
            return 0;
        }

        private void ChangeColumn(ColumnAction action)
        {
            ColumnLayout layout = _arranged.Table.Layout;
            int column = _arrangedColumn, place = PlaceOfArranged();
            float width = _arranged.Table.WidthOnShow(column);
            ArrangeColumns(_arranged, () =>
            {
                switch (action)
                {
                    case ColumnAction.MoveLeft: layout.MoveTo(column, place - 1); break;
                    case ColumnAction.MoveRight: layout.MoveTo(column, place + 1); break;
                    case ColumnAction.Narrower: layout.SetWidth(column, width - S0UiConstants.COLUMN_WIDTH_STEP); break;
                    case ColumnAction.Wider: layout.SetWidth(column, width + S0UiConstants.COLUMN_WIDTH_STEP); break;
                    case ColumnAction.Automatic: layout.ClearWidth(column); break;
                    default: layout.Hide(column); break;
                }
            });
            if (action == ColumnAction.Remove)
                _arrangedColumn = layout.Shown[Mathf.Min(place, layout.Shown.Count - 1)];
        }

        private void RefreshColumns()
        {
            if (!IsColumnsOpen) return;
            ColumnLayout layout = _arranged.Table.Layout;
            S0UiFactory.Set(_columnsTitle, _careerText.Text.Format("columns.title", "columns.title", C(_arranged.TitleRole)));
            S0UiFactory.Set(_columnsNote, _arranged.NoteRole == null ? "" : _careerText.Text.Format("columns.pending", "columns.pending", C(_arranged.NoteRole)));
            _columnsNote.gameObject.SetActive(_arranged.NoteRole != null);
            int chosen = PlaceOfArranged();
            for (int place = 0; place < layout.Shown.Count; place++)
            {
                if (_columnChips.Count <= place) AddColumnChip(place);
                _ui.SetButton(_columnChips[place], C(layout.Columns[layout.Shown[place]].NameRole));
                _ui.SetSelected(_columnChips[place], place == chosen);
                _columnChips[place].gameObject.SetActive(true);
            }

            for (int place = layout.Shown.Count; place < _columnChips.Count; place++)
                _columnChips[place].gameObject.SetActive(false);
            RovingTabStop(_columnChips, chosen);
            bool canAct = _career.IsInitialized && !_career.IsBusy;
            TableColumn column = layout.Columns[_arrangedColumn];
            bool isAutomatic = !layout.HasOwnWidth(_arrangedColumn);
            int width = layout.WidthOf(_arrangedColumn);
            void Allow(ColumnAction action, bool isAllowed) => _columnActions[(int)action].interactable = canAct && isAllowed;
            Allow(ColumnAction.MoveLeft, chosen > 0);
            Allow(ColumnAction.MoveRight, chosen < layout.Shown.Count - 1);
            Allow(ColumnAction.Narrower, isAutomatic || width > column.MinimumWidth);
            Allow(ColumnAction.Wider, isAutomatic || width < ClientAppConstants.COLUMN_MAX_WIDTH);
            Allow(ColumnAction.Automatic, !isAutomatic);
            Allow(ColumnAction.Remove, !column.IsRequired);
            foreach (ArrangedTable arranged in _arrangedTables) arranged.Choices.SetActive(arranged == _arranged);
            foreach (GameObject group in _arranged.Groups) group.SetActive(false);
            for (int i = 0; i < _arranged.Adders.Length; i++)
            {
                bool isShown = layout.IsShown(i);
                _arranged.Adders[i].gameObject.SetActive(!isShown);
                if (!isShown) _arranged.Groups[i].SetActive(true);
            }

            _columnsAll.gameObject.SetActive(layout.Shown.Count == layout.Columns.Count);
            LayoutRebuilder.MarkLayoutForRebuild(_columnsScroll.content);
        }

        private void AddColumnChip(int place)
        {
            Button chip = CareerControl(_columnsShown.transform, "", () => _arrangedColumn = _arranged.Table.Layout.Shown[place], _columnsScroll);
            chip.interactable = !_career.IsBusy;
            _columnChips.Add(chip);
        }

        /// <summary>Moves the focused table sideways when it has more columns than fit. Its headings keep their own arrows.</summary>
        private bool ScrollTable(int step)
        {
            GameObject selected = EventSystem.current?.currentSelectedGameObject;
            if (selected == null)
                return false;
            // A row is inside its table; a focused card has the table inside it.
            var view = selected.GetComponentInParent<S0TableView>();
            if (view == null && _focusRoles.TryGetValue(selected.GetComponent<Selectable>(), out S0FocusNavigation.Role role) && role == S0FocusNavigation.Role.Region)
                view = selected.GetComponentInChildren<S0TableView>();
            if (view == null || !view.IsWide)
                return false;
            foreach (Button heading in view.Table.Headings)
                if (heading.gameObject == selected)
                    return false;
            _keyboardFocus = true;
            view.ScrollBy(step * view.WheelStep);
            return true;
        }
    }
}
#region VersionHistory
// | Version | Date | Author | Notes |
// | 1.0 | 2026-12-31 | — | Owner request: columns can be added, removed, moved and resized in the squad table, the league table and the fixture list. |
#endregion
