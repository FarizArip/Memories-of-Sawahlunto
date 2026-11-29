
using System.Collections;
using UnityEngine;

public class HideNPCAfterObjective : MonoBehaviour
{
    public enum HideCondition
    {
        ObjectiveCompleted,
        EpilogueCompleted,
        PrologueCompleted
    }

    [Header("Hide Condition")]
    [SerializeField] private HideCondition hideCondition =
        HideCondition.ObjectiveCompleted;

    [Header("Quest Integration")]
    [SerializeField] private string objectiveID = "";

    private Coroutine initializationRoutine;
    private bool isSubscribed = false;

    private void OnEnable()
    {
        // Mode Epilogue tidak membutuhkan QuestManager.
        if (hideCondition == HideCondition.EpilogueCompleted)
        {
            initializationRoutine = StartCoroutine(WaitForEpilogueStatus());
            return;
        }

        if (hideCondition == HideCondition.PrologueCompleted)
        {
            initializationRoutine = StartCoroutine(WaitForPrologueStatus());
            return;
        }

        // Mekanisme Objective lama tetap dipertahankan.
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
        while (QuestManager.Instance == null)
        {
            yield return null;
        }

        QuestManager.Instance.OnObjectiveCompleted +=
            HandleObjectiveCompleted;

        isSubscribed = true;
        initializationRoutine = null;

        if (QuestManager.Instance.HasCompletedObjective(objectiveID))
        {
            HideNPC();
        }
    }

    private IEnumerator WaitForEpilogueStatus()
    {
        while (SaveManager.Instance == null ||
               SaveManager.Instance.CurrentData == null)
        {
            yield return null;
        }

        initializationRoutine = null;

        if (SaveManager.Instance.CurrentData.hasCompletedEpilogue)
        {
            HideNPC();
        }
    }

    private IEnumerator WaitForPrologueStatus()
    {
        while (SaveManager.Instance == null ||
            SaveManager.Instance.CurrentData == null)
            yield return null;

        initializationRoutine = null;

        if (SaveManager.Instance.CurrentData.hasCompletedPrologue)
            HideNPC();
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
        if (completedObjectiveID == objectiveID)
        {
            HideNPC();
        }
    }

    private void HideNPC()
    {
        gameObject.SetActive(false);
    }
}
