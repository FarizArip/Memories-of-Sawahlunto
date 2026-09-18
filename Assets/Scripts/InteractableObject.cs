using UnityEngine;
using TMPro;

public class InteractableObject : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private GameObject interactionIndicator;

    [Header("Dialogue")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text[] dialogueTexts;

    private int currentDialogueIndex = 0;
    private bool dialogueActive = false;
    private bool hasInteracted = false;

    private void Start()
    {
        // Indicator aktif di awal
        if (interactionIndicator != null)
        {
            interactionIndicator.SetActive(true);
        }

        // Panel dialog mati di awal
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        // Semua dialog mati di awal
        foreach (TMP_Text dialogue in dialogueTexts)
        {
            dialogue.gameObject.SetActive(false);
        }
    }

    public void Interact()
    {
        // Memulai dialog
        if (!dialogueActive && !hasInteracted)
        {
            StartDialogue();
            return;
        }

        // Lanjut ke dialog berikutnya
        if (dialogueActive)
        {
            NextDialogue();
        }
    }

    private void StartDialogue()
    {
        dialogueActive = true;
        currentDialogueIndex = 0;

        dialoguePanel.SetActive(true);

        ShowCurrentDialogue();
    }

    private void NextDialogue()
    {
        currentDialogueIndex++;

        // Kalau sudah tidak ada dialog lagi
        if (currentDialogueIndex >= dialogueTexts.Length)
        {
            EndDialogue();
            return;
        }

        ShowCurrentDialogue();
    }

    private void ShowCurrentDialogue()
    {
        // Matikan semua text
        foreach (TMP_Text dialogue in dialogueTexts)
        {
            dialogue.gameObject.SetActive(false);
        }

        // Nyalakan dialog yang sedang aktif
        dialogueTexts[currentDialogueIndex].gameObject.SetActive(true);
    }

    private void EndDialogue()
    {
        dialogueActive = false;
        hasInteracted = true;

        dialoguePanel.SetActive(false);

        if (interactionIndicator != null)
        {
            interactionIndicator.SetActive(false);
        }
    }
}