using System;
using System.Collections;
using System.Collections.Generic;
using Line98.Core;
using UnityEngine;

namespace Line98.Presentation
{
    /// <summary>Source of board clicks.</summary>
    public interface IBoardInput
    {
        event Action<GridPosition> CellClicked;
    }

    /// <summary>Tells where a cell is, in canvas units measured from the canvas center.</summary>
    public interface IBoardLayout
    {
        Vector2 GetCellPosition(GridPosition position);
    }

    /// <summary>Draws the board. Routines finish when their animation finishes.</summary>
    public interface IBoardView
    {
        void Clear();
        void Select(GridPosition position);
        void Deselect(GridPosition position);
        void ShowPreview(IReadOnlyList<BallSpawn> balls);
        IEnumerator Move(IReadOnlyList<GridPosition> path);
        IEnumerator Spawn(IReadOnlyList<BallSpawn> balls);
        IEnumerator Explode(IReadOnlyCollection<GridPosition> positions);
    }

    public interface IGameHud
    {
        event Action RestartClicked;

        void SetScore(int score, int bestScore);
        void ShowRecordBroken();
        void ShowResult(GameResult result);
        void HideMessages();
    }

    public interface IGameAudio
    {
        void PlaySelectedBallSound();
        void PlayImpossibleSelectedSound();
        void PlayBallMovingSound();
        void PlayExplosionSound();
        void PlayGameEndedSound();
    }
}
