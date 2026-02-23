using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class GroupController : MonoBehaviour
{
    public bool startFadedOut;
    private CanvasGroup group;
    [SerializeField] private bool fadingIn;
    [SerializeField] private bool fadingOut;


    private void Awake()
    {
        TryGetComponent(out group);
        if (startFadedOut) group.alpha = 0;
    }

    public void FadeIn(float duration)
    {
        StartCoroutine(FadeCoroutine(1f, duration));
    }

    public void FadeOut(float duration)
    {
        StartCoroutine(FadeCoroutine(0f, duration));
    }

    IEnumerator FadeCoroutine(float targetAlpha, float duration)
    {
        float elapsedTime = 0f;
        float startAlpha = group.alpha;
        bool isFadingOut = startAlpha > targetAlpha;


        if (isFadingOut)
        {
            if (fadingOut) yield break;
            Debug.Log("Group " + name + " started fading out");
            fadingOut = true;
        }
        if (!isFadingOut)
        {
            if (fadingIn) yield break;
            Debug.Log("Group " + name + " started fading in");
            fadingIn = true;
        }


        while (elapsedTime < duration)
        {
            if (isFadingOut && fadingIn)
            {
                fadingOut = false;
                yield break;
            }
            if (!isFadingOut && fadingOut)
            {
                fadingIn = false;
                yield break;
            }

            group.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / duration);

            elapsedTime += Time.deltaTime;

            yield return null;
        }

        group.alpha = targetAlpha;

        fadingIn = false;
        fadingOut = false;
        Debug.Log("Group " + name + " finished fading");
    }

}
