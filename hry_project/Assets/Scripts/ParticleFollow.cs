using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleFollow : MonoBehaviour
{
    public Transform player;
    public Vector3 offset;
    public float yMin;

    private ParticleSystem particles;
    private ParticleSystem.ShapeModule shapeModule;

    void Start()
    {
        particles = GetComponent<ParticleSystem>();
        shapeModule = particles.shape;
    }


    void Update()
    {
        Vector3 newPos = player.position + offset;
        newPos.y = Mathf.Max(newPos.y, yMin);
        shapeModule.position = newPos;
    }
}
