using System.Collections;
using UnityEngine;

public class PlatformingManager : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Camera")]
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private CameraPlatforming cameraPlatforming;

    [Header("Platforming Objects")]
    [SerializeField] private GameObject waveSystem;
    [SerializeField] private GameObject failZone;
    [SerializeField] private GameObject failZoneSection2;

    [Header("Completion UI")]
    [SerializeField] private GameObject completePanel;
    [SerializeField, Min(0f)] private float completeDelay = 3f;

    [Header("Failure UI")]
    [SerializeField] private GameObject failedPanel;
    [SerializeField, Min(0f)] private float failedPanelDelay = 3f;

    [Header("Sequence Start / Return")]
    [SerializeField] private SequenceRespawnController sequenceRespawnController;
    [SerializeField] private Transform platformingStartPoint;
    [SerializeField] private Transform platformingCameraStartPoint;

    [Header("Quest Integration")]
    [SerializeField] private string platformingObjectiveID = "MAP3_PLATFORMING_COMPLETE";

    private bool isCompleting;
    private bool isFailing;
    private bool isPlatformingActive;
    private bool isPlatformingCompleted;
    private Vector3 mainAreaCameraPosition;

    private void Awake()
    {
        if (waveSystem != null)
            waveSystem.SetActive(false);

        if (failedPanel != null)
            failedPanel.SetActive(false);

        if (failZone != null)
            failZone.SetActive(false);
        
        if (failZoneSection2 != null)
            failZoneSection2.SetActive(false);

        if (completePanel != null)
            completePanel.SetActive(false);

        if (cameraPlatforming != null)
            cameraPlatforming.enabled = false;

        if (cameraFollow != null)
            cameraFollow.enabled = true;
    }

    public void CompletePlatforming()
    {
        if (!isPlatformingActive ||
            isCompleting ||
            isFailing ||
            isPlatformingCompleted)
            return;

        if (!ReferencesAreValid())
            return;

        isCompleting = true;
        StartCoroutine(CompleteSequence());
    }


    public void HandlePlatformingFailure()
    {
        if (!isPlatformingActive ||
            isCompleting ||
            isFailing ||
            isPlatformingCompleted)
            return;

        if (sequenceRespawnController.IsRespawning)
            return;

        if (failedPanel == null)
        {
            Debug.LogWarning(
                "[PlatformingManager] Failed Panel belum dihubungkan!",
                this
            );
            return;
        }

        isFailing = true;

        StartCoroutine(HandleFailureSequence());
    }

    private IEnumerator HandleFailureSequence()
    {
        // Hentikan WaveSystem sementara.
        waveSystem.SetActive(false);

        // Mainkan suara ketika Rian gagal.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(
                AudioManager.SoundType.Hurt
            );
        }

        // Nonaktifkan FailZone agar tidak memicu kegagalan lagi.
        if (failZone != null)
            failZone.SetActive(false);

        if (failZoneSection2 != null)
            failZoneSection2.SetActive(false);

        // Kunci pergerakan Rian.
        playerMovement.SetMovementEnabled(false);

        // Tampilkan panel gagal.
        failedPanel.SetActive(true);

        // Tunggu selama 2 detik.
        yield return new WaitForSecondsRealtime(failedPanelDelay);

        // Sembunyikan panel gagal.
        failedPanel.SetActive(false);

        // Mulai proses respawn ke Platforming Start Point.
        sequenceRespawnController.Respawn();

        // Tunggu sampai proses respawn selesai.
        while (sequenceRespawnController.IsRespawning)
        {
            yield return null;
        }

        // Kembalikan kamera ke posisi awal platforming.
        ResetPlatformingCamera();

        // Aktifkan kembali sistem platforming.
        waveSystem.SetActive(true);

        if (failZone != null)
            failZone.SetActive(true);
        
        if (failZoneSection2 != null)
            failZoneSection2.SetActive(true);

        // Pastikan kontrol Rian aktif.
        playerMovement.SetMovementEnabled(true);

        isFailing = false;
    }

    private IEnumerator CompleteSequence()
    {
        // Hentikan sistem platforming.
        waveSystem.SetActive(false);

        // Mainkan suara ketika Rian berhasil menyelesaikan platforming.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(
                AudioManager.SoundType.GameplaySuccess
            );
        }

        if (failZone != null)
            failZone.SetActive(false);
        
        if (failZoneSection2 != null)
            failZoneSection2.SetActive(false);

        // Kunci kontrol Rian.
        playerMovement.SetMovementEnabled(false);

        // Tampilkan panel selesai.
        completePanel.SetActive(true);

        yield return new WaitForSecondsRealtime(completeDelay);

        // Sembunyikan panel selesai.
        completePanel.SetActive(false);

        // Matikan kamera platforming.
        cameraPlatforming.enabled = false;

        // Kembalikan Rian ke posisi interaksi NPC.
        sequenceRespawnController.EndSequence();

        // Kembalikan posisi kamera Main Area secara utuh.
        cameraFollow.transform.position = mainAreaCameraPosition;

        // Aktifkan kembali kamera gameplay utama.
        cameraFollow.enabled = true;

        // Pastikan kontrol Rian aktif.
        playerMovement.SetMovementEnabled(true);

        // Selesaikan objective platforming.
        if (QuestManager.Instance != null &&
            !string.IsNullOrEmpty(platformingObjectiveID))
        {
            if (!QuestManager.Instance.HasCompletedObjective(platformingObjectiveID))
            {
                bool objectiveCompleted =
                    QuestManager.Instance.CompleteObjective(platformingObjectiveID);

                if (!objectiveCompleted)
                {
                    Debug.LogWarning(
                        "[PlatformingManager] Objective gagal diselesaikan. " +
                        "Periksa Quest aktif dan urutan objective."
                    );
                }
            }
        }
        else
        {
            Debug.LogWarning(
                "[PlatformingManager] QuestManager tidak ditemukan " +
                "atau Platforming Objective ID belum diisi."
            );
        }

        isPlatformingActive = false;
        isPlatformingCompleted = true;
    }

    private bool ReferencesAreValid()
    {
        if (playerMovement == null ||
            cameraFollow == null ||
            cameraPlatforming == null ||
            sequenceRespawnController == null ||
            platformingStartPoint == null ||
            waveSystem == null ||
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

    public void StartPlatformingSequence()
    {
        // Cegah platforming dimainkan kembali jika objective sudah selesai.
        if (QuestManager.Instance != null &&
            QuestManager.Instance.HasCompletedObjective(platformingObjectiveID))
        {
            Debug.Log(
                "[PlatformingManager] Platforming Map3 sudah selesai sebelumnya."
            );
            return;
        }
        
        if (isPlatformingActive ||
            isCompleting ||
            isPlatformingCompleted)
            return;

        if (!ReferencesAreValid())
            return;

        if (sequenceRespawnController.IsSequenceActive)
            return;

        // Simpan posisi kamera Main Area.
        mainAreaCameraPosition = cameraFollow.transform.position;

        // Simpan posisi Rian dan teleport ke Platforming Start.
        sequenceRespawnController.BeginSequence(platformingStartPoint);

        // Nonaktifkan kamera gameplay utama.
        cameraFollow.enabled = false;

        // Tentukan posisi awal kamera platforming.
        Transform cameraPoint = platformingCameraStartPoint != null
            ? platformingCameraStartPoint
            : platformingStartPoint;

        Vector3 cameraPosition = cameraFollow.transform.position;

        cameraFollow.transform.position = new Vector3(
            cameraPoint.position.x,
            cameraPoint.position.y,
            cameraPosition.z
        );

        // Aktifkan kamera platforming.
        cameraPlatforming.enabled = true;

        // Pastikan Rian bisa bergerak.
        playerMovement.SetMovementEnabled(true);

        // Aktifkan sistem platforming.
        waveSystem.SetActive(true);

        if (failZone != null)
            failZone.SetActive(true);
        
        if (failZoneSection2 != null)
            failZoneSection2.SetActive(true);

        isPlatformingActive = true;
    }

    private void ResetPlatformingCamera()
    {
        if (cameraPlatforming == null ||
            platformingCameraStartPoint == null)
            return;

        cameraPlatforming.SnapToPosition(
            platformingCameraStartPoint.position
        );
    }

    public bool PrepareForEndpointCompletion()
    {
        if (!isPlatformingActive ||
            isCompleting ||
            isFailing ||
            isPlatformingCompleted)
            return false;

        if (!ReferencesAreValid())
            return false;

        isCompleting = true;

        // Hentikan sistem platforming.
        waveSystem.SetActive(false);

        if (failZone != null)
            failZone.SetActive(false);

        if (failZoneSection2 != null)
            failZoneSection2.SetActive(false);

        // Akhiri sequence.
        cameraPlatforming.enabled = false;
        sequenceRespawnController.EndSequenceAtCurrentPosition();

        // Akhiri sequence tanpa memindahkan Rian.
        sequenceRespawnController.EndSequenceAtCurrentPosition();

        // CameraFollow tetap nonaktif sampai teleportasi selesai.
        cameraFollow.enabled = true;

        // Selesaikan Quest Objective.
        if (QuestManager.Instance != null &&
            !string.IsNullOrEmpty(platformingObjectiveID))
        {
            if (!QuestManager.Instance.HasCompletedObjective(platformingObjectiveID))
            {
                bool objectiveCompleted =
                    QuestManager.Instance.CompleteObjective(platformingObjectiveID);

                if (!objectiveCompleted)
                {
                    Debug.LogWarning(
                        "[PlatformingManager] Objective gagal diselesaikan: "
                        + platformingObjectiveID
                    );
                }
            }
        }

        // Mainkan suara keberhasilan.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(
                AudioManager.SoundType.GameplaySuccess
            );
        }

        isPlatformingActive = false;
        isPlatformingCompleted = true;
        isCompleting = false;

        return true;
    }

}