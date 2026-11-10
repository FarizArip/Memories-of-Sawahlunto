
using UnityEngine;

public class JournalClosedDialogueTrigger : MonoBehaviour
{
    [Header("Journal")]
    [SerializeField] private JournalController journalController;

    [Header("Photo Camera")]
    [SerializeField] private PhotoCameraController photoCameraController;

    [Header("Monologue")]
    [SerializeField] private DialogueData monologueData;

    private bool hasTriggered = false;

    private void OnEnable()
    {
        if (journalController != null)
        {
            journalController.OnJournalClosed += HandleJournalClosed;
        }
        else
        {
            Debug.LogWarning(
                "JournalController belum dihubungkan!",
                this
            );
        }
    }

    private void OnDisable()
    {
        if (journalController != null)
        {
            journalController.OnJournalClosed -= HandleJournalClosed;
        }
    }

    private void HandleJournalClosed()
    {
        // Monolog hanya dimainkan satu kali.
        if (hasTriggered)
            return;

        if (photoCameraController == null ||
            monologueData == null ||
            DialogueManager.Instance == null)
        {
            Debug.LogWarning(
                "Referensi JournalClosedDialogueTrigger belum lengkap!",
                this
            );
            return;
        }

        hasTriggered = true;

        // 1. Nonaktifkan Photo Zone terlebih dahulu.
        photoCameraController.DisablePhotoZoneAfterJournal();

        Debug.Log("Photo Zone dinonaktifkan setelah jurnal ditutup.");

        // 2. Mulai monolog lanjutan Rian.
        DialogueManager.Instance.StartDialogue(
            monologueData,
            HandleMonologueCompleted
        );
    }

    private void HandleMonologueCompleted()
    {
        Debug.Log("Monolog lanjutan Rian selesai.");
    }
}
