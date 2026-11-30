using Cinemachine;
using UnityEngine;

public class CineZone : MonoBehaviour
{
    public CinemachineVirtualCamera cam;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            cam.Priority = 1000;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            cam.Priority = 0;
        }
    }
}
