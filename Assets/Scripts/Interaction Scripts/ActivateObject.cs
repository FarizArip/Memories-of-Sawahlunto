
using System.Collections;
using UnityEngine;

public class ActivateObjectAfterObjective : MonoBehaviour
{
    [Header("Object to Activate")]
    [SerializeField] private GameObject objectToActivate;

    [Header("Quest Integration")]
    [SerializeField] private string objectiveID = "";

    private Coroutine initializationRoutine;
    private bool isSubscribed = false;

    private void OnEnable()
    {
        if (objectToActivate != null)
        {
            // Pastikan objek belum aktif sebelum objective selesai.
            objectToActivate.SetActive(false);
        }

        if (string.IsNullOrWhiteSpace(objectiveID))
        {
            Debug.LogWarning(
                "Objective ID belum diisi!",
                this
            );
            return;
        }

        initializationRoutine =
            StartCoroutine(WaitForQuestManager());
    }

    private IEnumerator WaitForQuestManager()
    {
        // Menunggu sampai QuestManager tersedia.
        while (QuestManager.Instance == null)
        {
            yield return null;
        }

        // Mendengarkan event penyelesaian objective.
        QuestManager.Instance.OnObjectiveCompleted +=
            HandleObjectiveCompleted;

        isSubscribed = true;
        initializationRoutine = null;

        // Memeriksa progress yang sudah tersimpan.
        if (QuestManager.Instance.HasCompletedObjective(objectiveID))
        {
            ActivateTarget();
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
        if (completedObjectiveID == objectiveID)
        {
            ActivateTarget();
        }
    }

    private void ActivateTarget()
    {
        if (objectToActivate == null)
        {
            Debug.LogWarning(
                "Object To Activate belum dihubungkan!",
                this
            );
            return;
        }

        objectToActivate.SetActive(true);

        Debug.Log(
            "GameObject berhasil diaktifkan setelah objective selesai: " +
            objectiveID,
            this
        );
    }
}
