using UnityEngine;
using UnityEngine.UI;

namespace Line98.Presentation
{
    /// <summary>Factory: creates uGUI elements that share one theme.</summary>
    public sealed class UiFactory
    {
        public UiTheme Theme { get; }

        public UiFactory(UiTheme theme)
        {
            Theme = theme;
        }

        public RectTransform CreateRect(string name, Transform parent, Vector2 position, Vector2 size)
        {
            var gameObject = new GameObject(name, typeof(RectTransform));
            gameObject.layer = parent.gameObject.layer;

            var rect = (RectTransform)gameObject.transform;
            rect.SetParent(parent, false);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
        }

        public Image CreateImage(string name, Transform parent, Vector2 position, Vector2 size,
            Sprite sprite, Color color)
        {
            RectTransform rect = CreateRect(name, parent, position, size);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        /// <summary>Rounded box that keeps its corners at any size.</summary>
        public Image CreatePanel(string name, Transform parent, Vector2 position, Vector2 size, Color color)
        {
            Image image = CreateImage(name, parent, position, size, Theme.Panel, color);
            image.type = Image.Type.Sliced;
            return image;
        }

        public Text CreateText(string name, Transform parent, Vector2 position, Vector2 size,
            string content, int fontSize, Color color)
        {
            RectTransform rect = CreateRect(name, parent, position, size);
            var text = rect.gameObject.AddComponent<Text>();
            text.font = Theme.Font;
            text.text = content;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        public Button CreateButton(string name, Transform parent, Vector2 position, Vector2 size, Color color)
        {
            Image image = CreateImage(name, parent, position, size, Theme.Button, color);
            image.type = Image.Type.Sliced;
            image.raycastTarget = true;

            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            return button;
        }

        public Button CreateTextButton(string name, Transform parent, Vector2 position, Vector2 size,
            Color color, string content, int fontSize, Color textColor, out Text label)
        {
            Button button = CreateButton(name, parent, position, size, color);
            // The button art has a darker lower edge, so its face is centered a little higher.
            label = CreateText("Label", button.transform, new Vector2(0f, 5f), size,
                content, fontSize, textColor);
            return button;
        }

        /// <summary>Horizontal slider from 0 to 1.</summary>
        public Slider CreateSlider(string name, Transform parent, Vector2 position, Vector2 size)
        {
            const float barHeight = 18f;
            const float handleSize = 46f;

            // Invisible, but makes the whole height of the slider easy to touch.
            Image touchArea = CreateImage(name, parent, position, size, null, Color.clear);
            touchArea.raycastTarget = true;

            var barSize = new Vector2(size.x - handleSize, barHeight);
            CreatePanel("Bar", touchArea.transform, Vector2.zero, barSize, Theme.CardColor);

            RectTransform fillArea = CreateRect("FillArea", touchArea.transform, Vector2.zero, barSize);
            Image fill = CreatePanel("Fill", fillArea, Vector2.zero, Vector2.zero, Theme.AccentColor);

            RectTransform handleArea = CreateRect("HandleArea", touchArea.transform, Vector2.zero,
                new Vector2(barSize.x, handleSize));
            Image handle = CreateImage("Handle", handleArea, Vector2.zero, new Vector2(handleSize, 0f),
                Theme.Circle, Color.white);
            handle.raycastTarget = true;

            var slider = touchArea.gameObject.AddComponent<Slider>();
            slider.targetGraphic = handle;
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            return slider;
        }
    }
}
