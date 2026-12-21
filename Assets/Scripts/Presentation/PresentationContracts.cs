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
        void Restore(IReadOnlyList<BallSpawn> balls);
        void Select(GridPosition position);
        void Deselect(GridPosition position);
        void ShowPreview(IReadOnlyList<BallSpawn> balls);
        IEnumerator Move(IReadOnlyList<GridPosition> path);
        IEnumerator Shake(GridPosition position);
        IEnumerator Spawn(IReadOnlyList<BallSpawn> balls);
        IEnumerator Explode(IReadOnlyCollection<GridPosition> positions);

        /// <summary>World position of the middle of the given cells.</summary>
        Vector3 GetCenter(IReadOnlyCollection<GridPosition> positions);
    }

    public interface IGameHud
    {
        event Action RestartClicked;
        event Action UndoClicked;
        event Action SoundClicked;

        void SetScore(int score, int bestScore);
        void SetUndo(int undosLeft, bool canUndo);
        void SetSoundOn(bool isOn);
        void ShowRecordBroken();
        void ShowResult(GameResult result);
        void HideMessages();
    }

    public interface IGameAudio
    {
        void PlaySelectedBallSound();
        void PlayImpossibleSelectedSound();
        void PlayBallMovingSound();
        void PlaySpawnSound();
        void PlayExplosionSound();
        void PlayRecordSound();
        void PlayGameEndedSound();
        void PlayUndoSound();
    }

    public interface IHaptics
    {
        void PlayLight();
    }

    /// <summary>
    /// Extension point for floating text. Derive from it, implement Show, and assign the component
    /// to GameManager > Clear Feedback. Show is called at the moment a line explodes.
    /// </summary>
    public abstract class ClearFeedback : MonoBehaviour
    {
        /// <param name="clear">Points, cleared cells and combo (3 = hat-trick).</param>
        /// <param name="worldPosition">Middle of the cleared balls.</param>
        public abstract void Show(LineClear clear, Vector3 worldPosition);
    }
}
