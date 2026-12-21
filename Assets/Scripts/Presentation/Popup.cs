using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Line98.Presentation
{
    /// <summary>Modal window with a title, one line of text and one or two buttons.</summary>
    public sealed class Popup : MonoBehaviour
    {
        private const float OpenSeconds = 0.18f;
        private const float SideButtonOffset = 132f;

        private RectTransform _window;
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
            // Full-screen dimmer; it also blocks clicks on everything behind it.
            Image dimmer = ui.CreateImage("Popup", parent, Vector2.zero, Vector2.zero, null,
                new Color(0.03f, 0.03f, 0.10f, 0.72f));
            UiFactory.Stretch(dimmer.rectTransform);
            dimmer.raycastTarget = true;

            var popup = dimmer.gameObject.AddComponent<Popup>();
            popup.Build(ui);
            popup.Hide();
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

            gameObject.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(PlayOpen());
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void Build(UiFactory ui)
        {
            UiTheme theme = ui.Theme;
            Image window = ui.CreatePanel("Window", transform, new Vector2(0f, -40f),
                new Vector2(600f, 400f), theme.WindowColor);
            _window = window.rectTransform;

            _title = ui.CreateText("Title", _window, new Vector2(0f, 118f), new Vector2(560f, 70f),
                string.Empty, 46, Color.white);
            _details = ui.CreateText("Details", _window, new Vector2(0f, 32f), new Vector2(560f, 60f),
                string.Empty, 34, Color.white);

            var buttonSize = new Vector2(244f, 100f);
            _primaryButton = ui.CreateButton("PrimaryButton", _window, new Vector2(0f, -110f),
                buttonSize, theme.AccentColor);
            _primaryLabel = ui.CreateText("Label", _primaryButton.transform, new Vector2(0f, 5f),
                buttonSize, string.Empty, 32, theme.DarkTextColor);
            _primaryButton.onClick.AddListener(() => Close(_primaryAction));

            _secondaryButton = ui.CreateButton("SecondaryButton", _window, new Vector2(0f, -110f),
                buttonSize, theme.PrimaryColor);
            _secondaryLabel = ui.CreateText("Label", _secondaryButton.transform, new Vector2(0f, 5f),
                buttonSize, string.Empty, 32, Color.white);
            _secondaryButton.onClick.AddListener(() => Close(_secondaryAction));
        }

        private void Close(Action action)
        {
            Hide();
            action?.Invoke();
        }

        private IEnumerator PlayOpen()
        {
            for (float time = 0f; time < OpenSeconds; time += Time.unscaledDeltaTime)
            {
                float scale = Mathf.LerpUnclamped(0.7f, 1f, Easing.OutBack(time / OpenSeconds));
                _window.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }
            _window.localScale = Vector3.one;
        }

        private static void SetButtonX(Button button, float x)
        {
            var rect = (RectTransform)button.transform;
            rect.anchoredPosition = new Vector2(x, rect.anchoredPosition.y);
        }
    }
}
