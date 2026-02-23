using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PeriodicDeadlyObject : DeadlyObject
{
    [SerializeField] protected bool activated;
    public float initialOffset;
    public float activatedTime;
    public float deactivatedTime;


    protected override void AdditionalStart()
    {
        activated = false;
        InvokeRepeating(nameof(PeriodicActivation), initialOffset, deactivatedTime + activatedTime);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (triggered)
        {
            return;
        }

        if (!enabled || !activated)
        {
            return;
        }
        if (collision.CompareTag("Player"))
        {
            triggered = true;
            collision.GetComponent<Life>().OnDie();
            StartCoroutine(ResetTrigger());
        }
    }

    private void PeriodicActivation()
    {
        SetActivated(false);
        Invoke(nameof(Activate), deactivatedTime);
    }

    private void Activate()
    {
        SetActivated(true);
    }

    public void SetActivated(bool activated)
    {
        this.activated = activated;
        GetComponent<SpriteRenderer>().enabled = activated;
    }
}
