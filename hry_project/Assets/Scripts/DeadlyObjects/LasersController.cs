using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LasersController : MonoBehaviour
{
    public bool turnOn;
    [SerializeField] private List<PeriodicDeadlyObject> lasers = new();

    private void Awake()
    {
        this.enabled = false;
        GetChildObjects();
        if(turnOn) SetLasersState(false);
    }

    void Start()
    {
        SetLasersState(turnOn);
    }

    void GetChildObjects()
    {
        lasers.Clear(); // Clear the list before populating it again
        GetChildObjects(transform);
    }
    void GetChildObjects(Transform parentTransform)
    {
        foreach (Transform child in parentTransform)
        {
            if (child.gameObject.TryGetComponent(out PeriodicDeadlyObject laser))
            {
                lasers.Add(laser);
            }

            // Recursively call the function for each child to get nested children
            GetChildObjects(child);
        }
    }

    public void SetLasersState(bool newState)
    {
        foreach (var laser in lasers)
        {
            laser.enabled = newState;
            laser.GetComponent<SpriteRenderer>().enabled = newState;
            if (!newState) laser.SetActivated(false);
            if(!newState) laser.CancelInvoke();
        }
    }
}
