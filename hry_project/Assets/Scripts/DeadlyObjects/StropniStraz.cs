using UnityEngine;

public class StropniStraz : DeadlyObject
{
    public GameObject deadlyObject;
    public LayerMask groundLayer;

    [SerializeField] private Collider2D triggerCollider;
    [SerializeField] private Transform spriteTransform;
    [SerializeField] private Vector3 originalScale;
    [SerializeField] private float originalWidth;
    [SerializeField] private Vector2 localOrigin;
    [SerializeField] private Vector2 origin;

    [SerializeField] private float distance;

    [SerializeField] private Bounds worldBounds;
    [SerializeField] private Bounds localBounds;

    [SerializeField] private Vector2 hitPosition;

    [SerializeField] Vector2 texOff;

    protected override void AdditionalStart()
    {
        deadlyObject.TryGetComponent(out triggerCollider);
        deadlyObject.TryGetComponent(out spriteTransform);

        RecalculateBounds();

        originalScale = transform.localScale;
        originalWidth = localBounds.extents.x * 2;
        originalWidth = deadlyObject.GetComponent<SpriteRenderer>().sprite.bounds.size.x;
    }

    private void Update()
    {
        spriteTransform.localScale = new Vector3(distance / originalWidth * originalScale.x, transform.localScale.y, transform.localScale.z);
        spriteTransform.position = transform.position + transform.TransformDirection(Vector2.right) * distance / 2;
    }

    private void FixedUpdate()
    {
        RecalculateBounds();

        origin = transform.position;


        RaycastHit2D hit = Physics2D.Raycast(origin, transform.TransformDirection(Vector2.right), originalWidth, groundLayer);
        hitPosition = hit.point;

        Debug.DrawRay(localOrigin, transform.TransformDirection(Vector2.right), Color.red, Time.fixedDeltaTime, false);
        Debug.DrawRay(localOrigin, transform.TransformDirection(Vector2.up), Color.green, Time.fixedDeltaTime, false);

        if (hit.collider != null)
        {
            distance = Vector2.Distance(origin, hitPosition);
        }
        else
        {
            distance = originalWidth;
        }

        Debug.DrawRay(origin, transform.TransformDirection(Vector2.right) * distance, Color.green, Time.fixedDeltaTime, false);

        /**
        Debug.DrawLine(worldBounds.min, new(worldBounds.max.x, worldBounds.min.y), Color.cyan);
        Debug.DrawLine(worldBounds.min, new(worldBounds.min.x, worldBounds.max.y), Color.cyan);
        Debug.DrawLine(new(worldBounds.min.x, worldBounds.max.y), worldBounds.max, Color.cyan);
        Debug.DrawLine(new(worldBounds.max.x, worldBounds.min.y), worldBounds.max, Color.cyan);

        Debug.DrawLine(localBounds.min, new(localBounds.max.x, localBounds.min.y), Color.magenta);
        Debug.DrawLine(localBounds.min, new(localBounds.min.x, localBounds.max.y), Color.magenta);
        Debug.DrawLine(new(localBounds.min.x, localBounds.max.y), localBounds.max, Color.magenta);
        Debug.DrawLine(new(localBounds.max.x, localBounds.min.y), localBounds.max, Color.magenta);
        */
    }

    private void RecalculateBounds()
    {
        worldBounds = triggerCollider.bounds;
        // Convert the bounds to local space
        localBounds = new Bounds(
            transform.InverseTransformPoint(worldBounds.center),
            transform.InverseTransformVector(worldBounds.size)
        );
    }
}
