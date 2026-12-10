using DG.Tweening;
using UnityEngine;

public class RotateLoop : MonoBehaviour
{
      //Creates rotation of object on Y axis
    [Header("Object Details")]

    [SerializeField] private Transform objectToRotate;
    [Tooltip("Required only for MANUAL")][SerializeField] private EndlessRotatingInteraction controller;
    [SerializeField] private ERotationMode rotationMode;

    [Header("Animation Details")]

    [Tooltip("AUTO only! The rate of rotation for auto modes")][SerializeField] private float loopCycleLength;
    [Tooltip("MANUAL only! Should be equal to Speed Of Rotation on any other manually rotating object this one may be linked with," +
        "if sync is desired.")][SerializeField] private float manualRotationRate;
    [Tooltip("For BACK_FORTH types")][SerializeField] private float backForthRotationDistance;
    private Tween rotationTween;
    private Vector3 defaultLocation;

    private void OnValidate()
    {
        if (objectToRotate != null)
        {
            if (rotationMode == ERotationMode.LOOP_360)
            {
                objectToRotate.rotation = Quaternion.identity;
            }
        }

        defaultLocation = objectToRotate.transform.rotation.eulerAngles;
    }

    private void Awake()
    {
        EvaluateBehaviour();
    }


    public void EvaluateBehaviour()
    {
        switch (rotationMode)
        {
            case ERotationMode.BACK_FORTH:
                BackAndForth();
                break;
            case ERotationMode.LOOP_360:
                Loop360();
                break;
            case ERotationMode.MANUAL:
                AllowControl();
                break;
            default:
                break;
        }
    }

    public void PauseRotation()
    {
        rotationTween.Pause();
        DisableControl();
    }

    public void ResumeRotation()
    {
        rotationTween.Play();
        AllowControl();
    }

    public void AllowControl()
    {
        if (rotationMode != ERotationMode.MANUAL)
        {
            return;
        }

        if (controller)
        {
            controller.Enabled = true;
            controller.OnLongInteraction += RotateObjectManually;
        }
    }

    public void DisableControl()
    {
        if (rotationMode != ERotationMode.MANUAL)
        {
            return;
        }

        if (controller)
        {
            controller.Enabled = false;
            controller.OnLongInteraction -= RotateObjectManually;
        }
    }


    private void BackAndForth()
    {
        if (objectToRotate)
        {
            rotationTween = objectToRotate.DORotate(new Vector3(0, defaultLocation.y + backForthRotationDistance, 0), loopCycleLength).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        }
    }

    private void Loop360()
    {
        if (objectToRotate)
        {
            rotationTween = objectToRotate.DORotate(new Vector3(0, 360, 0), loopCycleLength, RotateMode.FastBeyond360).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
        }
    }

    private void RotateObjectManually(GameObject instigator, InteractionPhase phase, float delta)
    {
        switch (phase)
        {
            case InteractionPhase.CONTINUED:
                objectToRotate.Rotate(0, manualRotationRate * delta, 0, Space.World);
                break;
            case InteractionPhase.CANCELLED:
                break;
            default:
                break;
        }
    }
}
