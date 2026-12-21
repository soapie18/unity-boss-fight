using System.Collections;
using UnityEngine;

public class SpherecastBanisher : MonoBehaviour
{
    private GameObject player;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private Collider raycastZone;
    [SerializeField] private Transform rayStartPoint;
    [SerializeField] Transform hitPoint;
    [SerializeField] FadeTransition fadeTransition;


    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            player = other.gameObject;

            StartCoroutine(RaycastForPlayer());
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            StopAllCoroutines();
        }
    }

    IEnumerator RaycastForPlayer()
    {
        while (true)
        {

            Debug.DrawRay(transform.position, hitPoint.position - transform.position);


            if (Physics.Raycast(transform.position, hitPoint.position - transform.position, out RaycastHit hitInfo, 50, layerMask))
            {

                if (hitInfo.collider.gameObject.CompareTag("Player"))
                {
                    Debug.Log("Player hit");
                    Debug.Log(player);

                    /* Get the necessary component to trigger the death stuff */
                    
                    if (player.TryGetComponent<Banisher>(out Banisher banisher))
                    {
                        Debug.Log("Found banisher");

                        fadeTransition.FadeToBlack();

                        fadeTransition.OnFadeBlackFinished.AddListener(banisher.Banish);
                    }
                }
            }

            yield return null;
        }


    }
}
