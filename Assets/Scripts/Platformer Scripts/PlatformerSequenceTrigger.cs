using UnityEngine;

public class PlatformingSequenceTrigger : MonoBehaviour
{
    [Header("Platforming Manager")]
    [SerializeField] private PlatformingManager platformingManager;

    private bool waitingForDialogue = false;

    private void OnEnable()
    {
        DialogueManager.OnDialogueFinished += HandleDialogueFinished;
    }

    private void OnDisable()
    {
        DialogueManager.OnDialogueFinished -= HandleDialogueFinished;
    }

    public void PreparePlatformingSequence()
    {
        if (waitingForDialogue)
            return;

        waitingForDialogue = true;
    }

    private void HandleDialogueFinished()
    {
        if (!waitingForDialogue)
            return;

        waitingForDialogue = false;

        if (platformingManager == null)
        {
            Debug.LogWarning(
                "[PlatformingSequenceTrigger] PlatformingManager belum dihubungkan!",
                this
            );
            return;
        }

        platformingManager.StartPlatformingSequence();
    }
}