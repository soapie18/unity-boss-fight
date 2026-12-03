using DG.Tweening;
using UnityEngine;

public class ToggleableLight : MonoBehaviour
{
    [SerializeField] private Light lightSource;
    [SerializeField] private float fadeTime;
    [SerializeField] private Color defaultColour = Color.red;
    [SerializeField] private Color secondaryColor = Color.green;
    [SerializeField] private float defaultIntensity = 30;

    private void OnValidate()
    {
        if (lightSource)
        {
            lightSource.intensity = defaultIntensity;

            lightSource.color = defaultColour;
        }
    }

    private bool CheckNullLightSource()
    {
        if (lightSource)
        {
            return true;
        }
        else
        {
            Debug.Log("Warning: Null reference for LightSource in ToggleableLight: " + this + " so unable to function");
            return false;
        }
    }


    public void TurnOffLight()
    {
        if(!CheckNullLightSource())
        {
            return;
        }
        lightSource.intensity = 0;
    }

    public void TurnOnLight()
    {
        if (!CheckNullLightSource())
        {
            return;
        }
        lightSource.intensity = defaultIntensity;
    }

    public void FadeOutLight()
    {
        if (!CheckNullLightSource())
        {
            return;
        }
        lightSource.DOIntensity(0.0f, fadeTime).SetEase(Ease.Linear);
    }

    public void FadeInLight()
    {
        if (!CheckNullLightSource())
        {
            return;
        }
        lightSource.DOIntensity(defaultIntensity, fadeTime).SetEase(Ease.Linear);
    }

    public void ChangeLightColour()
    {
        if (!CheckNullLightSource())
        {
            return;
        }
        lightSource.DOColor(secondaryColor, fadeTime).SetEase(Ease.Linear);
    }

    public void ChangeLightColourToDefault()
    {
        if (!CheckNullLightSource())
        {
            return;
        }
        lightSource.DOColor(defaultColour, fadeTime).SetEase(Ease.Linear);
    }
}
