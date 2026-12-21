using System;
using System.Collections;
using Line98.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Line98.Presentation
{
    /// <summary>
    /// Score, best score, restart button and result panel.
    /// Builds itself inside the UI canvas, over the existing navbar.
    /// </summary>
    public sealed class GameHud : MonoBehaviour, IGameHud
    {
        // The navbar in SampleScene: 708 x 200, centered at y = 362 on the 720-wide canvas.
        private static readonly Vector2 NavbarPosition = new Vector2(0f, 362f);
        private static readonly Vector2 NavbarSize = new Vector2(708f, 200f);
        private static readonly Color CaptionColor = new Color(0.80f, 0.83f, 1f);
        private static readonly Color ButtonColor = new Color(0.17f, 0.18f, 0.48f);
        private static readonly Color PanelColor = new Color(0.12f, 0.13f, 0.36f);
        private static readonly Color HighlightColor = new Color(1f, 0.85f, 0.30f);
        private const float RecordMessageSeconds = 2f;

        private Text _scoreText;
        private Text _bestScoreText;
        private Text _recordText;
        private GameObject _resultPanel;
        private Text _resultTitle;
        private Text _resultDetails;

        public event Action RestartClicked;

        public static GameHud Create(Canvas canvas)
        {
            RectTransform root = UiFactory.CreateRect("GameHud", canvas.transform, Vector2.zero, Vector2.zero);
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;

            var hud = root.gameObject.AddComponent<GameHud>();
            hud.Build();
            return hud;
        }

        public void SetScore(int score, int bestScore)
        {
            _scoreText.text = score.ToString();
            _bestScoreText.text = bestScore.ToString();
        }

        public void ShowRecordBroken()
        {
            StopAllCoroutines();
            StartCoroutine(FlashRecordMessage());
        }

        public void ShowResult(GameResult result)
        {
            _resultTitle.text = result.Outcome == GameOutcome.Won ? "CHIẾN THẮNG!" : "HẾT CHỖ TRỐNG!";
            _resultDetails.text = result.IsNewRecord
                ? "Kỷ lục mới: " + result.Score
                : "Điểm của bạn: " + result.Score;
            _resultDetails.color = result.IsNewRecord ? HighlightColor : Color.white;
            _resultPanel.SetActive(true);
        }

        public void HideMessages()
        {
            StopAllCoroutines();
            _recordText.gameObject.SetActive(false);
            _resultPanel.SetActive(false);
        }

        private void Build()
        {
            BuildNavbar();
            BuildResultPanel();
            HideMessages();
        }

        private void BuildNavbar()
        {
            RectTransform navbar = UiFactory.CreateRect("Navbar", transform, NavbarPosition, NavbarSize);

            var captionSize = new Vector2(200f, 40f);
            var valueSize = new Vector2(200f, 70f);

            UiFactory.CreateText("ScoreCaption", navbar, new Vector2(-235f, 42f), captionSize,
                "ĐIỂM", 28, CaptionColor);
            _scoreText = UiFactory.CreateText("Score", navbar, new Vector2(-235f, -18f), valueSize,
                "0", 56, Color.white);

            UiFactory.CreateText("BestCaption", navbar, new Vector2(235f, 42f), captionSize,
                "KỶ LỤC", 28, CaptionColor);
            _bestScoreText = UiFactory.CreateText("Best", navbar, new Vector2(235f, -18f), valueSize,
                "0", 56, Color.white);

            Button restart = UiFactory.CreateButton("RestartButton", navbar, new Vector2(0f, -10f),
                new Vector2(200f, 72f), "Chơi lại", 32, ButtonColor, Color.white);
            restart.onClick.AddListener(NotifyRestart);

            _recordText = UiFactory.CreateText("RecordMessage", navbar, new Vector2(0f, 60f),
                new Vector2(260f, 40f), "KỶ LỤC MỚI!", 32, HighlightColor);
        }

        private void BuildResultPanel()
        {
            // Full-screen dimmer; it also blocks clicks on the board behind it.
            Image dimmer = UiFactory.CreateImage("ResultPanel", transform, Vector2.zero, Vector2.zero,
                new Color(0f, 0f, 0f, 0.65f));
            dimmer.rectTransform.anchorMin = Vector2.zero;
            dimmer.rectTransform.anchorMax = Vector2.one;
            _resultPanel = dimmer.gameObject;

            Image window = UiFactory.CreateImage("Window", dimmer.transform, new Vector2(0f, -60f),
                new Vector2(560f, 380f), PanelColor);

            _resultTitle = UiFactory.CreateText("Title", window.transform, new Vector2(0f, 110f),
                new Vector2(520f, 80f), string.Empty, 52, Color.white);
            _resultDetails = UiFactory.CreateText("Details", window.transform, new Vector2(0f, 20f),
                new Vector2(520f, 60f), string.Empty, 38, Color.white);

            Button playAgain = UiFactory.CreateButton("PlayAgainButton", window.transform,
                new Vector2(0f, -105f), new Vector2(300f, 90f), "Chơi lại", 40, HighlightColor, PanelColor);
            playAgain.onClick.AddListener(NotifyRestart);
        }

        private void NotifyRestart()
        {
            RestartClicked?.Invoke();
        }

        private IEnumerator FlashRecordMessage()
        {
            _recordText.gameObject.SetActive(true);
            yield return new WaitForSeconds(RecordMessageSeconds);
            _recordText.gameObject.SetActive(false);
        }
    }
}
