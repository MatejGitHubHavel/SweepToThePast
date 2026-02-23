using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickableItem : WithSavableLoadableState
{
    public PickableItemData itemData;
    public Sprite picked;
    public Sprite notPicked;
    public GameObject player;
    public bool changeSprite = false;
    private bool alreadyPicked = false;
    private bool alreadyPickedAndSaved = false;
    public bool isPotion = false;
    public PickableItemData potionItemData;
    private bool savedEnabled;

    public bool changePast = false;
    public GameObject pastObject;
    public Sprite newPastSprite;
    public Inventory inventory;

    private void Awake()
    {
        savedEnabled = enabled;
        alreadyPicked = false;
        notPicked = GetComponent<SpriteRenderer>().sprite;
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        // Debug.Log(itemData);
        if (!enabled) {
            Debug.Log("Cannot pick");
            return;
        }
        if (collision.CompareTag("Player") && Input.GetKey(KeyCode.F) && !alreadyPicked)
        {
            alreadyPicked = true;
            Debug.Log("Picking item");
            collision.GetComponent<Inventory>().AddItem(itemData, this);
            if (changeSprite) {
                GetComponent<Collider2D>().enabled = false;
                GetComponent<SpriteRenderer>().sprite = picked;
            } else {
                GetComponent<SpriteRenderer>().enabled = false;
                Debug.Log("load");
            }


            if (changePast) {
                pastObject.GetComponent<SpriteRenderer>().sprite = newPastSprite;
            }

            if (isPotion) {
                Debug.Log("Jsi neviditelný");
                becomeInvisible();
            }
        }
    }

    /*public void ResetItem()
    {
        alreadyPicked = false;
        GetComponent<SpriteRenderer>().sprite = notPicked;
        GetComponent<SpriteRenderer>().enabled = true;
    }*/

    protected override void SaveCurrentState()
    {
        savedEnabled = enabled;
        if (alreadyPicked)
        {
            alreadyPickedAndSaved = true;
        }
    }

    protected override void LoadSavedState()
    {
        enabled = savedEnabled;
        if (alreadyPicked && !alreadyPickedAndSaved)
        {
            alreadyPicked = false;
            GetComponent<SpriteRenderer>().sprite = notPicked;
            GetComponent<SpriteRenderer>().enabled = true;
        }
    }

    void becomeVisible() {
        // Debug.Log("jsem vidět");

        Color c = player.GetComponent<SpriteRenderer>().material.color;
        c.a += 0.01f;
        player.GetComponent<SpriteRenderer>().material.color = c;

        if (c.a < 1) {
            Invoke(nameof(becomeVisible), 0.1f);
        } else {
            Debug.Log("jsem vidět"); 
            // Inventory inventory = collision.GetComponent<Inventory>();
            // inventory.RemoveItemAmmount(potionItemData, 1);  
            player.GetComponent<Inventory>().RemoveItemAmmount(itemData, 1);
        }
    }

    void becomeInvisible() {
        Color c = player.GetComponent<SpriteRenderer>().material.color;
        c.a = 0.33f;
        player.GetComponent<SpriteRenderer>().material.color = c;
        Invoke(nameof(becomeVisible), 10f);
    }
}
