using UnityEngine;
using UnityEngine.Events;

public class NPCDialogue : MonoBehaviour
{
    [System.Serializable]
    private class NPCDialogueStage
    {
        [Header("Dialogue")]
        public DialogueData dialogueData;

        [Header("Quest")]
        public bool startsQuestAfterDialogue = true;
        public string questIDToStart;

        [Header("Quest Objective")]
        public bool countsAsQuestObjective;
        public string questTargetID;

        [Header("After Dialogue Event")]
        public UnityEvent onDialogueCompleted;
    }
    
    [Header("Legacy Dialogue")]
    [SerializeField] private DialogueData dialogueData;

    [Header("Legacy Quest Progress")]
    [SerializeField] private bool startsQuestAfterDialogue;
    [SerializeField] private string questIDToStart;

    [SerializeField] private bool countsAsQuestObjective;
    [SerializeField] private string questTargetID;

    [Header("Multiple Dialogue Stages")]
    [SerializeField] private bool useDialogueStages;
    [SerializeField] private NPCDialogueStage[] dialogueStages;

    public bool IsQuestInteractionCompleted
    {
        get
        {
            if (QuestManager.Instance == null)
                return false;

            // Mode lama: satu dialog dan satu konfigurasi quest.
            if (!useDialogueStages)
            {
                return IsObjectiveCompletedForTarget(
                    countsAsQuestObjective,
                    questTargetID
                );
            }

            // Jika tidak ada tahap yang tersedia, NPC belum bisa
            // menawarkan interaksi quest berikutnya.
            NPCDialogueStage stage = GetAvailableDialogueStage();

            if (stage == null)
                return true;

            return IsObjectiveCompletedForTarget(
                stage.countsAsQuestObjective,
                stage.questTargetID
            );
        }
    }

    public void StartNPCDialogue()
    {
        if (DialogueManager.Instance == null)
            return;

        // Mode beberapa tahap dialog.
        if (useDialogueStages)
        {
            NPCDialogueStage stage = GetAvailableDialogueStage();

            if (stage == null)
            {
                Debug.Log(
                    "Belum ada tahap dialog yang tersedia untuk NPC: " +
                    name,
                    this
                );
                return;
            }

            if (stage.dialogueData == null)
            {
                Debug.LogWarning(
                    "Dialogue Data belum diisi pada NPC stage: " + name,
                    this
                );
                return;
            }

            // Simpan referensi tahap untuk callback dialog ini.
            DialogueManager.Instance.StartDialogue(
                stage.dialogueData,
                () => HandleStageDialogueCompleted(stage)
            );

            return;
        }

        // Mode lama tetap berfungsi seperti sebelumnya.
        DialogueManager.Instance.StartDialogue(
            dialogueData,
            HandleDialogueCompleted
        );
    }

    private NPCDialogueStage GetAvailableDialogueStage()
    {
        QuestManager questManager = QuestManager.Instance;

        if (questManager == null || dialogueStages == null)
            return null;

        foreach (NPCDialogueStage stage in dialogueStages)
        {
            if (stage == null || stage.dialogueData == null)
                continue;

            string questID = stage.questIDToStart;

            // Jika Quest ID diisi, gunakan pemeriksaan quest
            // seperti sistem Dialogue Stage sebelumnya.
            if (!string.IsNullOrWhiteSpace(questID))
            {
                if (questManager.IsQuestCompleted(questID))
                    continue;

                if (questManager.IsQuestActive(questID))
                    continue;

                if (!questManager.CanStartQuest(questID))
                    continue;
            }
            else
            {
                // Stage tanpa Quest ID hanya diperbolehkan
                // jika tidak perlu memulai quest baru.
                if (stage.startsQuestAfterDialogue)
                    continue;

                // Jangan tawarkan dialog jika objective sudah selesai.
                if (stage.countsAsQuestObjective &&
                    IsObjectiveCompletedForTarget(
                        stage.countsAsQuestObjective,
                        stage.questTargetID))
                {
                    continue;
                }
            }

            return stage;
        }

        return null;
    }

    private bool IsObjectiveCompletedForTarget(
        bool countsAsObjective,
        string targetID)
    {
        if (!countsAsObjective ||
            string.IsNullOrWhiteSpace(targetID) ||
            QuestManager.Instance == null)
        {
            return false;
        }

        return QuestManager.Instance.IsObjectiveCompletedForTarget(
            targetID,
            QuestObjectiveType.NPCInteraction
        );
    }

    private void HandleStageDialogueCompleted(NPCDialogueStage stage)
    {
        if (stage == null)
            return;

        HandleDialogueCompleted(
            stage.startsQuestAfterDialogue,
            stage.questIDToStart,
            stage.countsAsQuestObjective,
            stage.questTargetID
        );

        stage.onDialogueCompleted?.Invoke();
    }

    private void HandleDialogueCompleted()
    {
        // Handler untuk NPC yang masih menggunakan konfigurasi lama.
        HandleDialogueCompleted(
            startsQuestAfterDialogue,
            questIDToStart,
            countsAsQuestObjective,
            questTargetID
        );
    }

    private void HandleDialogueCompleted(
        bool shouldStartQuest,
        string questID,
        bool shouldCompleteObjective,
        string targetID)
    {
        QuestManager questManager = QuestManager.Instance;

        if (questManager == null)
            return;

        // Mulai quest setelah dialog selesai jika diaktifkan.
        if (shouldStartQuest)
        {
            if (string.IsNullOrWhiteSpace(questID))
            {
                Debug.LogWarning(
                    "Quest ID belum diisi pada NPC: " + name,
                    this
                );
                return;
            }

            if (!questManager.StartQuest(questID))
                return;
        }

        // Catat objective interaksi NPC jika diperlukan.
        if (!shouldCompleteObjective)
            return;

        if (string.IsNullOrWhiteSpace(targetID))
        {
            Debug.LogWarning(
                "Quest Target ID belum diisi pada NPC: " + name,
                this
            );
            return;
        }

        bool completed = questManager.CompleteObjectiveByTarget(
            targetID,
            QuestObjectiveType.NPCInteraction
        );

        if (completed)
        {
            InteractableObject interactable =
                GetComponent<InteractableObject>();

            if (interactable != null)
                interactable.HideInteractionIndicator();
        }
    }
}
