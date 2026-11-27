using System.Collections;
using TMPro;
using UnityEngine;

public class HazardSequenceController : MonoBehaviour
{
    public static HazardSequenceController Instance { get; private set; }

    [Header("References")]
    [SerializeField] private HazardSpawner hazardSpawner;
    [SerializeField] private SequenceRespawnController sequenceRespawnController;
    [SerializeField] private Transform hazardStartPoint;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private InteractableObject hazardNPC;

    [Header("Hazard Duration")]
    [SerializeField] private float hazardDuration = 20f;

    [Header("Hazard Timer UI")]
    [SerializeField] private GameObject hazardHUDPanel;
    [SerializeField] private TMP_Text hazardTimerText;

    [Header("Gameplay Complete")]
    [SerializeField] private GameObject gameplayCompletePanel;
    [SerializeField] private float gameplayCompleteDelay = 3f;

    [Header("Gameplay Fail")]
    [SerializeField] private GameObject gameplayFailPanel;

    [Header("Quest Integration")]
    [SerializeField] private string hazardObjectiveID = "Hazard_M1_Complete";

    private bool isHazardActive = false;

    private Coroutine hazardSequenceCoroutine;
    private Coroutine gameplayCompleteCoroutine;

    public bool IsHazardActive => isHazardActive;
    public Transform HazardStartPoint => hazardStartPoint;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Sembunyikan panel selesai saat scene mulai
        if (gameplayCompletePanel != null)
        {
            gameplayCompletePanel.SetActive(false);
        }

        // Sembunyikan panel gagal saat scene mulai
        if (gameplayFailPanel != null)
        {
            gameplayFailPanel.SetActive(false);
        }

