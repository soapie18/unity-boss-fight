using UnityEngine;

public class Sticky : MonoBehaviour
{
    //Simple script only designed for player to move with platforms, since my game has no need for any other objects to be moveable in this sense. 

    public Collider platform;
    private CharacterController player;
    private Vector3 platformLastPos;

    private void Awake()
    {
        if(platform == null)
        {
            platform = GetComponent<Collider>();
        }
        platformLastPos = platform.transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collider: " + other + " entered trigger");

        if (player == null)
        {
            if (other.CompareTag("Player"))
            {
                Debug.Log("Set value of player");
                player = other.gameObject.GetComponent<CharacterController>();

                /* Adding this component so that leaving the trigger is actually detected & fired */
                player.gameObject.AddComponent<BoxCollider>();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("Collider: " + other + " left trigger");

        if (other.CompareTag("Player"))
        {
            /* The BoxCollider I made earlier is what would have fired this event, so im just destroying it now */
            other.enabled = false;
            player = null;
        }
    }
    
    private void Update()
    {
        if (player != null)
        {
            player.enabled = false;

            /* Adding offset to player position */
            player.transform.root.position += (platform.transform.position - platformLastPos);

            player.enabled = true;
        }

        platformLastPos = platform.transform.position;
    }
}
