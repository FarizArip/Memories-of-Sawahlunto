using System;
using System.Collections;
using UnityEngine;

public class SequenceRespawnController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private CameraPlatforming cameraPlatforming;
    [SerializeField] private Transform platformingCameraStartPoint;

    [Header("Respawn Settings")]
    [SerializeField] private float respawnDelay = 0.5f;

    private Rigidbody2D playerRigidbody;
    private SpriteRenderer[] playerSprites;

    // Posisi Player sebelum sequence dimulai
    private Vector3 returnPosition;

    // Starting point sequence yang sedang aktif
    private Transform sequenceStartPoint;

    private bool isSequenceActive = false;
    private bool isRespawning = false;

    private Coroutine respawnCoroutine;

    // Dipanggil ketika respawn selesai
    public event Action OnRespawnComplete;

    public bool IsSequenceActive => isSequenceActive;
    public bool IsRespawning => isRespawning;

    private void Awake()
    {
        if (player != null)
        {
            playerRigidbody = player.GetComponent<Rigidbody2D>();

            // Mengambil semua SpriteRenderer milik Player
            // termasuk yang berada di child object.
            playerSprites = player.GetComponentsInChildren<SpriteRenderer>(true);

            if (playerMovement == null)
            {
                playerMovement = player.GetComponent<PlayerMovement>();
            }
        }
    }

    /// <summary>
    /// Memulai sequence seperti Hazard atau Stealth.
    /// Posisi Player disimpan lalu Player dipindahkan
    /// ke starting point sequence.
    /// </summary>
    public void BeginSequence(Transform startPoint)
    {
        if (isSequenceActive)
            return;

        if (player == null)
        {
            Debug.LogWarning("SequenceRespawnController: Player belum diisi.");
            return;
        }

        if (startPoint == null)
        {
            Debug.LogWarning("SequenceRespawnController: Start Point belum diisi.");
            return;
        }

        // Simpan posisi asli Player
        returnPosition = player.position;

        // Simpan start point
        sequenceStartPoint = startPoint;

        isSequenceActive = true;
        isRespawning = false;

        ShowPlayer();

        MovePlayer(sequenceStartPoint.position);
    }

    /// <summary>
    /// Dipanggil ketika Player gagal dalam sequence.
    /// Player akan disembunyikan selama respawn delay.
    /// </summary>
    public void Respawn()
    {
        if (!isSequenceActive)
            return;

        if (isRespawning)
            return;

        respawnCoroutine = StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;

        // Matikan movement selama respawn
        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(false);
        }

        // Hilangkan avatar Player
        HidePlayer();

        // Berhentikan velocity Player
        if (playerRigidbody != null)
        {
            playerRigidbody.linearVelocity = Vector2.zero;
            playerRigidbody.angularVelocity = 0f;
        }

        // Tunggu delay respawn
        yield return new WaitForSeconds(respawnDelay);

        // Pastikan sequence masih aktif
        if (isSequenceActive && sequenceStartPoint != null)
        {
            // Kembalikan Player ke start point
            MovePlayer(sequenceStartPoint.position);

            // Tampilkan avatar lagi
            ShowPlayer();
        }

        // Movement kembali aktif
        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }

        isRespawning = false;
        respawnCoroutine = null;

        // Beri tahu controller bahwa respawn sudah selesai
        OnRespawnComplete?.Invoke();
    }

    /// <summary>
    /// Mengakhiri sequence.
    /// Player dikembalikan ke posisi sebelum sequence dimulai.
    /// </summary>
    public void EndSequence()
    {
        if (!isSequenceActive)
            return;

        // Hentikan coroutine respawn jika sedang berjalan
        if (respawnCoroutine != null)
        {
            StopCoroutine(respawnCoroutine);
            respawnCoroutine = null;
        }

        isRespawning = false;
        isSequenceActive = false;

        ShowPlayer();

        // Kembalikan Player ke posisi sebelum sequence
        MovePlayer(returnPosition);

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }

        sequenceStartPoint = null;
    }

    private void MovePlayer(Vector3 position)
    {
        if (player == null)
            return;

        player.position = position;

        if (playerRigidbody != null)
        {
            playerRigidbody.linearVelocity = Vector2.zero;
            playerRigidbody.angularVelocity = 0f;
        }

        // Camera mengikuti posisi baru Player
       // Atur kamera sesuai mode sequence yang sedang aktif.
        if (cameraPlatforming != null &&
            cameraPlatforming.isActiveAndEnabled &&
            platformingCameraStartPoint != null)
        {
            cameraPlatforming.SnapToPosition(
                platformingCameraStartPoint.position
            );
        }
        else if (cameraFollow != null)
        {
            cameraFollow.SnapToPosition(position);
        }
    }

    private void HidePlayer()
    {
        if (playerSprites == null)
            return;

        foreach (SpriteRenderer sprite in playerSprites)
        {
            if (sprite != null)
            {
                sprite.enabled = false;
            }
        }
    }

    private void ShowPlayer()
    {
        if (playerSprites == null)
            return;

        foreach (SpriteRenderer sprite in playerSprites)
        {
            if (sprite != null)
            {
                sprite.enabled = true;
            }
        }
    }

    public void EndSequenceAtCurrentPosition()
    {
        if (!isSequenceActive)
            return;

        // Hentikan coroutine respawn jika masih berjalan.
        if (respawnCoroutine != null)
        {
            StopCoroutine(respawnCoroutine);
            respawnCoroutine = null;
        }

        isRespawning = false;
        isSequenceActive = false;

        ShowPlayer();

        // Hentikan momentum Player.
        if (playerRigidbody != null)
        {
            playerRigidbody.linearVelocity = Vector2.zero;
            playerRigidbody.angularVelocity = 0f;
        }

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }

        sequenceStartPoint = null;
    }
}