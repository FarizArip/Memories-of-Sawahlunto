using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private GameObject interactionIndicator;

    private NPCDialogue npcDialogue;

    private void Awake()
    {
        npcDialogue = GetComponent<NPCDialogue>();
    }

    private void Start()
    {
        HideInteractionIndicator();
    }

    public void Interact()
    {
        if (npcDialogue == null)
            return;

        npcDialogue.StartNPCDialogue();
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