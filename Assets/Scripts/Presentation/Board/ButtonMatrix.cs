using System;
using Line98.Core;
using Line98.Presentation;
using UnityEngine;

/// <summary>
/// Gives every button its board coordinate, forwards clicks, and tells where each cell is.
/// </summary>
public class ButtonMatrix : MonoBehaviour, IBoardInput, IBoardLayout
{
    [SerializeField] private GameObject buttonCanvas;
    [SerializeField] private GameObject buttonTable;

    public event Action<GridPosition> CellClicked;

    private void Awake(){
        int rowCount = buttonTable.transform.childCount;
        for (int i = 0; i < rowCount; i++){
            Transform row = buttonTable.transform.GetChild(i);
            int buttonCountThisRow = row.childCount;
            for (int j = 0; j < buttonCountThisRow; j++){
                Transform button = row.GetChild(j);
                button.GetComponent<ButtonAttribute>().position = new Point(i, j);
                button.GetComponent<ButtonController>().Clicked += OnButtonClicked;
            }
        }
    }

    /// <summary>
    /// Reads the position of the button itself, so balls line up at any screen resolution.
    /// </summary>
    public Vector2 GetCellPosition(GridPosition position){
        Transform root = buttonCanvas.transform;
        Transform current = buttonTable.transform.GetChild(position.Row).GetChild(position.Column);

        Vector3 result = Vector3.zero;
        while (current != null && current != root){
            result = current.localPosition
                + current.localRotation * Vector3.Scale(current.localScale, result);
            current = current.parent;
        }
        return result;
    }

    private void OnButtonClicked(Point point){
        CellClicked?.Invoke(new GridPosition(point.x, point.y));
    }
}
