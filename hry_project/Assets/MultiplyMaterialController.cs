using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultiplyMaterialController : MonoBehaviour
{
    public UnityEngine.Color color;
    public bool isDisabled;

    void OnValidate()
    {
        if (isDisabled) return;
        if (GetComponent<Renderer>().sharedMaterial.name != "Multiply_material") return;

        Material material = new(GetComponent<Renderer>().sharedMaterial);

        material.SetColor("_Color", color);

        GetComponent<Renderer>().sharedMaterial = material;
    }
}
