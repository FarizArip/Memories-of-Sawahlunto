using System.Collections;
using UnityEngine;

public class PlatformingManager : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Camera")]
    [SerializeField] private Behaviour cameraFollow;
    [SerializeField] private Behaviour cameraPlatforming;

    [Header("Platforming Objects")]
    [SerializeField] private GameObject waveSystem;
    [SerializeField] private GameObject failZone;

    [Header("Completion UI")]
    [SerializeField] private GameObject completePanel;
    [SerializeField, Min(0f)] private float completeDelay = 3f;

    private bool isCompleting;

    public void CompletePlatforming()
    {
        if (isCompleting)
            return;

        if (!ReferencesAreValid())
            return;

        isCompleting = true;
        StartCoroutine(CompleteSequence());
    }

    private IEnumerator CompleteSequence()
    {
        // Hentikan sistem platforming.
        waveSystem.SetActive(false);
        failZone.SetActive(false);

        // Kunci kontrol Rian.
        playerMovement.SetMovementEnabled(false);

        // Tampilkan panel penyelesaian.
        completePanel.SetActive(true);

        yield return new WaitForSecondsRealtime(completeDelay);

        // Sembunyikan panel.
        completePanel.SetActive(false);

        // Kembalikan kamera ke mode gameplay utama.
        cameraPlatforming.enabled = false;
        cameraFollow.enabled = true;

        // Aktifkan kembali kontrol Rian.
        playerMovement.SetMovementEnabled(true);
    }

    private bool ReferencesAreValid()
    {
        if (playerMovement == null ||
            cameraFollow == null ||
            cameraPlatforming == null ||
            waveSystem == null ||
            failZone == null ||
            completePanel == null)
        {
            Debug.LogWarning(
                "[PlatformingManager] Ada Reference yang belum diisi!",
                this
            );

            return false;
        }

        return true;
    }
}