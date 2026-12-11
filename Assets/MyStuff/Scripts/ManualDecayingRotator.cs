using UnityEngine;

public class ManualDecayingRotator : MonoBehaviour
{
    [SerializeField] private EndlessRotatingInteraction controller;
    [SerializeField] private Transform objectToRotate;
    [SerializeField] private float rotationRate;
    [SerializeField] private EAxisOfMovement rotationAxis;

    private float x;
    private float y;
    private float z;

    private bool reversing;

    private Quaternion startingRotation;


    private void OnEnable()
    {
        if (controller)
        {
            controller.OnRotationStarted += RotateObject;
            controller.OnRotationStopped += ReverseRotation;
        }
        else
        {
            Debug.Log("Warning: Controller not set in ManualRotator: " + this);
        }
    }

    private void OnDisable()
    {
        if (controller)
        {
            controller.OnRotationStarted -= RotateObject;
            controller.OnRotationStopped -= ReverseRotation;
        }
    }

    private void Awake()
    {
        DetermineAxis();

        startingRotation = objectToRotate.rotation;
    }

    private void DetermineAxis()
    {
        switch (rotationAxis)
        {
            case (EAxisOfMovement.X):
                {
                    x = rotationRate;
                    y = 0;
                    z = 0;

                    break;
                }
            case (EAxisOfMovement.Y):
                {
                    x = 0;
                    y = rotationRate;
                    z = 0;

                    break;
                }
            case (EAxisOfMovement.Z):
                {
                    x = 0;
                    y = 0;
                    z = rotationRate;

                    break;
                }
            default:
                {
                    break;
                }
        }
    }

    private void ReverseRotation(float delta)
    {
        Debug.Log("Reversing...");
        if (objectToRotate)
        {
            reversing = true;
            objectToRotate.Rotate((x * -1) * delta, (y * -1) * delta, (z * -1) * delta, Space.World);
        }

        else
        {
            Debug.Log("Warning: ObjectToRotate not set in ManualRotator: " + this);
        }
    }

    private void RotateObject(float delta)
    {
        Debug.Log("Rotating...");
        if (objectToRotate)
        {
            reversing = false;
            objectToRotate.Rotate(x * delta, y * delta, z * delta, Space.World);
        }

        else
        {
            Debug.Log("Warning: ObjectToRotate not set in ManualRotator: " + this);
        }

    }

    private void Update()
    {
        if (reversing)
        {
            ReverseRotation(Time.deltaTime);

            if (objectToRotate.rotation == startingRotation)
            {
                reversing = false;
            }
        }
    }
}
