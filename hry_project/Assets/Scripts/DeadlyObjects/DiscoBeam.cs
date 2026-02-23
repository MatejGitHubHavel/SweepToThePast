using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiscoBeam : PeriodicDeadlyObject
{
    public float chargeTime;
    public Sprite chargeSprite;
    public Sprite activatedSprite;
    public bool targeting;
    public float targetingSpread;
    public Transform playerTransform;
    private SpriteRenderer spriteRenderer;

    protected override void AdditionalStart()
    {
        TryGetComponent(out spriteRenderer);
        Deactivate();
    }

    private void OnEnable()
    {
        triggered = false;
        activated = false;
        InvokeRepeating(nameof(PeriodicActivation), initialOffset, deactivatedTime + activatedTime + chargeTime);
    }
    private void OnDisable()
    {
        Deactivate();
        CancelInvoke();
        StopCoroutine(nameof(ChargeWidth));
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (triggered)
        {
            return;
        }

        if (!enabled || !activated)
        {
            return;
        }

        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player killed by: " + name);
            triggered = true;
            collision.GetComponent<Life>().OnDie();
        }
    }

    private void PeriodicActivation()
    {
        if (targeting) Target(playerTransform);
        Charge();
        Invoke(nameof(Activate), chargeTime);
        Invoke(nameof(Deactivate), activatedTime + chargeTime);
    }

    private void Target(Transform target)
    {
        // Get the direction from the current position to the target position
        Vector3 direction = target.position - transform.position;

        // Calculate the angle in degrees
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Rotate the sprite towards the target
        transform.rotation = Quaternion.AngleAxis(angle + 90 + Random.Range(-targetingSpread / 2, targetingSpread / 2), Vector3.forward);
    }


    private void Deactivate()
    {
        if(spriteRenderer != null) spriteRenderer.sprite = null;
        SetActivated(false);
    }

    private void Charge()
    {
        StartCoroutine(ChargeWidth(chargeTime));
        spriteRenderer.sprite = chargeSprite;
    }

    private void Activate()
    {
        spriteRenderer.sprite = activatedSprite;
        SetActivated(true);
    }

    public new void SetActivated(bool activated)
    {
        this.activated = activated;
    }


    private IEnumerator ChargeWidth(float chargeTime)
    {
        Vector3 originalScale = transform.localScale;
        transform.localScale = new(0, transform.localScale.y, transform.localScale.z);

        float elapsed = 0f;

        while (elapsed < chargeTime)
        {
            if (!enabled) break;
            transform.localScale = new(elapsed/chargeTime * originalScale.x, transform.localScale.y, transform.localScale.z);

            elapsed += Time.deltaTime;
            yield return null;
        }


        transform.localScale = originalScale;
    }
}
