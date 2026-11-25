
using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerWaveHitHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private PlayerMovement playerMovement;

    private WaveObstacleController activeWave;

    private int pushDirection;
    private float pushSpeed;

    private bool isBeingPushed;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();
    }

    public void BeginPush(
    WaveObstacleController source,
    int direction,
    float speed)
    {
        if (source == null || rb == null)
            return;

        Debug.Log("[PlayerWaveHitHandler] BeginPush called!");

        activeWave = source;

        // Play water splash SFX
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(
                AudioManager.SoundType.WaterSplash
            );
        }

        pushDirection = direction >= 0 ? 1 : -1;
        pushSpeed = speed;

        if (!isBeingPushed)
        {
            isBeingPushed = true;

            if (playerMovement != null)
                playerMovement.SetMovementEnabled(false);
        }
    }

    public void EndPush(WaveObstacleController source)
    {
        // Only the active wave can stop the push
        if (activeWave != source)
            return;

        StopPush();
    }

    private void FixedUpdate()
    {
        if (!isBeingPushed || rb == null)
            return;

        Vector2 velocity = rb.linearVelocity;

        velocity.x = pushDirection * pushSpeed;

        rb.linearVelocity = velocity;
    }

    private void StopPush()
    {
        if (!isBeingPushed)
            return;

        isBeingPushed = false;
        activeWave = null;

        // Stop horizontal movement but preserve vertical velocity
        if (rb != null)
        {
            Vector2 velocity = rb.linearVelocity;

            velocity.x = 0f;

            rb.linearVelocity = velocity;
        }

        if (playerMovement != null)
            playerMovement.SetMovementEnabled(true);
    }

    private void OnDisable()
    {
        StopPush();
    }
}
