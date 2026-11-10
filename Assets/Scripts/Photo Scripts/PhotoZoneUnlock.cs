
using UnityEngine;

public class PhotoZoneUnlockTrigger : MonoBehaviour
{
    [Header("Photo Zone")]
    [SerializeField] private PhotoZoneTrigger photoZone;

    [Header("Quest Integration")]
    [SerializeField] private string photoObjectiveID = "";

    private bool waitingForDialogue = false;

    private void OnEnable()
    {
        DialogueManager.OnDialogueFinished += HandleDialogueFinished;
    }

    private void OnDisable()
    {
        DialogueManager.OnDialogueFinished -= HandleDialogueFinished;
    }

    // Dipanggil sebelum NPCDialogue memulai dialog Rian.
    public void PreparePhotoZoneUnlock()
    {
        if (waitingForDialogue)
            return;

        // Jangan membuka kembali Photo Zone jika foto sudah diambil.
        if (QuestManager.Instance != null &&
            !string.IsNullOrWhiteSpace(photoObjectiveID) &&
            QuestManager.Instance.HasCompletedObjective(photoObjectiveID))
        {
            Debug.Log("Photo Objective sudah selesai.", this);
            return;
        }

        waitingForDialogue = true;
    }

    private void HandleDialogueFinished()
    {   
        if (!waitingForDialogue)
            return;

        waitingForDialogue = false;

        if (photoZone == null)
        {
            Debug.LogWarning(
                "Photo Zone belum dihubungkan!",
                this
            );
            return;
        }

        // Aktifkan area pengambilan foto setelah monolog selesai.
        photoZone.gameObject.SetActive(true);
    }
}
