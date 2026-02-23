using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class WithSavableLoadableState : MonoBehaviour
{
    protected void Start()
    {
        GameEvents.current.OnNewCheckpointTrigger += SaveCurrentState;
        GameEvents.current.OnLoadSavedChechpointTrigger += LoadSavedState;
    }

    protected abstract void SaveCurrentState();

    protected abstract void LoadSavedState();
}
