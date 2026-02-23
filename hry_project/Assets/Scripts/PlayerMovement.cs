using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public PlayerData playerData;
    public GameObject presentPlatforms;
    public GameObject pastPlatforms;
    public Animator animator;
    public bool present = true;
    public AudioSource runningSound;
    public AudioSource landingSound;

    public Rigidbody2D rb;
    public LayerMask groundLayer;
    public float rayDistance;
    public float sideRayOffset;

    public float coyoteTime;
    public float bufferedJumpTime;

    [HideInInspector] public bool isGrounded;

    [SerializeField] private bool leftHit;
    [SerializeField] private bool midHit;
    [SerializeField] private bool rightHit;

    [SerializeField] private float coyoteElapsed;
    [SerializeField] private bool bufferedJump;
    [SerializeField] private float bufferedJumpElapsed;

    private float horizontal;
    private bool jump;
    private bool wasInAir;
    private float landingSoundCooldown = 0.7f; // Cooldown time in seconds (adjust as needed)
    private float timeSinceLastLandingSound = 0f; // Time since the last sound was played

    void Start()
    {
        playerData.facingRight = true;
        wasInAir = false;
        timeSinceLastLandingSound = landingSoundCooldown;
        landingSound.Stop();
    }
 
    // Update is called once per frame
    void Update()
    {
        if(GameMenuManager.gameIsPaused) return;
        if (Time.timeSinceLevelLoad < 0.2) return;

        horizontal = Input.GetAxisRaw("Horizontal");
        isGrounded = Grounded();
        timeSinceLastLandingSound += Time.deltaTime;
        jump = Input.GetButtonDown("Jump") && !GameMenuManager.gameIsPaused;

        if (wasInAir && isGrounded && timeSinceLastLandingSound >= landingSoundCooldown)
        {
            landingSound.Play();  // Play the landing sound
            wasInAir = false;  // Reset the flag
            timeSinceLastLandingSound = 0f;  // Reset the sound timer
        }
        else if (!wasInAir && !isGrounded)
        {
            // Player just started jumping or falling
            wasInAir = true;
        }

        bufferedJumpElapsed += Time.deltaTime;
        if (!isGrounded && jump)
        {
            bufferedJump = true;
            bufferedJumpElapsed = 0;
        }

        if (isGrounded)
        {
            coyoteElapsed = 0;
            animator.SetBool("Jumping_up", false);
            animator.SetBool("Jumping_down", false);
            animator.SetFloat("Speed", Mathf.Abs(horizontal));
        } else
        {
            coyoteElapsed += Time.deltaTime;
            if (rb.velocity.y > 0)
            {
                animator.SetBool("Jumping_up", true);
                animator.SetBool("Jumping_down", false);
            }
            if (rb.velocity.y < 0) { 
                animator.SetBool("Jumping_down", true);
                animator.SetBool("Jumping_up", false);
            }
        }

        if (CanJump())
        {
            bufferedJump = false;
            rb.velocity = new Vector2(rb.velocity.x, playerData.jumpSpeed);
            animator.SetFloat("Speed", 0);
        }


        rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y - 9.8f * Time.deltaTime);
        Flip();
    }

    private void FixedUpdate()
    {
        rb.velocity = new Vector2(horizontal * playerData.movementSpeed, rb.velocity.y);
        if (Mathf.Abs(horizontal) > 0.00001f && Grounded())
        {
            runningSound.enabled = true;
        }
        else
        {
            runningSound.enabled = false;
        }
    }
    private bool CanJump()
    {
        return (jump || IsBufferedJump()) && (isGrounded || IsCoyoteJump()) && !GameMenuManager.gameIsPaused;
    }

    private bool Grounded()
    {
        CapsuleCollider2D coll = GetComponent<CapsuleCollider2D>();

        Physics2D.queriesStartInColliders = false;

        // Ground and Ceiling
        bool groundHit = Physics2D.CapsuleCast(coll.bounds.center, coll.size, coll.direction, 0, Vector2.down, rayDistance, groundLayer);

        return groundHit;

        /*float yOffset = Mathf.Sqrt(Mathf.Pow(coll.bounds.center.x - coll.bounds.min.x, 2) - Mathf.Pow(coll.bounds.center.x - coll.bounds.min.x - sideRayOffset, 2));

        Vector2 middle = new(coll.bounds.center.x, coll.bounds.min.y);
        Vector2 left = new(coll.bounds.min.x + sideRayOffset, coll.bounds.min.y + yOffset);
        Vector2 rigt = new(coll.bounds.max.x - sideRayOffset, coll.bounds.min.y + yOffset);

        RaycastHit2D hitMiddle = Physics2D.Raycast(middle, Vector2.down, rayDistance, groundLayer);
        RaycastHit2D hitLeft = Physics2D.Raycast(left, new Vector2(0.01f, -1), rayDistance, groundLayer);
        RaycastHit2D hitRight = Physics2D.Raycast(rigt, new Vector2(-0.01f, -1), rayDistance, groundLayer);

        leftHit = hitLeft.collider != null;
        midHit = hitMiddle.collider != null;
        rightHit = hitRight.collider != null;

        return leftHit || midHit || rightHit;*/
    }

    private void Flip()
    {
        if(playerData.facingRight && horizontal < 0f || !playerData.facingRight && horizontal > 0f)
        {
            playerData.facingRight = !playerData.facingRight;
            //Vector3 localScale = transform.localScale;
            //localScale.x *= -1f;
            //transform.localScale = localScale;
            GetComponent<SpriteRenderer>().flipX = !GetComponent<SpriteRenderer>().flipX;
        }
    }

    private bool IsBufferedJump()
    {
        return bufferedJump && bufferedJumpElapsed < bufferedJumpTime;
    }
    private bool IsCoyoteJump()
    {
        return coyoteElapsed < coyoteTime;
    }
}
