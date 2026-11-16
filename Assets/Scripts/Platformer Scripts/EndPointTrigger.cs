using UnityEngine;

public class EndpointTrigger : MonoBehaviour
{
    [Header("Platforming Manager")]
    [SerializeField] private PlatformingManager platformingManager;

    [Header("Trigger Settings")]
    [SerializeField] private bool triggerOnce = true;

    private bool hasTriggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Pastikan objek yang masuk adalah Player.
        if (other.GetComponentInParent<PlayerMovement>() == null)
            return;

        if (triggerOnce && hasTriggered)
            return;

        if (platformingManager == null)
        {
            Debug.LogWarning(
                "[EndpointTrigger] PlatformingManager belum dihubungkan!",
                this
            );
            return;
        }

        hasTriggered = true;

        Debug.Log("[EndpointTrigger] Rian mencapai Endpoint!");

        platformingManager.CompletePlatforming();
    }
}