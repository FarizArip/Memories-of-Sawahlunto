using UnityEngine;

public class CloudMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 0.5f;
    [SerializeField] private float resetDistance = 15f;

    private Transform cameraTransform;

    private void Start()
    {
        cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        transform.Translate(
            Vector3.right * moveSpeed * Time.deltaTime
        );

        if (transform.position.x >
            cameraTransform.position.x + resetDistance)
        {
            transform.position = new Vector3(
                cameraTransform.position.x - resetDistance,
                transform.position.y,
                transform.position.z
            );
        }
    }
}