using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class Inventory : WithSavableLoadableState
{
    public List<PickableItemInstance> items = new();
    public List<Tuple<string, PickableItem>> sources = new();
    public HorizontalLayoutGroup inventoryUI;
    public GameObject itemImagePrefab;
    public List<PickableItemInstance> savedItems = new();
    //public List<Tuple<string, PickableItem>> sources = new();

    private void Awake()
    {
        items.Clear();
        //sources.Clear();
    }
    public void AddItem(PickableItemData itemToAdd, PickableItem source)
    {
        //sources.Add(new Tuple<string, PickableItem>(itemToAdd.itemName ,source));
        PickableItemInstance foundItem = items.Find(item => item.itemType.itemName == itemToAdd.itemName);
        if(foundItem != null)
        {
            foundItem.ammount += itemToAdd.ammount;
            UpdateUICount(itemToAdd, foundItem.ammount);
        } else
        {
            AddItemToUI(itemToAdd);
            items.Add(new PickableItemInstance(itemToAdd));
        }

    }


    public void RemoveItem(PickableItemData itemToRemove)
    {
        items.RemoveAll(item => item.itemType.name == itemToRemove.itemName);
    }

    public void RemoveItemAmmount(PickableItemData itemToRemove, int ammount)
    {
        PickableItemInstance foundItem = items.Find(item => item.itemType.itemName == itemToRemove.itemName);
        if (foundItem != null)
        {
            foundItem.ammount = Mathf.Clamp(foundItem.ammount - ammount, 0, 100);
            UpdateUICount(itemToRemove, foundItem.ammount);
            if (foundItem.ammount == 0)
            {
                this.RemoveItem(itemToRemove);
                RemoveItemFromUI(itemToRemove);
            }
        }
    }

    public bool HasItem(PickableItemData itemToFind)
    {
        return items.Find(item => item.itemType.itemName == itemToFind.itemName) != null;
    }

    public bool HasItemWithAmmount(PickableItemData itemToFind, int ammount)
    {
        PickableItemInstance foundItem = items.Find(item => item.itemType.itemName == itemToFind.itemName);
        if( foundItem != null )
        {
            return foundItem.ammount >= ammount;
        }
        return false;
    }

    public void Reset()
    {
        /*foreach (var item in items)
        {
            if (item != null && item.ammount > 0)
            {
                foreach (var source in sources)
                {
                    if (source != null && source.Item1 == item.itemType.name)
                    {
                        source.Item2.ResetItem();
                        break;
                    }
                }
            }
        }*/

        Awake();
    }


    private void UpdateUICount(PickableItemData itemToAdd, int newCount)
    {
        if (itemToAdd.icon == null) return;
        Transform itemUI = inventoryUI.transform.Find(itemToAdd.itemName);
        itemUI.GetComponent<ItemUI>().SetCount(newCount);

    }
    private void AddItemToUI(PickableItemData itemToAdd)
    {
        if (itemToAdd.icon == null) return;
        GameObject newImage = Instantiate(itemImagePrefab, inventoryUI.transform);
        newImage.GetComponent<ItemUI>().SetIcon(itemToAdd.icon);

        float newWidth = 100 / itemToAdd.icon.rect.width;
        float newHeight = 100 / itemToAdd.icon.rect.height;
        float scaler = MathF.Min(newWidth, newHeight);
        newImage.GetComponent<ItemUI>().itemIcon.GetComponent<RectTransform>().sizeDelta = new Vector2(scaler * itemToAdd.icon.rect.width, scaler * itemToAdd.icon.rect.height);
        newImage.name = itemToAdd.itemName;

        newImage.transform.SetParent(inventoryUI.transform, false);
    }
    private void RemoveItemFromUI(PickableItemData itemToRemove)
    {
        if (itemToRemove.icon == null) return;
        GameObject itemUI = inventoryUI.transform.Find(itemToRemove.itemName).gameObject;
        Destroy(itemUI);
    }



    protected override void SaveCurrentState()
    {
        savedItems.Clear();
        foreach (var item in items)
        {
            savedItems.Add(item);
        }
    }

    protected override void LoadSavedState()
    {
        foreach (var item in items)
        {
            RemoveItemFromUI(item.itemType);
        }
        items.Clear();
        foreach (var item in savedItems)
        {
            items.Add(item);
            AddItemToUI(item.itemType);
            UpdateUICount(item.itemType, item.ammount);
        }
    }
}

[System.Serializable]
public class PickableItemInstance
{
    public PickableItemData itemType;
    public int ammount;

    public PickableItemInstance(PickableItemData itemData)
    {
        itemType = itemData;
        ammount = itemData.ammount;
    }
}
