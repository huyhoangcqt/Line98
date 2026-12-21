using System;
using System.Collections.Generic;

namespace Line98.Core
{
    /// <summary>A ball that will appear, or has appeared, in a cell.</summary>
    public readonly struct BallSpawn
    {
        public GridPosition Position { get; }
        public int Color { get; }

        public BallSpawn(GridPosition position, int color)
        {
            Position = position;
            Color = color;
        }
    }

    public interface IBallSpawner
    {
        /// <summary>Chooses cells and colors for the next balls. Returns fewer when space runs out.</summary>
        IReadOnlyList<BallSpawn> Plan(IReadOnlyBoard board, int count);

        /// <summary>Finds a new cell for a planned ball whose cell has been taken.</summary>
        bool TryRelocate(IReadOnlyBoard board, BallSpawn blocked, out BallSpawn relocated);
    }

    public sealed class RandomBallSpawner : IBallSpawner
    {
        private readonly Random _random;
        private readonly int _colorCount;

        public RandomBallSpawner(int colorCount, Random random)
        {
            if (colorCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(colorCount));

            _colorCount = colorCount;
            _random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public IReadOnlyList<BallSpawn> Plan(IReadOnlyBoard board, int count)
        {
            List<GridPosition> emptyCells = board.GetEmptyCells();
            var spawns = new List<BallSpawn>(count);

            while (spawns.Count < count && emptyCells.Count > 0)
            {
                int index = _random.Next(emptyCells.Count);
                spawns.Add(new BallSpawn(emptyCells[index], _random.Next(_colorCount)));
                emptyCells.RemoveAt(index);
            }

            return spawns;
        }

        public bool TryRelocate(IReadOnlyBoard board, BallSpawn blocked, out BallSpawn relocated)
        {
            List<GridPosition> emptyCells = board.GetEmptyCells();
            if (emptyCells.Count == 0)
            {
                relocated = default;
                return false;
            }

            relocated = new BallSpawn(emptyCells[_random.Next(emptyCells.Count)], blocked.Color);
            return true;
        }
    }
}
