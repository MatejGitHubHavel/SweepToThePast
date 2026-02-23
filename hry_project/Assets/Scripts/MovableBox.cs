using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class MovableBox : WithSavableLoadableState
{
    public bool isHolding;
    public float boxSpeed;
    public Vector2 holdingOffset;
    public PlayerData playerData;
    public Transform playerTransform;

    const int bigMass = 100000000;

    private Rigidbody2D body;
    private bool isPlayerNearby;
    private Collider2D collisionBox;
    private Collider2D triggerBox;

    private bool shaking;
    private bool queueShaking;

    private Vector3 savedPosition;
    private void Awake()
    {
        Collider2D[] colliders = GetComponents<Collider2D>();
        foreach (Collider2D collider in colliders)
        {
            if (collider.isTrigger)
            {
                triggerBox = collider;
            }
            else
            {
                collisionBox = collider;
            }
        }

        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;
        body.mass = bigMass;
        isHolding = false;
        isPlayerNearby = false;
        body.constraints = RigidbodyConstraints2D.FreezePositionY;
        savedPosition = transform.position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!triggerBox.enabled) return;
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player is nearby");
            isPlayerNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {

        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player is not nearby anymore");
            isPlayerNearby = false;
        }
    }

    private void Update()
    {
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.F) && (!isHolding) && (!playerData.isHolding))
        {
            isHolding = true;
            playerData.isHolding = true;
            collisionBox.enabled = false;
            triggerBox.enabled = false;
            body.bodyType = RigidbodyType2D.Static;
            playerData.movementSpeed = boxSpeed;
            playerData.jumpSpeed = 0;
            GetComponent<SpriteRenderer>().sortingOrder += 10;
        }
        else if (Input.GetKeyDown(KeyCode.F) && isHolding || (Input.GetKeyDown(KeyCode.T) && isHolding))
        {
            collisionBox.enabled = true;

            Collider2D[] colliders = new Collider2D[5]; // Adjust the array size based on your needs
            ContactFilter2D contactFilter = new()
            {
                useTriggers = false
            };
            int colliderCount = collisionBox.OverlapCollider(contactFilter, colliders);

            ///string text = string.Join("\n", colliders.ToSeparatedString(" "));
            ///Debug.Log("Number of colliding objects: " + colliderCount + "; " + text);
            

            foreach (Collider2D collider in colliders)
            {
                if (collider != null && collider.CompareTag("Player")) colliderCount--;
            }

            if (colliderCount == 0)
            {
                isHolding = false;
                playerData.isHolding = false;
                triggerBox.enabled = true;
                collisionBox.enabled = true;
                body.bodyType = RigidbodyType2D.Dynamic;
                playerData.movementSpeed = playerData.originalMovementSpeed;
                playerData.jumpSpeed = playerData.originalJumpSpeed;
                GetComponent<SpriteRenderer>().sortingOrder -= 10;
            } else
            {
                if (!shaking)
                {
                    shaking = true;
                    StartCoroutine(Shake());
                } else
                {
                    queueShaking = true;
                }
                collisionBox.enabled = false;
            }
        }

        if (isHolding)
        {
            transform.position = playerTransform.position + new Vector3((1.5f + holdingOffset.x) * (1 - 2 * (!playerData.facingRight ? 1 : 0)), holdingOffset.y);
        }

        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();

        if (boxCollider != null && boxCollider.enabled)
        {
            body.constraints &= ~RigidbodyConstraints2D.FreezePositionY;
        }
        else
        {
            body.constraints = RigidbodyConstraints2D.FreezePositionY;
        }

    }

    private IEnumerator Shake()
    {
        float duration = 0.2f; // Adjust the duration of the shake
        float magnitude = 0.1f; // Adjust the magnitude of the shake
        float magnitudeRotation = 0.01f; // Adjust the magnitude of the shake

        Vector3 originalPosition = transform.position;
        Quaternion originalRotation = transform.rotation;

        do
        {
            float elapsed = 0f;
            queueShaking = false;
            while (elapsed < duration)
            {
                float x = originalPosition.x + Mathf.Sin(elapsed * 50) * magnitude;
                float z = originalRotation.z - Mathf.Sin(elapsed * 50) * magnitudeRotation;

                transform.SetPositionAndRotation(new Vector3(x, originalPosition.y, originalPosition.z), 
                    new Quaternion(originalRotation.x, originalRotation.y, z, originalRotation.w));

                elapsed += Time.deltaTime;

                yield return null;
            }
            transform.SetPositionAndRotation(originalPosition, originalRotation); // Reset the position after the shake
        } while (queueShaking);

        shaking = false;
    }

    protected override void SaveCurrentState()
    {
        savedPosition = transform.position;
    }

    protected override void LoadSavedState()
    {
        transform.position = savedPosition;
    }
}
