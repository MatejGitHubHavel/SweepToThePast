using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OptionsMenu : MonoBehaviour
{
    public GameObject gameMenu;
    public GameObject optionsMenu;

    public GameObject musicManager;
    public GameObject soundsManager;

    public Slider musicSlider;
    public Slider soundsSlider;

    private void Start()
    {
        musicSlider.onValueChanged.AddListener(delegate { OnMusicVolumeChange(); });
        soundsSlider.onValueChanged.AddListener(delegate { OnSoundsVolumeChange(); });
    }
    public void OnMusicVolumeChange()
    {
        PlayerPrefs.SetFloat("musicVolume", musicSlider.value);
        musicManager.GetComponent<BGMusicManager>().UpdateAfterChange();
    }

    public void OnSoundsVolumeChange()
    {
        PlayerPrefs.SetFloat("soundsVolume", soundsSlider.value);
        soundsManager.GetComponent<PlayerSoundsManager>().UpdateAfterChange();
    }

    public void OnBackToGameMenu()
    {
        Debug.Log("back to game menu");
        gameMenu.SetActive(true);
        optionsMenu.SetActive(false);
    }
}

