
using UnityEngine;

public class EndpointTrigger : MonoBehaviour
{
    [Header("Platforming Manager")]
    [SerializeField] private PlatformingManager platformingManager;

    [Header("Completion Handler")]
    [SerializeField] private GameplayCompletionHandler completionHandler;

    [Header("Trigger Settings")]
    [SerializeField] private bool triggerOnce = true;

    private bool hasTriggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerMovement>() == null)
            return;

        if (triggerOnce && hasTriggered)
            return;

        if (platformingManager == null || completionHandler == null)
        {
            Debug.LogWarning(
                "[EndpointTrigger] Reference belum dihubungkan!",
                this
            );
            return;
        }

        hasTriggered = true;

        Debug.Log("[EndpointTrigger] Rian mencapai Endpoint!");

        if (!platformingManager.PrepareForEndpointCompletion())
        {
            hasTriggered = false;
            return;
        }

        completionHandler.CompleteGameplay();
    }
}
