using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrokenWall : MonoBehaviour
{
    public GameObject newWall;

    // Start is called before the first frame update
    void Start()
    {
        newWall.GetComponent<SpriteRenderer>().enabled = true;
        this.GetComponent<SpriteRenderer>().enabled = false;
        this.GetComponent<Collider2D>().enabled = false;
    }

    void Awake()
    {
        newWall.GetComponent<SpriteRenderer>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
