using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleporter : MonoBehaviour
{
    [SerializeField] Teleporter linkedTeleporter;
    [SerializeField] float timeToActivate;
    private bool isTeleporting = false;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!this.enabled)
        {
            return;
        }
        if (collision.tag == "Player" && Input.GetKey(KeyCode.F))
        {
            if (!isTeleporting)
            {
                StartCoroutine(waiter(collision));
            }
        }
    }

    private IEnumerator waiter(Collider2D collision)
    {
        isTeleporting = true;
        yield return new WaitForSeconds(timeToActivate);
        isTeleporting = false;
        Debug.Log("Teleporting");
        collision.GetComponent<Transform>().position = linkedTeleporter.transform.position;
    }
}
