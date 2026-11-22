
using UnityEngine;

public class GuardDetection : MonoBehaviour
{
    [SerializeField] private StealthModeManager stealthModeManager;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (stealthModeManager == null)
            return;

        if (stealthModeManager.IsFailed)
            return;

        PlayerCrouchController crouchController =
            other.GetComponentInParent<PlayerCrouchController>();

        if (crouchController == null)
            return;

        bool isHidden =
            crouchController.IsCrouching &&
            crouchController.IsInsideHidingArea;

        if (isHidden)
            return;

        stealthModeManager.PlayerCaught();
    }
}
