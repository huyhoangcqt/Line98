using Line98.Core;
using Line98.Presentation;
using Line98.Services;
using UnityEngine;

namespace Line98.Bootstrap
{
    /// <summary>
    /// Composition root: the only place that knows all concrete classes and connects them.
    /// Created automatically when the scene has a BallMatrix. Add it to the scene by hand
    /// (for example on DevSupport) to change the rules in the Inspector.
    /// </summary>
    public sealed class GameManager : Singleton<GameManager>
    {
        private const string UiCanvasName = "UICanvas";

        [SerializeField] private GameConfig config = new GameConfig();
        [SerializeField] private Canvas uiCanvas;

        private GameSession _session;
        private GamePresenter _presenter;
        private IBoardInput _input;
        private IGameHud _hud;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateIfMissing()
        {
            if (FindObjectOfType<BallMatrix>() == null || FindObjectOfType<GameManager>() != null)
                return;

            new GameObject(nameof(GameManager)).AddComponent<GameManager>();
        }

        private void Start()
        {
            BallMatrix board = FindObjectOfType<BallMatrix>();
            ButtonMatrix buttons = FindObjectOfType<ButtonMatrix>();
            Canvas canvas = uiCanvas != null ? uiCanvas : FindUiCanvas();

            if (board == null || buttons == null || canvas == null)
            {
                Debug.LogError("Line98: the scene needs BallMatrix, ButtonMatrix and a canvas named "
                    + UiCanvasName + ".", this);
                return;
            }

            board.Initialize(buttons);
            _input = buttons;
            _hud = GameHud.Create(canvas);
            _session = config.CreateSession(board.ColorCount, new PlayerPrefsHighScoreRepository());

            _presenter = gameObject.AddComponent<GamePresenter>();
            _presenter.Bind(_session, board, _hud, SoundController.instance);

            _input.CellClicked += OnCellClicked;
            _hud.RestartClicked += OnRestartClicked;

            _session.StartNewGame();
        }

        private void OnDestroy()
        {
            if (_input != null)
                _input.CellClicked -= OnCellClicked;
            if (_hud != null)
                _hud.RestartClicked -= OnRestartClicked;
        }

        private void OnCellClicked(GridPosition position)
        {
            if (!_presenter.IsBusy)
                _session.ClickCell(position);
        }

        private void OnRestartClicked()
        {
            _session.StartNewGame();
        }

        private static Canvas FindUiCanvas()
        {
            GameObject found = GameObject.Find(UiCanvasName);
            return found != null ? found.GetComponent<Canvas>() : null;
        }
    }
}
