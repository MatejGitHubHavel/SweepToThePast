using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal : MonoBehaviour
{
    [SerializeField] string nextSceneName;
    public float start;
    public float totalTime;
    private void Awake()
    {
        start = Time.time;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!this.enabled)
        {
            return;
        }
        if (collision.tag == "Player")
        {
            totalTime = Time.time - start;
            PlayerPrefs.SetInt("currentRunTime", (int)totalTime);
            Debug.Log("congratulation you finished the level");
            GameEvents.current.FinishLevelTrigger();
            //SceneManager.LoadScene(nextSceneName, LoadSceneMode.Single);
        }
    }
}
