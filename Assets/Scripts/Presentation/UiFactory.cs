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
    }
}
