using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class FadeTransition : MonoBehaviour
{
    [SerializeField] private CanvasGroup fadeScreen;
    [SerializeField] private float fadeDuration = 3.0f;
    private float currentAlpha = 0.0f;

    public UnityEvent OnFadeBlackFinished;
    public UnityEvent OnFadeClearFinished;

    private void Awake()
    {
        if(fadeScreen == null)
        {
            Debug.Log("Warning: You have not set the value of Fade Screen in Fade Tranition: " + this);
        }
    }

    IEnumerator FadeScreen(float targetAlpha)
    {
        bool fadingToBlack = false;
        float fadeBackDelay = 1.0f;

        if(targetAlpha == 1.0f)
        {
            fadingToBlack = true;
        }

        else
        {
            yield return new WaitForSeconds(fadeBackDelay);
        }

        float time = 0.0f;
        currentAlpha = fadeScreen.alpha;

        while(time<fadeDuration)
        {
            time += Time.deltaTime;

            fadeScreen.alpha = Mathf.Lerp(currentAlpha, targetAlpha, time/fadeDuration);

            yield return null;
        }

        currentAlpha = targetAlpha;

        if (fadingToBlack)
        {
            OnFadeBlackFinished?.Invoke();
        }
        else
        {
            OnFadeClearFinished?.Invoke();
        }
    }

    public void FadeToBlack()
    {
        StopAllCoroutines();

        StartCoroutine(FadeScreen(1.0f));
    }

    public void FadeToClear()
    {
        StopAllCoroutines();

        StartCoroutine(FadeScreen(0.0f));
    }

}
