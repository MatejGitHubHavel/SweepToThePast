using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TimeTable : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private TMP_Text bestTimeTextInfo;
    [SerializeField] private TMP_Text currentTimeTextInfo;
    void Start()
    {
        GameEvents.current.OnFinishLevelTrigger += DisplayTimes;
    }

    public void DisplayTimes()
    {
        Debug.Log("show me the times");
        int currentTime = PlayerPrefs.GetInt("currentRunTime");
        currentTimeTextInfo.SetText(currentTime.ToString() + " s");
        int bestTime = PlayerPrefs.GetInt(SceneManager.GetActiveScene().name + "_bestTime");
        if(bestTime > currentTime || bestTime == 0)
        {
            PlayerPrefs.SetInt(SceneManager.GetActiveScene().name + "_bestTime", currentTime);
            bestTimeTextInfo.SetText(currentTime.ToString() + " s");
        }
        else
        {
            bestTimeTextInfo.SetText(bestTime.ToString() + " s");
        }

    }

}
