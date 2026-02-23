using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DeadlyObject : MonoBehaviour
{
    protected bool triggered;


    private void Start()
    {
        triggered = false;
        AdditionalStart();
    }

    protected abstract void AdditionalStart();

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (triggered)
        {
            return;
        }

        if (!enabled)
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

    protected void OnTriggerExit2D(Collider2D collision)
    {
        triggered = false;
    }

    protected IEnumerator ResetTrigger()
    {
        yield return new WaitForSeconds(1);
        triggered = false;
    }
}
