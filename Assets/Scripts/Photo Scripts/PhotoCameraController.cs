using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PhotoCameraController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference takePhotoAction;
    [SerializeField] private InputActionReference closePhotoAction;

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private bool lockMovementWhileCameraMode = true;

    [Header("Player Visibility")]
    [Tooltip("GameObject Player yang sprite-nya disembunyikan saat mode kamera aktif.")]
    [SerializeField] private GameObject player;
    private SpriteRenderer[] playerSprites;
    private bool[] originalSpriteStates;

    [Header("UI References")]
    [SerializeField] private GameObject photoPrompt;
    [SerializeField] private GameObject cameraHUD;
    [SerializeField] private GameObject flashOverlay;
    [SerializeField] private GameObject photoPreviewPanel;
    [SerializeField] private RawImage capturedPhotoImage;

    [Header("Settings")]
    [SerializeField, Min(0f)] private float flashDuration = 0.5f;
    [SerializeField] private bool pauseGameplayWhilePreview = true;

    [Header("Camera Framing")]
    [SerializeField] private Camera gameplayCamera;
    [SerializeField, Min(0f)] private float photoCameraVerticalOffset = 2f;

    [Header("Quest Integration")]
    [SerializeField] private string photoObjectiveID = "MARKET_PHOTO_TAKEN";

    [Header("Journal Integration")]
    [SerializeField] private JournalController journalController;

    [Header("Photo Zone Completion")]
    [SerializeField] private PhotoZoneTrigger photoZoneToDisable;

    private float originalCameraY;
    private bool hasStoredCameraY;

    private readonly HashSet<PhotoZoneTrigger> activePhotoZones =
        new HashSet<PhotoZoneTrigger>();

    private Texture2D capturedTexture;
    private Coroutine captureCoroutine;
    private Coroutine movementRestoreCoroutine;
    private GameplayHUDController gameplayHUDController;

    private bool isCameraModeActive;
    private bool isPreviewOpen;
    private bool isBusy;
    private bool playerMovementLockedByPhoto;
    private bool hasPausedTimeScale;

    private bool enabledPhotoActionHere;
    private bool enabledCloseActionHere;

    private float previousTimeScale;

    private void Awake()
    {
        // Semua panel kamera mulai dalam keadaan tersembunyi.
        if (photoPrompt != null)
            photoPrompt.SetActive(false);

        if (cameraHUD != null)
            cameraHUD.SetActive(false);

        if (flashOverlay != null)
            flashOverlay.SetActive(false);

        if (photoPreviewPanel != null)
            photoPreviewPanel.SetActive(false);

        // Simpan keadaan awal SpriteRenderer agar bisa dipulihkan persis.
        if (player == null)
        {
            Debug.LogWarning("Player belum di-assign pada PhotoCameraController!", this);
            return;
        }

        playerSprites = player.GetComponentsInChildren<SpriteRenderer>(true);
        originalSpriteStates = new bool[playerSprites.Length];

        for (int i = 0; i < playerSprites.Length; i++)
        {
            originalSpriteStates[i] = playerSprites[i].enabled;
        }
    }

    private void Start()
    {
        gameplayHUDController =
        FindFirstObjectByType<GameplayHUDController>();

        if (gameplayHUDController == null)
        {
            Debug.LogWarning(
                "GameplayHUDController tidak ditemukan!",
                this
            );
        }
        
        // Periksa apakah referensi Photo Zone sudah diisi.
        if (photoZoneToDisable == null)
        {
            Debug.LogWarning(
                "Photo Zone To Disable belum dihubungkan.",
                this
            );
            return;
        }

        // Pastikan QuestManager tersedia.
        if (QuestManager.Instance == null)
        {
            Debug.LogWarning(
                "QuestManager tidak ditemukan saat memeriksa Photo Zone.",
                this
            );
            return;
        }

        // Periksa objective yang tersimpan.
        if (QuestManager.Instance.HasCompletedObjective(photoObjectiveID))
        {
            SetPhotoZonePresence(photoZoneToDisable, false);
            photoZoneToDisable.gameObject.SetActive(false);

            Debug.Log(
                "Photo Zone dinonaktifkan karena objective foto sudah selesai.",
                this
            );
        }
    }

    // Menyembunyikan/menampilkan sprite saja, bukan menonaktifkan GameObject Player.
    private void SetPlayerVisible(bool visible)
    {
        if (playerSprites == null || originalSpriteStates == null)
            return;

        for (int i = 0; i < playerSprites.Length; i++)
        {
            if (playerSprites[i] != null)
            {
                // Jika sprite memang nonaktif sejak awal, jangan aktifkan secara paksa.
                playerSprites[i].enabled = visible && originalSpriteStates[i];
            }
        }
    }

    private void OnEnable()
    {
        if (takePhotoAction != null && takePhotoAction.action != null)
        {
            InputAction action = takePhotoAction.action;
            action.performed += OnTakePhoto;

            if (!action.enabled)
            {
                action.Enable();
                enabledPhotoActionHere = true;
            }
        }
        else
        {
            Debug.LogError("Photo Action belum dihubungkan pada Inspector!", this);
        }

        if (closePhotoAction != null && closePhotoAction.action != null)
        {
            InputAction action = closePhotoAction.action;
            action.performed += OnClosePhoto;

            if (!action.enabled)
            {
                action.Enable();
                enabledCloseActionHere = true;
            }
        }
        else
        {
            Debug.LogError("Next/Close Photo Action belum dihubungkan pada Inspector!", this);
        }

        UpdatePhotoPrompt();
    }

    private void OnDisable()
    {
        if (takePhotoAction != null && takePhotoAction.action != null)
        {
            takePhotoAction.action.performed -= OnTakePhoto;

            if (enabledPhotoActionHere)
                takePhotoAction.action.Disable();
        }

        if (closePhotoAction != null && closePhotoAction.action != null)
        {
            closePhotoAction.action.performed -= OnClosePhoto;

            if (enabledCloseActionHere)
                closePhotoAction.action.Disable();
        }

        enabledPhotoActionHere = false;
        enabledCloseActionHere = false;

        if (captureCoroutine != null)
            StopCoroutine(captureCoroutine);

        if (movementRestoreCoroutine != null)
            StopCoroutine(movementRestoreCoroutine);

        captureCoroutine = null;
        movementRestoreCoroutine = null;

        isCameraModeActive = false;
        isPreviewOpen = false;
        isBusy = false;

        RestoreTimeScale();
        RestoreCameraVerticalPosition();
        RestorePlayerMovement();
        SetPlayerVisible(true); // Pastikan sprite Player pulih jika controller dinonaktifkan.
        ReleaseCapturedTexture();

        if (photoPrompt != null)
            photoPrompt.SetActive(false);

        if (cameraHUD != null)
            cameraHUD.SetActive(false);

        if (flashOverlay != null)
            flashOverlay.SetActive(false);

        if (photoPreviewPanel != null)
            photoPreviewPanel.SetActive(false);
        
        if (gameplayHUDController != null)
        {
            gameplayHUDController.SetPhotoCameraOpen(false);
        }
    }

    // Dipanggil oleh PhotoZoneTrigger saat Player masuk atau keluar zona foto.
    public void SetPhotoZonePresence(PhotoZoneTrigger zone, bool isInside)
    {
        if (zone == null)
            return;

        if (isInside)
        {
            activePhotoZones.Add(zone);
        }
        else
        {
            activePhotoZones.Remove(zone);
        }

        // Keluar dari semua zona foto akan menutup mode kamera.
        if (activePhotoZones.Count == 0 && isCameraModeActive)
        {
            ExitCameraMode(false);
        }
        else
        {
            UpdatePhotoPrompt();
        }
    }

    private void UpdatePhotoPrompt()
    {
        if (photoPrompt == null)
            return;

        // Petunjuk hanya muncul di zona foto saat mode kamera belum dibuka.
        bool shouldShowPrompt = activePhotoZones.Count > 0 && !isCameraModeActive;
        photoPrompt.SetActive(shouldShowPrompt);
    }

    private void OnTakePhoto(InputAction.CallbackContext context)
    {
        // F tidak berfungsi di luar PhotoZone.
        if (activePhotoZones.Count == 0)
            return;

        if (isBusy || isPreviewOpen)
            return;

        if (cameraHUD == null || flashOverlay == null ||
        photoPreviewPanel == null || capturedPhotoImage == null)
        {
            Debug.LogError(
                "Periksa referensi UI Photo Camera di Inspector.",
                this
            );
            return;
        }

        // ================================================================
        // BAGIAN 1 - MEMBUKA MODE KAMERA
        // Tekan F pertama kali: jalankan OpenCameraMode().
        // Tekan F berikutnya: ambil foto lewat CapturePhotoRoutine().
        // ================================================================
        if (!isCameraModeActive)
        {
            OpenCameraMode();
            return;
        }

        if (captureCoroutine == null)
            captureCoroutine = StartCoroutine(CapturePhotoRoutine());
    }

    private void OpenCameraMode()
    {
        isCameraModeActive = true;

        if (gameplayHUDController != null)
        {
            gameplayHUDController.SetPhotoCameraOpen(true);
        }

        MoveCameraUpForPhoto();

        // Player yang memegang kamera tidak tampak di layar.
        // GameObject Player tetap aktif agar komponen dan input tidak rusak.
        SetPlayerVisible(false);

        if (cameraHUD != null)
        {
            cameraHUD.SetActive(true);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.Play(
                    AudioManager.SoundType.CameraOpen
                );
            }
        }

        UpdatePhotoPrompt();

        // Kunci gerakan Player selama mode kamera jika opsi ini aktif.
        if (lockMovementWhileCameraMode && playerMovement != null)
        {
            playerMovement.SetMovementEnabled(false);
            playerMovementLockedByPhoto = true;
        }
    }

    private void MoveCameraUpForPhoto()
    {
        if (gameplayCamera == null)
            gameplayCamera = Camera.main;

        if (gameplayCamera == null)
        {
            Debug.LogWarning("Main Camera belum ditemukan!", this);
            return;
        }

        // Simpan posisi Y awal hanya sekali.
        if (!hasStoredCameraY)
        {
            originalCameraY = gameplayCamera.transform.position.y;
            hasStoredCameraY = true;
        }

        // Naikkan kamera sesuai offset tanpa mengubah posisi X dan Z.
        Vector3 cameraPosition = gameplayCamera.transform.position;
        cameraPosition.y = originalCameraY + photoCameraVerticalOffset;
        gameplayCamera.transform.position = cameraPosition;
    }

    private void RestoreCameraVerticalPosition()
    {
        if (!hasStoredCameraY)
            return;

        if (gameplayCamera != null)
        {
            Vector3 cameraPosition = gameplayCamera.transform.position;
            cameraPosition.y = originalCameraY;
            gameplayCamera.transform.position = cameraPosition;
        }

        hasStoredCameraY = false;
    }

    private IEnumerator CapturePhotoRoutine()
    {
        isBusy = true;

        // Sembunyikan UI kamera/preview/flash supaya tidak ikut masuk ke foto.
        if (cameraHUD != null)
            cameraHUD.SetActive(false);

        if (flashOverlay != null)
            flashOverlay.SetActive(false);

        if (photoPreviewPanel != null)
            photoPreviewPanel.SetActive(false);

        // Tunggu sampai UI selesai diperbarui sebelum menangkap layar.
        yield return new WaitForEndOfFrame();

        Texture2D rawTexture = ScreenCapture.CaptureScreenshotAsTexture();

        if (rawTexture == null)
        {
            if (cameraHUD != null)
                cameraHUD.SetActive(true);

            isBusy = false;
            captureCoroutine = null;
            yield break;
        }

        // ================================================================
        // BAGIAN 2 - MEMPERTAHANKAN WARNA FOTO
        // Salin pixel ke Texture2D RGB24, alih-alih langsung memakai tekstur
        // capture mentah. Ini adalah penanganan warna yang sudah dipakai
        // pada versi sebelumnya untuk menghindari preview yang pudar.
        // ================================================================
        if (capturedTexture != null)
            Destroy(capturedTexture);

        capturedTexture = new Texture2D(
            rawTexture.width,
            rawTexture.height,
            TextureFormat.RGB24,
            false
        );

        capturedTexture.SetPixels(rawTexture.GetPixels());
        capturedTexture.Apply(false, false);
        capturedTexture.filterMode = FilterMode.Point;
        capturedTexture.wrapMode = TextureWrapMode.Clamp;

        Destroy(rawTexture);

        // SFX saat foto berhasil diambil
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(
                AudioManager.SoundType.PhotoCapture
            );
        }

        // Foto berhasil ditangkap. Laporkan ke sistem quest.
        NotifyPhotoTaken();

        // ================================================================
        // BAGIAN 3 - FLASH PUTIH
        // Overlay putih ditampilkan setelah gambar berhasil ditangkap.
        // Durasi diatur lewat Flash Duration pada Inspector (default 0,5 detik).
        // ================================================================
        if (flashOverlay != null)
            flashOverlay.SetActive(true);

        yield return new WaitForSecondsRealtime(flashDuration);

        if (flashOverlay != null)
            flashOverlay.SetActive(false);

        // ================================================================
        // BAGIAN 4 - MENAMPILKAN PREVIEW FOTO
        // Foto hasil tangkapan dipasang ke RawImage, lalu panel preview dibuka.
        // ================================================================
        
        // Setelah flash selesai, akhiri mode kamera.
        
        // Tampilkan preview hasil foto.
        capturedPhotoImage.texture = capturedTexture;
        capturedPhotoImage.color = Color.white;

        photoPreviewPanel.SetActive(true);
        isPreviewOpen = true;

        if (pauseGameplayWhilePreview)
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            hasPausedTimeScale = true;
        }

        isBusy = false;
        captureCoroutine = null;
    }

    
    private void OnClosePhoto(InputAction.CallbackContext context)
    {
        if (!isCameraModeActive || isBusy)
            return;

        // Jika preview sedang tampil, Space akan beralih ke jurnal.
        if (isPreviewOpen)
        {
            // Tutup UI kamera dan preview terlebih dahulu.
            ExitCameraMode(false, true);

            // Hapus Photo Zone dari daftar zona aktif,
            // lalu nonaktifkan GameObject zona tersebut.
            if (photoZoneToDisable != null)
            {
                SetPhotoZonePresence(photoZoneToDisable, false);
            }
            else
            {
                Debug.LogWarning(
                    "Photo Zone To Disable belum dihubungkan.",
                    this
                );
            }

            // Buka jurnal pada frame berikutnya agar tombol Space
            // yang sama tidak langsung menutup jurnal.
            if (journalController != null)
            {
                StartCoroutine(OpenJournalNextFrame());
            }
            else
            {
                Debug.LogWarning(
                    "JournalController belum dihubungkan.",
                    this
                );
            }

            return;
        }

        // Jika foto belum diambil dan preview belum terbuka,
        // Space hanya menutup mode kamera seperti sebelumnya.
        ExitCameraMode(true);
    }

    private IEnumerator OpenJournalNextFrame()
    {
        // Hindari Space yang sama ikut menutup jurnal.
        yield return null;

        if (journalController != null)
        {
            journalController.OpenJournal();

            if (gameplayHUDController != null)
            {
                gameplayHUDController.SetPhotoCameraOpen(false);
            }
        }
    }

    private void ExitCameraMode(bool deferMovementRestore, bool keepGameplayHUDHidden = false)
    {
        if (captureCoroutine != null)
        {
            StopCoroutine(captureCoroutine);
            captureCoroutine = null;
        }

        if (movementRestoreCoroutine != null)
        {
            StopCoroutine(movementRestoreCoroutine);
            movementRestoreCoroutine = null;
        }

        isCameraModeActive = false;
        isPreviewOpen = false;
        isBusy = false;

        if (cameraHUD != null)
            cameraHUD.SetActive(false);

        if (flashOverlay != null)
            flashOverlay.SetActive(false);

        if (photoPreviewPanel != null)
            photoPreviewPanel.SetActive(false);

        // Player ditampilkan kembali saat keluar dari mode kamera.
        RestoreCameraVerticalPosition();
        SetPlayerVisible(true);

        ReleaseCapturedTexture();
        RestoreTimeScale();

        // Petunjuk muncul kembali jika Player masih berada di zona foto.
        UpdatePhotoPrompt();

        if (playerMovementLockedByPhoto)
        {
            if (deferMovementRestore)
            {
                movementRestoreCoroutine = StartCoroutine(RestoreMovementNextFrame());
            }
            else
            {
                RestorePlayerMovement();
            }
        }

        if (!keepGameplayHUDHidden && gameplayHUDController != null)
        {
            gameplayHUDController.SetPhotoCameraOpen(false);
        }
    }

    private IEnumerator RestoreMovementNextFrame()
    {
        yield return null;

        RestorePlayerMovement();
        movementRestoreCoroutine = null;
    }

    private void RestorePlayerMovement()
    {
        if (!playerMovementLockedByPhoto)
            return;

        if (playerMovement != null)
            playerMovement.SetMovementEnabled(true);

        playerMovementLockedByPhoto = false;
    }

    private void NotifyPhotoTaken()
    {
        if (string.IsNullOrWhiteSpace(photoObjectiveID))
            return;

        if (QuestManager.Instance == null)
        {
            Debug.LogWarning(
                "QuestManager tidak ditemukan. Objective foto tidak diperbarui.",
                this
            );
            return;
        }

        // Jangan memproses objective yang sudah selesai.
        if (QuestManager.Instance.HasCompletedObjective(photoObjectiveID))
            return;

        // QuestManager akan memeriksa urutan objective dan menyimpan progress.
        bool objectiveCompleted =
            QuestManager.Instance.CompleteObjective(photoObjectiveID);

        if (!objectiveCompleted)
        {
            Debug.LogWarning(
                "Objective foto belum dapat diselesaikan. " +
                "Periksa quest aktif dan urutan objective.",
                this
            );
        }
    }

    private void ReleaseCapturedTexture()
    {
        if (capturedPhotoImage != null)
            capturedPhotoImage.texture = null;

        if (capturedTexture != null)
        {
            Destroy(capturedTexture);
            capturedTexture = null;
        }
    }

    private void RestoreTimeScale()
    {
        if (!hasPausedTimeScale)
            return;

        Time.timeScale = previousTimeScale;
        hasPausedTimeScale = false;
    }

    public void DisablePhotoZoneAfterJournal()
    {
        if (photoZoneToDisable == null)
        {
            Debug.LogWarning(
                "Photo Zone To Disable belum dihubungkan.",
                this
            );
            return;
        }

        SetPhotoZonePresence(photoZoneToDisable, false);

        photoZoneToDisable.gameObject.SetActive(false);

        Debug.Log(
            "Photo Zone dinonaktifkan setelah monolog selesai.",
            this
        );
    }
}
