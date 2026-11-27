using System;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class JournalController : MonoBehaviour
{
    [Header("Journal UI")]
    [SerializeField] private GameObject journalPanel;

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Input")]
    [SerializeField] private InputActionReference nextAction;

    [Header("Journal Content")]
    [SerializeField] private JournalData journalEntryData;
    [SerializeField] private TMP_Text journalTitleText;
    [SerializeField] private TMP_Text journalContentText;

    [Header("Typewriter")]
    [SerializeField] private TypewriterEffect typewriterEffect;

    public bool IsJournalOpen { get; private set; }
    public event Action OnJournalClosed;

    private bool enabledNextActionHere;
    private bool playerMovementLockedByJournal;

    private void Awake()
    {
        if (journalPanel != null)
        {
            journalPanel.SetActive(false);
        }

        IsJournalOpen = false;
    }

    private void OnEnable()
    {
        if (nextAction != null && nextAction.action != null)
        {
            InputAction action = nextAction.action;

            action.performed += OnNextPerformed;

            // Aktifkan action hanya jika belum aktif.
            if (!action.enabled)
            {
                action.Enable();
                enabledNextActionHere = true;
            }
        }
        else
        {
            Debug.LogWarning(
                "Next Action belum dihubungkan pada JournalController.",
                this
            );
        }
    }

    private void OnDisable()
    {
        if (nextAction != null && nextAction.action != null)
        {
            nextAction.action.performed -= OnNextPerformed;

            if (enabledNextActionHere)
            {
                nextAction.action.Disable();
            }
        }

        enabledNextActionHere = false;

        if (journalPanel != null)
        {
            journalPanel.SetActive(false);
        }

        IsJournalOpen = false;

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetJournalOpen(false);
        }
        
        RestorePlayerMovement();
    }

    private void UpdateJournalContent()
    {
        if (journalEntryData == null)
        {
            Debug.LogWarning(
                "Journal Entry Data belum dihubungkan.",
                this
            );
            return;
        }

        if (journalTitleText != null)
        {
            journalTitleText.text = journalEntryData.JournalTitle;
        }

        if (journalContentText != null)
        {
            journalContentText.text = journalEntryData.JournalContent;
        }
    }

    // Dipanggil oleh PhotoCameraController setelah foto selesai diambil.
    public void OpenJournal()
    {
        if (journalPanel == null)
        {
            Debug.LogWarning(
                "Journal Panel belum dihubungkan.",
                this
            );
            return;
        }

        if (IsJournalOpen)
            return;

        if (DialogueManager.Instance != null &&
            DialogueManager.Instance.IsDialogueActive)
        {
            return;
        }

        UpdateJournalContent();

        journalPanel.SetActive(true);
        IsJournalOpen = true;

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetJournalOpen(true);
        }

        if (typewriterEffect != null)
        {
            typewriterEffect.Play(journalContentText, AudioManager.SoundType.JournalWriting);
        }

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(false);
            playerMovementLockedByJournal = true;
        }

        Debug.Log("Jurnal dibuka.");
    }

    // Space / Next menutup jurnal ketika jurnal sedang terbuka.
    private void OnNextPerformed(InputAction.CallbackContext context)
    {
        if (!IsJournalOpen)
            return;

        // Jika teks masih mengetik, tampilkan seluruh teks dahulu.
        if (typewriterEffect != null && typewriterEffect.Skip())
            return;

        CloseJournal();
    }

    public void CloseJournal()
    {
        if (typewriterEffect != null)
        {
            typewriterEffect.StopAndShowAll();
        }
        
        if (!IsJournalOpen)
            return;

        if (journalPanel != null)
        {
            journalPanel.SetActive(false);
        }

        IsJournalOpen = false;

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetJournalOpen(false);
        }

        RestorePlayerMovement();

        Debug.Log("Jurnal ditutup.");

        // Memberitahu sistem lain bahwa jurnal telah ditutup.
        OnJournalClosed?.Invoke();
    }

    private void RestorePlayerMovement()
    {
        if (!playerMovementLockedByJournal)
            return;

        if (playerMovement != null &&
            (DialogueManager.Instance == null ||
             !DialogueManager.Instance.IsDialogueActive))
        {
            playerMovement.SetMovementEnabled(true);
            playerMovementLockedByJournal = false;
        }
    }
}
