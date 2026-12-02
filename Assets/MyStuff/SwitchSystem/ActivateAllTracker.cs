using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ActivateAllTracker : MonoBehaviour
{
    /* This is a simple script for scenarios when you might want all switches to reach the
    same state, like a switchboard puzzle, and something to happen as a result. Use the 
    IncrementTracker() function as a UnityEvent response in a switch - depending if you 
    want to track when all have reached state A or all are in state B, you can decide.
    Remember to DecrementTracker() on the opposite state! */

    [Tooltip("Triggered when all switches tracked have reached the same state")]
    public UnityEvent OnAllActive;

    [Header("Switches to Track")]
    public List<LinkedSwitch> SwitchesToTrack = new();

    [Tooltip("Tracking when all switches referenced are in state A")]
    public bool trackStateA = false;
    [Tooltip("Tracking when all switches referenced are in state B")]
    public bool trackStateB = true;

/* Ensures only one caan be true. */
    private void OnValidate()
    {
        if (trackStateA)
        {
            if (trackStateB)
            {
                trackStateA = false;
            }
        }

        if (trackStateB)
        {
            if (trackStateA)
            {
                trackStateB = false;
            }
        }
    }

/* Checks to see if switches are in desired state, increments a tracker if true, if tracker matches
 array length by the end then invoke resulting event. */
    public void CheckStatusOfSwitches()
    {
        int tracker = 0;
        int numOfSwitches = 0;

        if (trackStateA)
        {
            foreach (LinkedSwitch s in SwitchesToTrack)
            {
                numOfSwitches++;

                if(s.inStateA)
                {
                    tracker++;
                }
            }
        }

        if (trackStateB)
        {
            foreach (LinkedSwitch s in SwitchesToTrack)
            {
                numOfSwitches++;

                if (!s.inStateA)
                {
                    tracker++;
                }
            }
        }

        if (numOfSwitches == tracker)
        {
            OnAllActive?.Invoke();
        }

    }

}
