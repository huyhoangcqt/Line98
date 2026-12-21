using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Reports a click on one cell. It does not decide what the click means.</summary>
public class ButtonController : MonoBehaviour
{
    public event Action<Point> Clicked;

    private void Awake(){
        GetComponent<Button>().onClick.AddListener(OnTriggerButton);
    }

    public void OnTriggerButton(){
        Clicked?.Invoke(GetComponent<ButtonAttribute>().position);
    }
}
