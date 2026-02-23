using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMenuManager : MonoBehaviour
{
    public GameObject GameMenu;
    public GameObject OptionsMenu;
    public static bool gameIsPaused;

    void Start()
    {
        gameIsPaused = false;
        GameMenu.SetActive(false);
        OptionsMenu.SetActive(false);
        Cursor.visible = false;
    }

    private void Update()
    {
        if (Input.GetButtonUp("Cancel"))
        {
            if (!gameIsPaused)
            {
                PauseGame();
                
            } else
            {
                ContinueButton();
            }
        }
    }

    public void ContinueButton()
    {
        //GameMenu.SetActive(false);
        //Cursor.visible = false;
        //PauseGame
        InvokeRealTime(nameof(PauseGame), 0.1f);
    }

    public void OptionsButton()
    {
        GameMenu.SetActive(false);
        OptionsMenu.SetActive(true);
    }

    public void RestartButton()
    {
        Time.timeScale = 1;
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    public void MainMenuButton()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }

    public void QuitButton()
    {
        Application.Quit();
    }
    private void PauseGame()
    {
        gameIsPaused = !gameIsPaused;
        GameMenu.SetActive(gameIsPaused);
        OptionsMenu.SetActive(false);

        Cursor.visible = gameIsPaused;
        if (gameIsPaused)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1;
        }
    }

    public void InvokeRealTime(string functionName, float delay)
    {
        StartCoroutine(InvokeRealTimeHelper(functionName, delay));
    }
    private IEnumerator InvokeRealTimeHelper(string functionName, float delay)
    {
        float timeElapsed = 0f;
        while (timeElapsed < delay)
        {
            timeElapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        SendMessage(functionName);
    }
}