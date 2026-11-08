using System.Collections;
using UnityEngine;

public class DisableInteractionAfterObjective : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Collider2D interactionTrigger;
    [SerializeField] private InteractableObject interactableObject;

    [Header("Quest Integration")]
    [SerializeField] private string objectiveID = "";

    private Coroutine initializationRoutine;
    private bool isSubscribed = false;

    private void Awake()
    {
        if (interactableObject == null)
        {
            interactableObject =
                GetComponentInParent<InteractableObject>();
        }
    }

    private void OnEnable()
    {
        if (string.IsNullOrWhiteSpace(objectiveID))
        {
            Debug.LogWarning(
                "Objective ID belum diisi!",
                this
            );
            return;
        }

        initializationRoutine =
            StartCoroutine(Initialize());
    }

    private IEnumerator Initialize()
    {
        // Menunggu QuestManager tersedia.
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
            DisableInteraction();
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
            DisableInteraction();
        }
    }

    private void DisableInteraction()
    {
        // Sembunyikan indikator yang mungkin sedang terlihat.
        if (interactableObject != null)
        {
            interactableObject.HideInteractionIndicator();
        }

        // Nonaktifkan hanya Interaction Trigger.
        if (interactionTrigger != null)
        {
            interactionTrigger.enabled = false;

            Debug.Log(
                "Interaction Trigger dinonaktifkan: " + objectiveID,
                this
            );
        }
        else
        {
            Debug.LogWarning(
                "Interaction Trigger belum dihubungkan!",
                this
            );
        }
    }
}
