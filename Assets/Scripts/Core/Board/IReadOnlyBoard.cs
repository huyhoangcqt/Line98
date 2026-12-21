using System.Collections.Generic;

namespace Line98.Core
{
    /// <summary>What the rules need to know about the board, without being able to change it.</summary>
    public interface IReadOnlyBoard
    {
        int Size { get; }
        int BallCount { get; }
        bool IsFull { get; }

        bool Contains(GridPosition position);
        bool IsEmpty(GridPosition position);

        /// <summary>Color index of the ball, or <see cref="Board.NoBall"/> when the cell is empty.</summary>
        int GetColor(GridPosition position);

        List<GridPosition> GetEmptyCells();
    }
}
