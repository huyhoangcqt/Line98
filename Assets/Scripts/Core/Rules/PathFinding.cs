using System.Collections.Generic;

namespace Line98.Core
{
    public interface IPathFinder
    {
        /// <summary>
        /// Finds a route through empty cells. The path includes both ends.
        /// </summary>
        bool TryFindPath(IReadOnlyBoard board, GridPosition from, GridPosition to,
            out IReadOnlyList<GridPosition> path);
    }

    /// <summary>Shortest path in four directions (breadth-first search).</summary>
    public sealed class BreadthFirstPathFinder : IPathFinder
    {
        private static readonly GridPosition[] Directions =
        {
            new GridPosition(-1, 0),
            new GridPosition(1, 0),
            new GridPosition(0, -1),
            new GridPosition(0, 1),
        };

        public bool TryFindPath(IReadOnlyBoard board, GridPosition from, GridPosition to,
            out IReadOnlyList<GridPosition> path)
        {
            path = null;
            if (from == to || !board.Contains(from) || !board.Contains(to) || !board.IsEmpty(to))
                return false;

            var previous = new Dictionary<GridPosition, GridPosition> { { from, from } };
            var frontier = new Queue<GridPosition>();
            frontier.Enqueue(from);

            while (frontier.Count > 0)
            {
                GridPosition current = frontier.Dequeue();
                if (current == to)
                {
                    path = BuildPath(previous, from, to);
                    return true;
                }

                foreach (GridPosition direction in Directions)
                {
                    GridPosition next = current.Offset(direction.Row, direction.Column);
                    if (!board.Contains(next) || !board.IsEmpty(next) || previous.ContainsKey(next))
                        continue;

                    previous.Add(next, current);
                    frontier.Enqueue(next);
                }
            }

            return false;
        }

        private static List<GridPosition> BuildPath(
            Dictionary<GridPosition, GridPosition> previous, GridPosition from, GridPosition to)
        {
            var path = new List<GridPosition> { to };
            GridPosition current = to;
            while (current != from)
            {
                current = previous[current];
                path.Add(current);
            }
            path.Reverse();
            return path;
        }
    }
}
