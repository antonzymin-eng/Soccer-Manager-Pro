// File:     src/ui-toolkit-gallery/UiComponentGallery.cs
// Created:  2026-11-30
// Modified:  2026-11-30
// Author:   —
// Spec:     UI / Client Framework #38 §7.2, UI Toolkit presentation design T1
// Purpose:  Host the component gallery in a standalone scene with the normal runtime input path.

using UnityEngine;
using UnityEngine.UIElements;

namespace TacticalDirector.UiToolkit
{
    /// <summary>Creates and releases the gallery's runtime panel with the scene.</summary>
    public sealed class UiComponentGallery : MonoBehaviour
    {
        [SerializeField] private VisualTreeAsset _layout;
        [SerializeField] private ThemeStyleSheet _runtimeTheme;

        private PanelSettings _panelSettings;
        private GameObject _host;
        private UiKeyboardScope _keyboard;

        private void OnEnable()
        {
            _panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
            _panelSettings.themeStyleSheet = _runtimeTheme;
            _panelSettings.scaleMode = PanelScaleMode.ConstantPixelSize;

            _host = new GameObject("Gallery document");
            _host.SetActive(false);
            _host.transform.SetParent(transform, worldPositionStays: false);
            var document = _host.AddComponent<UIDocument>();
            document.panelSettings = _panelSettings;
            document.visualTreeAsset = _layout;
            _host.SetActive(true);

            _keyboard = GalleryView.Build(document.rootVisualElement.Q<VisualElement>("gallery"));
        }

        private void OnDisable()
        {
            _keyboard?.Dispose();
            _keyboard = null;
            if (_host != null)
            {
                _host.SetActive(false);
                Destroy(_host);
                _host = null;
            }

            if (_panelSettings != null)
            {
                Destroy(_panelSettings);
                _panelSettings = null;
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                   |
// | 1.0     | 2026-11-30 | —      | Initial standalone gallery host.                        |
// | 1.1     | 2026-11-30 | —      | Move to the Unity source tree.                          |
#endregion
