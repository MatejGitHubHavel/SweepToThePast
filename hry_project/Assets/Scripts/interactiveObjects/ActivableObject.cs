using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Xml.Linq;
using UnityEngine;

public class ActivableObject : WithSavableLoadableState
{
    [SerializeField] public MonoBehaviour activableScript;
    [SerializeField] public PickableItemData requestedItem;
    [SerializeField] public int requestedAmmount;
    [SerializeField] public GameObject errorMessage;
    [SerializeField] public float showTime;
    [SerializeField] public float fadeTime;

    private SpriteRenderer errorRenderer;
    private bool errorMsgExists;

    private bool errorMsgShown;
    private bool errorMsgQueued;

    private bool shaking;
    private bool queueShaking;

    private bool activated;
    private bool activatedAndSaved;


    private void Awake()
    {
        activableScript.enabled = false;
        activated = false;

        errorMsgExists = errorMessage != null;
        if (errorMsgExists)
        {
            errorMsgExists = errorMessage.TryGetComponent(out errorRenderer);
            if (errorMsgExists) errorRenderer.enabled = false;
        }

    }

    private void OnTriggerStay2D(Collider2D collision)
    
    {
        if (!this.enabled)
        {
            return;
        }
        if (collision.CompareTag("Player") && Input.GetKey(KeyCode.F)) //Changed from GetKey to GetKeyDown, because it was eating more items then the intended amount
        {
            Inventory inventory = collision.GetComponent<Inventory>();

            if (!activated)
            {
                if (requestedItem == null)
                {
                    activableScript.enabled = true;
                    activated = true;
                }
                else if (inventory.HasItemWithAmmount(requestedItem, requestedAmmount))
                {
                    inventory.RemoveItemAmmount(requestedItem, requestedAmmount);
                    activableScript.enabled = true;
                    activated = true;
                }
                else if (errorMsgExists)
                {
                    if (!errorMsgShown)
                    {
                        StartCoroutine(ShowError());
                    }
                    else
                    {
                        errorMsgQueued = true;
                    }
                }
            }
        }
    }

    private IEnumerator ShowError()
    {
        errorMsgShown = true;
        errorRenderer.enabled = true;

        do
        {
            float elapsed = 0;
            errorMsgQueued = false;
            errorRenderer.color = new(1, 1, 1, 1);

            if (!shaking)
            {
                shaking = true;
                StartCoroutine(Shake(errorMessage));
            }
            else
            {
                queueShaking = true;
            }


            while (elapsed < showTime + fadeTime)
            {

                elapsed += Time.deltaTime;
                if (elapsed > showTime)
                {
                    UnityEngine.Color color = errorRenderer.color;
                    color.a -= Time.deltaTime / fadeTime;
                    errorRenderer.color = color;
                }
                yield return null;
                if (errorMsgQueued) break;
            }

        } while (errorMsgQueued);

        errorRenderer.enabled = false;
        errorMsgShown = false;
    }


    private IEnumerator Shake(GameObject gameObject)
    {
        do
        {
            queueShaking = false;

            float elapsed = 0f;
            float duration = 0.2f; // Adjust the duration of the shake
            float magnitude = 0.1f; // Adjust the magnitude of the shake
            float magnitudeRotation = 0.01f; // Adjust the magnitude of the shake

            Vector3 originalPosition = gameObject.transform.position;
            Quaternion originalRotation = gameObject.transform.rotation;
            while (elapsed < duration)
            {
                float x = originalPosition.x + Mathf.Sin(elapsed * 50) * magnitude;
                float z = originalRotation.z - Mathf.Sin(elapsed * 50) * magnitudeRotation;

                gameObject.transform.SetPositionAndRotation(new Vector3(x, originalPosition.y, originalPosition.z),
                    new Quaternion(originalRotation.x, originalRotation.y, z, originalRotation.w));

                elapsed += Time.deltaTime;

                yield return null;
            }
            gameObject.transform.SetPositionAndRotation(originalPosition, originalRotation); // Reset the position after the shake

        } while (queueShaking);

        shaking = false;
    }

    protected override void SaveCurrentState()
    {
        activatedAndSaved = activated;
    }

    protected override void LoadSavedState()
    {
        if (activatedAndSaved)
        {
            activableScript.enabled = true;
            activated = true;
        }
        else
        {
            Awake();
        }
    }
}

