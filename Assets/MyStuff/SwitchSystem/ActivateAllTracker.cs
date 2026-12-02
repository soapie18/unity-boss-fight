using UnityEngine;
using UnityEngine.Events;

public class ActivateAllTracker : MonoBehaviour
{
    /* This is a simple script for scenarios when you might want all switches to reach the
    same state, like a switchboard puzzle, and something to happen as a result. Use the 
    IncrementTracker() function as a UnityEvent response in a switch - depending if you 
    want to track when all have reached state A or all are in state B, you can decide.
    Remember to DecrementTracker() on the opposite state! */

    [Tooltip("What do you want to happen when all switches have reached the same state?")]
    public UnityEvent OnAllActive;
    [Tooltip("The number of switches you are trying to match up to the same state. Inputting " +
        "the wrong number might result in OnAllActive() being called at the wrong time")]
    public int switchesToTrack = 0;
    private int tracker = 0;

    public void IncrementTracker()
    {
        tracker++;

        if (tracker == switchesToTrack)
        {
            OnAllActive?.Invoke();
        }
    }

    public void DecrementTracker()
    {
        tracker--;
    }



    //decrementer will make it go negative!!


}
