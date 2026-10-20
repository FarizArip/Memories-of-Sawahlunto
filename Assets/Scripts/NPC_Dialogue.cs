using UnityEngine;

public class NPCDialogue : MonoBehaviour
{
    [Header("Dialogue Data")]
    [SerializeField] private DialogueData dialogueData;

    [Header("Quest Progress")]
    [SerializeField] private bool startsQuestAfterDialogue;
    [SerializeField] private string questIDToStart;

    [SerializeField] private bool countsAsQuestObjective;
    [SerializeField] private string questTargetID;

    public void StartNPCDialogue()
    {
        if (DialogueManager.Instance == null)
            return;

        DialogueManager.Instance.StartDialogue(dialogueData, HandleDialogueCompleted);
    }

    public bool IsQuestInteractionCompleted
    {
        get
        {
            if (!countsAsQuestObjective ||
                string.IsNullOrWhiteSpace(questTargetID) ||
                QuestManager.Instance == null)
            {
                return false;
            }

            return QuestManager.Instance.IsObjectiveCompletedForTarget(
                questTargetID,
                QuestObjectiveType.NPCInteraction
            );
        }
    }

    private void HandleDialogueCompleted()
    {
        QuestManager questManager = QuestManager.Instance;

        if (questManager == null)
            return;

        // Mulai quest setelah dialog pemberi quest selesai.
        if (startsQuestAfterDialogue)
        {
            if (string.IsNullOrWhiteSpace(questIDToStart))
            {
                Debug.LogWarning(
                    "Quest ID belum diisi pada NPC: " + name,
                    this
                );

                return;
            }

            if (!questManager.StartQuest(questIDToStart))
                return;
        }

        // Catat objektif interaksi NPC jika diaktifkan.
        if (!countsAsQuestObjective)
            return;

        if (string.IsNullOrWhiteSpace(questTargetID))
        {
            Debug.LogWarning(
                "Quest Target ID belum diisi pada NPC: " + name,
                this
            );

            return;
        }

        bool completed =
            questManager.CompleteObjectiveByTarget(
                questTargetID,
                QuestObjectiveType.NPCInteraction
            );

        // Sembunyikan indikator jika objektif berhasil diselesaikan.
        if (completed)
        {
            InteractableObject interactable =
                GetComponent<InteractableObject>();

            if (interactable != null)
                interactable.HideInteractionIndicator();
        }
    }
}