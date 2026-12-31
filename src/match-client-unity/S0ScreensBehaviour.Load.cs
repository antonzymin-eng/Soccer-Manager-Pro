// File:     src/match-client-unity/S0ScreensBehaviour.Load.cs
// Created:  2026-12-31
// Modified: 2026-12-31 (PR #607 review: delete only the confirmed save)
// Modified (prior): 2026-12-31
// Author:   —
// Spec:     docs/tracking/interactive-unity-client-design.md §5-P7 (D-P7-2 save promise, D-10), Code Standards #20
// Purpose:  Load career: a window with one card per save, and the question before a save is deleted.

using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

using TacticalDirector.ClientApp;

namespace TacticalDirector.MatchClientUnity
{
    public sealed partial class S0ScreensBehaviour
    {
        private sealed class SaveCard
        {
            internal GameObject Root, Badge;
            internal Text Initials, Title, Blocked, SlotLine, Facts, Problem;
            internal Button Load, Delete;
        }

        private readonly List<SaveCard> _saveCards = new List<SaveCard>();
        private RectTransform _loadArea, _loadWindow, _deletePopUp, _deleteFrame;
        private ScrollRect _loadScroll, _deleteScroll;
        private Selectable _careerLoadHeading;
        private Button _loadBack, _deleteCancel;
        private Text _deleteTarget;
        private CareerSlotSummary _deleteRow;

        private bool IsDeleteOpen => _deletePopUp != null && _deletePopUp.gameObject.activeInHierarchy;

        private void BuildLoadCareer(GameObject root)
        {
            RectTransform shell = CareerShell(root);
            _ui.Label(_ui.ShellBar("Top bar", shell, S0UiConstants.BAR_HEIGHT, true).transform, C("brand.title"), S0UiFactory.TextStyle.Identity);
            AddCareerNotice(shell);
            _loadArea = _ui.Node("Load career area", shell);
            _loadArea.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;
            _loadWindow = _ui.Window("Load career window", _loadArea, out _loadScroll, out RectTransform content);
            _careerLoadHeading = Heading(content, C("load"), _loadScroll, S0UiFactory.TextStyle.Identity);
            RectTransform cards = _ui.Column("Saves", content, 0);
            for (int i = 0; i < CareerSaveSlots.SlotCount; i++)
                _saveCards.Add(BuildSaveCard(cards, (CareerSaveSlot)i));
            _loadBack = CareerControl(_ui.Row("Window actions", content), C("back"), _career.CancelLoadCareer, _loadScroll);
            AddCareerFooter(shell);
            BuildDeletePopUp(shell.parent);
        }

        private SaveCard BuildSaveCard(Transform parent, CareerSaveSlot slot)
        {
            var card = new SaveCard();
            RectTransform row = _ui.Row("Save " + slot, parent);
            var layout = row.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = S0UiConstants.PADDING;
            layout.padding = new RectOffset(S0UiConstants.PADDING, S0UiConstants.PADDING, S0UiConstants.GAP + S0UiConstants.GAP / 2, S0UiConstants.GAP + S0UiConstants.GAP / 2);
            S0UiFactory.Fill(row, S0UiConstants.SUNKEN_COLOR);
            card.Root = row.gameObject;
            card.Initials = _ui.Badge(row, S0UiConstants.BADGE_MEDIUM);
            card.Badge = card.Initials.transform.parent.gameObject;
            RectTransform text = _ui.Column("Save text", row, 0);
            text.GetComponent<VerticalLayoutGroup>().spacing = S0UiConstants.GAP / 2;
            // Zero preferred width: the text takes what the badge and buttons leave, and wraps there.
            var size = text.gameObject.AddComponent<LayoutElement>();
            size.preferredWidth = 0;
            size.flexibleWidth = 1;
            RectTransform heading = _ui.Row("Save heading", text);
            card.Title = _ui.Label(heading, "", S0UiFactory.TextStyle.Subheading);
            card.Blocked = _ui.Tag(heading);
            card.Facts = _ui.Label(text, "", S0UiFactory.TextStyle.Body);
            card.SlotLine = _ui.Label(text, "", S0UiFactory.TextStyle.Small);
            card.Problem = _ui.Label(text, "", S0UiFactory.TextStyle.Small);
            card.Problem.color = S0UiConstants.FAILURE_COLOR;
            card.Load = CareerControl(row, C("load.action"), () => _career.LoadCareer(slot), _loadScroll, S0UiFactory.ControlKind.Primary);
            card.Delete = CareerControl(row, C("delete"), () => OpenDelete(slot), _loadScroll);
            _ui.Border(row, S0UiConstants.CARD_LINE_COLOR, false);
            return card;
        }

