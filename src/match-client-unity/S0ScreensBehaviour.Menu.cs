// File:     src/match-client-unity/S0ScreensBehaviour.Menu.cs
// Created:  2026-12-29
// Modified: 2026-12-29
// Author:   —
// Spec:     Interactive Unity client §5-P7 (owner request December 29, 2026), Main Menu mockup, Code Standards #20
// Purpose:  Main Menu pop-ups: Options, Credits and Exit game.

using System;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

using TacticalDirector.ClientApp;

namespace TacticalDirector.MatchClientUnity
{
    public sealed partial class S0ScreensBehaviour
    {
        private const string TEXT_SIZE_KEY = "SystemXI.TextSize";

        private enum MenuSheet
        {
            Options,
            Credits,
            Exit
        }

        private static readonly int SheetCount = Enum.GetValues(typeof(MenuSheet)).Length;
        private readonly RectTransform[] _sheetPages = new RectTransform[SheetCount];
        private readonly Button[] _sheetOpeners = new Button[SheetCount];
        // The control that has focus when a pop-up opens. For Exit game that is Cancel.
        private readonly Button[] _sheetEntries = new Button[SheetCount];
        private readonly Button[] _textSizes = new Button[S0PresentationConfiguration.TextSizes.Count];
        private RectTransform _sheet, _sheetFrame;
        private ScrollRect _sheetScroll;
        private Text _textSizeLabel;
        private MenuSheet _openSheet;
        private string _fullScreenOn, _fullScreenOff;
        private int _textSize;

        private bool IsSheetOpen => _sheet != null && _sheet.gameObject.activeInHierarchy;

        private float StoredTextScale() =>
            S0PresentationConfiguration.TryGetScale(PlayerPrefs.GetInt(TEXT_SIZE_KEY, 0), out float stored) ? stored : _textScale;

        private void BuildSheetOpeners(Transform entry)
        {
            RectTransform row = _ui.Row("More actions", entry);
            float widest = 0f;
            for (int i = 0; i < SheetCount; i++)
            {
                var sheet = (MenuSheet)i;
                Button opener = Control(row, C(sheet == MenuSheet.Options ? "options" : sheet == MenuSheet.Credits ? "credits" : "exit"),
                    () => OpenSheet(sheet), _menuScroll);
                opener.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
                Flexible(opener, 1);
                _sheetOpeners[i] = opener;
                widest = Mathf.Max(widest, LayoutUtility.GetPreferredWidth((RectTransform)opener.transform));
            }

            // Three equal columns, as in the mockup.
            foreach (Button opener in _sheetOpeners)
                opener.GetComponent<LayoutElement>().preferredWidth = widest;
        }

        private void BuildSheets(Transform canvas)
        {
            _sheet = _ui.Overlay("Menu pop-up", canvas);
            S0UiFactory.Stretch(_sheet);
            RectTransform backdrop = _ui.Node("Backdrop", _sheet);
            S0UiFactory.Stretch(backdrop);
            backdrop.gameObject.AddComponent<Image>().color = S0UiConstants.BACKDROP_COLOR;
            var outside = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
            outside.callback.AddListener(_ => CloseSheet());
            backdrop.gameObject.AddComponent<EventTrigger>().triggers.Add(outside);
            _sheetFrame = _ui.Node("Pop-up frame", _sheet);
            _sheetFrame.anchorMin = _sheetFrame.anchorMax = _sheetFrame.pivot = new Vector2(0.5f, 0.5f);
            _sheetFrame.gameObject.AddComponent<Image>().color = S0UiConstants.SURFACE_COLOR;
            RectTransform content = _ui.ScrollColumn(_sheetFrame, _sheetFrame, out _sheetScroll);
            _ui.Border(_sheetFrame, S0UiConstants.LINE_COLOR, false);

            RectTransform options = SheetPage(content, MenuSheet.Options, C("options"));
            _fullScreenOn = _careerText.Text.Format("options.screen.on", "options.screen", C("options.on"));
            _fullScreenOff = _careerText.Text.Format("options.screen.off", "options.screen", C("options.off"));
            _sheetEntries[(int)MenuSheet.Options] = Control(options, FullScreenLabel(), ToggleFullScreen, _sheetScroll);
            _textSizeLabel = _ui.Label(options, "", S0UiFactory.TextStyle.Strong);
            RectTransform sizes = _ui.Row("Text sizes", options);
            for (int i = 0; i < _textSizes.Length; i++)
            {
                int percent = S0PresentationConfiguration.TextSizes[i];
                _textSizes[i] = Control(sizes, _careerText.Text.Format("options.percent." + percent, "options.percent", percent),
                    () => ChooseTextSize(percent), _sheetScroll);
            }

            _ui.Label(options, C("options.reload"), S0UiFactory.TextStyle.Small);
            SheetAction(options, C("options.done"), ApplyOptions, S0UiFactory.ControlKind.Primary);

            RectTransform credits = SheetPage(content, MenuSheet.Credits, C("credits"));
            _ui.Label(credits, C("brand.title"), S0UiFactory.TextStyle.Strong);
            _ui.Label(credits, C("brand.subtitle"));
            _ui.Label(credits, C("credits.engine"));
            _sheetEntries[(int)MenuSheet.Credits] = SheetAction(credits, C("close"), CloseSheet, S0UiFactory.ControlKind.Primary);

            RectTransform exit = SheetPage(content, MenuSheet.Exit, C("exit.title"));
            _ui.Label(exit, C("exit.note"));
            RectTransform actions = _ui.Row("Pop-up actions", exit, TextAnchor.MiddleRight);
            _sheetEntries[(int)MenuSheet.Exit] = Control(actions, C("cancel"), CloseSheet, _sheetScroll);
            Control(actions, C("exit"), Application.Quit, _sheetScroll, S0UiFactory.ControlKind.Primary);
            _sheet.gameObject.SetActive(false);
        }

