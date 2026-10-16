
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PhotoZoneTrigger : MonoBehaviour
{
    [Header("Photo Camera")]
    [SerializeField]
    private PhotoCameraController photoCameraController;

    private readonly HashSet<Collider2D> playerColliders =
        new HashSet<Collider2D>();

    private void Reset()
    {
        Collider2D zoneCollider = GetComponent<Collider2D>();
        zoneCollider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Mendeteksi PlayerMovement pada object ini
        // atau parent-nya.
        if (other.GetComponentInParent<PlayerMovement>() == null)
            return;

        bool wasEmpty = playerColliders.Count == 0;
        playerColliders.Add(other);

        if (wasEmpty && playerColliders.Count > 0)
        {
            if (photoCameraController != null)
            {
                photoCameraController.SetPhotoZonePresence(
                    this, true
                );
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!playerColliders.Remove(other))
            return;

        if (playerColliders.Count == 0)
        {
            if (photoCameraController != null)
            {
                photoCameraController.SetPhotoZonePresence(
                    this, false
                );
            }
        }
    }

    private void OnDisable()
    {
        if (photoCameraController != null &&
            playerColliders.Count > 0)
        {
            photoCameraController.SetPhotoZonePresence(
                this, false
            );
        }

        playerColliders.Clear();
    }
}
