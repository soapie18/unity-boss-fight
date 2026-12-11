using UnityEngine;
using System;

public class EndlessRotatingInteraction : Interaction
{
    [Header("Rotation Details")]
    public Transform objectToRotate;
    public float speedOfRotation;

    public event Action<float> OnRotationStarted;
    public event Action<float> OnRotationStopped;

    private void OnEnable()
    {
        OnLongInteraction += RotateObject;
    }

    private void OnDisable()
    {
        OnLongInteraction -= RotateObject;
    }

    private void RotateObject(GameObject instigator, InteractionPhase phase, float delta)
    {
        switch (phase)
        {
            case InteractionPhase.CONTINUED:
                objectToRotate.Rotate(0, speedOfRotation * delta, 0, Space.World);
                OnRotationStarted?.Invoke(delta);
                break;
            case InteractionPhase.CANCELLED:
                OnRotationStopped?.Invoke(delta);
                break;
            case InteractionPhase.COMPLETED:
                OnRotationStopped?.Invoke(delta);
                break;
            default:
                break;
        }

    }

}
