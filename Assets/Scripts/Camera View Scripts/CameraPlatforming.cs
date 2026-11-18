
using UnityEngine;

public class CameraPlatforming : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Horizontal Camera Bounds")]
    [SerializeField] private float leftLimit = -0.2f;
    [SerializeField] private float rightLimit = 0.2f;

    [Header("Camera Movement")]
    [SerializeField] private float smoothSpeed = 2f;

    [Header("Vertical Follow")]
    [SerializeField] private float upwardFollowThreshold = 1.5f;
    [SerializeField] private float downwardFollowThreshold = 1.5f;
    [SerializeField] private float verticalSmoothSpeed = 2f;

    private void LateUpdate()
    {
        if (player == null)
            return;

        // Horizontal Follow
        float targetX = transform.position.x;

        if (player.position.x > transform.position.x + rightLimit)
        {
            targetX = player.position.x - rightLimit;
        }
        else if (player.position.x < transform.position.x + leftLimit)
        {
            targetX = player.position.x - leftLimit;
        }

        float newX = Mathf.Lerp(
            transform.position.x,
            targetX,
            smoothSpeed * Time.deltaTime
        );

       
        // Vertical Follow (Upward and Downward)
        float targetY = transform.position.y;

        // Follow Upward
        if (player.position.y > transform.position.y + upwardFollowThreshold)
        {
            targetY = player.position.y - upwardFollowThreshold;
        }
        // Follow Downward
        else if (player.position.y < transform.position.y - downwardFollowThreshold)
        {
            targetY = player.position.y + downwardFollowThreshold;
        }

        float newY = Mathf.Lerp(
            transform.position.y,
            targetY,
            verticalSmoothSpeed * Time.deltaTime
        );

        // Apply Camera Position
        transform.position = new Vector3(
            newX,
            newY,
            transform.position.z
        );
    }

    public void SnapToPosition(Vector3 position)
    {
        transform.position = new Vector3(
            position.x,
            position.y,
            transform.position.z
        );
    }
}
