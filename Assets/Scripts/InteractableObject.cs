using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private GameObject interactionIndicator;

    private NPCDialogue npcDialogue;
    private PuzzleInteractable puzzleInteractable;
    private HazardSequenceTrigger hazardSequenceTrigger;

    private void Awake()
    {
        npcDialogue = GetComponent<NPCDialogue>();
        puzzleInteractable = GetComponent<PuzzleInteractable>();
        hazardSequenceTrigger = GetComponent<HazardSequenceTrigger>();
    }

    private void Start()
    {
        HideInteractionIndicator();
    }

    public void Interact()
    {
        if (DialogueManager.Instance != null &&
            DialogueManager.Instance.IsDialogueActive)
        {
            return;
        }

        if (npcDialogue != null)
        {
            if (hazardSequenceTrigger != null)
            {
                hazardSequenceTrigger.PrepareHazardSequence();
            }

            npcDialogue.StartNPCDialogue();
            return;
        }

        if (puzzleInteractable != null)
        {
            puzzleInteractable.StartPuzzle();
            return;
        }
    }

    public void ShowInteractionIndicator()
    {
        if (interactionIndicator != null)
        {
            interactionIndicator.SetActive(true);
        }
    }

    public void HideInteractionIndicator()
    {
        if (interactionIndicator != null)
        {
            interactionIndicator.SetActive(false);
        }
    }
}