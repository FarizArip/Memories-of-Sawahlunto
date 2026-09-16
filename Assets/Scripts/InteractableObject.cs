using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private GameObject interactionIndicator;

    private bool hasInteracted = false;

    private void Start()
    {
        if (interactionIndicator != null)
        {
            interactionIndicator.SetActive(true);
        }
    }

    public void Interact()
    {
        if (hasInteracted)
            return;

        hasInteracted = true;

        if (interactionIndicator != null)
        {
            interactionIndicator.SetActive(false);
        }
    }
}