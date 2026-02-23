using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeTravel : WithSavableLoadableState
{
    //Boolean vars
    public bool inPresent = true;
    private bool isTimeTraveling = false;
    private bool savedPresentTimeline = true;
    private bool isCollision = false;
    
    private float timeHeld = 0f;
    private float cooldownTimer = 0f;
    //Colors
    private Color initColor;
    //private Color cooldownColor = new(0.5f, 0f, 0.5f, 1f);
    private Color collisionColor = new(1f, 0f, 0f, 1f);
    private Color sphereInitColor;
    //private Color sphereCooldownColor = new(1f, 0f, 0f, 1f);
    //Time management
    private readonly float maxHoldTime = 3f;
    private readonly float cooldownTime = 0.5f; // test, org 5
    private readonly float sphereGrowthRate = 1f;

    private readonly float sphereEffectDuration = 0.25f;


    public GameObject sphere;
    public PlayerData playerData;
    public SpriteRenderer sprite;
    public SpriteRenderer sphereSprite;
    public LevelTimeTravel levelTT;
    public PlayerMovement player;
    public Collider2D[] triggers;
    public Rigidbody2D rb;
    public CapsuleCollider2D TimeTravelChecker;

    private void Start()
    {
        base.Start();
        
        rb = player.rb;
        // Make sure the sphere and cooldown indicator are assigned in the Unity Editor
        if (sphere == null)
        {
            Debug.LogError("Main Sphere is not assigned in the Unity Editor!");
            return;
        }
        initColor = sprite.color;
        sphereInitColor = sphereSprite.color;
        GameObject level3Obj = GameObject.Find("Level_3");

        // If an object named "Level_3" exists, set inPresent to false
        if (level3Obj != null)
        {
            inPresent = false;
        }

        // Hide the main sphere and indicators at the start
        HideSphere();
        
    }

    private void Update()
    {
        triggers = levelTT.triggers;
        float tmp;
        if (cooldownTimer > 0f)//Changing of character color for cooldown indication
        {
            cooldownTimer -= Time.deltaTime;
            //sprite.color = cooldownColor; //Cooldown is so low that the indication is unneccesary
        }
        else
        {
            sprite.color = initColor;
        }

        //Disregard holdtime
        /*if (timeHeld >= maxHoldTime)//Changing of sphere color for holdtime indicator
        {
            sphereSprite.color = sphereCooldownColor;
        }
        else
        {
            sphereSprite.color = sphereInitColor;
        }*/


        if (isTimeTraveling)
        {
            //Debug.Log("TimeTraveling");
            timeHeld += Time.deltaTime;

            // Adjust the sphere scale based on the time held
            float sphereScale = Mathf.Clamp(timeHeld * sphereGrowthRate, 0f, maxHoldTime);


            //if (playerData.facingRight)
            sphere.transform.localScale = Vector3.one * (0.6f * sphereScale);
            //else
            //    sphere.transform.localScale = new Vector3((float)(-0.6 * sphereScale), (float)(0.6 * sphereScale), (float)(0.6 * sphereScale));

            //Show inside of sphere

            //Collision check for time travel
            isCollision = CheckCollision();

            if (isCollision)//Changing of character color for collision in teleport indication
            {
                ///Debug.Log("is touching trigger");
                //sprite.color = collisionColor;
                sphereSprite.color = collisionColor;
            }
            else
            {
                //sprite.color = initColor;
                sphereSprite.color = sphereInitColor;
            }

            if (Input.GetButtonUp("Timetravel"))
            {
                tmp = cooldownTimer;

                isTimeTraveling = false;
                playerData.movementSpeed = playerData.originalMovementSpeed;
                playerData.jumpSpeed = playerData.originalJumpSpeed;

                // Check if the time held is less than the maximum hold time (NOW only check for collision regardelss of time)
                //if (timeHeld < maxHoldTime && !isCollision) 
                if (!isCollision)
                {
                    if (cooldownTimer <= 0f)
                    {
                        //ExpandSphereInstant(); // Expand the original sphere
                        StartCoroutine(TimeTravelEffect(sphereEffectDuration));
                    }
                    else
                    {
                        Debug.Log("Cooldown is active. Cannot time travel.");
                        cooldownTimer = tmp;
                        HideSphere();
                    }
                } else
                {
                    StartCoroutine(TimeTravelCancelEffect(sphereEffectDuration / 2));
                }
                // Reset the time held and hide the spheres
                timeHeld = 0f;
            }
        }
        else
        {
            if (Input.GetButtonDown("Timetravel") && cooldownTimer <= 0)
            {
                isTimeTraveling = true;
                playerData.movementSpeed = 1f;
                playerData.jumpSpeed = 0f;

                ShowSphere();
            }
        }
    }

    // Show the main sphere
    private void ShowSphere()
    {
        sphere.SetActive(true);
    }

    // Hide the main sphere
    private void HideSphere()
    {
        sphere.SetActive(false);
        sphere.transform.localScale = Vector3.zero;
    }

    private IEnumerator TimeTravelEffect(float duration)
    {
        float elapsed = 0f;

        float uniformScale = 6f;
        Vector3 targetScale = Vector3.one * uniformScale;
        Vector3 originalScale = sphere.transform.localScale;

        cooldownTimer = cooldownTime;

        while (elapsed < duration)
        {
            if (isTimeTraveling) yield break;

            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            sphere.transform.localScale = Vector3.Lerp(originalScale, targetScale, t);

            yield return null;
        }

        if (inPresent)
        {
            GameEvents.current.TravelToPastTrigger();
            inPresent = false;

        }
        else
        {
            GameEvents.current.TravelToPresentTrigger();
            inPresent = true;
        }

        HideSphere();
    }

    private IEnumerator TimeTravelCancelEffect(float duration)
    {
        float elapsed = 0f;

        float uniformScale = 0f;
        Vector3 targetScale = Vector3.one * uniformScale;
        Vector3 originalScale = sphere.transform.localScale;

        while (elapsed < duration)
        {
            if (isTimeTraveling) yield break;

            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            sphere.transform.localScale = Vector3.Lerp(originalScale, targetScale, t);

            yield return null;
        }

        HideSphere();
    }


    private bool CheckCollision()
    {
        Debug.Log("Checking Collision");

        foreach (Collider2D trigger in triggers)
        {
            if (CollidersOverlap(TimeTravelChecker,trigger))
            {
                Debug.Log($"CapsuleCollider is within the trigger collider: {trigger.gameObject.name}");
                return true;  // You can return true here or continue checking other trigger colliders.
            }
        }
        return false;
       
    }

    bool CollidersOverlap(CapsuleCollider2D capsuleCol, Collider2D boxCol)
    {
        // Check if the capsule and box colliders overlap
        bool xOverlap = Mathf.Abs(capsuleCol.bounds.center.x - boxCol.bounds.center.x) < (capsuleCol.bounds.extents.x + boxCol.bounds.extents.x);
        bool yOverlap = Mathf.Abs(capsuleCol.bounds.center.y - boxCol.bounds.center.y) < (capsuleCol.bounds.extents.y + boxCol.bounds.extents.y);

        return xOverlap && yOverlap;
    }

    protected override void SaveCurrentState()
    {
        savedPresentTimeline = inPresent;
    }

    protected override void LoadSavedState()
    {
        if (savedPresentTimeline)
        {
            GameEvents.current.TravelToPresentTrigger();
            inPresent = true;
        } else
        {
            GameEvents.current.TravelToPastTrigger();
            inPresent = false;
        }
    }
}
