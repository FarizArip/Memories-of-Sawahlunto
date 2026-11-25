
using System.Collections;
using UnityEngine;

public class StealthModeManager : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform stealthStartPoint;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerCrouchController crouchController;

    [Header("Camera")]
    [SerializeField] private CameraFollow cameraFollow;

    [Header("Guards")]
    [SerializeField] private GuardPatrol[] guards;

    [Header("UI")]
    [SerializeField] private GameObject failedPanel;

    [Header("Settings")]
    [SerializeField] private float failedDuration = 2f;

    private bool isFailed;
    public bool IsFailed => isFailed;
    private bool isStealthStarted;
    public bool IsStealthStarted => isStealthStarted;
    private Coroutine failCoroutine;
    
    private void Start()
    {
        foreach (GuardPatrol guard in guards)
        {
            if (guard != null)
                guard.StopPatrol();
        }
    }

    public void PlayerCaught()
    {
        if (isFailed)
            return;

        isFailed = true;

        // Play SFX ketika Rian tertangkap satpam.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(AudioManager.SoundType.Hurt);
        }
        
        failCoroutine = StartCoroutine(FailSequence());
    }

    public void StartStealthSequence()
    {
        if (isStealthStarted || isFailed)
            return;

        if (player == null || stealthStartPoint == null ||
            playerMovement == null)
        {
            Debug.LogWarning(
                "[StealthModeManager] Player, StealthStartPoint, atau PlayerMovement belum dihubungkan!",
                this
            );
            return;
        }

        isStealthStarted = true;

        // Kunci pergerakan Rian sementara.
        playerMovement.SetMovementEnabled(false);

        // Pindahkan Rian ke titik awal stealth.
        player.position = stealthStartPoint.position;

        // Snap kamera ke posisi baru Rian.
        if (cameraFollow != null)
        {
            cameraFollow.SnapToPosition(player.position);
        }

        // Reset kondisi crouch Rian.
        if (crouchController != null)
        {
            crouchController.ResetCrouch();
        }

        // Aktifkan kembali pergerakan Rian.
        playerMovement.SetMovementEnabled(true);

        // Mulai patroli seluruh Guard.
        foreach (GuardPatrol guard in guards)
        {
            if (guard != null)
                guard.StartPatrol();
        }
    }

    private IEnumerator FailSequence()
    {
        // Hentikan pergerakan Rian.
        playerMovement.SetMovementEnabled(false);

        // Hentikan seluruh patrol satpam.
        foreach (GuardPatrol guard in guards)
        {
            if (guard != null)
                guard.StopPatrol();
        }

        // Tampilkan Failed Panel.
        failedPanel.SetActive(true);

        yield return new WaitForSecondsRealtime(failedDuration);

        // Kembalikan Rian ke titik awal.
        player.position = stealthStartPoint.position;

        // Snap kamera setelah respawn.
        if (cameraFollow != null)
        {
            cameraFollow.SnapToPosition(player.position);
        }

        // Reset status crouch.
        crouchController.ResetCrouch();

        // Reset seluruh satpam.
        foreach (GuardPatrol guard in guards)
        {
            if (guard != null)
                guard.StartPatrol();
        }

        // Tutup Failed Panel.
        failedPanel.SetActive(false);

        // Aktifkan kembali pergerakan Rian.
        playerMovement.SetMovementEnabled(true);

        isFailed = false;
        failCoroutine = null;
    }
}
