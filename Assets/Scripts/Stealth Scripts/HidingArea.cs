
using UnityEngine;

public class HidingArea : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerCrouchController crouchController =
            other.GetComponentInParent<PlayerCrouchController>();

        if (crouchController == null)
            return;

        crouchController.SetInsideHidingArea(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerCrouchController crouchController =
            other.GetComponentInParent<PlayerCrouchController>();

        if (crouchController == null)
            return;

        crouchController.SetInsideHidingArea(false);
    }
}
