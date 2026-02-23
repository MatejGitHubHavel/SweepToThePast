using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class LinkedActivator : WithSavableLoadableState
{
    [SerializeField] public MonoBehaviour linkedObject;
    [SerializeField] public bool isActivated;
    public bool stayActivated;
    public ObjectLinkedToActivator objectToOperate;
    protected bool isChangingState;
    protected int timeToActivate = 1;
    protected Sprite normal;


    protected void Awake()
    {
        normal = GetComponent<SpriteRenderer>().sprite;
        objectToOperate = linkedObject.GetComponent<ObjectLinkedToActivator>();
        isChangingState = false;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!this.enabled)
        {
            return;
        }
        if (collision.CompareTag("Player") && Input.GetKey(KeyCode.F) && !isChangingState && (!stayActivated || !isActivated))
        {
            isChangingState = true;
            if (isActivated)
            {
                SetDeactivate();
            } else
            {
                SetActivate();
            }
        }
    }
    public void SetActivate()
    {
        objectToOperate.Activate(0);
        isActivated = true;
        OnActivate();
        if (this.gameObject.activeInHierarchy) StartCoroutine(Waiter());
    }

    public void SetDeactivate()
    {
        objectToOperate.Deactivate(0);
        isActivated = false;
        OnDeactivate();
        if (this.gameObject.activeInHierarchy) StartCoroutine(Waiter());
    }

    private IEnumerator Waiter()
    {
        yield return new WaitForSeconds(timeToActivate);
        isChangingState = false;
    }

    protected abstract void OnActivate();

    protected abstract void OnDeactivate();
}
