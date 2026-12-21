using System;
using System.Collections.Generic;

namespace Line98.Core
{
    /// <summary>
    /// Runs the turn sequence of Lines 98 and reports every step through events.
    /// All rules are injected, so each one can be replaced on its own.
    /// </summary>
    public sealed class GameSession : IGameEvents
    {
        private readonly Board _board;
        private readonly GameSettings _settings;
        private readonly IPathFinder _pathFinder;
        private readonly ILineDetector _lineDetector;
        private readonly IScoreStrategy _scoreStrategy;
        private readonly IBallSpawner _spawner;
        private readonly IGameEndRule _endRule;
        private readonly IHighScoreRepository _highScores;
        private readonly GameHistory _history;

        private IGameState _state = new GameOverState();
        private IReadOnlyList<BallSpawn> _plannedBalls = Array.Empty<BallSpawn>();
        private int _score;
        private int _combo;
        private int _bestScore;
        private int _bestScoreAtStart;

        public event Action GameStarted;
        public event Action<GridPosition> BallSelected;
        public event Action<GridPosition> BallDeselected;
        public event Action EmptyCellClicked;
        public event Action<GridPosition> MoveRejected;
        public event Action<IReadOnlyList<GridPosition>> BallMoved;
        public event Action<LineClear> LineCleared;
        public event Action<IReadOnlyList<BallSpawn>> BallsSpawned;
        public event Action<IReadOnlyList<BallSpawn>> NextBallsPlanned;
        public event Action<int, int> ScoreChanged;
        public event Action RecordBroken;
        public event Action<GameResult> GameEnded;
        public event Action<IReadOnlyList<BallSpawn>> BoardRestored;
        public event Action<int, bool> UndoStatusChanged;

        public GameSession(
            Board board,
            GameSettings settings,
            IPathFinder pathFinder,
            ILineDetector lineDetector,
            IScoreStrategy scoreStrategy,
            IBallSpawner spawner,
            IGameEndRule endRule,
            IHighScoreRepository highScores)
        {
            _board = board ?? throw new ArgumentNullException(nameof(board));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _pathFinder = pathFinder ?? throw new ArgumentNullException(nameof(pathFinder));
            _lineDetector = lineDetector ?? throw new ArgumentNullException(nameof(lineDetector));
            _scoreStrategy = scoreStrategy ?? throw new ArgumentNullException(nameof(scoreStrategy));
            _spawner = spawner ?? throw new ArgumentNullException(nameof(spawner));
            _endRule = endRule ?? throw new ArgumentNullException(nameof(endRule));
            _highScores = highScores ?? throw new ArgumentNullException(nameof(highScores));
            _history = new GameHistory(settings.MaxUndos);
        }

        public void StartNewGame()
        {
            _board.Clear();
            _score = 0;
            _combo = 0;
            _history.Reset();
            _bestScore = _highScores.Load();
            _bestScoreAtStart = _bestScore;

            GameStarted?.Invoke();
            ScoreChanged?.Invoke(_score, _bestScore);

            _plannedBalls = _spawner.Plan(_board, _settings.InitialBalls);
            SpawnPlannedBalls();
            FinishTurn();
        }

        public void ClickCell(GridPosition position)
        {
            if (_board.Contains(position))
                _state.OnCellClicked(this, position);
        }

        /// <summary>Returns to the position before the last move, also after the game has ended.</summary>
        public void Undo()
        {
            if (!_history.TryUndo(out GameSnapshot snapshot))
                return;

            _board.Clear();
            foreach (BallSpawn ball in snapshot.Balls)
                _board.Place(ball.Position, ball.Color);

            _plannedBalls = snapshot.PlannedBalls;
            _score = snapshot.Score;
            _combo = snapshot.Combo;
            RevertBestScore();

            BoardRestored?.Invoke(snapshot.Balls);
            NextBallsPlanned?.Invoke(_plannedBalls);
            ScoreChanged?.Invoke(_score, _bestScore);
            NotifyUndoStatus();
            ChangeState(new IdleState());
        }

        internal void ChangeState(IGameState state)
        {
            _state = state;
            _state.Enter(this);
        }

        internal bool HasBall(GridPosition position)
        {
            return !_board.IsEmpty(position);
        }

        internal bool TryFindPath(GridPosition from, GridPosition to,
            out IReadOnlyList<GridPosition> path)
        {
            return _pathFinder.TryFindPath(_board, from, to, out path);
        }

