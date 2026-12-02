using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class LinkedSwitch : MonoBehaviour
{
    /* Do not directly add this script as a component! */

    /*This is invoked externally.*/
    public Action Triggered;

    public event Action ToggleOpposers;

    [HideInInspector]
    public bool inStateA = false;

    [Header("Switch Properties")]
    [SerializeField] 
    protected bool notInteractable = false;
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

    /*Switches always start in state A, unless otherwise specified.*/
    void Start()
    {
        if(startInB)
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

    /*In the event of Triggered being fired, this function is called. Toggle any opposers.*/
    protected void TriggerToggleOpposition()
    {
        ToggleOpposers?.Invoke();
    }

    /*Tied to Triggered delegate that triggers FlipState() and ToggleOpposers().*/
    protected void ResetTimer()
    {
        timeLeftInB = timeSpentInB;
    }

    /*This function is for when another switch toggles, and how this object responds to that.*/
    protected void ToggleResponse()
    {
        FlipState();
    }

    /*A switch can check its current state and flip to the opposite. Also resets timer if necessary.*/
    protected void FlipState()
    {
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

            if(onTimerForB)
            {
                ResetTimer();
            }

            return;
        }
        
    }

    /*Designer can call response behaviour in inspector using UnityEvents.*/
    protected void ActivateStateA()
    {
        OnStateA?.Invoke();
    }

    protected void ActivateStateB()
    {
        OnStateB?.Invoke();
    }

    /*Cooldown for timed switches to be able to turn themselves back to state A.*/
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
