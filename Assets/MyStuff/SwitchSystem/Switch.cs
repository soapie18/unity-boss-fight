using System;
using UnityEngine;

public class Switch : MonoBehaviour
{
    /* Do not directly add this script as a component! Use Child classes 'ControlledToggleSwitch' or 'FreeToggleSwitch' */

    /*This is invoked externally.*/
    public Action Triggered;

    public event Action OnInteractableChanged;

    public bool notInteractable = false;

    public void SetInteractableStatusToTrue()
    {
        notInteractable = false;
        OnInteractableChanged?.Invoke();
    }

    public void SetInteractableStatusToFalse()
    {
        notInteractable = true;
        OnInteractableChanged?.Invoke();
    }
}