        internal void NotifySelected(GridPosition position)
        {
            BallSelected?.Invoke(position);
        }

        internal void NotifyDeselected(GridPosition position)
        {
            BallDeselected?.Invoke(position);
        }

        internal void NotifyEmptyCellClicked()
        {
            EmptyCellClicked?.Invoke();
        }

        internal void RejectMove(GridPosition position)
        {
            MoveRejected?.Invoke(position);
        }

        internal void PlayTurn(IReadOnlyList<GridPosition> path)
        {
            GridPosition from = path[0];
            GridPosition to = path[path.Count - 1];

            _history.Push(new GameSnapshot(_board.GetBalls(), _plannedBalls, _score, _combo));

            _board.Move(from, to);
            BallMoved?.Invoke(path);

            // Completing a line earns a free turn: no new balls appear.
            _combo++;
            bool clearedLine = ClearLines(new[] { to });
            if (!clearedLine)
                _combo = 0;

            // An empty board would leave the player without a move, so balls are still added then.
            if (!clearedLine || _board.BallCount == 0)
                SpawnPlannedBalls();

            FinishTurn();
        }

        private void FinishTurn()
        {
            NotifyUndoStatus();

            GameOutcome outcome = _endRule.Evaluate(_board, _score);
            if (outcome == GameOutcome.None)
            {
                ChangeState(new IdleState());
                return;
            }

            ChangeState(new GameOverState());
            bool isNewRecord = _score > _bestScoreAtStart;
            GameEnded?.Invoke(new GameResult(outcome, _score, isNewRecord));
        }

        /// <summary>Puts the planned balls on the board, clears lines they form, plans the next ones.</summary>
        private void SpawnPlannedBalls()
        {
            do
            {
                IReadOnlyList<BallSpawn> spawned = PlacePlannedBalls();
                BallsSpawned?.Invoke(spawned);

                var origins = new List<GridPosition>(spawned.Count);
                foreach (BallSpawn spawn in spawned)
                    origins.Add(spawn.Position);
                ClearLines(origins);

                _plannedBalls = _spawner.Plan(_board, _settings.BallsPerTurn);
                NextBallsPlanned?.Invoke(_plannedBalls);
            }
            while (_board.BallCount == 0);
        }

        private List<BallSpawn> PlacePlannedBalls()
        {
            var placed = new List<BallSpawn>(_plannedBalls.Count);
            var blocked = new List<BallSpawn>();

            foreach (BallSpawn planned in _plannedBalls)
            {
                if (_board.IsEmpty(planned.Position))
                    Place(planned, placed);
                else
                    blocked.Add(planned);
            }

            // Relocate last, so a moved ball never takes a cell that another planned ball needs.
            foreach (BallSpawn planned in blocked)
            {
                if (_spawner.TryRelocate(_board, planned, out BallSpawn relocated))
                    Place(relocated, placed);
            }

            return placed;
        }

        private void Place(BallSpawn spawn, List<BallSpawn> placed)
        {
            _board.Place(spawn.Position, spawn.Color);
            placed.Add(spawn);
        }

        private bool ClearLines(IEnumerable<GridPosition> origins)
        {
            IReadOnlyCollection<GridPosition> matches = _lineDetector.FindMatches(_board, origins);
            if (matches.Count == 0)
                return false;

            foreach (GridPosition position in matches)
                _board.Remove(position);

            int points = _scoreStrategy.Calculate(matches.Count);
            LineCleared?.Invoke(new LineClear(matches, points, _combo));
            AddScore(points);
            return true;
        }

        private void NotifyUndoStatus()
        {
            UndoStatusChanged?.Invoke(_history.UndosLeft, _history.CanUndo);
        }

        /// <summary>A record set by a move that was undone does not count.</summary>
        private void RevertBestScore()
        {
            int best = Math.Max(_bestScoreAtStart, _score);
            if (best == _bestScore)
                return;

            _bestScore = best;
            _highScores.Save(_bestScore);
        }

        private void AddScore(int points)
        {
            bool hadRecord = _score > _bestScoreAtStart;
            _score += points;

            if (_score > _bestScore)
            {
                _bestScore = _score;
                _highScores.Save(_bestScore);
            }

            ScoreChanged?.Invoke(_score, _bestScore);

            // The very first game has no record to break.
            if (!hadRecord && _score > _bestScoreAtStart && _bestScoreAtStart > 0)
                RecordBroken?.Invoke();
        }
    }
}
