using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SingleScriptManager : MonoBehaviour
{
    [SerializeField] MonoBehaviour activableScript;

    private void Awake()
    {
        activableScript.enabled = false;
    }
    public void activateScript()
    {
        activableScript.enabled = true;
    }
    public void deactivateScript()
    {
        activableScript.enabled = false;
    }
}
