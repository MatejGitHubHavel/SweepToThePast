using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CameraMovement : MonoBehaviour
{
    public Transform player;
    public float smoothSpeedX = 0.2f;
    public float smoothSpeedY = 0.5f;
    public Vector3 offset;
    public float lookDownDistance;
    public float lookAheadDistance;

    [HideInInspector] public bool isFollowing;
    [HideInInspector] public Vector3 nonFollowTarget;

    private PlayerMovement playerMovement;
    private PlayerData playerData;
    private Vector3 realOffset;
    private Vector3 currentVelocity;
    private float elapsed;
    private float preJumpY;

    private void Start()
    {
        isFollowing = true;
        playerMovement = player.GetComponentInParent<PlayerMovement>();
        playerData = playerMovement.playerData;
    }

    private void Update()
    {
        if (playerMovement.isGrounded)
        {
            preJumpY = player.position.y;
        }

        if(Input.GetAxisRaw("Vertical") < 0)
        {
            elapsed += Time.deltaTime;
            Vector3 target = offset + new Vector3(0, -lookDownDistance);
            realOffset = Vector3.Lerp(offset, target, elapsed);
        } else
        {
            elapsed = 0;
            realOffset = offset;
        }
    }

    private void LateUpdate()
    {
        SmoothFollow();
    }

    public void SmoothFollow()
    {
        Vector3 playerPosition = new(player.position.x, player.position.y, player.position.z);
        playerPosition.y = Mathf.Min(playerPosition.y, preJumpY);
        Vector3 lookAhead = new(playerData.facingRight ? lookAheadDistance : -lookAheadDistance, 0);

        Vector3 target = playerPosition + realOffset + lookAhead;
        if (!isFollowing) target = nonFollowTarget;

        Vector3 xPos = Vector3.SmoothDamp(
            new(transform.position.x, 0),
            new(target.x, 0),
            ref currentVelocity,
            smoothSpeedX
        );
        Vector3 yPos = Vector3.SmoothDamp(
            new(0, transform.position.y),
            new(0, target.y),
            ref currentVelocity,
            smoothSpeedY
        );

        transform.position = xPos + yPos + new Vector3(0, 0, realOffset.z);

    }
}
