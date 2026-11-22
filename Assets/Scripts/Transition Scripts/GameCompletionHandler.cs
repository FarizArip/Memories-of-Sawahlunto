using System.Collections;
using UnityEngine;

public class GameplayCompletionHandler : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform player;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerCrouchController crouchController;

    [Header("Completion UI")]
    [SerializeField] private GameObject completePanel;
    [SerializeField] private float completeDuration = 2f;

    [Header("Teleport")]
    [SerializeField] private Transform teleportPoint;

    [Header("Camera")]
    [SerializeField] private CameraFollow cameraFollow;

    private bool isCompleting;

    public void CompleteGameplay()
    {
        if (isCompleting)
            return;

        if (player == null || playerMovement == null ||
            completePanel == null || teleportPoint == null)
        {
            Debug.LogWarning(
                "[GameplayCompletionHandler] Ada referensi yang belum dihubungkan!",
                this
            );
            return;
        }

        isCompleting = true;
        StartCoroutine(CompletionSequence());
    }

    private IEnumerator CompletionSequence()
    {
        // Kunci pergerakan Rian.
        playerMovement.SetMovementEnabled(false);

        // Tampilkan Complete Panel.
        completePanel.SetActive(true);

        yield return new WaitForSecondsRealtime(completeDuration);

        // Sembunyikan Complete Panel.
        completePanel.SetActive(false);

        // Teleport Rian ke titik tujuan.
        player.position = teleportPoint.position;

        // Reset kondisi crouch jika komponen tersedia.
        if (crouchController != null)
        {
            crouchController.ResetCrouch();
        }

        // Snap kamera ke posisi baru Rian.
        if (cameraFollow != null)
        {
            cameraFollow.SnapToPosition(player.position);
        }

        // Aktifkan kembali pergerakan Rian.
        playerMovement.SetMovementEnabled(true);

        isCompleting = false;
    }
}