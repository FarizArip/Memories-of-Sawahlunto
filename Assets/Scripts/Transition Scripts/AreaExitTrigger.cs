
using UnityEngine;

public class AreaExitTrigger : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Rigidbody2D playerRigidbody;

    [Header("Destination")]
    [SerializeField] private Transform destinationSpawnPoint;

    [Header("Camera")]
    [SerializeField] private CameraFollow cameraFollow;

    [Header("Fade Transition")]
    [SerializeField] private ScreenFader screenFader;

    private bool isTransitioning = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Pastikan yang menyentuh adalah Player.
        if (other.attachedRigidbody != playerRigidbody)
            return;

        // Mencegah transisi dipanggil berulang kali.
        if (isTransitioning)
            return;

        // Periksa seluruh referensi yang dibutuhkan.
        if (playerRigidbody == null ||
            destinationSpawnPoint == null ||
            cameraFollow == null ||
            screenFader == null)
        {
            Debug.LogWarning(
                "Referensi AreaExitTrigger belum lengkap!",
                this
            );
            return;
        }

        isTransitioning = true;

        // Jalankan Fade Transition sebelum teleportasi.
        screenFader.PlayTransition(TeleportPlayer);
    }

    private void TeleportPlayer()
    {
        // Hentikan kecepatan Player.
        playerRigidbody.linearVelocity = Vector2.zero;

        // Pindahkan Player ke tujuan.
        playerRigidbody.position = new Vector2(
            destinationSpawnPoint.position.x,
            destinationSpawnPoint.position.y
        );

        // Pindahkan kamera ke area tujuan.
        cameraFollow.SnapToPosition(
            destinationSpawnPoint.position
        );

        Debug.Log(
            "Player berhasil berpindah ke: " +
            destinationSpawnPoint.name,
            this
        );
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Izinkan trigger digunakan kembali setelah Player keluar.
        if (other.attachedRigidbody == playerRigidbody)
        {
            isTransitioning = false;
        }
    }
}
