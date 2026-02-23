using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GateManipulation : ObjectLinkedToActivator
{
    [SerializeField] public float moveSpeed;
    [SerializeField] public float accelaration;
    [SerializeField] public float moveUpHowMuch;
    private bool isMovingUp;
    private bool isMovingDown;

    private float maxY;
    [SerializeField] private float offY;
    private float minY;

    private Vector3 savedPosition;

    private void Start()
    {
        base.Start();
        maxY = transform.position.y + moveUpHowMuch;
        minY = transform.position.y;
        offY = 0;
        savedPosition = transform.position;
    }

    private void Update()
    {
        if(isMovingUp)
        {
            if(transform.position.y < maxY) 
            {
                offY += moveSpeed * Time.deltaTime * accelaration;
                transform.position = new Vector3(transform.position.x, minY + offY * offY * Mathf.Sign(offY), transform.position.z);
                if (transform.position.y >= maxY)
                {
                    transform.position = new Vector3(transform.position.x, maxY, transform.position.z); 
                }
            } 
            else
            {
                isMovingUp = false;
            }
        } 
        else if(isMovingDown)
        {
            if (transform.position.y > minY)
            {
                offY -= moveSpeed * Time.deltaTime * accelaration;
                transform.position = new Vector3(transform.position.x, minY + offY * offY * Mathf.Sign(offY), transform.position.z);
                if (transform.position.y <= minY)
                {
                    offY = 0;
                    transform.position = new Vector3(transform.position.x, minY, transform.position.z);
                }
            }
            else
            {
                isMovingDown = false;
            }
        }
    }
    public override void Activate(int par)
    {
        isMovingDown = false;
        isMovingUp = true;
    }

    public override void Deactivate(int par)
    {
        isMovingUp = false;
        isMovingDown = true;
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