        private void BuildDeletePopUp(Transform canvas)
        {
            _deletePopUp = _ui.PopUp("Delete pop-up", canvas, CloseDelete, out _deleteFrame, out _deleteScroll, out RectTransform content);
            _ui.Label(content, C("delete.title"), S0UiFactory.TextStyle.Subheading);
            _deleteTarget = _ui.Label(content, "", S0UiFactory.TextStyle.Strong);
            _ui.Label(content, C("delete.note"));
            RectTransform actions = _ui.Row("Pop-up actions", content, TextAnchor.MiddleRight);
            _deleteCancel = CareerControl(actions, C("cancel"), CloseDelete, _deleteScroll);
            CareerControl(actions, C("delete"), () =>
            {
                CloseDelete();
                _career.DeleteSave(_deleteRow);
            }, _deleteScroll, S0UiFactory.ControlKind.Primary);
            _deletePopUp.gameObject.SetActive(false);
        }

        private void OpenDelete(CareerSaveSlot slot)
        {
            _deleteRow = _career.Load.Slots[(int)slot];
            S0UiFactory.Set(_deleteTarget, _careerText.SaveToDelete(in _deleteRow));
            _deletePopUp.gameObject.SetActive(true);
            // The first pass gives the text its width and the second its wrapped height.
            for (int pass = 0; pass < 2; pass++)
            {
                Canvas.ForceUpdateCanvases();
                LayoutLoadCareer();
            }

            Focus(_deleteCancel);
        }

        private void CloseDelete()
        {
            _deletePopUp.gameObject.SetActive(false);
            Focus(_saveCards[(int)_deleteRow.Slot].Delete);
        }

        private void LayoutLoadCareer()
        {
            if (_loadArea == null || !_loadArea.gameObject.activeInHierarchy)
                return;
            _ui.FitFrame(_loadArea, _loadWindow, _loadScroll, S0UiConstants.LOAD_WINDOW_WIDTH);
            if (IsDeleteOpen)
                _ui.FitFrame(_deletePopUp, _deleteFrame, _deleteScroll, S0UiConstants.SHEET_WIDTH);
        }

        private void RefreshLoadCareer(bool canAct)
        {
            var slots = _career.Load.Slots;
            for (int i = 0; i < _saveCards.Count; i++)
            {
                SaveCard card = _saveCards[i];
                card.Root.SetActive(slots != null);
                if (slots == null) continue;
                CareerSlotSummary slot = slots[i];
                bool hasSave = slot.State != CareerSlotState.Empty;
                string problem = _careerText.SaveProblem(in slot);
                S0UiFactory.Set(card.Title, _careerText.SaveTitle(in slot));
                S0UiFactory.SetTag(card.Blocked, problem.Length > 0 ? C("load.blocked") : "", S0UiConstants.FAILURE_COLOR, S0UiConstants.NEGATIVE_FILL_COLOR);
                ShowLine(card.Facts, _careerText.SaveFacts(in slot));
                ShowLine(card.SlotLine, _careerText.SaveSlotLine(in slot));
                ShowLine(card.Problem, problem);
                card.Badge.SetActive(slot.ManagedClubName.Length > 0);
                if (card.Badge.activeSelf)
                    S0UiFactory.SetBadge(card.Initials, slot.ManagedClubName, slot.ManagedClubId);
                card.Load.gameObject.SetActive(slot.IsLoadable);
                card.Load.interactable = canAct && slot.IsLoadable;
                card.Delete.gameObject.SetActive(hasSave);
                card.Delete.interactable = canAct && hasSave;
            }
        }

        private static void ShowLine(Text line, string text)
        {
            S0UiFactory.Set(line, text);
            line.gameObject.SetActive(text.Length > 0);
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-31 | —      | Owner review: save cards in a window smaller than the screen, the reason a save cannot be loaded, and delete with a confirmation. |
// | 1.1     | 2026-12-31 | —      | PR #607 review: a delete names the save it was confirmed for. |
#endregion
