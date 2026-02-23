using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeactivableObject : MonoBehaviour
{
    [SerializeField] MonoBehaviour activableScript;
    [SerializeField] PickableItemData requestedItem;
    [SerializeField] int requestedAmmount;


    private void Awake()
    {
        activableScript.enabled = false;
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(!this.enabled)
        {
            return;
        }
        if (collision.tag == "Player")
        {
            Debug.Log("collision with player");
            Inventory inventory = collision.GetComponent<Inventory>();
            if (inventory.HasItem(requestedItem) && inventory.HasItemWithAmmount(requestedItem, requestedAmmount))
            {
                activableScript.enabled = false;
            } else
            {   
                Debug.Log("still active");
                activableScript.enabled = true;
            }
        }
    }
}
