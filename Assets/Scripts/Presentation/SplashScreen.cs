using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Line98.Presentation
{
    /// <summary>
    /// Opening screen: balls drop in, the title fades in, and the game scene loads meanwhile.
    /// A tap skips the wait.
    /// </summary>
    public sealed class SplashScreen : MonoBehaviour
    {
        private const float BallSpacing = 90f;
        private const float BallSize = 124f;
        private const float BallRestY = 20f;
        private const float BallStartY = 800f;
        private const float BallDropSeconds = 0.9f;
        private const float BallDelaySeconds = 0.09f;
        private const float FadeSeconds = 0.3f;

        [SerializeField] private UiTheme theme;
        [SerializeField] private Sprite background;
        [SerializeField] private Sprite[] balls = new Sprite[0];
        [SerializeField] private string gameSceneName = "SampleScene";
        [SerializeField, Min(0f)] private float showSeconds = 2.6f;

        private RectTransform[] _ballRects;
        private CanvasGroup _titleGroup;
        private Image _fader;
        private Color _fadeColor;

        private void Awake()
        {
            if (theme == null)
                theme = ScriptableObject.CreateInstance<UiTheme>();
            Build(new UiFactory(theme));
        }

        private IEnumerator Start()
        {
            AsyncOperation loading = SceneManager.LoadSceneAsync(gameSceneName);
            if (loading == null)
                yield break; // Unity has already logged that the scene is not in Build Settings.
            loading.allowSceneActivation = false;

            for (float time = 0f; time < showSeconds && !IsSkipped(); time += Time.deltaTime)
            {
                Animate(time);
                yield return null;
            }
            Animate(showSeconds);

            for (float time = 0f; time < FadeSeconds; time += Time.deltaTime)
            {
                SetFade(time / FadeSeconds);
                yield return null;
            }
            SetFade(1f);

            loading.allowSceneActivation = true;
        }

        private void Build(UiFactory ui)
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(720f, 1280f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            Image backdrop = ui.CreateImage("Background", transform, Vector2.zero, Vector2.zero,
                background, Color.white);
            UiFactory.Stretch(backdrop.rectTransform);

            _ballRects = new RectTransform[balls.Length];
            for (int i = 0; i < balls.Length; i++)
            {
                float x = (i - (balls.Length - 1) / 2f) * BallSpacing;
                Image ball = ui.CreateImage("Ball", transform, new Vector2(x, BallStartY),
                    new Vector2(BallSize, BallSize), balls[i], Color.white);
                _ballRects[i] = ball.rectTransform;
            }

            RectTransform titleRoot = ui.CreateRect("Title", transform, Vector2.zero, Vector2.zero);
            _titleGroup = titleRoot.gameObject.AddComponent<CanvasGroup>();
            _titleGroup.alpha = 0f;
            ui.CreateText("Name", titleRoot, new Vector2(0f, 190f), new Vector2(700f, 150f),
                "LINE 98", 124, Color.white);
            ui.CreateText("Tagline", titleRoot, new Vector2(0f, -110f), new Vector2(700f, 50f),
                "Xếp 5 bóng cùng màu", 34, theme.CaptionColor);

            _fadeColor = new Color(0.06f, 0.06f, 0.18f, 1f);
            _fader = ui.CreateImage("Fader", transform, Vector2.zero, Vector2.zero, null, _fadeColor);
            UiFactory.Stretch(_fader.rectTransform);
            SetFade(0f);
        }

        private void Animate(float time)
        {
            for (int i = 0; i < _ballRects.Length; i++)
            {
                float progress = (time - i * BallDelaySeconds) / BallDropSeconds;
                float y = Mathf.Lerp(BallStartY, BallRestY, Easing.OutBounce(progress));
                _ballRects[i].anchoredPosition = new Vector2(_ballRects[i].anchoredPosition.x, y);
            }

            float titleProgress = Easing.OutCubic((time - 0.7f) / 0.6f);
            _titleGroup.alpha = titleProgress;
            float scale = Mathf.Lerp(0.85f, 1f, titleProgress);
            _titleGroup.transform.localScale = new Vector3(scale, scale, 1f);
        }

        private void SetFade(float alpha)
        {
            _fadeColor.a = alpha;
            _fader.color = _fadeColor;
        }

        private static bool IsSkipped()
        {
            return Input.anyKeyDown;
        }
    }
}
