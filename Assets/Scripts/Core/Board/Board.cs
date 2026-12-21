using System;
using System.Collections.Generic;

namespace Line98.Core
{
    /// <summary>Stores which color sits in which cell. Knows nothing about rules or visuals.</summary>
    public sealed class Board : IReadOnlyBoard
    {
        public const int DefaultSize = 9;
        public const int NoBall = -1;

        private readonly int[,] _colors;

        public int Size { get; }
        public int BallCount { get; private set; }
        public bool IsFull => BallCount == Size * Size;

        public Board(int size = DefaultSize)
        {
            if (size <= 0)
                throw new ArgumentOutOfRangeException(nameof(size));

            Size = size;
            _colors = new int[size, size];
            Clear();
        }

        public bool Contains(GridPosition position)
        {
            return position.Row >= 0 && position.Row < Size
                && position.Column >= 0 && position.Column < Size;
        }

        public bool IsEmpty(GridPosition position)
        {
            return GetColor(position) == NoBall;
        }

        public int GetColor(GridPosition position)
        {
            return _colors[position.Row, position.Column];
        }

        public List<GridPosition> GetEmptyCells()
        {
            var cells = new List<GridPosition>(Size * Size - BallCount);
            for (int row = 0; row < Size; row++)
            {
                for (int column = 0; column < Size; column++)
                {
                    if (_colors[row, column] == NoBall)
                        cells.Add(new GridPosition(row, column));
                }
            }
            return cells;
        }

        /// <summary>Every ball on the board, for example to take a snapshot.</summary>
        public List<BallSpawn> GetBalls()
        {
            var balls = new List<BallSpawn>(BallCount);
            for (int row = 0; row < Size; row++)
            {
                for (int column = 0; column < Size; column++)
                {
                    if (_colors[row, column] != NoBall)
                        balls.Add(new BallSpawn(new GridPosition(row, column), _colors[row, column]));
                }
            }
            return balls;
        }

        public void Place(GridPosition position, int color)
        {
            if (color < 0)
                throw new ArgumentOutOfRangeException(nameof(color));
            if (!IsEmpty(position))
                throw new InvalidOperationException("Cell " + position + " already has a ball.");

            _colors[position.Row, position.Column] = color;
            BallCount++;
        }

        public void Remove(GridPosition position)
        {
            if (IsEmpty(position))
                return;

            _colors[position.Row, position.Column] = NoBall;
            BallCount--;
        }

        public void Move(GridPosition from, GridPosition to)
        {
            int color = GetColor(from);
            Place(to, color);
            Remove(from);
        }

        public void Clear()
        {
            for (int row = 0; row < Size; row++)
            {
                for (int column = 0; column < Size; column++)
                    _colors[row, column] = NoBall;
            }
            BallCount = 0;
        }
    }
}
