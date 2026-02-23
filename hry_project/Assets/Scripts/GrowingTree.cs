using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrowingTree : MonoBehaviour
{

    public PickableItemData Fertilizer;
    public PickableItemData Pipe;
    public PickableItemData Seed;
    public PickableItemData Soil;

    public PickableItemData MidTreeTeleporter;
    public PickableItemData BigTreeTeleporter;

    public GameObject FutureSoil;
    public GameObject DeadTree;
    public GameObject MidTree;
    public GameObject BigTree;

    public GameObject SoilObject;
    public GameObject SeedObject;
    public GameObject PipeObject;
    public GameObject FertilizerObject;

    public GameObject MidTeleporterDown;
    public GameObject BigTeleporterDown;

    public MonoBehaviour interactive;


    private int phaseOfTree = -1;


    // Start is called before the first frame update
    void Start()
    {
        GameEvents.current.OnTravelToPastTrigger += OnTravelToPastChange;
        GameEvents.current.OnTravelToPresentTrigger += OnTravelToPresentChange;

        // SoilObject.SetActivate(false);
        SoilObject.GetComponent<SpriteRenderer>().enabled = false;
        PipeObject.GetComponent<SpriteRenderer>().enabled = false;
        SeedObject.GetComponent<SpriteRenderer>().enabled = false;
        FertilizerObject.GetComponent<SpriteRenderer>().enabled = false;

        DeadTree.GetComponent<SpriteRenderer>().enabled = false;
        DeadTree.gameObject.GetComponent<Collider2D>().enabled = false;
        MidTree.GetComponent<SpriteRenderer>().enabled = false;
        MidTree.gameObject.GetComponent<BoxCollider2D>().enabled = false;
        MidTree.gameObject.GetComponent<CircleCollider2D>().enabled = false;
        BigTree.GetComponent<SpriteRenderer>().enabled = false;
        BigTree.gameObject.GetComponent<CircleCollider2D>().enabled = false;
        BigTree.gameObject.GetComponent<BoxCollider2D>().enabled = false;
        FutureSoil.GetComponent<SpriteRenderer>().enabled = false;

        BigTeleporterDown.SetActive(false);
        BigTeleporterDown.GetComponent<Teleporter>().enabled = false;

        MidTeleporterDown.SetActive(false);
        MidTeleporterDown.GetComponent<Teleporter>().enabled = false;

    }

    void Awake() {
        
    }

    void OnTravelToPastChange() {
        Debug.Log("travel to past");

        DeadTree.gameObject.GetComponent<Collider2D>().enabled = false;
        MidTree.gameObject.GetComponent<Collider2D>().enabled = false;
        BigTree.gameObject.GetComponent<Collider2D>().enabled = false;

        //Debug.Log(DeadTree.gameObject.GetComponent<Collider2D>().enabled);
    }

    void OnTravelToPresentChange()
    {
        DeadTree.gameObject.GetComponent<Collider2D>().enabled = false;
        MidTree.gameObject.GetComponent<Collider2D>().enabled = false;
        BigTree.gameObject.GetComponent<Collider2D>().enabled = false;

        switch (phaseOfTree)
        {
            case 1:
                DeadTree.gameObject.GetComponent<Collider2D>().enabled = true;
                break;
            case 2:
                MidTree.gameObject.GetComponent<Collider2D>().enabled = true;
                break;
            case 3:
                BigTree.gameObject.GetComponent<Collider2D>().enabled = true;
                break;
        }
    }


    private void OnTriggerStay2D(Collider2D collision) {
        if (collision.tag == "Player" && Input.GetKey(KeyCode.F)) {
            Debug.Log("kolize");
            Inventory inventory = collision.GetComponent<Inventory>();

            if (phaseOfTree == 2 && inventory.HasItem(Fertilizer) && inventory.HasItemWithAmmount(Fertilizer, 1)) {
                phaseOfTree = 3;
                Debug.Log("mam hnojivo");

                inventory.RemoveItemAmmount(Fertilizer, 1);
                FertilizerObject.GetComponent<SpriteRenderer>().enabled = true;
                PipeObject.GetComponent<SpriteRenderer>().enabled = false;

                BigTree.GetComponent<SpriteRenderer>().enabled = true;
                MidTree.GetComponent<SpriteRenderer>().enabled = false;
                inventory.AddItem(BigTreeTeleporter, null);
                MidTeleporterDown.SetActive(false);
                MidTeleporterDown.GetComponent<Teleporter>().enabled = false;
                BigTeleporterDown.SetActive(true);
                BigTeleporterDown.GetComponent<Teleporter>().enabled = true;
                interactive.enabled = false;


            } else if (phaseOfTree == 1 && inventory.HasItem(Pipe) && inventory.HasItemWithAmmount(Pipe, 1)) {
                phaseOfTree = 2;
                Debug.Log("mam hadici");

                inventory.RemoveItemAmmount(Pipe, 1);
                PipeObject.GetComponent<SpriteRenderer>().enabled = true;
                SeedObject.GetComponent<SpriteRenderer>().enabled = false;

                MidTree.GetComponent<SpriteRenderer>().enabled = true;
                DeadTree.GetComponent<SpriteRenderer>().enabled = false;
                DeadTree.gameObject.GetComponent<Collider2D>().enabled = false;
                MidTeleporterDown.SetActive(true);
                MidTeleporterDown.GetComponent<Teleporter>().enabled = true;
                interactive.enabled = false;

            } else if (phaseOfTree == 0 && inventory.HasItem(Seed) && inventory.HasItemWithAmmount(Seed, 1)) {
                phaseOfTree = 1;
                Debug.Log("mam seminka");

                if (inventory.HasItem(Soil) && inventory.HasItemWithAmmount(Soil, 1)) {
                    inventory.RemoveItemAmmount(Soil, 1);
                }

                inventory.RemoveItemAmmount(Seed, 1);
                SeedObject.GetComponent<SpriteRenderer>().enabled = true;
                SoilObject.GetComponent<SpriteRenderer>().enabled = false;
                
                DeadTree.GetComponent<SpriteRenderer>().enabled = true;   
                //DeadTree.gameObject.GetComponent<Collider2D>().enabled = true;  
                FutureSoil.GetComponent<SpriteRenderer>().enabled = false;
                interactive.enabled = false;

            } else if (inventory.HasItem(Soil) && inventory.HasItemWithAmmount(Soil, 1)) {
                phaseOfTree = 0;
                Debug.Log("mam hlinu");
                inventory.RemoveItemAmmount(Soil, 1);
                Debug.Log("after rem");
                FutureSoil.GetComponent<SpriteRenderer>().enabled = true;
                SoilObject.GetComponent<SpriteRenderer>().enabled = true;
                interactive.enabled = false;
            }
        }
    }
}
