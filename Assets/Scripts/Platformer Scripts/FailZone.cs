
using UnityEngine;

public class PlatformingFailZone : MonoBehaviour
{
    [Header("Platforming Manager")]
    [SerializeField] private PlatformingManager platformingManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Pastikan yang menyentuh adalah Player.
        if (other.GetComponentInParent<PlayerMovement>() == null)
            return;

        if (platformingManager == null)
        {
            Debug.LogWarning(
                "[PlatformingFailZone] PlatformingManager belum dihubungkan!",
                this
            );
            return;
        }

        // Beritahu Manager bahwa Player mengalami kegagalan.
        platformingManager.HandlePlatformingFailure();

        Debug.Log("[PlatformingFailZone] Rian menyentuh FailZone!");
    }
}
