using System.Collections;
using UnityEngine;

public class MusicDampener : MonoBehaviour
{
    public AudioSource musicSource;
    public float fadeDuration = 3f; // Duration of the fade in/out in seconds

    private bool playerInsideZone = false;
    private float initialVolume;
    private Coroutine fadeOutCoroutine;
    private Coroutine fadeInCoroutine;

    private void Start()
    {
        initialVolume = musicSource.volume;
    }


    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!enabled || !GetComponent<Collider2D>().enabled) return;
        if (!gameObject.activeSelf) return;

        if (collision.CompareTag("Player"))
        {
            // Player entered the zone
            playerInsideZone = true;

            // Stop any existing fadeIn coroutine and start a new fadeOut coroutine
            if (fadeInCoroutine != null)
                StopCoroutine(fadeInCoroutine);

            fadeOutCoroutine = StartCoroutine(FadeOutMusic());
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (!gameObject.activeSelf) return;

        if (collision.CompareTag("Player"))
        {
            // Player exited the zone
            playerInsideZone = false;

            // Stop any existing fadeOut coroutine and start a new fadeIn coroutine
            if (fadeOutCoroutine != null)
                StopCoroutine(fadeOutCoroutine);

            fadeInCoroutine = StartCoroutine(FadeInMusic());
        }
    }

    IEnumerator FadeInMusic()
    {
        float startVolume = musicSource.volume;
        musicSource.UnPause();

        // Gradually increase the volume over time
        for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
        {
            musicSource.volume = Mathf.Lerp(startVolume, initialVolume, t / fadeDuration);
            yield return null;
        }

        musicSource.volume = initialVolume;
    }

    IEnumerator FadeOutMusic()
    {
        float startVolume = musicSource.volume;

        // Gradually decrease the volume over time
        for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
        {
            musicSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
            yield return null;
        }

        musicSource.Pause();
        musicSource.volume = 0f;
    }
}
