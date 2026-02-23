using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;

public class CombinationManager : MonoBehaviour
{
    public SingleScriptManager[] objectsWithSingleScriptManager;
    public GameObject[] ladders;
    public float[] ladderTargetDistance;
    public GameObject[] laddersInPast;
    // combinations in form: 1000 1001 1110
    public string[] combinations;

    private bool[] isLadderSlidingOut;
    private bool[] isLadderReturning;

    private Vector3[] initialPositions;
    private Vector3[] targetPositions;

    private int[] currentCombination;

    private void Awake()
    {
        Initialize();
        currentCombination = new int[] {0, 0, 0, 0};
    }

    private void Initialize()
    {
        initialPositions = new Vector3[ladders.Length];
        targetPositions = new Vector3[ladders.Length];
        isLadderSlidingOut = new bool[ladders.Length];
        isLadderReturning = new bool[ladders.Length];
        for (int ladderId = 0; ladderId < ladders.Length; ladderId++)
        {
            initialPositions[ladderId] = ladders[ladderId].transform.position;
            targetPositions[ladderId] = ladders[ladderId].transform.position;
            targetPositions[ladderId].y += ladderTargetDistance[ladderId];
            isLadderSlidingOut[ladderId] = false;
            isLadderReturning[ladderId] = false;
            laddersInPast[ladderId].GetComponent<SpriteRenderer>().enabled = false;
        }
    }

    internal void Activate(int leverInputId)
    {
        currentCombination[leverInputId] = 1;
        var activatedScriptId = CheckCurrentCombination();
        ///Debug.Log("Activated script: " + activatedScriptId);

        EvaluateActivateScriptId(activatedScriptId);
    }

    internal void Deactivate(int leverInputId)
    {
        currentCombination[leverInputId] = 0;
        var activatedScriptId = CheckCurrentCombination();
        ///Debug.Log("Deactivated script: " + activatedScriptId);

        EvaluateActivateScriptId(activatedScriptId);
    }

    private int CheckCurrentCombination()
    {
        var currentCombinationStr = string.Join(string.Empty, currentCombination);
        ///Debug.Log("Current combination: " + currentCombinationStr);
        for (int i = 0; i < combinations.Length; i++)
        {
            if(currentCombinationStr == combinations[i]) { 
                return i; 
            }
        }
        return -1;
    }

    private void EvaluateActivateScriptId(int activatedScriptId)
    {
        for (int i = 0; i < objectsWithSingleScriptManager.Length; i++)
        {
            if (i == activatedScriptId) 
            {
                objectsWithSingleScriptManager[i].activateScript();

                isLadderSlidingOut[i] = true;
                isLadderReturning[i] = false;
                StartCoroutine(MoveLadder(i, true));
                laddersInPast[i].GetComponent<SpriteRenderer>().enabled = true;

            } else
            {
                objectsWithSingleScriptManager[i].deactivateScript();

                isLadderSlidingOut[i] = false;
                isLadderReturning[i] = true;
                StartCoroutine(MoveLadder(i, false));
                laddersInPast[i].GetComponent<SpriteRenderer>().enabled = false;
            }
        }
    }

    IEnumerator MoveLadder(int ladderId, bool slideOut)
    {
        GameObject ladder = ladders[ladderId];

        Vector3 currentPosition = ladder.transform.position;
        Vector3 targetPosition = slideOut ? targetPositions[ladderId] : initialPositions[ladderId];
        ///Debug.Log("Ladder " + ladderId + " current y pos: " + currentPosition.y);
        ///Debug.Log("Ladder " + ladderId + " target y pos: " + targetPosition.y);

        if (Vector3.Distance(currentPosition, targetPosition) < 0.01) yield break;

        float duration = Mathf.Abs((currentPosition.y - targetPosition.y) / 2);
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            if (slideOut && !isLadderSlidingOut[ladderId]) yield break;
            if (!slideOut && !isLadderReturning[ladderId]) yield break;

            ladder.transform.position = Vector3.Lerp(currentPosition, targetPosition, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        ///Debug.Log("Ladder movement FINISHED");

        // Ensure the ladder reaches the exact target position
        ladder.transform.position = targetPosition;
        if (slideOut) isLadderSlidingOut[ladderId] = false;
        if (!slideOut) isLadderReturning[ladderId] = false;
    }
}
