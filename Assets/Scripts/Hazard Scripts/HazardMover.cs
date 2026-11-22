
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Hazard))]
public class HazardMover : MonoBehaviour
{
    [Header("Movement Points")]
    [SerializeField] private Transform leftPoint;
    [SerializeField] private Transform rightPoint;

    [Header("Visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Tooltip("Centang jika sprite asli menghadap ke kiri.")]
    [SerializeField] private bool spriteFacesLeft = false;

    [Header("Patrol Settings")]
    [Min(1)]
    [SerializeField] private int patrolCyclesBeforeDespawn = 1;

    private Rigidbody2D rb;
    private Hazard hazard;

    private float moveSpeed;
    private int direction;
    private int endpointHits;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        hazard = GetComponent<Hazard>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void Initialize(Transform left, Transform right, bool moveRight)
    {
        leftPoint = left;
        rightPoint = right;

        endpointHits = 0;

        if (hazard.Data == null)
        {
            Debug.LogWarning(
                "Hazard Data belum diisi: " + gameObject.name,
                this
            );
            return;
        }

        moveSpeed = hazard.Data.moveSpeed;
        direction = moveRight ? 1 : -1;

        UpdateVisualDirection();
    }

    private void FixedUpdate()
    {
        if (leftPoint == null || rightPoint == null)
            return;

        if (moveSpeed <= 0f || direction == 0)
            return;

        Vector2 position = rb.position;
        bool shouldDespawn = false;

        position.x += direction * moveSpeed * Time.fixedDeltaTime;

        if (position.x >= rightPoint.position.x)
        {
            position.x = rightPoint.position.x;
            direction = -1;
            endpointHits++;

            UpdateVisualDirection();
        }
        else if (position.x <= leftPoint.position.x)
        {
            position.x = leftPoint.position.x;
            direction = 1;
            endpointHits++;

            UpdateVisualDirection();
        }

        // Satu siklus penuh berarti menyentuh kedua ujung lintasan.
        int requiredEndpointHits =
            Mathf.Max(1, patrolCyclesBeforeDespawn) * 2;

        if (endpointHits >= requiredEndpointHits)
            shouldDespawn = true;

        rb.MovePosition(position);

        if (shouldDespawn)
            Destroy(gameObject);
    }

    private void UpdateVisualDirection()
    {
        if (spriteRenderer == null)
            return;

        spriteRenderer.flipX = spriteFacesLeft
            ? direction > 0
            : direction < 0;
    }
}
