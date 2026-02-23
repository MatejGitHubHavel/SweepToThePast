using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PickableItemData", menuName = "Pickable Item Data")]
public class PickableItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public int ammount;
    public string description;
}
