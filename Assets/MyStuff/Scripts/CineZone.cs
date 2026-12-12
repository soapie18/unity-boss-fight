using Cinemachine;
using UnityEngine;
using UnityEngine.Events;

public class CineZone : MonoBehaviour
{
    public CinemachineVirtualCamera cam;

    public UnityEvent OnCutsceneStart;

    private void OnTriggerEnter(Collider other)
    {
        other.TryGetComponent<Interactor>(out Interactor player);

        if (player)
        {
            cam.Priority = 1000;

            OnCutsceneStart?.Invoke();
        }
    }

    //Incase a cutscene needs to be triggered as a result of an interaction for example instead of an overlap.
    public void OnCutsceneTrigger()
    {
        cam.Priority = 1000;

        OnCutsceneStart?.Invoke();
    }
}
