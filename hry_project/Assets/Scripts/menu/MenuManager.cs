using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject MainMenu;
    public GameObject LevelsMenu;

    void Start()
    {
        MainMenuButton();
    }

    private void Update()
    {
        if (LevelsMenu.activeSelf && Input.GetButtonUp("Cancel"))
            MainMenuButton();
    }

    public void PlayTutorialButton()
    {
        SceneManager.LoadScene("IntroCutscene", LoadSceneMode.Single);
    }
    public void PlayLevel1Button()
    {
        SceneManager.LoadScene("Level1Cutscene", LoadSceneMode.Single);
    }
    public void PlayLevel2Button()
    {
        SceneManager.LoadScene("Level2", LoadSceneMode.Single);
    }
    public void PlayLevel3Button()
    {
        SceneManager.LoadScene("Level_3", LoadSceneMode.Single);
    }
    public void PlayLastLevelButton()
    {
        switch (PlayerPrefs.GetInt("unlockedLevels"))
        {
            case 0:
                PlayTutorialButton();
                break;
            case 1:
                PlayLevel1Button();
                break;
            case 2:
                PlayLevel2Button();
                break;
            case 3:
                PlayLevel3Button();
                break;
            default:
                PlayTutorialButton();
                break;
        }
    }
    public void LevelsMenuButton()
    {
        MainMenu.SetActive(false);
        LevelsMenu.SetActive(true);
    }

    public void MainMenuButton()
    {
        MainMenu.SetActive(true);
        LevelsMenu.SetActive(false);
    }

    public void QuitButton()
    {
        Application.Quit();
    }
}
