
using UnityEngine;

public class StealthSequenceTrigger : MonoBehaviour
{
    [Header("Stealth Manager")]
    [SerializeField] private StealthModeManager stealthModeManager;

    private bool waitingForDialogue = false;

    private void OnEnable()
    {
        DialogueManager.OnDialogueFinished += HandleDialogueFinished;
    }

    private void OnDisable()
    {
        DialogueManager.OnDialogueFinished -= HandleDialogueFinished;
    }

    public void PrepareStealthSequence()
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

        if (stealthModeManager == null)
        {
            Debug.LogWarning(
                "[StealthSequenceTrigger] StealthModeManager belum dihubungkan!",
                this
            );
            return;
        }

        stealthModeManager.StartStealthSequence();
    }
}
