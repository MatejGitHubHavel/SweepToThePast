using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGMusicManager : MonoBehaviour
{
    public AudioSource bgMusicSource;
    // Update is called once per frame
    void Start()
    {
        if (!PlayerPrefs.HasKey("musicVolume"))
        {
            PlayerPrefs.SetFloat("musicVolume", 0.3f);
        }

        if(bgMusicSource != null)
        {
            bgMusicSource.volume = PlayerPrefs.GetFloat("musicVolume");
        }
    }

    public void UpdateAfterChange()
    {
        if(bgMusicSource != null)
        {
            bgMusicSource.volume = PlayerPrefs.GetFloat("musicVolume");
        }
    }
}
