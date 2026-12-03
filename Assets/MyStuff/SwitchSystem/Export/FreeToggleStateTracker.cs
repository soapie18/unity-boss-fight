using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FreeToggleStateTracker : MonoBehaviour
{
    /* This is a simple script for scenarios when you might want all switches to reach the
    same state, like a switchboard puzzle, and something to happen as a result. Use the 
    CheckStatusOfSwitches() function each time the desired state to track's UnityEvent is 
    invoked on each switch you want to track to keep checks up to date */

    [Tooltip("Triggered when all switches tracked have reached the same state")]
    public UnityEvent OnAllActive;

    [Header("Switches to Track")]
    public List<FreeToggleSwitch> SwitchesToTrack = new();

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
     number of valid switches by the end then invoke resulting event. */
    public void CheckStatusOfSwitches()
    {
        int tracker = 0;
        int numOfSwitches = 0;

        if (trackStateA)
        {
            foreach (FreeToggleSwitch s in SwitchesToTrack)
            {
                if (s == null)
                {
                    Debug.Log("Warning: found null element in list of tracked switches in tracker: " + this + " Unable to track state.");
                    return;
                }

                numOfSwitches++;

                if (s.GetInStateA())
                {
                    tracker++;
                }
            }
        }

        if (trackStateB)
        {
            foreach (FreeToggleSwitch s in SwitchesToTrack)
            {
                if (s == null)
                {
                    Debug.Log("Warning: found null element in list of tracked switches in tracker: " + this + " Unable to track state.");
                    return;
                }

                numOfSwitches++;

                if (!s.GetInStateA())
                {
                    tracker++;
                }
            }
        }

        if (numOfSwitches == tracker && numOfSwitches != 0)
        {
            OnAllActive?.Invoke();
        }

    }
}
