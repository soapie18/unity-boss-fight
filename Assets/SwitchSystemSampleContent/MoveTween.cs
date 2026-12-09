using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

public class MoveTween : MonoBehaviour
{
    [Header("Tween Attributes")]
    [SerializeField] private Transform objectToMove;
    [SerializeField] private float animationDuration = 0.0f;
    [SerializeField] private float animationDistance;
    [SerializeField] private EAxisOfMovement axisOfMovement;
    private Tween movement;

    //defaults
    private Vector3 defaultPos;
    private Vector3 newPos;
    

    void Awake()
    {
        if(objectToMove)
        {
            defaultPos = objectToMove.localPosition;
            newPos = defaultPos;
            DetermineAxis();
        }
        else
        {
            Debug.Log("Warning: ObjectToMove in MoveTween : " + this + " is not set.");
        }
        
    }


    private void DetermineAxis()
    {
        switch (axisOfMovement)
        {
            case EAxisOfMovement.Y:
                newPos.y = defaultPos.y + animationDistance;
                break;
            case EAxisOfMovement.X:
                newPos.x = defaultPos.x + animationDistance;
                break;
            case EAxisOfMovement.Z:
                newPos.z = defaultPos.z + animationDistance;
                break;
        }
    }

    public void MoveObject()
    {
        if(objectToMove)
        {
            movement = objectToMove.DOLocalMove(newPos, animationDuration);
        }
        
    }

    public void ReturnObject()
    {
        if (objectToMove)
        {
            movement = objectToMove.DOLocalMove(defaultPos, animationDuration);
        }
            
    }
}
