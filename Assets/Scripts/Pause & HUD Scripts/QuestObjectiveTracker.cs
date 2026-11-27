
using System;
using UnityEngine;
using TMPro;

[Serializable]
public class ObjectiveDescription
{
    public ObjectiveEntryType objectiveType;

    [Header("Quest Objective")]
    public string questID;
    public string objectiveID;

    [Header("Additional Objective")]
    public string showAfterQuestID;

    [TextArea(2, 4)]
    public string description;
}

public enum ObjectiveEntryType
{
    QuestObjective,
    AdditionalObjective
}

public class QuestObjectiveTracker : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject trackerPanel;
    [SerializeField] private TMP_Text objectiveText;

    [Header("Objective Descriptions")]
    [SerializeField] private ObjectiveDescription[] objectiveDescriptions;

    private QuestManager questManager;
    private int currentEntryIndex = -1;
    private void Start()
    {
        questManager = QuestManager.Instance;

        if (questManager == null)
        {
            Debug.LogWarning("QuestManager tidak ditemukan.");
            trackerPanel.SetActive(false);
            return;
        }

        questManager.OnObjectiveCompleted += HandleObjectiveCompleted;

        RefreshObjective();
    }
    
    private void Update()
    {
        RefreshObjective();
    }

    private void OnDestroy()
    {
        if (questManager != null)
        {
            questManager.OnObjectiveCompleted -= HandleObjectiveCompleted;
        }
    }

    private void HandleObjectiveCompleted(string objectiveID)
    {
        RefreshObjective();
    }

    
    private void RefreshObjective()
    {
        // Periksa apakah Quest Tracker boleh ditampilkan.
        if (GameplayHUDController.Instance != null &&
            !GameplayHUDController.Instance.IsQuestTrackerAllowed)
        {
            trackerPanel.SetActive(false);
            return;
        }
        
        if (questManager == null)
            return;

        QuestData activeQuest = questManager.ActiveQuest;
        QuestObjectiveData activeObjective = questManager.ActiveObjective;

        string description = null;
        int entryIndex = -1;

        // PRIORITAS 1: Quest Objective yang sedang aktif.
        if (activeQuest != null && activeObjective != null)
        {
            for (int i = 0; i < objectiveDescriptions.Length; i++)
            {
                ObjectiveDescription entry = objectiveDescriptions[i];

                if (entry == null)
                    continue;

                if (entry.objectiveType == ObjectiveEntryType.QuestObjective &&
                    entry.questID == activeQuest.QuestID &&
                    entry.objectiveID == activeObjective.ObjectiveID)
                {
                    description = entry.description;
                    entryIndex = i;
                    break;
                }
            }
        }
        // PRIORITAS 2: Additional Objective setelah quest selesai.
        else
        {
            string lastCompletedQuestID =
                questManager.LastCompletedQuestID;

            for (int i = 0; i < objectiveDescriptions.Length; i++)
            {
                ObjectiveDescription entry = objectiveDescriptions[i];

                if (entry == null ||
                    entry.objectiveType != ObjectiveEntryType.AdditionalObjective)
                {
                    continue;
                }

                // Additional Objective awal permainan.
                if (string.IsNullOrEmpty(entry.showAfterQuestID) &&
                    string.IsNullOrEmpty(lastCompletedQuestID))
                {
                    description = entry.description;
                    entryIndex = i;
                    break;
                }

                // Additional Objective setelah quest tertentu selesai.
                if (!string.IsNullOrEmpty(entry.showAfterQuestID) &&
                    entry.showAfterQuestID == lastCompletedQuestID)
                {
                    description = entry.description;
                    entryIndex = i;
                    break;
                }
            }
        }

        // Tidak ada deskripsi yang cocok.
        if (entryIndex < 0 || string.IsNullOrWhiteSpace(description))
        {
            currentEntryIndex = -1;
            trackerPanel.SetActive(false);
            return;
        }

        // Hindari pembaruan UI berulang.
        if (currentEntryIndex == entryIndex &&
            trackerPanel.activeSelf)
        {
            return;
        }

        currentEntryIndex = entryIndex;

        objectiveText.text = description;
        trackerPanel.SetActive(true);
    }


    private string GetObjectiveDescription(
        string questID,
        string objectiveID)
    {
        if (objectiveDescriptions == null)
            return null;

        foreach (ObjectiveDescription entry in objectiveDescriptions)
        {
            if (entry == null)
                continue;

            if (entry.questID == questID &&
                entry.objectiveID == objectiveID)
            {
                return entry.description;
            }
        }

        return null;
    }
}
