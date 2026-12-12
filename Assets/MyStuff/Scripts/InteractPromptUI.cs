using TMPro;
using UnityEngine;

public class InteractPromptUI : MonoBehaviour
{
    private Interactor interactor;
    public GameObject promptUI;
    public TMP_Text promptText;

    private void OnEnable()
    {
        interactor = GetComponent<Interactor>();
        if (interactor != null)
        {
            interactor.OnInteractionEntered += ShowPrompt;
            interactor.OnInteractionExited += HidePrompt;
        }
    }

    private void OnDisable()
    {
        if (interactor != null)
        {
            interactor.OnInteractionEntered -= ShowPrompt;
            interactor.OnInteractionExited -= HidePrompt;
        }
    }

    private void Awake()
    {
        promptUI.SetActive(false);
    }

    private void HidePrompt(GameObject instigator, Interaction interaction)
    {
        promptUI.SetActive(false);
    }

    private void ShowPrompt(GameObject instigator, Interaction interaction)
    {
        promptText.text = interaction.promptText;
        promptUI.SetActive(true);
    }


}

