 using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishMenuManager : MonoBehaviour
{
    public GameObject GameMenu;
    public static bool gameIsPaused;
    [SerializeField] public string nameOfNextScene;    

    void Start()
    {
        gameIsPaused = false;
        GameMenu.SetActive(false);
        Cursor.visible = false;

        GameEvents.current.OnFinishLevelTrigger += OnFinishLevelMenuOpen;
    }

    private void OnFinishLevelMenuOpen()
    {
        GameMenu.SetActive(true);
        Cursor.visible = true;
        Time.timeScale = 0f;
        GetComponentInChildren<TimeTable>().DisplayTimes();

        int currentlyUnlockedLevels = PlayerPrefs.GetInt("unlockedLevels");
        if (SceneManager.GetActiveScene().name.Contains(currentlyUnlockedLevels.ToString()))
        {
            PlayerPrefs.SetInt("unlockedLevels", Mathf.Min(currentlyUnlockedLevels + 1, 3));
        }
    }

    public void NextLevelButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nameOfNextScene);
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