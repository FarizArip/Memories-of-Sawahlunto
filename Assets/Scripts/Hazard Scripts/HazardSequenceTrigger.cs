using UnityEngine;

public class HazardSequenceTrigger : MonoBehaviour
{
    private bool waitingForDialogue = false;

    private void OnEnable()
    {
        DialogueManager.OnDialogueFinished += HandleDialogueFinished;
    }

    private void OnDisable()
    {
        DialogueManager.OnDialogueFinished -= HandleDialogueFinished;
    }

    public void PrepareHazardSequence()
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

        HazardSequenceController controller =
            HazardSequenceController.Instance;

        if (controller == null)
            return;

        controller.StartHazardSequence();
    }
}