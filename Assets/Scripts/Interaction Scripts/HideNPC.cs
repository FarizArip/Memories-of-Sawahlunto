
using System.Collections;
using UnityEngine;

public class HideNPCAfterObjective : MonoBehaviour
{
    [Header("Quest Integration")]
    [SerializeField] private string objectiveID = "";

    private Coroutine initializationRoutine;
    private bool isSubscribed = false;

    private void OnEnable()
    {
        if (string.IsNullOrEmpty(objectiveID))
        {
            Debug.LogWarning("Objective ID belum diisi!", this);
            return;
        }

        initializationRoutine = StartCoroutine(
            WaitForQuestManager()
        );
    }

    private IEnumerator WaitForQuestManager()
    {
        // Menunggu sampai QuestManager tersedia.
        while (QuestManager.Instance == null)
        {
            yield return null;
        }

        // Mendaftarkan event.
        QuestManager.Instance.OnObjectiveCompleted +=
            HandleObjectiveCompleted;

        isSubscribed = true;
        initializationRoutine = null;

        // Memeriksa progress yang sudah tersimpan.
        if (QuestManager.Instance.HasCompletedObjective(objectiveID))
        {
            HideNPC();
        }
    }

    private void OnDisable()
    {
        if (initializationRoutine != null)
        {
            StopCoroutine(initializationRoutine);
            initializationRoutine = null;
        }

        if (isSubscribed && QuestManager.Instance != null)
        {
            QuestManager.Instance.OnObjectiveCompleted -=
                HandleObjectiveCompleted;
        }

        isSubscribed = false;
    }

    private void HandleObjectiveCompleted(string completedObjectiveID)
    {
        Debug.Log(
            "Objective event diterima: " + completedObjectiveID,
            this
        );

        if (completedObjectiveID == objectiveID)
        {
            HideNPC();
        }
    }

    private void HideNPC()
    {
        Debug.Log(
            "NPC menghilang karena objective selesai: " + objectiveID,
            this
        );

        gameObject.SetActive(false);
    }
}
