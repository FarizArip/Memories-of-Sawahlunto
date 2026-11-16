
using UnityEngine;

public class WaveObstacleController : MonoBehaviour
{
    private enum WaveState
    {
        Idle,
        Surface,
        Falling
    }

    [Header("Wave Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Falling Settings")]
    [SerializeField] private float fallGravity = 25f;
    [SerializeField] private float maxFallSpeed = 12f;

    [Header("Player Push")]
    [SerializeField] private float pushPlayerSpeed = 5f;

    [Header("Surface Detection")]
    [SerializeField] private LayerMask surfaceLayer;
    [SerializeField] private float surfaceCheckDistance = 0.15f;
    [SerializeField] private float edgeProbeInset = 0.05f;
    [SerializeField] private float landingCheckExtra = 0.15f;

    private Collider2D waveCollider;

    private Transform endPoint;

    private bool isMoving;

    private int moveDirection;

    private float fallVelocity;

    private WaveState currentState = WaveState.Idle;

    private readonly System.Collections.Generic.HashSet<PlayerWaveHitHandler>
    pushedPlayers = new System.Collections.Generic.HashSet<PlayerWaveHitHandler>();

    private void Awake()
    {
        waveCollider = GetComponent<Collider2D>();
    }

    private void Update()
    {
        if (!isMoving || endPoint == null || waveCollider == null)
            return;

        // Check whether wave has reached its endpoint
        if (HasReachedEndPoint())
        {
            FinishWave();
            return;
        }

        float deltaTime = Time.deltaTime;

        // Horizontal movement
        Vector3 position = transform.position;

        position.x += moveDirection * moveSpeed * deltaTime;

        transform.position = position;

        // Handle movement according to current state
        if (currentState == WaveState.Surface)
        {
            CheckSurfaceOrStartFalling();
        }
        else if (currentState == WaveState.Falling)
        {
            UpdateFalling(deltaTime);
        }

        // Check endpoint again after movement
        if (HasReachedEndPoint())
        {
            FinishWave();
        }
    }

    private void CheckSurfaceOrStartFalling()
    {
        Bounds bounds = waveCollider.bounds;

        // Probe the front part of the wave
        float probeX = transform.position.x +
            moveDirection * Mathf.Max(0f, bounds.extents.x - edgeProbeInset);

        Vector2 rayOrigin = new Vector2(
            probeX,
            bounds.max.y + surfaceCheckDistance
        );

        float rayDistance = bounds.size.y + surfaceCheckDistance * 2f;

        RaycastHit2D hit = Physics2D.Raycast(
            rayOrigin,
            Vector2.down,
            rayDistance,
            surfaceLayer
        );

        // No platform detected ahead
        if (hit.collider == null)
        {
            StartFalling();
            return;
        }

        float surfaceY = hit.fraction <= Mathf.Epsilon
            ? hit.collider.bounds.max.y
            : hit.point.y;

        float targetY = surfaceY + bounds.extents.y;

        // Platform is too far below or above
        if (Mathf.Abs(targetY - transform.position.y) > surfaceCheckDistance)
        {
            StartFalling();
            return;
        }

        // Keep wave on the platform surface
        Vector3 position = transform.position;
        position.y = targetY;
        transform.position = position;
    }

    private void StartFalling()
    {
        currentState = WaveState.Falling;
        fallVelocity = 0f;
    }

    private void UpdateFalling(float deltaTime)
    {
        // Apply gravity
        fallVelocity += fallGravity * deltaTime;

        fallVelocity = Mathf.Min(fallVelocity, maxFallSpeed);

        float fallDistance = fallVelocity * deltaTime;

        // Move downward
        transform.position += Vector3.down * fallDistance;

        Bounds bounds = waveCollider.bounds;

        // Check the front part of the wave for a lower platform
        float probeX = transform.position.x +
            moveDirection * Mathf.Max(0f, bounds.extents.x - edgeProbeInset);

        Vector2 rayOrigin = new Vector2(
            probeX,
            bounds.center.y
        );

        float rayDistance =
            bounds.extents.y + fallDistance + landingCheckExtra;

        RaycastHit2D hit = Physics2D.Raycast(
            rayOrigin,
            Vector2.down,
            rayDistance,
            surfaceLayer
        );

        if (hit.collider == null)
            return;

        float surfaceY = hit.fraction <= Mathf.Epsilon
            ? hit.collider.bounds.max.y
            : hit.point.y;

        float distanceFromBottom = bounds.min.y - surfaceY;

        // Check whether the wave is close enough to land
        if (distanceFromBottom <= fallDistance + landingCheckExtra &&
            distanceFromBottom >= -landingCheckExtra)
        {
            Vector3 position = transform.position;

            position.y = surfaceY + bounds.extents.y;

            transform.position = position;

            // Return to horizontal movement
            currentState = WaveState.Surface;
            fallVelocity = 0f;
        }
    }

    private bool HasReachedEndPoint()
    {
        if (moveDirection > 0)
            return transform.position.x >= endPoint.position.x;

        return transform.position.x <= endPoint.position.x;
    }

    private void FinishWave()
    {
        StopPushingPlayers();

        isMoving = false;
        currentState = WaveState.Idle;

        gameObject.SetActive(false);
    }

    public void Launch(Transform spawnPoint, Transform destinationPoint)
    {
        if (spawnPoint == null || destinationPoint == null)
        {
            Debug.LogWarning("Wave spawn point or end point is missing!");
            return;
        }

        if (waveCollider == null)
            waveCollider = GetComponent<Collider2D>();

        if (waveCollider == null)
        {
            Debug.LogWarning("Wave Collider2D is missing!");
            return;
        }

        float horizontalDistance =
            destinationPoint.position.x - spawnPoint.position.x;

        if (Mathf.Abs(horizontalDistance) < 0.01f)
        {
            Debug.LogWarning("Wave End Point must have a different X position!");
            return;
        }

        endPoint = destinationPoint;

        // Determine horizontal direction
        moveDirection = horizontalDistance > 0f ? 1 : -1;

        // Reset wave position and movement
        transform.position = spawnPoint.position;

        fallVelocity = 0f;
        currentState = WaveState.Surface;

        // Activate wave
        gameObject.SetActive(true);

        isMoving = true;
    }

    private void OnDisable()
    {
        StopPushingPlayers();
        isMoving = false;
        currentState = WaveState.Idle;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("[Wave] Trigger detected: " + other.name);

        if (!isMoving)
        {
            Debug.Log("[Wave] Wave is not moving!");
            return;
        }

        PlayerWaveHitHandler player =
            other.GetComponentInParent<PlayerWaveHitHandler>();

        if (player == null)
        {
            Debug.Log("[Wave] PlayerWaveHitHandler not found!");
            return;
        }

        Debug.Log("[Wave] Player detected! Starting push.");

        pushedPlayers.Add(player);

        player.BeginPush(
            this,
            moveDirection,
            pushPlayerSpeed
        );
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerWaveHitHandler player =
            other.GetComponentInParent<PlayerWaveHitHandler>();

        if (player == null)
            return;

        if (pushedPlayers.Remove(player))
        {
            player.EndPush(this);
        }
    }

    private void StopPushingPlayers()
    {
        foreach (PlayerWaveHitHandler player in pushedPlayers)
        {
            if (player != null)
                player.EndPush(this);
        }

        pushedPlayers.Clear();
    }
}
