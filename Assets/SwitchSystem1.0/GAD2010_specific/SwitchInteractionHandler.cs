using UnityEngine;
using UnityEngine.Events;

public class SwitchInteractionHandler : Interaction
{

    [SerializeField] AudioBank audioBank;
    [SerializeField] Transform emitter;

    private Switch toggleableSwitch;
    private bool interactAvailable = true;

    public UnityEvent OnInteractUnavailable;

    private void Awake()
    {
        toggleableSwitch = GetComponent<Switch>();

    }

    private void Start()
    {
        if (toggleableSwitch != null)
        {
            UpdateInteractAvailable();
        }
        else
        {
            Debug.Log("Warning: SwitchInteractionHandler could not find Switch: " + this);
        }
    }

    private void OnEnable()
    {
        OnShortInteraction += TriggerInteractionOccurred;
        OnLongInteraction += CheckInteractionComplete;

        if (toggleableSwitch != null)
        {
            toggleableSwitch.OnInteractableChanged += UpdateInteractAvailable;
        }

    }


    private void UpdateInteractAvailable()
    {
        if (toggleableSwitch.notInteractable)
        {
            interactAvailable = false;
        }
        else
        {
            interactAvailable = true;
        }
    }

    private void CheckInteractionComplete(GameObject instigator, InteractionPhase phase, float arg3)
    {
        if (phase == InteractionPhase.COMPLETED)
        {
            TriggerInteractionOccurred(instigator);
        }
    }

    private void OnDisable()
    {
        OnShortInteraction -= TriggerInteractionOccurred;
        OnLongInteraction += CheckInteractionComplete;

        if (toggleableSwitch != null)
        {
            toggleableSwitch.OnInteractableChanged += UpdateInteractAvailable;
        }
    }

    private void TriggerInteractionOccurred(GameObject instigator)
    {
        if(interactAvailable)
        {
            toggleableSwitch.Triggered?.Invoke();
        }
        else
        {
            Debug.Log("Switch currently uninteractable! " + this);
            OnInteractUnavailable?.Invoke(); 
        }
    }


}
