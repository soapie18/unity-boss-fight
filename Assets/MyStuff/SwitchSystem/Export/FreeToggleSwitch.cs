using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FreeToggleSwitch : Switch
{
    public event Action ToggleOpposition;

    private bool inStateA = false;

    public bool GetInStateA()
    {
        return inStateA;
    }

    [Header("Switch Properties")]
    [SerializeField]
    protected bool startInB = false;
    [SerializeField]
    protected bool onTimerForB = false;
    [SerializeField]
    protected float timeSpentInB = 0;

    [Header("Toggle Events")]
    public UnityEvent OnStateA;
    public UnityEvent OnStateB;

    protected float timeLeftInB;

    [Header("Switch Links")]
    public List<FreeToggleSwitch> SwitchesLinkedTo = new();

    /* Subscribing to the delegate which can be called to trigger logic such as
     flipping the state of itself and responding when switches it references are
     toggled */
    private void OnEnable()
    {
        NullCheckSwitches();

        foreach (FreeToggleSwitch s in SwitchesLinkedTo)
        {
            if(s == null)
            {
                Debug.Log("Warning: Did not bind to event of a switch linked to in switch: " + this + " due to null reference being found in list");
            }
            else
            {
                s.ToggleOpposition += ToggleResponse;
            }
                
        }

        Triggered += FlipState;
        Triggered += TriggerToggleOpposition;


        if (onTimerForB)
        {
            Triggered += ResetTimer;
        }

    }

    private void OnDisable()
    {

        foreach (FreeToggleSwitch s in SwitchesLinkedTo)
        {
            s.ToggleOpposition -= ToggleResponse;
        }

        Triggered -= FlipState;
        Triggered -= TriggerToggleOpposition;

        if (onTimerForB)
        {
            Triggered -= ResetTimer;
        }

    }

    private void NullCheckSwitches()
    {
        if (SwitchesLinkedTo.Count != 0)
        {
            foreach (FreeToggleSwitch s in SwitchesLinkedTo)
            {
                if (s == null)
                {
                    Debug.Log("Warning: Null reference found in SwitchesLinkedTo on a switch: " + this +
                        "A switch may be trying to listen to a destroyed switch or you may have forgot to populate the field in inspector.");
                }
            }
        }
        else
        {
            Debug.Log("Warning: No switches are being referenced by a switch: " + this + ". If this was intentional, ignore this warning.");
        }
    }

    /* Switches always start in state A, unless otherwise specified */
    void Start()
    {
        if (startInB)
        {
            ActivateStateB();
            inStateA = false;
        }

        else
        {
            ActivateStateA();
            inStateA = true;
        }
    }

    /* In the event of Triggered being fired, this function is called. Toggle any opposers */
    protected void TriggerToggleOpposition()
    {
        ToggleOpposition?.Invoke();
    }

    /* Tied to Triggered delegate that triggers FlipState() and ToggleOpposers() */
    protected void ResetTimer()
    {
        timeLeftInB = timeSpentInB;
    }

    /* This function is for when another switch toggles, and how this object responds to that */
    protected void ToggleResponse()
    {
        FlipState();
    }

    /* A switch can check its current state and flip to the opposite. Also resets timer if necessary */
    protected void FlipState()
    {
        NullCheckSwitches();

        if (!inStateA)
        {
            ActivateStateA();
            inStateA = true;

            return;
        }

        if (inStateA)
        {
            ActivateStateB();
            inStateA = false;

            if (onTimerForB)
            {
                ResetTimer();
            }

            return;
        }

    }

    /* Designer can call response behaviour in inspector using UnityEvents */
    protected void ActivateStateA()
    {
        OnStateA?.Invoke();
    }

    protected void ActivateStateB()
    {
        OnStateB?.Invoke();
    }


    /* Cooldown for timed switches to be able to turn themselves back to state A */
    private void Update()
    {
        if (onTimerForB && !inStateA)
        {
            timeLeftInB -= Time.deltaTime;

            if (timeLeftInB <= 0)
            {
                FlipState();
                TriggerToggleOpposition();
            }
        }
    }
}