        private RectTransform SheetPage(Transform content, MenuSheet sheet, string title)
        {
            RectTransform page = _ui.Column(title, content, 0);
            _ui.Label(page, title, S0UiFactory.TextStyle.Subheading);
            _sheetPages[(int)sheet] = page;
            return page;
        }

        private Button SheetAction(Transform page, string label, Action action, S0UiFactory.ControlKind kind) =>
            Control(_ui.Row("Pop-up actions", page, TextAnchor.MiddleRight), label, action, _sheetScroll, kind);

        private void OpenSheet(MenuSheet sheet)
        {
            _openSheet = sheet;
            for (int i = 0; i < SheetCount; i++)
                _sheetPages[i].gameObject.SetActive(i == (int)sheet);
            ChooseTextSize(Mathf.RoundToInt(_ui.Scale * 100f));
            _sheet.gameObject.SetActive(true);
            Canvas.ForceUpdateCanvases();
            LayoutSheet();
            Focus(_sheetEntries[(int)sheet]);
        }

        private void CloseSheet()
        {
            _sheet.gameObject.SetActive(false);
            Focus(_sheetOpeners[(int)_openSheet]);
        }

        private void LayoutSheet()
        {
            if (!IsSheetOpen)
                return;
            Vector2 window = _sheet.rect.size;
            float width = Mathf.Min(_ui.Px(S0UiConstants.SHEET_WIDTH), window.x - S0UiConstants.GAP * 2);
            float height = Mathf.Min(LayoutUtility.GetPreferredHeight(_sheetScroll.content), window.y - S0UiConstants.GAP * 2);
            var size = new Vector2(Mathf.Round(width), Mathf.Round(height));
            if (_sheetFrame.sizeDelta != size)
                _sheetFrame.sizeDelta = size;
            // The window can also change by Alt+Enter, and a change shows only on a later frame.
            _ui.SetButton(_sheetEntries[(int)MenuSheet.Options], FullScreenLabel());
        }

        private string FullScreenLabel() => Screen.fullScreen ? _fullScreenOn : _fullScreenOff;

        private static void ToggleFullScreen()
        {
            int width = Display.main.systemWidth, height = Display.main.systemHeight;
            if (Screen.fullScreen)
                Screen.SetResolution(Mathf.RoundToInt(width * S0UiConstants.WINDOWED_SHARE), Mathf.RoundToInt(height * S0UiConstants.WINDOWED_SHARE), FullScreenMode.Windowed);
            else
                Screen.SetResolution(width, height, FullScreenMode.FullScreenWindow);
        }

        private void ChooseTextSize(int percent)
        {
            _textSize = percent;
            S0UiFactory.Set(_textSizeLabel, _careerText.Text.Format("options.text", "options.text", percent));
            for (int i = 0; i < _textSizes.Length; i++)
                _ui.SetSelected(_textSizes[i], S0PresentationConfiguration.TextSizes[i] == percent);
        }

        // Every size in the client comes from the text scale it was built with, so a new one builds the client again.
        // No match or career is open on the Main Menu, so nothing is lost by that.
        private void ApplyOptions()
        {
            if (_textSize == Mathf.RoundToInt(_ui.Scale * 100f))
            {
                CloseSheet();
                return;
            }

            PlayerPrefs.SetInt(TEXT_SIZE_KEY, _textSize);
            PlayerPrefs.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-29 | —      | Owner review of the Main Menu: Options (full screen, text size), Credits and Exit game from the mockup. |
#endregion
