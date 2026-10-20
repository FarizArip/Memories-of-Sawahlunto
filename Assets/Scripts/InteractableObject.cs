using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private GameObject interactionIndicator;

    private NPCDialogue npcDialogue;
    private PuzzleInteractable puzzleInteractable;
    private HazardSequenceTrigger hazardSequenceTrigger;
    private StoryCutsceneTrigger storyCutsceneTrigger;

    private void Awake()
    {
        npcDialogue = GetComponent<NPCDialogue>();
        puzzleInteractable = GetComponent<PuzzleInteractable>();
        hazardSequenceTrigger = GetComponent<HazardSequenceTrigger>();
        storyCutsceneTrigger = GetComponent<StoryCutsceneTrigger>();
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

        if (IsCompletedQuestNPC())
        {
            HideInteractionIndicator();
            return;
        }

        if (interactionIndicator != null)
        {
            interactionIndicator.SetActive(true);
        }

        // Jika NPC memiliki StoryCutsceneTrigger,
        // langsung jalankan cutscene.
        if (storyCutsceneTrigger != null)
        {
            storyCutsceneTrigger.PlayCutscene();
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
        if (IsCompletedQuestNPC())
            return;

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

    private bool IsCompletedQuestNPC()
    {
        return npcDialogue != null &&
            hazardSequenceTrigger == null &&
            storyCutsceneTrigger == null &&
            npcDialogue.IsQuestInteractionCompleted;
    }
}