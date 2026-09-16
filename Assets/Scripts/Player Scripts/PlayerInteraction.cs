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
        if (currentInteractable == null)
            return;

        currentInteractable.Interact();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        InteractableObject interactable =
            other.GetComponentInParent<InteractableObject>();

        if (interactable != null)
        {
            currentInteractable = interactable;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        InteractableObject interactable =
            other.GetComponentInParent<InteractableObject>();

        if (interactable == currentInteractable)
        {
            currentInteractable = null;
        }
    }
}