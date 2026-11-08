using UnityEngine;

public class MuseumEntrance : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Rigidbody2D playerRigidbody;

    [Header("Museum Interior")]
    [SerializeField] private Transform interiorSpawnPoint;

    [Header("Camera")]
    [SerializeField] private CameraFollow cameraFollow;

    [Header("Fade Transition")]
    [SerializeField] private ScreenFader screenFader;

    private bool waitingForDialogue = false;

    private void OnEnable()
    {
        DialogueManager.OnDialogueFinished += HandleDialogueFinished;
    }

    private void OnDisable()
    {
        DialogueManager.OnDialogueFinished -= HandleDialogueFinished;
    }

    public void PrepareMuseumEntrance()
    {
        if (waitingForDialogue)
            return;

        waitingForDialogue = true;
    }

    private void HandleDialogueFinished()
    {
        if (!waitingForDialogue)
            return;

        waitingForDialogue = false;

        if (playerRigidbody == null ||
            interiorSpawnPoint == null ||
            cameraFollow == null)
        {
            Debug.LogWarning(
                "Referensi MuseumEntrance belum lengkap!",
                this
            );
            return;
        }
        
        screenFader.PlayTransition(
            TeleportPlayerToInterior
        );

        // // Hentikan kecepatan Player.
        // playerRigidbody.linearVelocity = Vector2.zero;

        // // Pindahkan Player ke interior museum.
        // playerRigidbody.position = new Vector2(
        //     interiorSpawnPoint.position.x,
        //     interiorSpawnPoint.position.y
        // );

        // // Pindahkan kamera langsung ke posisi interior.
        // cameraFollow.SnapToPosition(
        //     interiorSpawnPoint.position
        // );

        Debug.Log("Player berhasil memasuki interior museum!");
    }

    private void TeleportPlayerToInterior()
    {
        // Hentikan kecepatan Player.
        playerRigidbody.linearVelocity = Vector2.zero;

        // Pindahkan Player.
        playerRigidbody.position = new Vector2(
            interiorSpawnPoint.position.x,
            interiorSpawnPoint.position.y
        );

        // Pindahkan kamera.
        cameraFollow.SnapToPosition(
            interiorSpawnPoint.position
        );

        // Simpan status bahwa Player sudah memasuki museum.
        if (SaveManager.Instance != null &&
            SaveManager.Instance.CurrentData != null)
        {
            SaveManager.Instance.CurrentData.hasEnteredMuseum = true;

            SaveManager.Instance.SaveProgress();

            Debug.Log("Status kunjungan museum berhasil disimpan!");
        }
        else
        {
            Debug.LogWarning(
                "SaveManager atau SaveData belum tersedia!",
                this
            );
        }

        Debug.Log(
            "Player berhasil memasuki interior museum!"
        );
    }
}
