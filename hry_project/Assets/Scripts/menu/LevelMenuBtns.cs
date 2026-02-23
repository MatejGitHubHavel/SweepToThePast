using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelMenuBtns : MonoBehaviour
{
    public GameObject level1Btn;
    public GameObject level2Btn;
    public GameObject level3Btn;
    void Start()
    {

        level1Btn.GetComponent<Button>().interactable = false;
        level2Btn.GetComponent<Button>().interactable = false;
        level3Btn.GetComponent<Button>().interactable = false;

        switch (PlayerPrefs.GetInt("unlockedLevels"))
        {
            case 0:
                break;
            case 1:
                level1Btn.GetComponent<Button>().interactable = true;
                break;
            case 2:
                level1Btn.GetComponent<Button>().interactable = true;
                level2Btn.GetComponent<Button>().interactable = true;
                break;
            case 3:
                level1Btn.GetComponent<Button>().interactable = true;
                level2Btn.GetComponent<Button>().interactable = true;
                level3Btn.GetComponent<Button>().interactable = true;
                break;
            default:
                break;
        }
    }

    public void UnlockAllLevels()
    {
        level1Btn.GetComponent<Button>().interactable = true;
        level2Btn.GetComponent<Button>().interactable = true;
        level3Btn.GetComponent<Button>().interactable = true;
    }

}
