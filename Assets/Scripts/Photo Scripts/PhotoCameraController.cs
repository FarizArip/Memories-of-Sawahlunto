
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

    [Header("UI References")]
    [SerializeField] private GameObject photoPrompt;
    [SerializeField] private GameObject cameraHUD;
    [SerializeField] private GameObject flashOverlay;
    [SerializeField] private GameObject photoPreviewPanel;
    [SerializeField] private RawImage capturedPhotoImage;

    [Header("Settings")]
    [SerializeField, Min(0f)] private float flashDuration = 0.5f;
    [SerializeField] private bool pauseGameplayWhilePreview = true;

    private readonly HashSet<PhotoZoneTrigger> activePhotoZones =
        new HashSet<PhotoZoneTrigger>();

    private Texture2D capturedTexture;
    private Coroutine captureCoroutine;
    private Coroutine movementRestoreCoroutine;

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
        if (photoPrompt != null)
            photoPrompt.SetActive(false);

        if (cameraHUD != null)
            cameraHUD.SetActive(false);

        if (flashOverlay != null)
            flashOverlay.SetActive(false);

        if (photoPreviewPanel != null)
            photoPreviewPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (takePhotoAction != null &&
            takePhotoAction.action != null)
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
            Debug.LogError("Photo Action belum dihubungkan!", this);
        }

        if (closePhotoAction != null &&
            closePhotoAction.action != null)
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
            Debug.LogError("Next Action belum dihubungkan!", this);
        }

        UpdatePhotoPrompt();
    }

    private void OnDisable()
    {
        if (takePhotoAction != null &&
            takePhotoAction.action != null)
        {
            takePhotoAction.action.performed -= OnTakePhoto;

            if (enabledPhotoActionHere)
                takePhotoAction.action.Disable();
        }

        if (closePhotoAction != null &&
            closePhotoAction.action != null)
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
        RestorePlayerMovement();
        ReleaseCapturedTexture();

        if (photoPrompt != null)
            photoPrompt.SetActive(false);

        if (cameraHUD != null)
            cameraHUD.SetActive(false);

        if (flashOverlay != null)
            flashOverlay.SetActive(false);

        if (photoPreviewPanel != null)
            photoPreviewPanel.SetActive(false);
    }

    // Dipanggil saat Player masuk atau keluar PhotoZone.
    public void SetPhotoZonePresence(
        PhotoZoneTrigger zone, bool isInside)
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

        // Keluar dari seluruh zona akan menutup mode kamera.
        if (activePhotoZones.Count == 0 &&
            isCameraModeActive)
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

        // Petunjuk hanya muncul di zona foto saat
        // mode kamera belum terbuka.
        bool shouldShowPrompt =
            activePhotoZones.Count > 0 &&
            !isCameraModeActive;

        photoPrompt.SetActive(shouldShowPrompt);
    }

    private void OnTakePhoto(
        InputAction.CallbackContext context)
    {
        // F tidak berfungsi di luar PhotoZone.
        if (activePhotoZones.Count == 0)
            return;

        if (isBusy || isPreviewOpen)
            return;

        if (cameraHUD == null ||
            flashOverlay == null ||
            photoPreviewPanel == null ||
            capturedPhotoImage == null)
        {
            Debug.LogError(
                "Periksa referensi UI Photo Camera di Inspector.",
                this
            );
            return;
        }

        // F pertama membuka kamera.
        if (!isCameraModeActive)
        {
            OpenCameraMode();
            return;
        }

        // F berikutnya mengambil foto.
        if (captureCoroutine == null)
            captureCoroutine = StartCoroutine(CapturePhotoRoutine());
    }

    private void OpenCameraMode()
    {
        isCameraModeActive = true;

        if (cameraHUD != null)
            cameraHUD.SetActive(true);

        UpdatePhotoPrompt();

        if (lockMovementWhileCameraMode &&
            playerMovement != null)
        {
            playerMovement.SetMovementEnabled(false);
            playerMovementLockedByPhoto = true;
        }
    }

    private IEnumerator CapturePhotoRoutine()
    {
        isBusy = true;

        // Sembunyikan elemen UI agar tidak ikut terfoto.
        cameraHUD.SetActive(false);
        flashOverlay.SetActive(false);
        photoPreviewPanel.SetActive(false);

        yield return new WaitForEndOfFrame();

        Texture2D rawTexture =
            ScreenCapture.CaptureScreenshotAsTexture();

        if (rawTexture == null)
        {
            cameraHUD.SetActive(true);
            isBusy = false;
            captureCoroutine = null;
            yield break;
        }

        // Mempertahankan penanganan warna hasil capture.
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

        // Flash putih selama 0,5 detik.
        flashOverlay.SetActive(true);

        yield return new WaitForSecondsRealtime(flashDuration);

        flashOverlay.SetActive(false);

        // Preview menggunakan gambar yang telah ditangkap.
        capturedPhotoImage.texture = capturedTexture;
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

    private void OnClosePhoto(
        InputAction.CallbackContext context)
    {
        if (!isCameraModeActive || isBusy)
            return;

        // Space menutup preview dan keluar dari mode kamera.
        ExitCameraMode(true);
    }

    private void ExitCameraMode(bool deferMovementRestore)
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

        ReleaseCapturedTexture();
        RestoreTimeScale();

        // Petunjuk kembali jika Player masih di zona foto.
        UpdatePhotoPrompt();

        if (playerMovementLockedByPhoto)
        {
            if (deferMovementRestore)
            {
                movementRestoreCoroutine =
                    StartCoroutine(RestoreMovementNextFrame());
            }
            else
            {
                RestorePlayerMovement();
            }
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
}
