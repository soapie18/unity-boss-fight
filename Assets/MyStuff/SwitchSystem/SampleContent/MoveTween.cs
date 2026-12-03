using DG.Tweening;
using UnityEngine;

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
        if(objectToMove == null)
        {
            Debug.Log("Warning: Null reference for ObjectToMove in MoveTween: " + this + " so unable to function");
        }
        else
        {
            defaultPos = objectToMove.localPosition;
            newPos = defaultPos;
            DetermineAxis();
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
