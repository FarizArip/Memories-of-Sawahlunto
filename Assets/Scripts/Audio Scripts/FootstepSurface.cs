
using UnityEngine;

public class FootstepSurfaceZone : MonoBehaviour
{
    [Header("Surface Settings")]
    [SerializeField] private FootstepAudioController.FootstepSurface surfaceType;

    private void OnTriggerEnter2D(Collider2D other)
    {
        FootstepAudioController footstep =
            other.GetComponentInParent<FootstepAudioController>();
            
        if (footstep == null)
            return;

        footstep.SetSurface(surfaceType);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        FootstepAudioController footstep =
            other.GetComponentInParent<FootstepAudioController>();

        if (footstep == null)
            return;

        footstep.SetSurface(
            FootstepAudioController.FootstepSurface.Outdoor
        );
    }
}
