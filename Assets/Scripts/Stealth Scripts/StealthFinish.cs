
using UnityEngine;

public class StealthEndpoint : MonoBehaviour
{
    [Header("Quest Integration")]
    [SerializeField] private string questObjectiveID = "MAP2_STEALTH";

    [Header("Completion Handler")]
    [SerializeField] private GameplayCompletionHandler completionHandler;

    private bool isCompleted;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCompleted)
            return;

        PlayerMovement playerMovement =
            other.GetComponentInParent<PlayerMovement>();

        if (playerMovement == null)
            return;

        if (completionHandler == null)
        {
            Debug.LogWarning(
                "[StealthEndpoint] GameplayCompletionHandler belum dihubungkan!",
                this
            );
            return;
        }

        isCompleted = true;

        // Selesaikan objective Stealth.
        if (QuestManager.Instance != null)
        {
            if (!QuestManager.Instance.HasCompletedObjective(questObjectiveID))
            {
                bool objectiveCompleted =
                    QuestManager.Instance.CompleteObjective(questObjectiveID);

                if (!objectiveCompleted)
                {
                    Debug.LogWarning(
                        "[StealthEndpoint] Objective gagal diselesaikan: "
                        + questObjectiveID,
                        this
                    );
                }
            }
        }
        else
        {
            Debug.LogWarning(
                "[StealthEndpoint] QuestManager tidak ditemukan!",
                this
            );
        }

        // Putar SFX Gameplay Success.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(
                AudioManager.SoundType.GameplaySuccess
            );
        }

        // Jalankan proses penyelesaian gameplay.
        completionHandler.CompleteGameplay();
    }
}
