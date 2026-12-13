using System;
using UnityEngine;

public class ManualDecayTranslator : MonoBehaviour
{
    [SerializeField] private EndlessRotatingInteraction controller;
    [SerializeField] private Transform objectToMove;
    public float movementSpeed;
    public EAxisOfMovement axisOfMovement;

    private float timeMovedFor = 0;
    private float timeReversingFor = 0;

    private float x;
    private float y;
    private float z;

    private bool reversing = false;

    private void OnEnable()
    {
        if (controller)
        {
            controller.OnRotationStarted += MoveObject;
            controller.OnRotationStopped += ReverseMovement;
        }
        else
        {
            Debug.Log("Warning: Controller not set in ManualTranslator: " + this);
        }
    }

    private void OnDisable()
    {
        if (controller)
        {
            controller.OnRotationStarted -= MoveObject;
            controller.OnRotationStopped -= ReverseMovement;
        }
    }

    private void Awake()
    {
        SetDirection();
    }

    private void SetDirection()
    {
        switch (axisOfMovement)
        {
            case (EAxisOfMovement.X):
                {
                    x = movementSpeed;
                    y = 0;
                    z = 0;

                    break;
                }
            case (EAxisOfMovement.Y):
                {
                    x = 0;
                    y = movementSpeed;
                    z = 0;

                    break;
                }
            case (EAxisOfMovement.Z):
                {
                    x = 0;
                    y = 0;
                    z = movementSpeed;

                    break;
                }
            default:
                {
                    break;
                }
        }
    }

    private void ReverseMovement(float delta)
    {
        Debug.Log("Reversing...");
        if (objectToMove)
        {
            reversing = true;
            objectToMove.Translate((x * -1) * delta, (y * -1) * delta, (z * -1) * delta, Space.Self);
        }

        else
        {
            Debug.Log("Warning: ObjectToMove not set in ManualTranslator: " + this);
        }
    }

    private void MoveObject(float delta)
    {
        timeMovedFor += delta;

        Debug.Log("Moving...");
        if (objectToMove)
        {
            reversing = false;
            objectToMove.Translate(x * delta, y * delta, z * delta, Space.Self);
        }

        else
        {
            Debug.Log("Warning: ObjectToMove not set in ManualTranslator: " + this);
        }
    }

    private void Update()
    {s
        if (reversing)
        {
            controller.enabled = false;

            timeReversingFor += Time.deltaTime;
            ReverseMovement(Time.deltaTime);

            if (timeReversingFor >= timeMovedFor)
            {
                reversing = false;
            }
        }
        else
        {
            controller.enabled = true;
        }
    }
}
