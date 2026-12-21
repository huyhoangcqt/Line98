using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Line98.Presentation
{
    /// <summary>Settings window: music volume, sound volume and the background track.</summary>
    public sealed class SettingsPopup : PopupWindow
    {
        private const float WindowWidth = 620f;
        private const float HeightWithoutTracks = 550f;
        private const float TrackSpacing = 74f;

        private readonly List<Image> _trackPanels = new List<Image>();
        private readonly List<Text> _trackLabels = new List<Text>();
        private UiTheme _theme;
        private ITrackSetting _track;

        /// <summary>Raised when the window closes: a good moment to save.</summary>
        public event Action Closed;

        public static SettingsPopup Create(UiFactory ui, Transform parent, IVolumeSetting music,
            IVolumeSetting sound, ITrackSetting track, IReadOnlyList<string> trackTitles)
        {
            SettingsPopup popup = CreateWindow<SettingsPopup>("SettingsPopup", ui, parent,
                Vector2.zero, new Vector2(WindowWidth, HeightWithoutTracks + trackTitles.Count * TrackSpacing));
            popup._theme = ui.Theme;
            popup._track = track;
            popup.Build(ui, music, sound, trackTitles);
            track.Changed += popup.RefreshTracks;
            popup.RefreshTracks();
            return popup;
        }

        public void Show()
        {
            Open();
        }

        public override void Hide()
        {
            base.Hide();
            Closed?.Invoke();
        }

        private void OnDestroy()
        {
            if (_track != null)
                _track.Changed -= RefreshTracks;
        }

        private void Build(UiFactory ui, IVolumeSetting music, IVolumeSetting sound,
            IReadOnlyList<string> trackTitles)
        {
            // Rows are placed from the top edge, so the window fits any number of tracks.
            float top = Window.sizeDelta.y / 2f;

            ui.CreateText("Title", Window, new Vector2(0f, top - 65f), new Vector2(560f, 70f),
                "CÀI ĐẶT", 46, Color.white);

            VolumeRow.Create(ui, Window, top - 165f, "Nhạc nền", _theme.MusicOnIcon, _theme.MusicOffIcon, music);
            VolumeRow.Create(ui, Window, top - 285f, "Âm thanh", _theme.SoundOnIcon, _theme.SoundOffIcon, sound);

            ui.CreateText("TracksCaption", Window, new Vector2(0f, top - 376f), new Vector2(540f, 40f),
                "CHỌN BÀI NHẠC", 24, _theme.CaptionColor);
            for (int i = 0; i < trackTitles.Count; i++)
                CreateTrackButton(ui, i, trackTitles[i], top - 442f - i * TrackSpacing);

            Button done = ui.CreateTextButton("DoneButton", Window, new Vector2(0f, 75f - top),
                new Vector2(280f, 100f), _theme.AccentColor, "Xong", 34, _theme.DarkTextColor, out _);
            done.onClick.AddListener(Hide);
        }

        private void CreateTrackButton(UiFactory ui, int index, string title, float y)
        {
            Image panel = ui.CreatePanel("Track" + (index + 1), Window,
                new Vector2(0f, y), new Vector2(540f, 64f), Color.white);
            panel.raycastTarget = true;

            var button = panel.gameObject.AddComponent<Button>();
            button.targetGraphic = panel;
            button.onClick.AddListener(() => _track.Index = index);

            Text label = ui.CreateText("Label", panel.transform, Vector2.zero, new Vector2(500f, 60f),
                title, 28, Color.white);
            _trackPanels.Add(panel);
            _trackLabels.Add(label);
        }

        private void RefreshTracks()
        {
            // A saved index may be too large after tracks were removed.
            int selected = Mathf.Min(_track.Index, _trackPanels.Count - 1);
            for (int i = 0; i < _trackPanels.Count; i++)
            {
                bool isSelected = i == selected;
                _trackPanels[i].color = isSelected ? _theme.AccentColor : _theme.CardColor;
                _trackLabels[i].color = isSelected ? _theme.DarkTextColor : Color.white;
            }
        }
    }
}
