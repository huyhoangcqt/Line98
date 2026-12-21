using System;

namespace Line98.Core
{
    /// <summary>Immutable board coordinate. Row 0 is the top row.</summary>
    public readonly struct GridPosition : IEquatable<GridPosition>
    {
        public int Row { get; }
        public int Column { get; }

        public GridPosition(int row, int column)
        {
            Row = row;
            Column = column;
        }

        public GridPosition Offset(int rows, int columns)
        {
            return new GridPosition(Row + rows, Column + columns);
        }

        public bool Equals(GridPosition other)
        {
            return Row == other.Row && Column == other.Column;
        }

        public override bool Equals(object obj)
        {
            return obj is GridPosition other && Equals(other);
        }

        public override int GetHashCode()
        {
            return (Row * 397) ^ Column;
        }

        public override string ToString()
        {
            return "(" + Row + ", " + Column + ")";
        }

        public static bool operator ==(GridPosition a, GridPosition b)
        {
            return a.Equals(b);
        }

        public static bool operator !=(GridPosition a, GridPosition b)
        {
            return !a.Equals(b);
        }
    }
}