        // Sembunyikan seluruh HUD saat hazard belum dimulai
        SetHazardHUDVisible(false);
    }

    private void Start()
    {
        RefreshHazardNPCState();
    }

    private void RefreshHazardNPCState()
    {
        if (hazardNPC == null)
            return;

        if (QuestManager.Instance != null &&
            QuestManager.Instance.HasCompletedObjective(hazardObjectiveID))
        {
            hazardNPC.HideCompletedHazardNPC();
        }
    }

    private void OnEnable()
    {
        if (sequenceRespawnController != null)
        {
            sequenceRespawnController.OnRespawnComplete += HandleRespawnComplete;
        }
    }

    private void OnDisable()
    {
        if (sequenceRespawnController != null)
        {
            sequenceRespawnController.OnRespawnComplete -= HandleRespawnComplete;
        }

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetHazardActive(false);
        }
    }

    public void StartHazardSequence()
    {
        // Cegah hazard dimainkan kembali jika objective sudah selesai
        if (QuestManager.Instance != null &&
            QuestManager.Instance.HasCompletedObjective(hazardObjectiveID))
        {
            Debug.Log("Hazard sudah selesai sebelumnya. Sequence tidak dimulai lagi.");
            return;
        }

        if (isHazardActive)
            return;

        if (hazardSpawner == null)
        {
            Debug.LogWarning("HazardSequenceController: HazardSpawner belum diisi.");
            return;
        }

        if (sequenceRespawnController == null)
        {
            Debug.LogWarning("HazardSequenceController: SequenceRespawnController belum diisi.");
            return;
        }

        if (hazardStartPoint == null)
        {
            Debug.LogWarning("HazardSequenceController: Hazard Start Point belum diisi.");
            return;
        }

        isHazardActive = true;

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetHazardActive(true);
        }

        // Mulai sequence:
        // simpan posisi Player dan pindahkan ke Hazard Start Point
        sequenceRespawnController.BeginSequence(hazardStartPoint);

        // Pastikan Player bisa bergerak
        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }

        // Tampilkan HUD
        SetHazardHUDVisible(true);
        UpdateTimerText(hazardDuration);

        // Mulai hazard
        hazardSpawner.StartSpawning();

        // Mulai timer
        StartHazardTimer();
    }

    private void StartHazardTimer()
    {
        if (hazardSequenceCoroutine != null)
        {
            StopCoroutine(hazardSequenceCoroutine);
        }

        hazardSequenceCoroutine = StartCoroutine(HazardSequenceRoutine());
    }

    private IEnumerator HazardSequenceRoutine()
    {
        float remainingTime = hazardDuration;

        while (remainingTime > 0f)
        {
            UpdateTimerText(remainingTime);

            remainingTime -= Time.deltaTime;

            yield return null;
        }

        UpdateTimerText(0f);

        EndHazardSequence();
    }

    /// <summary>
    /// Dipanggil ketika Player terkena hazard.
    /// </summary>
    public void RespawnPlayer()
    {
        if (!isHazardActive)
            return;

        if (sequenceRespawnController == null)
            return;

        if (sequenceRespawnController.IsRespawning)
            return;

        // Hentikan timer
        if (hazardSequenceCoroutine != null)
        {
            StopCoroutine(hazardSequenceCoroutine);
            hazardSequenceCoroutine = null;
        }

        // Hentikan spawn hazard baru.
        // Hazard lama tetap berjalan selama respawn delay.
        if (hazardSpawner != null)
        {
            hazardSpawner.StopSpawning();
        }

        // Sembunyikan HUD sementara Player respawn
        SetHazardHUDVisible(false);
        
        // Tampilkan panel gagal
        if (gameplayFailPanel != null)
        {
            gameplayFailPanel.SetActive(true);
        }

        // Mulai proses respawn
        sequenceRespawnController.Respawn();
    }

    /// <summary>
    /// Dipanggil setelah Player selesai respawn.
    /// </summary>
    private void HandleRespawnComplete()
    {
        if (!isHazardActive)
            return;

        // Sembunyikan panel gagal setelah respawn selesai
        if (gameplayFailPanel != null)
        {
            gameplayFailPanel.SetActive(false);
        }

        // Hapus hazard lama setelah Player respawn
        if (hazardSpawner != null)
        {
            hazardSpawner.ClearActiveHazards();

            // Mulai spawn hazard dari awal
            hazardSpawner.StartSpawning();
        }

        // Tampilkan HUD kembali
        SetHazardHUDVisible(true);
        UpdateTimerText(hazardDuration);

        // Timer kembali dari awal
        StartHazardTimer();
    }

    /// <summary>
    /// Dipanggil ketika timer hazard selesai.
    /// </summary>
    private void EndHazardSequence()
    {
        if (!isHazardActive)
            return;

        isHazardActive = false;

        // SFX ketika gameplay Hazard berhasil diselesaikan
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(
                AudioManager.SoundType.GameplaySuccess
            );
        }

        // Hentikan timer
        if (hazardSequenceCoroutine != null)
        {
            StopCoroutine(hazardSequenceCoroutine);
            hazardSequenceCoroutine = null;
        }

        // Hentikan spawn dan hapus semua hazard
        if (hazardSpawner != null)
        {
            hazardSpawner.StopSpawning();
            hazardSpawner.ClearActiveHazards();
        }

        // Sembunyikan seluruh HUD
        SetHazardHUDVisible(false);

        // Tampilkan pesan gameplay selesai
        gameplayCompleteCoroutine = StartCoroutine(GameplayCompleteRoutine());
    }

    private IEnumerator GameplayCompleteRoutine()
    {
        // Player tidak bisa bergerak
        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(false);
        }

        // Tampilkan panel selesai
        if (gameplayCompletePanel != null)
        {
            gameplayCompletePanel.SetActive(true);
        }

        // Tunggu beberapa detik
        yield return new WaitForSeconds(gameplayCompleteDelay);

        // Sembunyikan panel selesai
        if (gameplayCompletePanel != null)
        {
            gameplayCompletePanel.SetActive(false);
        }

        // Kembalikan Player ke posisi sebelum hazard dimulai
       if (sequenceRespawnController != null)
        {
            // Kembalikan Player ke posisi interaksi awal
            sequenceRespawnController.EndSequence();

            // Simpan penyelesaian objective hazard
            if (QuestManager.Instance != null &&
                !string.IsNullOrEmpty(hazardObjectiveID))
            {
                QuestManager.Instance.CompleteObjective(hazardObjectiveID);

                // Sembunyikan NPC hanya jika objective benar-benar selesai
                RefreshHazardNPCState();
            }
            else
            {
                Debug.LogWarning(
                    "HazardSequenceController: QuestManager tidak ditemukan " +
                    "atau Hazard Objective ID belum diisi."
                );
            }
        }

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetHazardActive(false);
        }

        gameplayCompleteCoroutine = null;
    }

    private void UpdateTimerText(float remainingTime)
    {
        if (hazardTimerText == null)
            return;

        int totalSeconds = Mathf.CeilToInt(Mathf.Max(remainingTime, 0f));

        hazardTimerText.text = totalSeconds.ToString();
    }

    private void SetHazardHUDVisible(bool isVisible)
    {
        if (hazardHUDPanel != null)
        {
            hazardHUDPanel.SetActive(isVisible);
            return;
        }

        // Fallback jika HUD Panel belum dihubungkan
        if (hazardTimerText != null)
        {
            hazardTimerText.gameObject.SetActive(isVisible);
        }
    }
}