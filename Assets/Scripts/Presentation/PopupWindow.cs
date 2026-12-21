using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Line98.Presentation
{
    /// <summary>Base of all popups: a dimmed backdrop, a window, and the opening animation.</summary>
    public abstract class PopupWindow : MonoBehaviour
    {
        private const float OpenSeconds = 0.18f;

        protected RectTransform Window { get; private set; }

        /// <summary>Creates a hidden popup. The backdrop blocks clicks on everything behind it.</summary>
        protected static T CreateWindow<T>(string name, UiFactory ui, Transform parent, Vector2 position, Vector2 size)
            where T : PopupWindow
        {
            Image backdrop = ui.CreateImage(name, parent, Vector2.zero, Vector2.zero, null,
                new Color(0.03f, 0.03f, 0.10f, 0.72f));
            UiFactory.Stretch(backdrop.rectTransform);
            backdrop.raycastTarget = true;

            var popup = backdrop.gameObject.AddComponent<T>();
            PopupWindow basePopup = popup;
            basePopup.Window = ui.CreatePanel("Window", backdrop.transform, position, size,
                ui.Theme.WindowColor).rectTransform;
            backdrop.gameObject.SetActive(false);
            return popup;
        }

        public virtual void Hide()
        {
            gameObject.SetActive(false);
        }

        protected void Open()
        {
            gameObject.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(PlayOpen());
        }

        private IEnumerator PlayOpen()
        {
            for (float time = 0f; time < OpenSeconds; time += Time.unscaledDeltaTime)
            {
                float scale = Mathf.LerpUnclamped(0.7f, 1f, Easing.OutBack(time / OpenSeconds));
                Window.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }
            Window.localScale = Vector3.one;
        }
    }
}
