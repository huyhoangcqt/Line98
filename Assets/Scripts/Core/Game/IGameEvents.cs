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

    /// <summary>Observer: everything that listeners (view, HUD, audio) can react to.</summary>
    public interface IGameEvents
    {
        event Action GameStarted;
        event Action<GridPosition> BallSelected;
        event Action<GridPosition> BallDeselected;
        event Action<GridPosition> MoveRejected;
        event Action<IReadOnlyList<GridPosition>> BallMoved;
        event Action<IReadOnlyCollection<GridPosition>> BallsCleared;
        event Action<IReadOnlyList<BallSpawn>> BallsSpawned;
        event Action<IReadOnlyList<BallSpawn>> NextBallsPlanned;

        /// <summary>Arguments: current score, best score.</summary>
        event Action<int, int> ScoreChanged;

        /// <summary>Raised once per game, when the previous best score is passed.</summary>
        event Action RecordBroken;

        event Action<GameResult> GameEnded;
    }
}
