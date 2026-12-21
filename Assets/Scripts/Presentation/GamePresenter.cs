using System;
using System.Collections;
using System.Collections.Generic;
using Line98.Core;
using UnityEngine;

namespace Line98.Presentation
{
    /// <summary>
    /// Observes the game session and replays its events one after another as animations.
    /// The session resolves a turn instantly; this queue keeps the visuals in order.
    /// </summary>
    public sealed class GamePresenter : MonoBehaviour
    {
        private readonly Queue<Func<IEnumerator>> _steps = new Queue<Func<IEnumerator>>();
        private bool _isPlaying;

        private IGameEvents _events;
        private IBoardView _board;
        private IGameHud _hud;
        private IGameAudio _audio;
        private IHaptics _haptics;
        private ClearFeedback _clearFeedback;

        /// <summary>True while animations are running; clicks should be ignored.</summary>
        public bool IsBusy => _isPlaying;

        /// <param name="clearFeedback">Optional; may be null.</param>
        public void Bind(IGameEvents events, IBoardView board, IGameHud hud, IGameAudio gameAudio,
            IHaptics haptics, ClearFeedback clearFeedback)
        {
            Unbind();

            _events = events;
            _board = board;
            _hud = hud;
            _audio = gameAudio;
            _haptics = haptics;
            _clearFeedback = clearFeedback;

            _events.GameStarted += OnGameStarted;
            _events.BallSelected += OnBallSelected;
            _events.BallDeselected += OnBallDeselected;
            _events.EmptyCellClicked += OnEmptyCellClicked;
            _events.MoveRejected += OnMoveRejected;
            _events.BallMoved += OnBallMoved;
            _events.LineCleared += OnLineCleared;
            _events.BallsSpawned += OnBallsSpawned;
            _events.NextBallsPlanned += OnNextBallsPlanned;
            _events.ScoreChanged += OnScoreChanged;
            _events.RecordBroken += OnRecordBroken;
            _events.GameEnded += OnGameEnded;
            _events.BoardRestored += OnBoardRestored;
            _events.UndoStatusChanged += OnUndoStatusChanged;
        }

        private void OnDestroy()
        {
            Unbind();
        }

        private void Unbind()
        {
            if (_events == null)
                return;

            _events.GameStarted -= OnGameStarted;
            _events.BallSelected -= OnBallSelected;
            _events.BallDeselected -= OnBallDeselected;
            _events.EmptyCellClicked -= OnEmptyCellClicked;
            _events.MoveRejected -= OnMoveRejected;
            _events.BallMoved -= OnBallMoved;
            _events.LineCleared -= OnLineCleared;
            _events.BallsSpawned -= OnBallsSpawned;
            _events.NextBallsPlanned -= OnNextBallsPlanned;
            _events.ScoreChanged -= OnScoreChanged;
            _events.RecordBroken -= OnRecordBroken;
            _events.GameEnded -= OnGameEnded;
            _events.BoardRestored -= OnBoardRestored;
            _events.UndoStatusChanged -= OnUndoStatusChanged;
            _events = null;
        }

        private void OnGameStarted()
        {
            // A restart may interrupt running animations.
            StopAllCoroutines();
            _steps.Clear();
            _isPlaying = false;

            _board.Clear();
            _hud.HideMessages();
        }

        private void OnBallSelected(GridPosition position)
        {
            EnqueueAction(() =>
            {
                _board.Select(position);
                _audio.PlaySelectedBallSound();
            });
        }

        private void OnBallDeselected(GridPosition position)
        {
            EnqueueAction(() => _board.Deselect(position));
        }

        private void OnEmptyCellClicked()
        {
            EnqueueAction(() => _audio.PlayImpossibleSelectedSound());
        }

        private void OnMoveRejected(GridPosition position)
        {
            EnqueueAction(() =>
            {
                _audio.PlayImpossibleSelectedSound();
                _haptics.PlayLight();
            });
            Enqueue(() => _board.Shake(position));
        }

        private void OnBallMoved(IReadOnlyList<GridPosition> path)
        {
            EnqueueAction(() => _audio.PlayBallMovingSound());
            Enqueue(() => _board.Move(path));
        }

        private void OnLineCleared(LineClear clear)
        {
            EnqueueAction(() =>
            {
                _audio.PlayExplosionSound();
                if (_clearFeedback != null)
                    _clearFeedback.Show(clear, _board.GetCenter(clear.Positions));
            });
            Enqueue(() => _board.Explode(clear.Positions));
        }

        private void OnBallsSpawned(IReadOnlyList<BallSpawn> balls)
        {
            EnqueueAction(() => _audio.PlaySpawnSound());
            Enqueue(() => _board.Spawn(balls));
        }

        private void OnNextBallsPlanned(IReadOnlyList<BallSpawn> balls)
        {
            EnqueueAction(() => _board.ShowPreview(balls));
        }

        private void OnScoreChanged(int score, int bestScore)
        {
            EnqueueAction(() => _hud.SetScore(score, bestScore));
        }

        private void OnRecordBroken()
        {
            EnqueueAction(() =>
            {
                _audio.PlayRecordSound();
                _hud.ShowRecordBroken();
            });
        }

        private void OnGameEnded(GameResult result)
        {
            EnqueueAction(() =>
            {
                if (result.Outcome == GameOutcome.Won)
                    _audio.PlayRecordSound();
                else
                    _audio.PlayGameEndedSound();
                _hud.ShowResult(result);
            });
        }

        private void OnBoardRestored(IReadOnlyList<BallSpawn> balls)
        {
            EnqueueAction(() =>
            {
                _hud.HideMessages();
                _board.Restore(balls);
                _audio.PlayUndoSound();
            });
        }

        private void OnUndoStatusChanged(int undosLeft, bool canUndo)
        {
            EnqueueAction(() => _hud.SetUndo(undosLeft, canUndo));
        }

        private void EnqueueAction(Action action)
        {
            Enqueue(() =>
            {
                action();
                return null;
            });
        }

        private void Enqueue(Func<IEnumerator> step)
        {
            _steps.Enqueue(step);
            if (_isPlaying)
                return;

            _isPlaying = true;
            StartCoroutine(PlaySteps());
        }

        private IEnumerator PlaySteps()
        {
            while (_steps.Count > 0)
            {
                IEnumerator animation = _steps.Dequeue().Invoke();
                if (animation != null)
                    yield return animation;
            }
            _isPlaying = false;
        }
    }
}
