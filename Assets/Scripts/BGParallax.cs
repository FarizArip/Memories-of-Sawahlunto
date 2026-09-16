using UnityEngine;

public class BGParallax : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float parallaxStrength = 0.2f;

    private Vector3 lastCameraPosition;

    private void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }

        lastCameraPosition = cameraTransform.position;
    }

    private void LateUpdate()
    {
        Vector3 cameraMovement =
            cameraTransform.position - lastCameraPosition;

        transform.position += new Vector3(
            cameraMovement.x * parallaxStrength,
            0f,
            0f
        );

        lastCameraPosition = cameraTransform.position;
    }
}