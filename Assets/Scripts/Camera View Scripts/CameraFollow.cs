using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Camera Bounds")]
    [SerializeField] private float leftLimit = -0.2f;
    [SerializeField] private float rightLimit = 0.2f;
    

    [Header("Camera Movement")]
    [SerializeField] private float smoothSpeed = 2f;

    private void LateUpdate()
    {
        if (player == null)
            return;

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

        transform.position = new Vector3(
            newX,
            transform.position.y,
            transform.position.z
        );
    }

    public void SnapToPosition(Vector3 targetPosition)
    {
        transform.position = new Vector3(
            targetPosition.x,
            transform.position.y,
            transform.position.z
        );
    }
}