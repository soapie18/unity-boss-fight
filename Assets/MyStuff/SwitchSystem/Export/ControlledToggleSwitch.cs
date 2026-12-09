using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ControlledToggleSwitch : Switch
{
    public event Action SwitchOthersOff;

    private bool activeState = false;
    private bool reachedActive = false;

    public bool GetIsActive()
    {
        return reachedActive;
    }

    [Header("Switch Properties")]

    [Tooltip("Should this switch start active - will call OnActivate on Start")]
    [SerializeField]
    private bool startActive = false;
    [Tooltip("Will countdown by amount specified in timeActiveFor when active before flipping itself back inactive")]
    [SerializeField]
    private bool onTimerWhileActive = false;
    [SerializeField]
    private float timeActiveFor = 0;

    [Header("Toggle Events")]
    public UnityEvent OnActivate;
    public UnityEvent OnDeactivate;

    [Header("Switch Links")]
    public List<ControlledToggleSwitch> SwitchesLinkedTo = new();

    private float timeLeftActive;

    private void OnValidate()
    {
        if (startActive)
        {
            if (SwitchesLinkedTo.Count != 0)
            {
                foreach (ControlledToggleSwitch s in SwitchesLinkedTo)
                {
                    if(s.startActive)
                    {
                        Debug.Log("A referenced switch was already set to startActive == true, can only have 1 be active on start when" +
                        " using ControlledToggleSwitch type. Value on this one reverted");
                        this.startActive = false;
                    }
                }
            }
        }

    }

    private void NullCheckSwitches()
    {
        if(SwitchesLinkedTo.Count != 0)
        {
            foreach (ControlledToggleSwitch s in SwitchesLinkedTo)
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

    /* Subscribing each referenced switch to the delegate which can be called to trigger logic such as
    flipping the state of a switch and also its linked switches */
    private void OnEnable()
    {
        NullCheckSwitches();

        foreach (ControlledToggleSwitch s in SwitchesLinkedTo)
        {
            s.SwitchOthersOff += ToggleResponse;
        }

        Triggered += Activate;
        Triggered += TriggerToggleOpposition;

        if (onTimerWhileActive)
        {
            Triggered += ResetTimer;
        }

    }

    private void OnDisable()
    {
        NullCheckSwitches();

        foreach (ControlledToggleSwitch s in SwitchesLinkedTo)
        {
            s.SwitchOthersOff -= ToggleResponse;
        }

        Triggered -= Activate;
        Triggered -= TriggerToggleOpposition;


        if (onTimerWhileActive)
        {
            Triggered -= ResetTimer;
        }
    }

    private void Start()
    {
        if (startActive)
        {
            Activate();
            activeState = true;
        }
        else
        {
            Deactivate();
            activeState = false;
        }
    }

/* Behaviour for when another switch turns on and toggles this one off*/
    private void ToggleResponse()
    {
        Debug.Log(this + " I got toggled");

        if (activeState)
        {
            activeState = false;

            Deactivate();
        }
    }

    private void ResetTimer()
    {
        timeLeftActive = timeActiveFor;
    }


    private void TriggerToggleOpposition()
    {
        if (!activeState)
        {
            SwitchOthersOff?.Invoke();
            activeState = true;
        }
    }

    private void Activate()
    {
        NullCheckSwitches();

        OnActivate?.Invoke();
    }

    private void Deactivate()
    {
        NullCheckSwitches();

        OnDeactivate?.Invoke();

        if (onTimerWhileActive)
        {
            ResetTimer();
        }
    }

    private void Update()
    {
        if (onTimerWhileActive && activeState)
        {
            timeLeftActive -= Time.deltaTime;

            if(timeLeftActive <= 0)
            {
                Deactivate();
                activeState = false;
            }
        }
    }
}
