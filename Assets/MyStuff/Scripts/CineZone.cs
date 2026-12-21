using Cinemachine;
using UnityEngine;
using UnityEngine.Events;

public class CineZone : MonoBehaviour
{
    public CinemachineVirtualCamera cam;

    public UnityEvent OnCutsceneStart;

    private bool doneOnce = false;

    private void OnTriggerEnter(Collider other)
    {
        if(!doneOnce)
        {
            other.TryGetComponent<Interactor>(out Interactor player);

            if (player)
            {
                cam.Priority = 1000;

                OnCutsceneStart?.Invoke();

                doneOnce = true;
            }
        }
    }

    //Incase a cutscene needs to be triggered as a result of an interaction for example instead of an overlap.
    public void OnCutsceneTrigger()
    {
        cam.Priority = 1000;

        OnCutsceneStart?.Invoke();
    }

    public void ResetCamPriority()
    {
        cam.Priority = -1;
    }
}
