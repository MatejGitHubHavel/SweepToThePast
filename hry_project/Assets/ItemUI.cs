using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

public class ItemUI : MonoBehaviour
{
    public Image itemIcon;
    public TextMeshProUGUI itemCounter;
    private int count;

    public void SetIcon(Sprite icon)
    {
        itemIcon.sprite = icon;
        count = 1;
        RectTransform rectTransform = itemIcon.GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(icon.rect.width, icon.rect.height);
    }

    public void SetCount(int newCount)
    {
        count = newCount;
        if (count > 1) itemCounter.text = count.ToString();
        else itemCounter.text = "";
    }
}
