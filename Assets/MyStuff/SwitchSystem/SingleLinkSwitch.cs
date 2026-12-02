using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class SingleLinkSwitch : LinkedSwitch
{
    /* This script is a type of switch. It can only reference one other switch. 
    Useful for situations such as a classic switchboard puzzle, where you need
    there to be controlled reactivity between switches. */

    [Header("Switch Links")]
    public SingleLinkSwitch twinSwitch;

    /* Subscribing to the delegate which can be called to trigger logic such as
     flipping the state of a switch and also its opposers. */
    private void OnEnable()
    {
        if (twinSwitch)
        {
            twinSwitch.ToggleOpposition += ToggleResponse;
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
        if (twinSwitch)
        {
            twinSwitch.ToggleOpposition -= ToggleResponse;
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
