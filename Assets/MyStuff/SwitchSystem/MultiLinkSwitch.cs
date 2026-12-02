using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MultiLinkSwitch : LinkedSwitch
{
    /* This script is a type of switch. You have control over the amount of other 
    switches it references. Useful for environmental puzzles where things
    react to eachother as the player interacts with individual objects.*/

    [Header("Switch Links")]
    public List<MultiLinkSwitch> SwitchesLinkedTo = new();

    /* Subscribing to the delegate which can be called to trigger logic such as
     flipping the state of a switch and also its opposers (the switches referencing it). */
    private void OnEnable()
    {
        foreach (MultiLinkSwitch s in SwitchesLinkedTo)
        {
            s.ToggleOpposition += ToggleResponse;
        }

        if (!notInteractable)
        {
            Triggered += FlipState;
            Triggered += TriggerToggleOpposition;
        }

        if (onTimerForB)
        {
            Triggered += ResetTimer;
        }

    }

    private void OnDisable()
    {
        foreach (MultiLinkSwitch s in SwitchesLinkedTo)
        {
            s.ToggleOpposition -= ToggleResponse;
        }


        if (!notInteractable)
        {
            Triggered -= FlipState;
            Triggered -= TriggerToggleOpposition;
        }

        if (onTimerForB)
        {
            Triggered -= ResetTimer;
        }

    }


}

