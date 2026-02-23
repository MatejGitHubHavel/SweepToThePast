using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiscoPhaseControl : MonoBehaviour
{
    public float phaseOffset;

    private void Awake()
    {
        AddPhaseOffset();
    }


    void AddPhaseOffset()
    {
        AddPhaseOffset(transform);
    }
    void AddPhaseOffset(Transform parentTransform)
    {
        foreach (Transform child in parentTransform)
        {
            if (child.gameObject.TryGetComponent(out DiscoBeam beam))
            {
                beam.initialOffset += phaseOffset;
            }

            AddPhaseOffset(child);
        }
    }
}
