using System;
using System.Collections.Generic;
using Line98.Core;
using UnityEngine;

namespace Line98.Bootstrap
{
    /// <summary>Inspector values, and the factory that turns them into rule objects.</summary>
    [Serializable]
    public sealed class GameConfig
    {
        private const int MinLineLength = 5;

        [SerializeField, Range(1, 40)] private int initialBalls = 5;
        [SerializeField, Range(1, MinLineLength - 1)] private int ballsPerTurn = 3;
        [SerializeField, Range(0, 20)] private int maxUndos = 3;
        [SerializeField, Min(1)] private int pointsPerLine = 10;
        [SerializeField, Min(0)] private int extraBallBonus = 2;

        [Tooltip("0 = classic endless game. Above 0 = the player wins on reaching this score.")]
        [SerializeField, Min(0)] private int targetScore = 0;

        public GameSession CreateSession(int colorCount, IHighScoreRepository highScores)
        {
            return new GameSession(
                new Board(),
                new GameSettings(initialBalls, ballsPerTurn, MinLineLength, maxUndos),
                new BreadthFirstPathFinder(),
                new StraightLineDetector(MinLineLength),
                new QuadraticBonusScore(MinLineLength, pointsPerLine, extraBallBonus),
                new RandomBallSpawner(colorCount, new System.Random()),
                CreateEndRule(),
                highScores);
        }

        private IGameEndRule CreateEndRule()
        {
            var rules = new List<IGameEndRule>();
            if (targetScore > 0)
                rules.Add(new TargetScoreRule(targetScore));
            rules.Add(new BoardFullRule());
            return new CompositeEndRule(rules);
        }
    }
}
