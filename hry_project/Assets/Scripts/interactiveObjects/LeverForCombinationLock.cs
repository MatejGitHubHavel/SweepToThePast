using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeverForCombinationLock : MonoBehaviour
{
    [SerializeField] int combinationInputId;
    private CombinationManager combinationManager;
    private bool isChangingState;
    private bool isActivated;
    private readonly int timeToActivate = 1;

    public Sprite pastTurnOn;
    public Sprite pastTurnOff;

    public Sprite presentTurnOn;
    public Sprite presentTurnOff;

    public Sprite selectedOn;
    public Sprite selectedOff;
    public GameObject presentLever;

    private void Awake()
    {
        combinationManager = GetComponentInParent<CombinationManager>();
        isChangingState = false;
        isActivated = false;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!this.enabled)
        {
            return;
        }
        if (collision.CompareTag("Player") && Input.GetKey(KeyCode.F) && !isChangingState)
        {
            isChangingState = true;
            if (isActivated)
            {
                SetDeactivate();
            }
            else
            {
                SetActivate();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (!this.enabled)
        {
            return;
        }

        if (collision.CompareTag("Player")) {
            if (isActivated) {
                GetComponent<SpriteRenderer>().sprite = selectedOn;
            } else {
                GetComponent<SpriteRenderer>().sprite = selectedOff;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if (!this.enabled)
        {
            return;
        }
        
        if (collision.CompareTag("Player")) {
            if (isActivated) {
                GetComponent<SpriteRenderer>().sprite = pastTurnOn;
            } else {
                GetComponent<SpriteRenderer>().sprite = pastTurnOff;
            }
        }
    }

    private void SetActivate()
    {
        combinationManager.Activate(combinationInputId);
        isActivated = true;
        OnActivate();
        StartCoroutine(Waiter());
    }

    private void OnActivate()
    {
        GetComponent<SpriteRenderer>().sprite = pastTurnOn;
        presentLever.GetComponent<SpriteRenderer>().sprite = presentTurnOn;
    }

    private void SetDeactivate()
    {
        combinationManager.Deactivate(combinationInputId);
        isActivated = false;
        OnDeActivate();
        StartCoroutine(Waiter());
    }

    private void OnDeActivate()
    {
        GetComponent<SpriteRenderer>().sprite = pastTurnOff;
        presentLever.GetComponent<SpriteRenderer>().sprite = presentTurnOff;
    }

    private IEnumerator Waiter()
    {
        yield return new WaitForSeconds(timeToActivate);
        isChangingState = false;
    }
}
