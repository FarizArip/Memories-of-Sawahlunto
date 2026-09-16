using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Camera Bounds")]
    [SerializeField] private float leftLimit = -3f;
    [SerializeField] private float rightLimit = 3f;

    [Header("Camera Movement")]
    [SerializeField] private float smoothSpeed = 5f;

    private void LateUpdate()
    {
        if (player == null)
            return;

        float targetX = transform.position.x;

        // Player melewati batas kanan
        if (player.position.x > transform.position.x + rightLimit)
        {
            targetX = player.position.x - rightLimit;
        }

        // Player melewati batas kiri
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
}