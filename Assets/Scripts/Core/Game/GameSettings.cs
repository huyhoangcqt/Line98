using System;

namespace Line98.Core
{
    /// <summary>Validated numbers that drive a session.</summary>
    public sealed class GameSettings
    {
        public int InitialBalls { get; }
        public int BallsPerTurn { get; }

        public GameSettings(int initialBalls, int ballsPerTurn, int minLineLength)
        {
            if (initialBalls < 1)
                throw new ArgumentOutOfRangeException(nameof(initialBalls));

            // Fewer than a full line, so new balls on an empty board can never clear themselves.
            if (ballsPerTurn < 1 || ballsPerTurn >= minLineLength)
                throw new ArgumentOutOfRangeException(nameof(ballsPerTurn));

            InitialBalls = initialBalls;
            BallsPerTurn = ballsPerTurn;
        }
    }
}
