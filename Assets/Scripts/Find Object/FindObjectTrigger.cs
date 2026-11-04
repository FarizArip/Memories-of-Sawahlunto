
using UnityEngine;

public class FindObjectTrigger : MonoBehaviour
{
    [Header("Find Object")]
    [SerializeField] private FindObjectController findObjectController;

    private bool waitingForDialogue = false;

    private void OnEnable()
    {
        DialogueManager.OnDialogueFinished += HandleDialogueFinished;
    }

    private void OnDisable()
    {
        DialogueManager.OnDialogueFinished -= HandleDialogueFinished;
    }

    public void PrepareHiddenObject()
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

        if (findObjectController == null)
        {
            Debug.LogWarning(
                "FindObjectController belum dihubungkan!",
                this
            );
            return;
        }

        findObjectController.OpenPuzzle();

        Debug.Log("Hidden Object dimulai!");
    }
}
