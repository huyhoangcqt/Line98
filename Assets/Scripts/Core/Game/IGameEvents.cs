using System;
using System.Collections.Generic;

namespace Line98.Core
{
    public readonly struct GameResult
    {
        public GameOutcome Outcome { get; }
        public int Score { get; }
        public bool IsNewRecord { get; }

        public GameResult(GameOutcome outcome, int score, bool isNewRecord)
        {
            Outcome = outcome;
            Score = score;
            IsNewRecord = isNewRecord;
        }
    }

    /// <summary>One clear: which cells, how many points, and how long the player's streak is.</summary>
    public readonly struct LineClear
    {
        public IReadOnlyCollection<GridPosition> Positions { get; }
        public int Points { get; }

        /// <summary>
        /// Moves in a row that cleared a line: 1 = first, 3 = hat-trick.
        /// 0 when newly spawned balls completed the line by luck.
        /// </summary>
        public int Combo { get; }

        public LineClear(IReadOnlyCollection<GridPosition> positions, int points, int combo)
        {
            Positions = positions;
            Points = points;
            Combo = combo;
        }
    }

    /// <summary>Observer: everything that listeners (view, HUD, audio) can react to.</summary>
    public interface IGameEvents
    {
        event Action GameStarted;
        event Action<GridPosition> BallSelected;
        event Action<GridPosition> BallDeselected;

        /// <summary>An empty cell was clicked while no ball was selected.</summary>
        event Action EmptyCellClicked;

        /// <summary>No route to the chosen cell. Argument: the ball that could not move.</summary>
        event Action<GridPosition> MoveRejected;

        event Action<IReadOnlyList<GridPosition>> BallMoved;
        event Action<LineClear> LineCleared;
        event Action<IReadOnlyList<BallSpawn>> BallsSpawned;
        event Action<IReadOnlyList<BallSpawn>> NextBallsPlanned;

        /// <summary>Arguments: current score, best score.</summary>
        event Action<int, int> ScoreChanged;

        /// <summary>Raised once per game, when the previous best score is passed.</summary>
        event Action RecordBroken;

        event Action<GameResult> GameEnded;

        /// <summary>An undo replaced the whole board. Argument: every ball now on it.</summary>
        event Action<IReadOnlyList<BallSpawn>> BoardRestored;

        /// <summary>Arguments: undos left, and whether undo is possible right now.</summary>
        event Action<int, bool> UndoStatusChanged;
    }
}
