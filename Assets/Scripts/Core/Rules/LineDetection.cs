using System.Collections.Generic;

namespace Line98.Core
{
    public interface ILineDetector
    {
        /// <summary>
        /// Returns every ball that belongs to a complete line passing through one of the origins.
        /// A ball shared by two lines is returned once.
        /// </summary>
        IReadOnlyCollection<GridPosition> FindMatches(
            IReadOnlyBoard board, IEnumerable<GridPosition> origins);
    }

    /// <summary>Same-color lines: horizontal, vertical and both diagonals.</summary>
    public sealed class StraightLineDetector : ILineDetector
    {
        // One direction per axis; the opposite side is scanned with the negated direction.
        private static readonly GridPosition[] Axes =
        {
            new GridPosition(0, 1),
            new GridPosition(1, 0),
            new GridPosition(1, 1),
            new GridPosition(1, -1),
        };

        private readonly int _minLength;

        public StraightLineDetector(int minLength)
        {
            _minLength = minLength;
        }

        public IReadOnlyCollection<GridPosition> FindMatches(
            IReadOnlyBoard board, IEnumerable<GridPosition> origins)
        {
            var matches = new HashSet<GridPosition>();
            var line = new List<GridPosition>();

            foreach (GridPosition origin in origins)
            {
                if (board.IsEmpty(origin))
                    continue;

                foreach (GridPosition axis in Axes)
                {
                    line.Clear();
                    line.Add(origin);
                    CollectSameColor(board, origin, axis.Row, axis.Column, line);
                    CollectSameColor(board, origin, -axis.Row, -axis.Column, line);

                    if (line.Count >= _minLength)
                        matches.UnionWith(line);
                }
            }

            return matches;
        }

        private static void CollectSameColor(IReadOnlyBoard board, GridPosition origin,
            int rowStep, int columnStep, List<GridPosition> result)
        {
            int color = board.GetColor(origin);
            GridPosition next = origin.Offset(rowStep, columnStep);
            while (board.Contains(next) && board.GetColor(next) == color)
            {
                result.Add(next);
                next = next.Offset(rowStep, columnStep);
            }
        }
    }
}
