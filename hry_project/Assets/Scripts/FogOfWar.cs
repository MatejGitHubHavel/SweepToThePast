using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class FogOfWar : MonoBehaviour
{
    private Renderer spriteRenderer;
    public bool isCloud = false;
    void Start()
    {
        // Get the Sprite Renderer component attached to the GameObject
        
        // Check if the Sprite Renderer component is found
        if (!TryGetComponent<Renderer>(out spriteRenderer))
        {
            Debug.LogError("Sprite Renderer component not found on this GameObject.");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            spriteRenderer.enabled = false;
        }
    }

        private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            spriteRenderer.enabled = false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (isCloud) {
                Invoke(nameof(showSprite), 1.0f);
            } else {
                showSprite();
            }
            // spriteRenderer.enabled = true;
        }
    }

    private void showSprite() {
        spriteRenderer.enabled = true;
    }
}
