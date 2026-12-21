using System.Collections.Generic;

namespace Line98.Core
{
    /// <summary>Memento: everything needed to return to an earlier turn.</summary>
    public sealed class GameSnapshot
    {
        public IReadOnlyList<BallSpawn> Balls { get; }
        public IReadOnlyList<BallSpawn> PlannedBalls { get; }
        public int Score { get; }
        public int Combo { get; }

        public GameSnapshot(IReadOnlyList<BallSpawn> balls, IReadOnlyList<BallSpawn> plannedBalls,
            int score, int combo)
        {
            Balls = balls;
            PlannedBalls = plannedBalls;
            Score = score;
            Combo = combo;
        }
    }

    /// <summary>Keeps the latest snapshots and counts how many undos are left in this game.</summary>
    public sealed class GameHistory
    {
        private readonly int _maxUndos;
        private readonly List<GameSnapshot> _snapshots = new List<GameSnapshot>();

        public int UndosLeft { get; private set; }
        public bool CanUndo => UndosLeft > 0 && _snapshots.Count > 0;

        public GameHistory(int maxUndos)
        {
            _maxUndos = maxUndos;
            Reset();
        }

        public void Reset()
        {
            _snapshots.Clear();
            UndosLeft = _maxUndos;
        }

        public void Push(GameSnapshot snapshot)
        {
            _snapshots.Add(snapshot);

            // Older snapshots can never be reached with the undos that remain.
            while (_snapshots.Count > UndosLeft)
                _snapshots.RemoveAt(0);
        }

        public bool TryUndo(out GameSnapshot snapshot)
        {
            snapshot = null;
            if (!CanUndo)
                return false;

            int last = _snapshots.Count - 1;
            snapshot = _snapshots[last];
            _snapshots.RemoveAt(last);
            UndosLeft--;
            return true;
        }
    }
}
