using System;
using System.Collections.Generic;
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
        [SerializeField] private MusicPlayer musicPlayer;

        [Tooltip("Optional. Shows floating text when a line is cleared.")]
        [SerializeField] private ClearFeedback clearFeedback;

        private GameSession _session;
        private GamePresenter _presenter;
        private IBoardInput _input;
        private IGameHud _hud;
        private SoundController _sound;
        private AudioPreferences _audioPreferences;
        private SettingsPopup _settings;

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
            if (theme == null)
                theme = ScriptableObject.CreateInstance<UiTheme>();

            _hud = GameHud.Create(canvas, theme);
            SetUpAudio(canvas);
            _session = config.CreateSession(board.ColorCount, new PlayerPrefsHighScoreRepository());

            _presenter = gameObject.AddComponent<GamePresenter>();
            _presenter.Bind(_session, board, _hud, _sound, new DeviceHaptics(), clearFeedback);

            _input.CellClicked += OnCellClicked;
            _hud.RestartClicked += OnRestartClicked;
            _hud.UndoClicked += OnUndoClicked;
            _hud.SettingsClicked += OnSettingsClicked;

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
                _hud.SettingsClicked -= OnSettingsClicked;
            }
            if (_settings != null)
                _settings.Closed -= OnSettingsClosed;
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

        private void SetUpAudio(Canvas canvas)
        {
            _audioPreferences = new AudioPreferences();

            _sound = SoundController.instance;
            _sound.Bind(_audioPreferences.Sound);

            IReadOnlyList<string> trackTitles = Array.Empty<string>();
            if (musicPlayer != null)
            {
                musicPlayer.Bind(_audioPreferences.Music, _audioPreferences.Track);
                trackTitles = musicPlayer.TrackTitles;
            }

            // Created after the HUD, so it is drawn on top of it.
            _settings = SettingsPopup.Create(new UiFactory(theme), canvas.transform,
                _audioPreferences.Music, _audioPreferences.Sound, _audioPreferences.Track, trackTitles);
            _settings.Closed += OnSettingsClosed;
        }

        private void OnSettingsClicked()
        {
            _sound.PlayButtonSound();
            _settings.Show();
        }

        private void OnSettingsClosed()
        {
            _sound.PlayButtonSound();
            _audioPreferences.Save();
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
