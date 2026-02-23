using UnityEngine;

public class CircleStencilController : MonoBehaviour
{
    public Material circleStencilMaterial;
    public float circleRadius;

    void Start()
    {
        Initialize();
    }

    void Update()
    {
        Initialize();
    }

    void Initialize()
    {
        Renderer renderer = GetComponent<Renderer>();
        circleRadius = renderer.bounds.extents.x;

        if (circleStencilMaterial != null)
        {
            //circleStencilMaterial.SetFloat("_Radius", circleRadius);
            //circleStencilMaterial.SetFloat("_CenterX", transform.position.x);
            //circleStencilMaterial.SetFloat("_CenterY", transform.position.y);
        }
        else
        {
            Debug.LogError("CircleStencilMaterial is not assigned!");
        }
    }
}