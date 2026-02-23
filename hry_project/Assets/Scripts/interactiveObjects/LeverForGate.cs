using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeverForGate : LinkedActivator
{
    public Animator gateAnimator;
    public Sprite activated;
    public InteractiveObject interactiveObject;

    private bool alreadyActivated;
    private bool savedIsActivated;
    private bool savedAlreadyActivated;
    private Sprite notActivated;

    private void Awake()
    {
        base.Awake();
        savedIsActivated = isActivated;
        alreadyActivated = false;
        savedAlreadyActivated = false;
        notActivated = GetComponent<SpriteRenderer>().sprite;

    }
    protected override void OnDeactivate()
    {
        Debug.Log("deactivate");
        alreadyActivated = false;
        gateAnimator.SetBool("activated", false);
        GetComponent<SpriteRenderer>().sprite = notActivated;
    }

    protected override void OnActivate()
    {
        Debug.Log("activate");
        alreadyActivated = true;
        if (stayActivated) interactiveObject.enabled = false;

        if(activated != null) GetComponent<SpriteRenderer>().sprite = activated;
        gateAnimator.SetBool("activated", true);
        
    }

    protected override void SaveCurrentState()
    {
        savedAlreadyActivated = alreadyActivated;
        savedIsActivated = isActivated;
    }

    protected override void LoadSavedState()
    {
        alreadyActivated = savedAlreadyActivated;
        isActivated = savedIsActivated;

        if (savedAlreadyActivated)
        {
            OnActivate();
        }
        else
        {
            OnDeactivate();
        }
    }
}
