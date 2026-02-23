using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Alarm : MonoBehaviour
{

    public float rotationSpeed = 45.0f; // Adjust the rotation speed as needed

    private void Start()
    {
        transform.Rotate(Vector3.forward, Random.Range(0f,360f));
    }

    void Update()
    {
        // Rotate the object around its up axis (Y-axis) by a constant amount every frame
        transform.Rotate(Vector3.forward, - rotationSpeed * Time.deltaTime);
    }
}
