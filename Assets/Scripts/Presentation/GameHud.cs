using System;
using System.Collections;
using Line98.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Line98.Presentation
{
    /// <summary>
    /// Title, scores, the button bar and popups.
    /// Builds itself inside the UI canvas, around the board of SampleScene.
    /// </summary>
    public sealed class GameHud : MonoBehaviour, IGameHud
    {
        // Heights on the 720 x 1280 canvas. The board covers y = -455 to 254.
        private const float TitleY = 545f;
        private const float RecordMessageY = 482f;
        private const float ScoreY = 365f;
        private const float ButtonBarY = -545f;

        private const float CountSeconds = 0.35f;
        private const float RecordMessageSeconds = 2.5f;

        private UiFactory _ui;
        private Text _scoreText;
        private Text _bestScoreText;
        private Text _recordText;
        private Text _undoCountText;
        private Button _undoButton;
        private CanvasGroup _undoGroup;
        private Image _soundIcon;
        private Popup _popup;

        private int _score;
        private bool _canUndo;
        private Coroutine _countRoutine;
        private Coroutine _recordRoutine;

        public event Action RestartClicked;
        public event Action UndoClicked;
        public event Action SoundClicked;

        public static GameHud Create(Canvas canvas, UiTheme theme)
        {
            var ui = new UiFactory(theme);
            RectTransform root = ui.CreateRect("GameHud", canvas.transform, Vector2.zero, Vector2.zero);
            UiFactory.Stretch(root);

            var hud = root.gameObject.AddComponent<GameHud>();
            hud.Build(ui);
            return hud;
        }

        public void SetScore(int score, int bestScore)
        {
            int previous = _score;
            _score = score;
            _bestScoreText.text = bestScore.ToString();

            StopRoutine(ref _countRoutine);
            _scoreText.transform.localScale = Vector3.one;

            if (score > previous)
                _countRoutine = StartCoroutine(CountUp(previous, score));
            else
                _scoreText.text = score.ToString();
        }

        public void SetUndo(int undosLeft, bool canUndo)
        {
            _canUndo = canUndo;
            _undoCountText.text = undosLeft.ToString();
            _undoButton.interactable = canUndo;
            _undoGroup.alpha = canUndo ? 1f : 0.45f;
        }

        public void SetSoundOn(bool isOn)
        {
            _soundIcon.sprite = isOn ? _ui.Theme.SoundOnIcon : _ui.Theme.SoundOffIcon;
        }

        public void ShowRecordBroken()
        {
            StopRoutine(ref _recordRoutine);
            _recordRoutine = StartCoroutine(FlashRecordMessage());
        }

        public void ShowResult(GameResult result)
        {
            _popup.SetPrimary("Ván mới", NotifyRestart);
            if (_canUndo)
                _popup.SetSecondary("Hoàn tác", NotifyUndo);
            else
                _popup.SetSecondary(null, null);

            _popup.Show(
                result.Outcome == GameOutcome.Won ? "CHIẾN THẮNG!" : "HẾT CHỖ TRỐNG!",
                (result.IsNewRecord ? "Kỷ lục mới: " : "Điểm của bạn: ") + result.Score,
                result.IsNewRecord ? _ui.Theme.AccentColor : Color.white);
        }

        public void HideMessages()
        {
            StopRoutine(ref _recordRoutine);
            _recordText.gameObject.SetActive(false);
            _popup.Hide();
        }

        private void Build(UiFactory ui)
        {
            _ui = ui;
            UiTheme theme = ui.Theme;

            ui.CreateText("Title", transform, new Vector2(0f, TitleY), new Vector2(600f, 80f),
                "LINE 98", 64, Color.white);
            _recordText = ui.CreateText("RecordMessage", transform, new Vector2(0f, RecordMessageY),
                new Vector2(600f, 40f), "KỶ LỤC MỚI!", 30, theme.AccentColor);

            _scoreText = CreateScoreCard("ScoreCard", -170f, "ĐIỂM", Color.white);
            _bestScoreText = CreateScoreCard("BestCard", 170f, "KỶ LỤC", theme.AccentColor);

            BuildButtonBar(theme);

            // Created last, so it covers everything else.
            _popup = Popup.Create(ui, transform);
            HideMessages();
        }

        private Text CreateScoreCard(string name, float x, string caption, Color valueColor)
        {
            Image card = _ui.CreatePanel(name, transform, new Vector2(x, ScoreY),
                new Vector2(324f, 148f), _ui.Theme.CardColor);
            _ui.CreateText("Caption", card.transform, new Vector2(0f, 42f), new Vector2(300f, 36f),
                caption, 24, _ui.Theme.CaptionColor);
            return _ui.CreateText("Value", card.transform, new Vector2(0f, -18f), new Vector2(300f, 76f),
                "0", 62, valueColor);
        }

        private void BuildButtonBar(UiTheme theme)
        {
            _undoButton = CreateIconButton("UndoButton", -214f, 268f, theme.UndoIcon, "Hoàn tác");
            _undoButton.onClick.AddListener(NotifyUndo);
            _undoGroup = _undoButton.gameObject.AddComponent<CanvasGroup>();

            Image badge = _ui.CreatePanel("Badge", _undoButton.transform, new Vector2(118f, 42f),
                new Vector2(50f, 50f), theme.AccentColor);
            _undoCountText = _ui.CreateText("Count", badge.transform, Vector2.zero, new Vector2(50f, 50f),
                "0", 28, theme.DarkTextColor);

            Button restart = CreateIconButton("RestartButton", 72f, 268f, theme.RestartIcon, "Ván mới");
            restart.onClick.AddListener(AskRestart);

            Button sound = CreateIconButton("SoundButton", 285f, 122f, theme.SoundOnIcon, null);
            sound.onClick.AddListener(() => SoundClicked?.Invoke());
            _soundIcon = sound.transform.GetChild(0).GetComponent<Image>();
        }

        private Button CreateIconButton(string name, float x, float width, Sprite icon, string label)
        {
            Button button = _ui.CreateButton(name, transform, new Vector2(x, ButtonBarY),
                new Vector2(width, 104f), _ui.Theme.PrimaryColor);

            // The button art has a darker lower edge, so its face is centered a little higher.
            const float faceY = 5f;
            float iconX = label == null ? 0f : -width / 2f + 52f;
            _ui.CreateImage("Icon", button.transform, new Vector2(iconX, faceY), new Vector2(52f, 52f),
                icon, Color.white);

            if (label != null)
            {
                _ui.CreateText("Label", button.transform, new Vector2(34f, faceY),
                    new Vector2(width - 90f, 60f), label, 30, Color.white);
            }
            return button;
        }

        /// <summary>A stray tap must not throw away a running game.</summary>
        private void AskRestart()
        {
            if (_score == 0)
            {
                NotifyRestart();
                return;
            }

            _popup.SetPrimary("Ván mới", NotifyRestart);
            _popup.SetSecondary("Chơi tiếp", null);
            _popup.Show("BẮT ĐẦU LẠI?", "Điểm của ván này sẽ mất.", Color.white);
        }

        private void NotifyRestart()
        {
            RestartClicked?.Invoke();
        }

        private void NotifyUndo()
        {
            UndoClicked?.Invoke();
        }

        private IEnumerator CountUp(int from, int to)
        {
            for (float time = 0f; time < CountSeconds; time += Time.deltaTime)
            {
                float progress = time / CountSeconds;
                _scoreText.text = Mathf.RoundToInt(Mathf.Lerp(from, to, Easing.OutCubic(progress))).ToString();

                float scale = 1f + 0.2f * Mathf.Sin(progress * Mathf.PI);
                _scoreText.transform.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }
            _scoreText.text = to.ToString();
            _scoreText.transform.localScale = Vector3.one;
            _countRoutine = null;
        }

        private IEnumerator FlashRecordMessage()
        {
            _recordText.gameObject.SetActive(true);
            for (float time = 0f; time < RecordMessageSeconds; time += Time.deltaTime)
            {
                float scale = 1f + 0.08f * Mathf.Sin(time * 10f);
                _recordText.transform.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }
            _recordText.gameObject.SetActive(false);
            _recordRoutine = null;
        }

        private void StopRoutine(ref Coroutine routine)
        {
            if (routine != null)
                StopCoroutine(routine);
            routine = null;
        }
    }
}
