using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public class InteractiveObject : MonoBehaviour { 

    public Sprite selected;

    public bool automatic_outline;
    public Material selected_mat;

    private Sprite normal;
    private Material normal_mat;
    private bool selected_material_active;

    private void Start()
    {
        selected_material_active = false;
        normal = GetComponent<SpriteRenderer>().sprite;
        normal_mat = GetComponent<SpriteRenderer>().material;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!this.enabled)
        {
            return;
        }
        if (collision.CompareTag("Player") && GetComponent<SpriteRenderer>().enabled)
        {
            if (automatic_outline)
            {
                if (!selected_material_active) normal_mat = GetComponent<SpriteRenderer>().material;
                GetComponent<SpriteRenderer>().material = selected_mat;
                selected_material_active = true;
            } else
            {
                GetComponent<SpriteRenderer>().sprite = selected;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!this.enabled)
        {
            return;
        }
        if (collision.CompareTag("Player") && GetComponent<SpriteRenderer>().enabled)
        {
            if (automatic_outline)
            {
                GetComponent<SpriteRenderer>().material = normal_mat;
                selected_material_active = false;
            }
            else
            {
                GetComponent<SpriteRenderer>().sprite = normal;
            }
        }
    }

    public void OnDisable()
    {
        if (automatic_outline)
        {
            GetComponent<SpriteRenderer>().material = normal_mat;
            selected_material_active = false;
        }
        else
        {
            GetComponent<SpriteRenderer>().sprite = normal;
        }
    }
}
