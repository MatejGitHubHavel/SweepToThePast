using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool triggered;
    private void Awake()
    {
        triggered = false;
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(triggered)
        {
            return;
        }

        if (!this.enabled)
        {
            return;
        }
        if (collision.tag == "Player")
        {
            triggered = true;
            collision.GetComponent<Life>().setCheckpoint(transform.position);
            GameEvents.current.NewCheckpointTrigger();
            StartCoroutine(ResetTrigger());
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        triggered = false;
    }

    private IEnumerator ResetTrigger()
    {
        yield return new WaitForSeconds(1);
        triggered = false;
    }
}
