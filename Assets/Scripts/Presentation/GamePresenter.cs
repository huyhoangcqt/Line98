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

        /// <summary>True while animations are running; clicks should be ignored.</summary>
        public bool IsBusy => _isPlaying;

        public void Bind(IGameEvents events, IBoardView board, IGameHud hud, IGameAudio gameAudio)
        {
            Unbind();

            _events = events;
            _board = board;
            _hud = hud;
            _audio = gameAudio;

            _events.GameStarted += OnGameStarted;
            _events.BallSelected += OnBallSelected;
            _events.BallDeselected += OnBallDeselected;
            _events.MoveRejected += OnMoveRejected;
            _events.BallMoved += OnBallMoved;
            _events.BallsCleared += OnBallsCleared;
            _events.BallsSpawned += OnBallsSpawned;
            _events.NextBallsPlanned += OnNextBallsPlanned;
            _events.ScoreChanged += OnScoreChanged;
            _events.RecordBroken += OnRecordBroken;
            _events.GameEnded += OnGameEnded;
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
            _events.MoveRejected -= OnMoveRejected;
            _events.BallMoved -= OnBallMoved;
            _events.BallsCleared -= OnBallsCleared;
            _events.BallsSpawned -= OnBallsSpawned;
            _events.NextBallsPlanned -= OnNextBallsPlanned;
            _events.ScoreChanged -= OnScoreChanged;
            _events.RecordBroken -= OnRecordBroken;
            _events.GameEnded -= OnGameEnded;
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

        private void OnMoveRejected(GridPosition position)
        {
            EnqueueAction(() => _audio.PlayImpossibleSelectedSound());
        }

        private void OnBallMoved(IReadOnlyList<GridPosition> path)
        {
            EnqueueAction(() => _audio.PlayBallMovingSound());
            Enqueue(() => _board.Move(path));
        }

        private void OnBallsCleared(IReadOnlyCollection<GridPosition> positions)
        {
            EnqueueAction(() => _audio.PlayExplosionSound());
            Enqueue(() => _board.Explode(positions));
        }

        private void OnBallsSpawned(IReadOnlyList<BallSpawn> balls)
        {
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
            EnqueueAction(() => _hud.ShowRecordBroken());
        }

        private void OnGameEnded(GameResult result)
        {
            EnqueueAction(() =>
            {
                _audio.PlayGameEndedSound();
                _hud.ShowResult(result);
            });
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
