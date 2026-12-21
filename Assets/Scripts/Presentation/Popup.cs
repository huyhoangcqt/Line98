using System;
using UnityEngine;
using UnityEngine.UI;

namespace Line98.Presentation
{
    /// <summary>Message popup: a title, one line of text and one or two buttons.</summary>
    public sealed class Popup : PopupWindow
    {
        private const float SideButtonOffset = 132f;

        private Text _title;
        private Text _details;
        private Button _primaryButton;
        private Button _secondaryButton;
        private Text _primaryLabel;
        private Text _secondaryLabel;
        private Action _primaryAction;
        private Action _secondaryAction;

        public static Popup Create(UiFactory ui, Transform parent)
        {
            Popup popup = CreateWindow<Popup>("Popup", ui, parent, new Vector2(0f, -40f), new Vector2(600f, 400f));
            popup.Build(ui);
            return popup;
        }

        public void SetPrimary(string label, Action action)
        {
            _primaryLabel.text = label;
            _primaryAction = action;
        }

        /// <summary>Pass a null label to show only the primary button.</summary>
        public void SetSecondary(string label, Action action)
        {
            bool isVisible = label != null;
            _secondaryButton.gameObject.SetActive(isVisible);
            _secondaryLabel.text = label ?? string.Empty;
            _secondaryAction = action;

            float offset = isVisible ? SideButtonOffset : 0f;
            SetButtonX(_primaryButton, offset);
            SetButtonX(_secondaryButton, -offset);
        }

        public void Show(string title, string details, Color detailsColor)
        {
            _title.text = title;
            _details.text = details;
            _details.color = detailsColor;
            Open();
        }

        private void Build(UiFactory ui)
        {
            UiTheme theme = ui.Theme;
            _title = ui.CreateText("Title", Window, new Vector2(0f, 118f), new Vector2(560f, 70f),
                string.Empty, 46, Color.white);
            _details = ui.CreateText("Details", Window, new Vector2(0f, 32f), new Vector2(560f, 60f),
                string.Empty, 34, Color.white);

            var buttonPosition = new Vector2(0f, -110f);
            var buttonSize = new Vector2(244f, 100f);
            _primaryButton = ui.CreateTextButton("PrimaryButton", Window, buttonPosition, buttonSize,
                theme.AccentColor, string.Empty, 32, theme.DarkTextColor, out _primaryLabel);
            _primaryButton.onClick.AddListener(() => Close(_primaryAction));

            _secondaryButton = ui.CreateTextButton("SecondaryButton", Window, buttonPosition, buttonSize,
                theme.PrimaryColor, string.Empty, 32, Color.white, out _secondaryLabel);
            _secondaryButton.onClick.AddListener(() => Close(_secondaryAction));
        }

        private void Close(Action action)
        {
            Hide();
            action?.Invoke();
        }

        private static void SetButtonX(Button button, float x)
        {
            var rect = (RectTransform)button.transform;
            rect.anchoredPosition = new Vector2(x, rect.anchoredPosition.y);
        }
    }
}
