using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PastBox : MonoBehaviour
{
    public Transform otherBox;

    private bool isPresent;
    private bool changedPosition;

    private MovableBox movableBox;


    private void Start()
    {
        isPresent = true;
        changedPosition = false;
        movableBox = GetComponent<MovableBox>();
        GameEvents.current.OnTravelToPastTrigger += TravelToPast;
        GameEvents.current.OnTravelToPresentTrigger += TravelToPresent;
    }

    // Update is called once per frame
    void Update()
    {
        if (movableBox.playerData.isHolding)
        {
            changedPosition = true;
        }

        if (!isPresent && changedPosition)
        {
            otherBox.position = transform.position;
            otherBox.rotation = transform.rotation;
        }
    }

    public void TravelToPast()
    {
        changedPosition = false;
        isPresent = false;
    }

    public void TravelToPresent()
    {
        isPresent = true;
    }
}
