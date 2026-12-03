using System;
using UnityEngine;

public class SwitchInteractionHandler : Interaction
{
    /* NOTE - Currently will only work with LinkedSwitch types! */

    private LinkedSwitch toggleableSwitch;
    private bool interactAvailable = false;

    private void Awake()
    {
        toggleableSwitch = GetComponent<LinkedSwitch>();

        if (toggleableSwitch != null)
        {
            interactAvailable = toggleableSwitch.notInteractable;
        }
        else
        {
            Debug.Log("Warning: SwitchInteractionHandler could not find Switch: " + this);
        }
    }

    private void OnEnable()
    {
        OnShortInteraction += TriggerInteractionOccurred;
        OnLongInteraction += CheckInteractionComplete;

        if (toggleableSwitch != null)
        {
            toggleableSwitch.OnInteractableChanged += UpdateInteractAvailable;
        }

    }

    private void UpdateInteractAvailable()
    {
        if (toggleableSwitch.notInteractable)
        {
            interactAvailable = false;
        }
        else
        {
            interactAvailable = true;
        }
    }

    private void CheckInteractionComplete(GameObject instigator, InteractionPhase phase, float arg3)
    {
        if (phase == InteractionPhase.COMPLETED && interactAvailable)
        {
            TriggerInteractionOccurred(instigator);
        }
    }

    private void OnDisable()
    {
        OnShortInteraction -= TriggerInteractionOccurred;
        OnLongInteraction += CheckInteractionComplete;

        if (toggleableSwitch != null)
        {
            toggleableSwitch.OnInteractableChanged += UpdateInteractAvailable;
        }
    }

    private void TriggerInteractionOccurred(GameObject instigator)
    {
        toggleableSwitch.Triggered?.Invoke();
    }

}
