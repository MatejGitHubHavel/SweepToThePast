using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangePositionForTime : MonoBehaviour
{
    [SerializeField] private float pastPositionX;
    [SerializeField] private float pastPositionY;

    private Vector3 presentPosition;
    private Vector3 pastPosition;
    private Vector3 lastPastPosition;

    private Rigidbody2D body;
    private bool inPresent;
    // Start is called before the first frame update
    private void Start()
    {
        pastPosition = new Vector3 (pastPositionX, pastPositionY, 0);
        presentPosition = transform.position;
        inPresent = true;
        body = GetComponent<Rigidbody2D>();
        GameEvents.current.OnTravelToPastTrigger += BackToPast;
        GameEvents.current.OnTravelToPresentTrigger += BackToPresent;
    }

    private void Update()
    {
        if (inPresent)
        {
            presentPosition = transform.position;
        } else
        {
            pastPosition = transform.position;
        }
    }

    public void BackToPast()
    {
        Debug.Log("back to past");
        body.position = pastPosition;
        lastPastPosition = pastPosition;
        inPresent = false;
    }

    public void BackToPresent()
    {
        Debug.Log("back to present");

        float dif = Mathf.Abs(pastPosition.x - lastPastPosition.x);
        if (dif > 0.01)
        {
            Debug.Log("object was moved in past ");
            body.position = pastPosition;
        } else
        {
            body.position = presentPosition;
        }
        inPresent = true;
    }
}
