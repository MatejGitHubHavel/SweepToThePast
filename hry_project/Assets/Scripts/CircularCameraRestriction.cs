using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircularCameraRestriction : MonoBehaviour
{
    public Transform player; // Reference to the player's transform
    public float radius = 5f; // The radius around the player

    private void Update()
    {
        if (player != null)
        {
            // Update camera position to follow the player
            //transform.position = new Vector3(player.position.x, player.position.y, transform.position.z);

            // Apply circular restriction
            ApplyCircularRestriction();
        }
    }

    private void ApplyCircularRestriction()
    {
        // Calculate the distance from the player
        float distance = Vector2.Distance(transform.position, player.position);

        // If the camera is outside the allowed radius, adjust its position
        if (distance > radius)
        {
            // Calculate the position within the circular radius
            Vector3 direction = (transform.position - player.position).normalized;
            transform.position = player.position + direction * radius;
        }
    }
}
