using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEvents : MonoBehaviour
{
    public static GameEvents current;

    private void Awake()
    {
        current = this;
    }

    public event Action OnTravelToPastTrigger;
    public void TravelToPastTrigger()
    {
        OnTravelToPastTrigger?.Invoke();
    }

    public event Action OnTravelToPresentTrigger;
    public void TravelToPresentTrigger()
    {
        OnTravelToPresentTrigger?.Invoke();
    }

    public event Action OnLayersChangeTrigger;
    public void LayersChangeTrigger()
    {
        OnLayersChangeTrigger?.Invoke();
    }

    public event Action OnNewCheckpointTrigger;
    public void NewCheckpointTrigger()
    {
        OnNewCheckpointTrigger?.Invoke();
    }

    public event Action OnLoadSavedChechpointTrigger;
    public void LoadSavedChechpointTrigger()
    {
        OnLoadSavedChechpointTrigger?.Invoke();
    }

    public event Action OnFinishLevelTrigger;
    public void FinishLevelTrigger()
    {
        OnFinishLevelTrigger?.Invoke();
    }
}
