using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPath : MonoBehaviour
{
    public LineRenderer path;
    public float speed = 2.0f;
    public float pauseTime;
    public bool loop = true;
    public float offset = 0f;

    private int currentWaypoint = 0;
    private int direction = 1;
    private int lastIndex = 0;
    private float factor = 0;
    private bool active = true;

    void Start()
    {
        lastIndex = path.positionCount - 1;
        if (path == null || path.positionCount < 2)
        {
            Debug.LogError("Path or path positions not assigned properly. Please assign a LineRenderer with positions.");
            enabled = false;
            return;
        }

        InvokeRepeating("ResetPath", offset, pauseTime + CalculatePathLength() / speed);
    }

    void Update()
    {
        if (!active) return;

        Vector3 currentPos = path.GetPosition(currentWaypoint);
        Vector3 nextPos = path.GetPosition(currentWaypoint + direction);

        float speedCorrection = 1 / (Vector3.Distance(currentPos, nextPos));
        float delta = Time.deltaTime * speed * direction * speedCorrection;

        factor += delta;

        if (direction == 1) currentWaypoint = Mathf.FloorToInt(factor);
        else currentWaypoint = Mathf.CeilToInt(factor);

        // Check if the object has reached the end of the path
        if ((direction == 1 && currentWaypoint == lastIndex) || (direction == -1 && currentWaypoint == 0))
        {
            if (loop)
            {
                factor = 0;
                currentWaypoint = 0;
            }
            else
            {
                if (direction == 1)
                {
                    factor = lastIndex;
                }
                else
                {
                    factor = 0;
                    currentWaypoint = 0;
                }
                direction *= -1; // Reverse the speed
            }
            active = false;
            return;
        }

        MoveAlongPath();
    }

    void ResetPath()
    {
        active = true;
    }

    void MoveAlongPath()
    {
        // Calculate the next position on the path
        Vector3 targetPosition;
        Vector3 currentPos = path.GetPosition(currentWaypoint);
        currentPos.z = 0;
        Vector3 nextPos = path.GetPosition(currentWaypoint + direction);
        nextPos.z = 0;
        float normalizedFactor = (factor % 1);


        if (direction == 1) 
            targetPosition = Vector3.Lerp(currentPos, nextPos, normalizedFactor);
        else 
            targetPosition = Vector3.Lerp(currentPos, nextPos, 1 - normalizedFactor);

        // Move the object to the next position
        Vector3 newPos = targetPosition + path.transform.position;
        newPos.z = transform.position.z;
        transform.position = newPos;
    }

    float CalculatePathLength()
    {
        float length = 0.0f;

        for (int i = 0; i < path.positionCount - 1; i++)
        {
            length += Vector3.Distance(path.GetPosition(i), path.GetPosition(i + 1));
        }

        return length;
    }
}
