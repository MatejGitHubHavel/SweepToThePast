using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSoundsManager : MonoBehaviour
{
    public AudioSource playerSoundSource1;
    public AudioSource playerSoundSource2;
    public AudioSource playerSoundSource3;
    public AudioSource playerSoundSource4;
    public AudioSource playerSoundSource5;
    public AudioSource playerSoundSource6;

    private float originalVolume1;
    private float originalVolume2;
    private float originalVolume3;
    private float originalVolume4;
    private float originalVolume5;
    private float originalVolume6;

    // Start is called before the first frame update
    void Start()
    {
        if (!PlayerPrefs.HasKey("soundsVolume"))
        {
            PlayerPrefs.SetFloat("soundsVolume", 1.0f);
        }

        originalVolume1 = playerSoundSource1.volume;
        originalVolume2 = playerSoundSource2.volume;
        originalVolume3 = playerSoundSource3.volume;
        originalVolume4 = playerSoundSource4.volume;
        originalVolume5 = playerSoundSource5.volume;
        originalVolume6 = playerSoundSource6.volume;

        playerSoundSource1.volume = originalVolume1 * PlayerPrefs.GetFloat("soundsVolume");
        playerSoundSource2.volume = originalVolume2 * PlayerPrefs.GetFloat("soundsVolume");
        playerSoundSource3.volume = originalVolume3 * PlayerPrefs.GetFloat("soundsVolume");
        playerSoundSource4.volume = originalVolume4 * PlayerPrefs.GetFloat("soundsVolume");
        playerSoundSource5.volume = originalVolume5 * PlayerPrefs.GetFloat("soundsVolume");
        playerSoundSource6.volume = originalVolume6 * PlayerPrefs.GetFloat("soundsVolume");
    }

    public void UpdateAfterChange()
    {
        playerSoundSource1.volume = originalVolume1 * PlayerPrefs.GetFloat("soundsVolume");
        playerSoundSource2.volume = originalVolume2 * PlayerPrefs.GetFloat("soundsVolume");
        playerSoundSource3.volume = originalVolume3 * PlayerPrefs.GetFloat("soundsVolume");
        playerSoundSource4.volume = originalVolume4 * PlayerPrefs.GetFloat("soundsVolume");
        playerSoundSource5.volume = originalVolume5 * PlayerPrefs.GetFloat("soundsVolume");
        playerSoundSource6.volume = originalVolume6 * PlayerPrefs.GetFloat("soundsVolume");
    }
}
