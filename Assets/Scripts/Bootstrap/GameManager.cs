using Line98.Core;
using Line98.Presentation;
using Line98.Services;
using UnityEngine;

namespace Line98.Bootstrap
{
    /// <summary>
    /// Composition root: the only place that knows all concrete classes and connects them.
    /// Lives on DevSupport in SampleScene; the rules can be changed there in the Inspector.
    /// If the first scene has a BallMatrix but no GameManager, one with default values is added.
    /// </summary>
    public sealed class GameManager : Singleton<GameManager>
    {
        private const string UiCanvasName = "UICanvas";

        [SerializeField] private GameConfig config = new GameConfig();
        [SerializeField] private Canvas uiCanvas;
        [SerializeField] private UiTheme theme;

        [Tooltip("Optional. Shows floating text when a line is cleared.")]
        [SerializeField] private ClearFeedback clearFeedback;

        private GameSession _session;
        private GamePresenter _presenter;
        private IBoardInput _input;
        private IGameHud _hud;
        private SoundController _sound;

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
            _hud = GameHud.Create(canvas, theme != null ? theme : ScriptableObject.CreateInstance<UiTheme>());
            _sound = SoundController.instance;
            _session = config.CreateSession(board.ColorCount, new PlayerPrefsHighScoreRepository());

            _presenter = gameObject.AddComponent<GamePresenter>();
            _presenter.Bind(_session, board, _hud, _sound, new DeviceHaptics(), clearFeedback);

            _input.CellClicked += OnCellClicked;
            _hud.RestartClicked += OnRestartClicked;
            _hud.UndoClicked += OnUndoClicked;
            _hud.SoundClicked += OnSoundClicked;
            _hud.SetSoundOn(!_sound.IsMuted);

            _session.StartNewGame();
        }

        private void OnDestroy()
        {
            if (_input != null)
                _input.CellClicked -= OnCellClicked;
            if (_hud != null)
            {
                _hud.RestartClicked -= OnRestartClicked;
                _hud.UndoClicked -= OnUndoClicked;
                _hud.SoundClicked -= OnSoundClicked;
            }
        }

        private void OnCellClicked(GridPosition position)
        {
            if (!_presenter.IsBusy)
                _session.ClickCell(position);
        }

        private void OnUndoClicked()
        {
            if (!_presenter.IsBusy)
                _session.Undo();
        }

        private void OnSoundClicked()
        {
            _sound.ToggleMute();
            _hud.SetSoundOn(!_sound.IsMuted);
            _sound.PlayButtonSound();
        }

        private void OnRestartClicked()
        {
            _sound.PlayButtonSound();
            _session.StartNewGame();
        }

        private static Canvas FindUiCanvas()
        {
            GameObject found = GameObject.Find(UiCanvasName);
            return found != null ? found.GetComponent<Canvas>() : null;
        }
    }
}
