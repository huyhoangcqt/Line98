using System.Collections.Generic;

namespace Line98.Core
{
    public enum GameOutcome
    {
        None,
        Won,
        Lost,
    }

    /// <summary>Strategy: decides whether the game is over after a finished turn.</summary>
    public interface IGameEndRule
    {
        GameOutcome Evaluate(IReadOnlyBoard board, int score);
    }

    /// <summary>Classic Lines 98: the game is lost when no empty cell is left.</summary>
    public sealed class BoardFullRule : IGameEndRule
    {
        public GameOutcome Evaluate(IReadOnlyBoard board, int score)
        {
            return board.IsFull ? GameOutcome.Lost : GameOutcome.None;
        }
    }

    /// <summary>Optional win condition: reach a target score.</summary>
    public sealed class TargetScoreRule : IGameEndRule
    {
        private readonly int _targetScore;

        public TargetScoreRule(int targetScore)
        {
            _targetScore = targetScore;
        }

        public GameOutcome Evaluate(IReadOnlyBoard board, int score)
        {
            return score >= _targetScore ? GameOutcome.Won : GameOutcome.None;
        }
    }

    /// <summary>Composite: the first rule with a result wins.</summary>
    public sealed class CompositeEndRule : IGameEndRule
    {
        private readonly IReadOnlyList<IGameEndRule> _rules;

        public CompositeEndRule(IReadOnlyList<IGameEndRule> rules)
        {
            _rules = rules;
        }

        public GameOutcome Evaluate(IReadOnlyBoard board, int score)
        {
            foreach (IGameEndRule rule in _rules)
            {
                GameOutcome outcome = rule.Evaluate(board, score);
                if (outcome != GameOutcome.None)
                    return outcome;
            }
            return GameOutcome.None;
        }
    }
}
