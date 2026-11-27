using System;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }
    public event Action<string> OnObjectiveCompleted;

    [Header("Quest Sequence")]
    [Tooltip("Urutkan QuestData dari quest pertama hingga terakhir.")]
    [SerializeField] private QuestData[] questSequence;

    private QuestSaveData SaveData
    {
        get
        {
            if (SaveManager.Instance == null)
                return null;

            return SaveManager.Instance.CurrentData;
        }
    }

    // Quest yang sedang aktif.
    public QuestData ActiveQuest
    {
        get
        {
            QuestSaveData data = SaveData;

            if (data == null || string.IsNullOrEmpty(data.activeQuestID))
                return null;

            return GetQuestByID(data.activeQuestID);
        }
    }

    // Objective yang sedang aktif.
    public QuestObjectiveData ActiveObjective
    {
        get
        {
            QuestData activeQuest = ActiveQuest;

            if (activeQuest == null)
                return null;

            return GetNextIncompleteObjective(activeQuest);
        }
    }

    // Mengambil Quest ID terakhir yang berhasil diselesaikan.
    public string LastCompletedQuestID
    {
        get
        {
            QuestSaveData data = SaveData;

            if (data == null ||
                data.completedQuestIDs == null ||
                data.completedQuestIDs.Count == 0)
            {
                return null;
            }

            return data.completedQuestIDs[
                data.completedQuestIDs.Count - 1
            ];
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // Memulai quest jika quest tersebut merupakan
    // quest berikutnya dalam urutan.
    public bool StartQuest(string questID)
    {
        QuestSaveData data = SaveData;

        if (data == null || string.IsNullOrEmpty(questID))
        {
            Debug.LogWarning("Quest tidak dapat dimulai: data tidak tersedia.");
            return false;
        }

        if (IsQuestCompleted(questID))
        {
            Debug.Log("Quest ini sudah selesai: " + questID);
            return false;
        }

        // Jika sudah ada quest aktif, jangan menggantinya.
        if (!string.IsNullOrEmpty(data.activeQuestID))
        {
            if (data.activeQuestID == questID)
                return true;

            Debug.LogWarning(
                "Selesaikan quest aktif terlebih dahulu: " +
                data.activeQuestID
            );

            return false;
        }

        QuestData nextQuest = GetNextQuestInSequence();

        if (nextQuest == null || nextQuest.QuestID != questID)
        {
            Debug.LogWarning(
                "Quest belum tersedia atau bukan urutan berikutnya: " +
                questID
            );

            return false;
        }

        data.activeQuestID = questID;
        SaveManager.Instance.SaveProgress();

        Debug.Log("Quest dimulai: " + nextQuest.QuestTitle);
        return true;
    }

    // Menandai objektif selesai berdasarkan Objective ID.
    // Hanya objektif berikutnya yang boleh diselesaikan.
    public bool CompleteObjective(string objectiveID)
    {
        QuestSaveData data = SaveData;
        QuestData activeQuest = ActiveQuest;

        if (data == null || activeQuest == null)
        {
            Debug.LogWarning("Tidak ada quest aktif untuk diperbarui.");
            return false;
        }

        if (string.IsNullOrEmpty(objectiveID))
            return false;

        if (HasCompletedObjective(objectiveID))
        {
            Debug.Log("Objektif sudah pernah diselesaikan: " + objectiveID);
            return false;
        }

        QuestObjectiveData requestedObjective = null;

        foreach (QuestObjectiveData objective in activeQuest.Objectives)
        {
            if (objective != null && objective.ObjectiveID == objectiveID)
            {
                requestedObjective = objective;
                break;
            }
        }

        if (requestedObjective == null)
        {
            Debug.LogWarning(
                "Objektif tidak ditemukan pada quest aktif: " + objectiveID
            );

            return false;
        }

        QuestObjectiveData nextObjective =
            GetNextIncompleteObjective(activeQuest);

        if (nextObjective == null ||
            nextObjective.ObjectiveID != objectiveID)
        {
            Debug.LogWarning(
                "Objektif belum bisa diselesaikan. Tahapan berikutnya: " +
                (nextObjective != null
                    ? nextObjective.ObjectiveID
                    : "tidak ada")
            );

            return false;
        }

        data.completedObjectiveIDs.Add(objectiveID);

        Debug.Log("Objektif selesai: " + objectiveID);

        // Jika semua objektif selesai, quest juga selesai.
        if (AreAllObjectivesCompleted(activeQuest))
        {
            if (!data.completedQuestIDs.Contains(activeQuest.QuestID))
            {
                data.completedQuestIDs.Add(activeQuest.QuestID);
            }

            data.activeQuestID = "";

            Debug.Log("Quest selesai: " + activeQuest.QuestTitle);
        }

        SaveManager.Instance.SaveProgress();

        // Memberitahu sistem lain bahwa objective selesai.
        OnObjectiveCompleted?.Invoke(objectiveID);
        
        return true;
    }

    // Alternatif untuk gameplay yang mengenali objek berdasarkan Target ID.
    // Contoh: NPC_MARKET_01 atau MARKET_HAZARD_01.
    public bool CompleteObjectiveByTarget(
        string targetID,
        QuestObjectiveType objectiveType)
    {
        QuestData activeQuest = ActiveQuest;

        if (activeQuest == null ||
            string.IsNullOrEmpty(targetID) ||
            activeQuest.Objectives == null)
        {
            return false;
        }

        foreach (QuestObjectiveData objective in activeQuest.Objectives)
        {
            if (objective == null)
                continue;

            if (objective.TargetID == targetID &&
                objective.ObjectiveType == objectiveType &&
                !HasCompletedObjective(objective.ObjectiveID))
            {
                return CompleteObjective(objective.ObjectiveID);
            }
        }

        return false;
    }

    // Memeriksa apakah Objective ID sudah selesai.
    public bool HasCompletedObjective(string objectiveID)
    {
        QuestSaveData data = SaveData;

        return data != null &&
               data.completedObjectiveIDs != null &&
               data.completedObjectiveIDs.Contains(objectiveID);
    }

    // Memeriksa apakah quest sudah selesai.
    public bool IsQuestCompleted(string questID)
    {
        QuestSaveData data = SaveData;

        return data != null &&
               data.completedQuestIDs != null &&
               data.completedQuestIDs.Contains(questID);
    }

    // Memeriksa apakah quest sedang aktif.
    public bool IsQuestActive(string questID)
    {
        QuestSaveData data = SaveData;

        return data != null &&
               data.activeQuestID == questID;
    }

    // Memeriksa apakah suatu quest boleh dimulai.
    public bool CanStartQuest(string questID)
    {
        QuestSaveData data = SaveData;

        if (data == null || string.IsNullOrEmpty(questID))
            return false;

        if (IsQuestCompleted(questID))
            return false;

        if (!string.IsNullOrEmpty(data.activeQuestID))
            return data.activeQuestID == questID;

        QuestData nextQuest = GetNextQuestInSequence();

        return nextQuest != null && nextQuest.QuestID == questID;
    }

    // Memeriksa apakah objektif untuk target tertentu sudah selesai.
    // Bisa digunakan untuk NPC atau hazard dari quest mana pun.
    public bool IsObjectiveCompletedForTarget(
        string targetID,
        QuestObjectiveType objectiveType)
    {
        if (string.IsNullOrEmpty(targetID) || questSequence == null)
            return false;

        foreach (QuestData quest in questSequence)
        {
            if (quest == null || quest.Objectives == null)
                continue;

            foreach (QuestObjectiveData objective in quest.Objectives)
            {
                if (objective == null)
                    continue;

                if (objective.TargetID == targetID &&
                    objective.ObjectiveType == objectiveType &&
                    HasCompletedObjective(objective.ObjectiveID))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private QuestData GetNextQuestInSequence()
    {
        if (questSequence == null)
            return null;

        foreach (QuestData quest in questSequence)
        {
            if (quest != null && !IsQuestCompleted(quest.QuestID))
                return quest;
        }

        return null;
    }

    private QuestData GetQuestByID(string questID)
    {
        if (questSequence == null)
            return null;

        foreach (QuestData quest in questSequence)
        {
            if (quest != null && quest.QuestID == questID)
                return quest;
        }

        return null;
    }

    // Mengambil objektif belum selesai yang paling awal.
    private QuestObjectiveData GetNextIncompleteObjective(QuestData quest)
    {
        if (quest == null || quest.Objectives == null)
            return null;

        foreach (QuestObjectiveData objective in quest.Objectives)
        {
            if (objective == null ||
                string.IsNullOrEmpty(objective.ObjectiveID))
            {
                continue;
            }

            if (!HasCompletedObjective(objective.ObjectiveID))
                return objective;
        }

        return null;
    }

    private bool AreAllObjectivesCompleted(QuestData quest)
    {
        if (quest == null || quest.Objectives == null)
            return false;

        int validObjectiveCount = 0;

        foreach (QuestObjectiveData objective in quest.Objectives)
        {
            if (objective == null ||
                string.IsNullOrEmpty(objective.ObjectiveID))
            {
                continue;
            }

            validObjectiveCount++;

            if (!HasCompletedObjective(objective.ObjectiveID))
                return false;
        }

        // Quest tanpa objektif tidak otomatis dianggap selesai.
        return validObjectiveCount > 0;
    }
}
