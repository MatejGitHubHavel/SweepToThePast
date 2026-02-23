using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrokenGlass : MonoBehaviour
{
    public Transform toShow;
    public Transform toHide;
    public Sprite brokenBox;
    public InteractiveObject interactiveObject;

    private bool isBroken = false;

    void Awake()
    {
        ///Debug.Log("Highly dangerous has been awaken");
        foreach (Transform child in toShow)
        {
            GameObject childObject = child.gameObject;
            childObject.GetComponent<SpriteRenderer>().enabled = false;
            childObject.GetComponent<Collider2D>().enabled = false;

            ///Debug.Log("Processing object: " + childObject.name);
        }
    }

    void Update() {
        if (isBroken) {
            GetComponent<SpriteRenderer>().sprite = brokenBox;
        }
    }

    void Start()
    {
        ///Debug.Log("Glass broken");
        GetComponent<SpriteRenderer>().sprite = brokenBox;
        isBroken = true;
        Debug.Log("Glass broken");
        interactiveObject.enabled = false;
        foreach (Transform child in toShow)
        {
            GameObject childObject = child.gameObject;
            childObject.GetComponent<SpriteRenderer>().enabled = true;
            if (childObject.GetComponent<Collider2D>() != null) {
                childObject.GetComponent<Collider2D>().enabled = true;
            }
        }

        foreach (Transform child in toHide)
        {
            GameObject childObject = child.gameObject;
            childObject.GetComponent<SpriteRenderer>().enabled = false;

            if (childObject.GetComponent<Collider2D>() != null) {
                childObject.GetComponent<Collider2D>().enabled = false;
            }
            
        }
    }
}
