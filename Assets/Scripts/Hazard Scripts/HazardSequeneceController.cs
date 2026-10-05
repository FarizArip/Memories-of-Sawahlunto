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

    [Header("Hazard Duration")]
    [SerializeField] private float hazardDuration = 20f;

    [Header("Hazard Timer UI")]
    [SerializeField] private TMP_Text hazardTimerText;

    [Header("Gameplay Complete")]
    [SerializeField] private GameObject gameplayCompletePanel;
    [SerializeField] private float gameplayCompleteDelay = 3f;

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

        // Sembunyikan timer saat hazard belum dimulai
        if (hazardTimerText != null)
        {
            hazardTimerText.gameObject.SetActive(false);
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
    }

    public void StartHazardSequence()
    {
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

        // Mulai sequence:
        // simpan posisi Player dan pindahkan ke Hazard Start Point
        sequenceRespawnController.BeginSequence(hazardStartPoint);

        // Pastikan Player bisa bergerak
        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }

        // Tampilkan timer
        if (hazardTimerText != null)
        {
            hazardTimerText.gameObject.SetActive(true);
            UpdateTimerText(hazardDuration);
        }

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

        // Sembunyikan timer sementara Player respawn
        if (hazardTimerText != null)
        {
            hazardTimerText.gameObject.SetActive(false);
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

        // Hapus hazard lama setelah Player respawn
        if (hazardSpawner != null)
        {
            hazardSpawner.ClearActiveHazards();

            // Mulai spawn hazard dari awal
            hazardSpawner.StartSpawning();
        }

        // Tampilkan timer lagi
        if (hazardTimerText != null)
        {
            hazardTimerText.gameObject.SetActive(true);
            UpdateTimerText(hazardDuration);
        }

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

        // Sembunyikan timer
        if (hazardTimerText != null)
        {
            hazardTimerText.gameObject.SetActive(false);
        }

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
            sequenceRespawnController.EndSequence();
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
}