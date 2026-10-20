using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    private PlayerInputActions inputActions;

    private InteractableObject currentInteractable;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.Interact.performed += OnInteract;
    }

    private void OnDisable()
    {
        inputActions.Player.Interact.performed -= OnInteract;
        inputActions.Player.Disable();
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        // Puzzle aktif → E tidak melakukan apa-apa
        if (PuzzleManager.Instance != null &&
            PuzzleManager.Instance.IsPuzzleActive)
        {
            return;
        }

        // Dialogue aktif → E tidak melakukan apa-apa
        if (DialogueManager.Instance != null &&
            DialogueManager.Instance.IsDialogueActive)
        {
            return;
        }

        if (currentInteractable == null)
            return;

        currentInteractable.Interact();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        InteractableObject interactable =
            other.GetComponentInParent<InteractableObject>();

        if (interactable == null)
            return;

        currentInteractable = interactable;

        // InteractableObject akan menentukan apakah indikator boleh tampil.
        currentInteractable.ShowInteractionIndicator();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        InteractableObject interactable =
            other.GetComponentInParent<InteractableObject>();

        if (interactable == null)
            return;

        if (interactable == currentInteractable)
        {
            currentInteractable.HideInteractionIndicator();
            currentInteractable = null;
        }
    }
}