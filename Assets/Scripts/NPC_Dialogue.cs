using UnityEngine;

public class NPCDialogue : MonoBehaviour
{
    [SerializeField] private DialogueData dialogueData;

    public void StartNPCDialogue()
    {
        if (DialogueManager.Instance == null)
            return;

        DialogueManager.Instance.StartDialogue(dialogueData);
    }
}