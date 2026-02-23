using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;

public class LevelTimeTravel : MonoBehaviour
{
    public GameObject presentPlatforms;
    public GameObject pastPlatforms;
    public Component[] presentComponents;
    public Component[] pastComponents;
    public Renderer[] presentRenderers;
    public Renderer[] pastRenderers;
    public Collider2D[] triggers;
    //public Material timelineMaterial;

    public bool inPresent;

    void Start()
    {
        InitializeArrays();

        GameObject levelGameObject = GameObject.Find("Level_3");
        if (levelGameObject != null)
        {
            ToPast();
        }
        else
        {
            ToPresent();
        }
        GameEvents.current.OnTravelToPastTrigger += ToPast;
        GameEvents.current.OnTravelToPresentTrigger += ToPresent;
    }

    void Update()
    {
        if (inPresent)
        {
            // Code for present state
        }
        else
        {
            // Code for past state
        }
    }
    public void ToPast()
    {
        SetComponentsEnabled(presentComponents, false);
        SetComponentsEnabled(pastComponents, true);
        inPresent = false;
        SwapMaterials();
        GameEvents.current.LayersChangeTrigger();
    }


    public void ToPresent()
    {
        SetComponentsEnabled(pastComponents, false);
        SetComponentsEnabled(presentComponents, true);
        inPresent = true;
        SwapMaterials();
        GameEvents.current.LayersChangeTrigger();
    }
    private void SwapMaterials()
    {
        SetMaterials(pastRenderers, !inPresent); // Change to the material to be rendered only outside of the sphere
        SetMaterials(presentRenderers, inPresent); // Change to the material to be rendered only inside of the sphere
    }

    void InitializeArrays()
    {
        // Fill presentComponents array with components from presentPlatforms and its children
        presentComponents = GetComponentsRecursive(presentPlatforms);
        presentRenderers = GetRenderersRecursive(presentPlatforms);


        // Fill pastComponents array with components from pastPlatforms and its children
        pastComponents = GetComponentsRecursive(pastPlatforms);
        pastRenderers = GetRenderersRecursive(pastPlatforms);

        // Fill triggers array with BoxCollider2D components from presentPlatforms and pastPlatforms
        List<Collider2D> triggerComponents = new();
        triggerComponents.AddRange(GetTriggersRecursive(presentPlatforms));
        triggerComponents.AddRange(GetTriggersRecursive(pastPlatforms));
        triggers = triggerComponents.ToArray();

        InitializeMaterials(pastRenderers);
        InitializeMaterials(presentRenderers);
    }

    Collider2D[] GetTriggersRecursive(GameObject parent)
    {
        List<Collider2D> triggerComponentsList = new();

        // Include components from the GameObject itself
        Collider2D[] parentColliders = parent.GetComponents<Collider2D>();
        foreach (var collider in parentColliders)
        {
            if (parent.name == "Trigger")
            {
                triggerComponentsList.Add(collider);
            }
        }

        foreach (Transform child in parent.transform)
        {
            // Include components from the child GameObject if it's named "Trigger"
            if (child != null && child.name == "Trigger")
            {
                Collider2D[] childColliders = child.GetComponents<Collider2D>();
                triggerComponentsList.AddRange(childColliders);
            }

            // Include components from all children GameObjects recursively
            triggerComponentsList.AddRange(GetTriggersRecursive(child.gameObject));
        }

        return triggerComponentsList.ToArray();
    }

    Component[] GetComponentsRecursive(GameObject parent)
    {
        List<Component> componentsList = new();

        foreach (Transform child in parent.transform)
        {
            if (child != null && child.name != "Trigger")
            {
                // Include components from the GameObject if it's not a trigger
                componentsList.AddRange(child.GetComponents<Component>());

                // Include components from all children GameObjects recursively
                componentsList.AddRange(GetComponentsRecursive(child.gameObject));
            }
        }

        return componentsList.ToArray();
    }

    Renderer[] GetRenderersRecursive(GameObject parent)
    {
        List<Renderer> componentsList = new();

        foreach (Transform child in parent.transform)
        {
            if (child != null && child.name != "Trigger")
            {
                // Include components from the GameObject if it's not a trigger
                componentsList.AddRange(child.GetComponents<Renderer>());

                // Include components from all children GameObjects recursively
                componentsList.AddRange(GetRenderersRecursive(child.gameObject));
            }
        }

        return componentsList.ToArray();
    }


    void SetComponentsEnabled(Component[] components, bool enabled)
    {
        foreach (var component in components)
        {
            if (component != null && component is not MonoBehaviour)
            {
                if (!component.gameObject.CompareTag("Fog"))
                {
                    if (component is Behaviour behaviour)
                    {
                        behaviour.enabled = enabled;
                    }
                }
            }
        }
    }

    void InitializeMaterials(Component[] components)
    {
        for (int i = 0; i < components.Length; i++)
        {
            if (components[i].TryGetComponent<Renderer>(out var renderer))
            {
                if (!components[i].CompareTag("Timetravel_ignore"))
                {
                    //renderer.material = timelineMaterial;
                }
            }
        }
    }
    void SetMaterials(Component[] components, bool setToActive)
    {
        for (int i = 0; i < components.Length; i++)
        {
            if (components[i].TryGetComponent<SpriteRenderer>(out var renderer))
            {
                if (setToActive) 
                    renderer.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
                else
                    renderer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            }
            else if (components[i].TryGetComponent<ParticleSystemRenderer>(out var particelRenderer))
            {
                if (setToActive)
                    particelRenderer.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
                else
                    particelRenderer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            }
            else if (components[i].TryGetComponent<SpriteShapeRenderer>(out var shapeRenderer))
            {
                if (setToActive)
                    shapeRenderer.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
                else
                    shapeRenderer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            }
        }
    }
}