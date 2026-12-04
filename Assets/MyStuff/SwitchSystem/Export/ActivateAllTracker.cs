using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ActivateAllTracker : MonoBehaviour
{
    /* This is a simple script for scenarios when you might want all switches to reach the
    same state, like a switchboard puzzle, and something to happen as a result. Use the 
    CheckStatusOfSwitches() function each time the desired state to track's UnityEvent is 
    invoked on each switch you want to track to keep checks up to date */

    [Tooltip("Triggered when all switches tracked have reached the same state")]
    public UnityEvent OnAllActive;

    [Header("Switches to Track")]
    public List<ControlledToggleSwitch> SwitchesToTrack = new();

    /* Checks to see if switches are in desired state, increments a tracker if true, if tracker matches
     number of valid switches by the end then invoke resulting event. */
    public void CheckStatusOfSwitches()
    {
        int tracker = 0;
        int numOfSwitches = 0;

        foreach (ControlledToggleSwitch s in SwitchesToTrack)
        {
            if (s == null)
            {
                Debug.Log("Warning: found null element in list of tracked switches in tracker: " + this + " Unable to track state.");
                return;
            }

            if (!s.GetIsActive())
            {

                tracker++;
            }

            numOfSwitches = SwitchesToTrack.Count;
        }

        if (numOfSwitches == tracker && numOfSwitches > 0)
        {
            Debug.Log("Invoking event");
            OnAllActive?.Invoke();
        }

    }
}
