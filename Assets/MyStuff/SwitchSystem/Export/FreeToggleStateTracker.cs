using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FreeToggleStateTracker : MonoBehaviour
{
    /* This is a simple script for scenarios when you might want all switches to reach the
    same state, like a switchboard puzzle, and something to happen as a result. Use the 
    CheckStatusOfSwitches() function each time the state B event is invoked on each switch! */

    [Tooltip("Triggered when all switches tracked have reached the same state")]
    public UnityEvent OnAllInStateB;

    [Header("Switches to Track")]
    private List<FreeToggleSwitch> SwitchesToTrack = new();


    public void AddToSwitchesToTrack(FreeToggleSwitch switchToAdd)
    {
        SwitchesToTrack.Add(switchToAdd);
    }


    /* Checks to see if switches are in desired state, increments a tracker if true, if tracker matches
     number of valid switches by the end then invoke resulting event. */
    public void CheckStatusOfSwitches()
    {
        int switchesToCount = 0;
        int tracker = 0;

        foreach (FreeToggleSwitch s in SwitchesToTrack)
        {
            if(s == null)
            {
                Debug.Log("Warning: Null switch reference found in list SwitchesToTrack on tracker: " + this);
                continue;
            }

            switchesToCount++;

            if (s.GetInStateB())
            {
                tracker++;
            }
        }

        Debug.Log("tracker = " + tracker + " switches counted = " + switchesToCount);

        if (tracker == switchesToCount)
        {
            Debug.Log("All found to be in state B");
            OnAllInStateB?.Invoke();
        }

    }
}
