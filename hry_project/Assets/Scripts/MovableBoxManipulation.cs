using System;
using UnityEngine;
using UnityEngine.Events;

public class MovableBoxManipulation : MonoBehaviour
{
    [SerializeField] private LayerMask playerLayer;
    private Rigidbody2D body;
    private CircleCollider2D capsuleCollider;
    private bool isMoving;
    private bool isHolding;
    private bool isPlayerNearby;
    //private PlayerMovement playerMovementScript;
    [SerializeField] private float boxSpeed;
    public PlayerData playerData;
    const int bigMass = 100000000;

    private void Awake() {
        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;
        capsuleCollider = GetComponent<CircleCollider2D>();
        body.mass = bigMass;
        boxSpeed = 1;
        isMoving = false;
        isHolding = false;
        isPlayerNearby = false;
        //playerMovementScript = GameObject.FindAnyObjectByType<PlayerMovement>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            isPlayerNearby = true;
        }
            
        //Debug.Log("entering colider");
        /*if (collision.tag == "Player" && Input.GetKey(KeyCode.F))
        {
            Debug.Log("holding F");
            isMoving = true;
            //playerMovementScript.rb.mass = bigMass;
            playerData.movementSpeed = boxSpeed;
        } else
        {
            isMoving = false;
            //playerMovementScript.rb.mass = playerData.originalMass;
            playerData.movementSpeed = playerData.originalMovementSpeed;
        }*/
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        /*
        if (collision.tag == "Player" && Input.GetKeyDown(KeyCode.F) && !isHolding)
        {
            Debug.Log("start holding");
            isMoving = true;
            isHolding = true;
            //playerMovementScript.rb.mass = bigMass;
            playerData.movementSpeed = boxSpeed;
        }
        if (collision.tag == "Player" && Input.GetKeyDown(KeyCode.F) && isHolding)
        {
            Debug.Log("release");
            isMoving = false;
            isHolding = false;
            //playerMovementScript.rb.mass = playerData.originalMass;
            playerData.movementSpeed = playerData.originalMovementSpeed;
        }*/
    }

    private void OnTriggerExit2D(Collider2D collision)
    {

        if (collision.tag == "Player")
        {
            Debug.Log("Player is not nearby anymore");
            isPlayerNearby = false;
            isHolding = false;
            isMoving = false;
            playerData.movementSpeed = playerData.originalMovementSpeed;
        }
        /*
        if (collision.tag == "Player")
        {
            isMoving = false;
            isHolding = false;
            //playerMovementScript.rb.mass = playerData.originalMass;
            playerData.movementSpeed = playerData.originalMovementSpeed;
        }*/
    }

    private void Update() {
       // Debug.Log("touching: " + capsuleCollider.IsTouchingLayers(playerLayer));
       // Debug.Log("f: " + Input.GetKey(KeyCode.F));

        /*
         * if (capsuleCollider.IsTouchingLayers(playerLayer) && Input.GetKey(KeyCode.F))
        {
            isMoving = true;
            //playerMovementScript.rb.mass = bigMass;
            playerData.movementSpeed = boxSpeed;
        }

        if(Input.GetKeyUp(KeyCode.F) || !capsuleCollider.IsTouchingLayers(playerLayer))
        {
            isMoving = false;
            //playerMovementScript.rb.mass = playerData.originalMass;
            playerData.movementSpeed = playerData.originalMovementSpeed;
        }
        */

        if(isPlayerNearby && Input.GetKeyDown(KeyCode.F) && (!isHolding))
        {
            isHolding = true;
            isMoving = true;
            playerData.movementSpeed = boxSpeed;
        } else if (isPlayerNearby && Input.GetKeyDown(KeyCode.F) && isHolding)
        {
            isHolding = false;
            isMoving = false;
            playerData.movementSpeed = playerData.originalMovementSpeed;
        }

        if (isMoving)
        {
            body.velocity = new Vector2(Input.GetAxis("Horizontal") * boxSpeed, body.velocity.y);
        }

    }

}
