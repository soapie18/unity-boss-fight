using System.Collections.Generic;
using UnityEngine;

public class MovingObjectSpawner : ObjectSpawner
{
    [Header("Movement Details")]

    [Tooltip("What direction should the objects spawned here move in?")][SerializeField] private EAxisOfMovement axisOverride;
    [Tooltip("All objects will pull from this value for their speed and not their own value.")][SerializeField] private float movementSpeedOverride;
    [HideInInspector] public Vector3 direction;

    protected override void Awake()
    {
        base.Awake();

        foreach (var obj in pool)
        {
            obj.TryGetComponent<EndlessMovement>(out EndlessMovement mover);
            if (mover != null)
            {
                mover.spawner = this;
            }
            else
            {
                Debug.Log("Warning: ObjectToPool in MovingObjectSpawner: " + this + " did not contain required component 'EndlessMovement'");
            }
        }
    }

    private void Start()
    {
        SetDirectionSpawnerUses();
    }

    private void SetDirectionSpawnerUses()
    {
        switch (axisOverride)
        {
            case EAxisOfMovement.X:
                direction = new Vector3(movementSpeedOverride, 0, 0);
                break;
            case EAxisOfMovement.Y:
                direction = new Vector3(0, movementSpeedOverride, 0);
                break;
            case EAxisOfMovement.Z:
                direction = new Vector3(0, 0, movementSpeedOverride);
                break;
            default:
                break;
        }

    }

    protected override void Update()
    {
        base.Update();
    }

}
