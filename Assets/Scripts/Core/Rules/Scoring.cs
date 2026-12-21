namespace Line98.Core
{
    /// <summary>Strategy: how many points one clear is worth.</summary>
    public interface IScoreStrategy
    {
        int Calculate(int clearedBalls);
    }

    /// <summary>
    /// base + bonus * extra^2, where extra is the number of balls beyond the minimum.
    /// With 10 and 2: 5 balls = 10, 6 = 12, 7 = 18, 8 = 28, 9 = 42.
    /// </summary>
    public sealed class QuadraticBonusScore : IScoreStrategy
    {
        private readonly int _minLineLength;
        private readonly int _basePoints;
        private readonly int _bonusFactor;

        public QuadraticBonusScore(int minLineLength, int basePoints, int bonusFactor)
        {
            _minLineLength = minLineLength;
            _basePoints = basePoints;
            _bonusFactor = bonusFactor;
        }

        public int Calculate(int clearedBalls)
        {
            int extra = clearedBalls - _minLineLength;
            return extra < 0 ? 0 : _basePoints + _bonusFactor * extra * extra;
        }
    }
}
