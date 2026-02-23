using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class CutsceneManager : MonoBehaviour
{
    [SerializeField] VideoPlayer[] players;
    [SerializeField] string nextScene;

    [SerializeField] float skipWindowLength;
    [SerializeField] float skipHoldTime;
    [SerializeField] Image skipProgressBar;
    [SerializeField] Image skipText;
    [SerializeField] GroupController skipGroup;
    [SerializeField] float showSkipOffset;
    [SerializeField] Color skipInactiveColor;
    [SerializeField] Color skipActiveColor;
    private readonly float fadeInDuration = 2;
    private readonly float fadeOutDuration = 2;

    [SerializeField] GroupController proceedGroup;
    [SerializeField] float showProceedOffset;

    [SerializeField] private bool holding;
    [SerializeField] private float skipHoldElapsed;

    [SerializeField] private int currentPlayerIdx;
    [SerializeField] private bool finishedPlaying;

    private void Start()
    {
        Debug.Log("Timescale: " + Time.timeScale);
        currentPlayerIdx = 0;

        StartNextPlayer();
        Invoke(nameof(StartFadeIn), showSkipOffset);
    }

    private void Update()
    {
        Debug.Log("Update");
        if (Input.GetKey(KeyCode.Space))
        {
            if (Time.timeSinceLevelLoad < skipWindowLength) holding = true;
            if (holding)
            {
                skipGroup.FadeIn(0.3f);
                skipHoldElapsed += Time.deltaTime;
                skipProgressBar.fillAmount = skipHoldElapsed / skipHoldTime;
                skipText.color = skipActiveColor;

                if (skipHoldElapsed >= skipHoldTime)
                {
                    LoadNextScene();
                }
            }
        }
        else
        {
            skipText.color = skipInactiveColor;
            skipProgressBar.fillAmount = 0;
            holding = false;
            skipHoldElapsed = 0;
        }

        if (Time.timeSinceLevelLoad > skipWindowLength - fadeOutDuration && Time.timeSinceLevelLoad > 0 && !holding)
            skipGroup.FadeOut(fadeOutDuration);


        if (finishedPlaying && Input.anyKeyDown)
        {
            proceedGroup.FadeOut(0.3f);
            currentPlayerIdx++;
            StartNextPlayer();
        }
    }

    private void StartNextPlayer()
    {
        if (currentPlayerIdx < players.Length)
        {
            StartVideo(players[currentPlayerIdx]);
        }
        else
        {
            LoadNextScene();
        }
    }

    private void StartVideo(VideoPlayer player)
    {
        if (player != null)
        {
            finishedPlaying = false;
            player.Play();
            player.loopPointReached += OnVideoFinished;
        }
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        ///Debug.Log("Video " + currentPlayerIdx + " finished playing");
        finishedPlaying = true;
        Invoke(nameof(ShowProceedText), showProceedOffset);
    }

    private void ShowProceedText()
    {
        proceedGroup.FadeIn(fadeInDuration);
    }

    private void LoadNextScene()
    {
        SceneManager.LoadScene(nextScene, LoadSceneMode.Single);
    }

    public void StartFadeIn()
    {
        skipGroup.FadeIn(fadeInDuration);
    }
}
