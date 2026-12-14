using System.Collections;
using UnityEngine;

public class SpherecastBanisher : MonoBehaviour
{
    private Coroutine randomKid;
    private GameObject player;
    [SerializeField] private Collider raycastZone;
    [SerializeField] private Transform startPoint;
    public LayerMask layerMask;
    private bool playerHit = false;
    private bool playerInRange = false;

    [SerializeField] Transform hitPoint;

    void Awake()
    {/*
        layerMask = LayerMask.GetMask("Player", "Cover");*/
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerInRange = true;

            StartCoroutine(RaycastForPlayer());
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Bye");
            playerInRange = false;

            StopAllCoroutines();
        }
    }

    IEnumerator RaycastForPlayer()
    {
        while (true)
        {
            Debug.Log("Raycasting..");

            Debug.DrawRay(transform.position, hitPoint.position - transform.position);


            if (Physics.Raycast(transform.position, hitPoint.position - transform.position, out RaycastHit hitInfo, 50, layerMask))
            {
                Debug.Log("Hit something: " + hitInfo.collider);

                if (hitInfo.collider.gameObject.CompareTag("Player"))
                {
                    Debug.Log("Player hit");

                    playerHit = true;

                    /* Get the necessary components to trigger the death stuff *//*
                    var fadeTransition = player.GetComponentInParent<FadeTransition>();
                    var banisher = player.GetComponentInParent<Banisher>();

                    if(fadeTransition != null)
                    {
                        fadeTransition.FadeToBlack();

                        *//*if(banisher != null)

                        fadeTransition.OnFadeFinished.AddListener(banisher.Banish);*//*
                    }*/
                }
            }

            yield return null;
        }


    }
}
