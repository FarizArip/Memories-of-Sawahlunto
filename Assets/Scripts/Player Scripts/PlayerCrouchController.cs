
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCrouchController : MonoBehaviour
{
    private PlayerInputActions inputActions;
    private Animator animator;
    private PlayerMovement playerMovement;

    private bool isCrouching;
    public bool IsCrouching => isCrouching;
    private bool isInsideHidingArea;
    public bool IsInsideHidingArea => isInsideHidingArea;

    private void Awake()
    {
        inputActions = new PlayerInputActions();

        animator = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();

        isCrouching = animator.GetBool("IsCrouching");
    }

    private void OnEnable()
    {
        inputActions.Player.Crouch.performed += OnCrouch;
        inputActions.Player.Crouch.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Crouch.performed -= OnCrouch;
        inputActions.Player.Crouch.Disable();
    }

    private void OnCrouch(InputAction.CallbackContext context)
    {
        if (!playerMovement.IsMovementEnabled)
        {
            return;
        }

        isCrouching = !isCrouching;
        animator.SetBool("IsCrouching", isCrouching);

        if (isCrouching)
        {
            // Rian mulai jongkok, pergerakan langsung dikunci.
            playerMovement.SetCrouching(true);
        }
    }

    public void OnCrouchUpFinished()
    {
        if (!isCrouching)
        {
            playerMovement.SetCrouching(false);
        }
    }

    public void ResetCrouch()
    {
        isCrouching = false;
        isInsideHidingArea = false;

        animator.SetBool("IsCrouching", false);

        playerMovement.SetCrouching(false);
    }

    public void SetInsideHidingArea(bool inside)
    {
        isInsideHidingArea = inside;
    }
}
