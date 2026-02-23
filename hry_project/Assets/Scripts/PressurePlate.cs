using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PressurePlate : LinkedActivator
{
    public Animator gateAnimator;
    public Sprite activated;

    private bool savedEnabled;

    private void Start()
    {
        base.Start();
        savedEnabled = enabled;
    }

    private void OnTriggerStay2D(Collider2D collision) { }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!this.enabled)
        {
            return;
        }
        if ((collision.CompareTag("Player") || collision.CompareTag("MovableBox")))
        {
            SetActivate();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!this.enabled)
        {
            return;
        }
        if ((collision.CompareTag("Player") || collision.CompareTag("MovableBox")))
        {
            SetDeactivate();
        }
    }

    protected override void OnDeactivate()
    {
        Debug.Log("deactivate");
        GetComponent<SpriteRenderer>().sprite = normal;
        gateAnimator.SetBool("activated", false);
    }

    protected override void OnActivate()
    {
        Debug.Log("activate");
        GetComponent<SpriteRenderer>().sprite = activated;
        gateAnimator.SetBool("activated", true);
    }

    protected override void SaveCurrentState()
    {
        savedEnabled = enabled;
    }

    protected override void LoadSavedState()
    {
        enabled = savedEnabled;
    }
}
