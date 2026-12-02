using System;
using System.Collections.Generic;
using System.Linq;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Events;

public class ControlledToggleSwitch : Switch
{
    public event Action SwitchOthersOff;

    private bool isActive = false;

    [Header("Switch Properties")]

    [Tooltip("")]
    [SerializeField]
    private bool startActive = false;
    [Tooltip("")]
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

    /* Subscribing each referenced switch to the delegate which can be called to trigger logic such as
    flipping the state of a switch and also its linked switches */
    private void OnEnable()
    {
        foreach (ControlledToggleSwitch s in SwitchesLinkedTo)
        {
            s.SwitchOthersOff += ToggleResponse;
        }

        Triggered += ToggleSelf;
        Triggered += TriggerToggleOpposition;

        if (onTimerWhileActive)
        {
            Triggered += ResetTimer;
        }

    }

    private void OnDisable()
    {
        foreach (ControlledToggleSwitch s in SwitchesLinkedTo)
        {
            s.SwitchOthersOff -= ToggleResponse;
        }

        Triggered -= ToggleSelf;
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
            isActive = true;
        }
        else
        {
            Deactivate();
            isActive = false;
        }
    }

/* Checking current state and flipping */
    private void ToggleSelf()
    {
        Debug.Log(isActive);

        if (isActive)
        {
            Debug.Log(this + " Deactivating...");
            Deactivate();
            isActive = false;
            return;
        }

        if(!isActive)
        {
            Debug.Log(this + " Activating...");
            TriggerToggleOpposition();
            Activate();
            isActive = true;
            return;
        }
    }

/* Behaviour for when another switch turns on and toggles this one off*/
    private void ToggleResponse()
    {
        Debug.Log(this + " I got toggled");

        if (this.isActive)
        {
            isActive = false;

            Deactivate();
        }
    }

    private void ResetTimer()
    {
        timeLeftActive = timeActiveFor;
    }


    private void TriggerToggleOpposition()
    {
        if (!isActive)
        {
            SwitchOthersOff?.Invoke();
            isActive = true;
        }
    }

    private void Activate()
    {
        OnActivate?.Invoke();
    }

    private void Deactivate()
    {
        OnDeactivate?.Invoke();

        isActive = false;

        if (onTimerWhileActive)
        {
            ResetTimer();
        }
    }

    private void Update()
    {
        if (onTimerWhileActive && isActive)
        {
            timeLeftActive -= Time.deltaTime;

            if(timeLeftActive <= 0)
            {
                Deactivate();
                isActive = false;
            }
        }
    }
}
