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

    private Rigidbody2D rb;
    private Hazard hazard;

    private float moveSpeed;
    private int direction;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        hazard = GetComponent<Hazard>();

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    public void Initialize(Transform left, Transform right)
    {
        leftPoint = left;
        rightPoint = right;

        if (hazard.Data == null)
            return;

        moveSpeed = hazard.Data.moveSpeed;
        direction = hazard.Data.moveRight ? 1 : -1;

        UpdateVisualDirection();
    }

    private void FixedUpdate()
    {
        if (leftPoint == null || rightPoint == null)
            return;

        Vector2 position = rb.position;

        position.x += direction * moveSpeed * Time.fixedDeltaTime;

        if (position.x >= rightPoint.position.x)
        {
            position.x = rightPoint.position.x;
            direction = -1;

            UpdateVisualDirection();
        }
        else if (position.x <= leftPoint.position.x)
        {
            position.x = leftPoint.position.x;
            direction = 1;

            UpdateVisualDirection();
        }

        rb.MovePosition(position);
    }

    private void UpdateVisualDirection()
    {
        if (spriteRenderer == null)
            return;

        // direction 1 = kanan
        // direction -1 = kiri
        spriteRenderer.flipX = direction < 0;
    }
}