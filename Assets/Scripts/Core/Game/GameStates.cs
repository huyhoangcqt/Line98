using System.Collections.Generic;

namespace Line98.Core
{
    /// <summary>State: what a click on a cell means at this moment of the game.</summary>
    internal interface IGameState
    {
        void Enter(GameSession session);
        void OnCellClicked(GameSession session, GridPosition position);
    }

    /// <summary>Nothing is selected; waiting for the player to pick a ball.</summary>
    internal sealed class IdleState : IGameState
    {
        public void Enter(GameSession session)
        {
        }

        public void OnCellClicked(GameSession session, GridPosition position)
        {
            if (session.HasBall(position))
                session.ChangeState(new BallSelectedState(position));
            else
                session.NotifyEmptyCellClicked();
        }
    }

    /// <summary>A ball is selected; waiting for a destination.</summary>
    internal sealed class BallSelectedState : IGameState
    {
        private readonly GridPosition _selected;

        public BallSelectedState(GridPosition selected)
        {
            _selected = selected;
        }

        public void Enter(GameSession session)
        {
            session.NotifySelected(_selected);
        }

        public void OnCellClicked(GameSession session, GridPosition position)
        {
            session.NotifyDeselected(_selected);

            if (position == _selected)
            {
                session.ChangeState(new IdleState());
            }
            else if (session.HasBall(position))
            {
                session.ChangeState(new BallSelectedState(position));
            }
            else if (session.TryFindPath(_selected, position, out IReadOnlyList<GridPosition> path))
            {
                session.PlayTurn(path);
            }
            else
            {
                session.RejectMove(_selected);
                session.ChangeState(new IdleState());
            }
        }
    }

    /// <summary>The game has ended; clicks are ignored until a new game starts.</summary>
    internal sealed class GameOverState : IGameState
    {
        public void Enter(GameSession session)
        {
        }

        public void OnCellClicked(GameSession session, GridPosition position)
        {
        }
    }
}
