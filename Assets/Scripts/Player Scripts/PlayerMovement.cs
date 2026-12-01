using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;

    private Rigidbody2D rb;
    private PlayerInputActions inputActions;
    private Animator animator;

    private Vector2 moveInput;
    private bool isGrounded;
    private bool isCrouching;
    private bool movementEnabled = true;
    public bool IsMovementEnabled => movementEnabled;
    private SpriteRenderer spriteRenderer;
    private HashSet<Collider2D> groundColliders =
    new HashSet<Collider2D>();

    private const float groundNormalThreshold = 0.5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inputActions = new PlayerInputActions();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.Jump.performed += OnJump;
    }

    private void OnDisable()
    {
        inputActions.Player.Jump.performed -= OnJump;
        inputActions.Player.Disable();
    }

    private void Update()
    {
        moveInput = inputActions.Player.Move.ReadValue<Vector2>();

        if (!movementEnabled || isCrouching)
        {
            moveInput = Vector2.zero;
            animator.SetBool("IsMoving", false);
            return;
        }

        if (moveInput.x > 0.01f)
        {
            spriteRenderer.flipX = false;
        }
        else if (moveInput.x < -0.01f)
        {
            spriteRenderer.flipX = true;
        }

        animator.SetBool("IsMoving", Mathf.Abs(moveInput.x) > 0.01f);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            moveInput.x * moveSpeed,
            rb.linearVelocity.y
        );

        if (!movementEnabled)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (!movementEnabled)
        {
            return;
        }

        if (!isGrounded)
        {
            return;
        }

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpForce
        );

        isGrounded = false;

        animator.SetBool("IsGrounded", false);
        animator.SetTrigger("Jump");

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(
                AudioManager.SoundType.Jump
            );
        }
    }

    // private void OnCollisionEnter2D(Collision2D collision)
    // {
    //     if (collision.gameObject.CompareTag("Ground"))
    //     {
    //         isGrounded = true;
    //         animator.SetBool("IsGrounded", true);
    //     }
    // }

    // private void OnCollisionExit2D(Collision2D collision)
    // {
    //     if (collision.gameObject.CompareTag("Ground"))
    //     {
    //         isGrounded = false;
    //         animator.SetBool("IsGrounded", false);
    //     }
    // }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            groundColliders.Remove(collision.collider);
            RefreshGroundedState();
        }
    }

    private void UpdateGroundContact(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Ground"))
            return;

        bool hasGroundContact = false;

        // Jangan menganggap player grounded ketika sedang naik.
        if (rb.linearVelocity.y <= 0.05f)
        {
            for (int i = 0; i < collision.contactCount; i++)
            {
                ContactPoint2D contact = collision.GetContact(i);

                // Hanya kontak dari arah atas yang dianggap pijakan.
                if (contact.normal.y > groundNormalThreshold)
                {
                    hasGroundContact = true;
                    break;
                }
            }
        }

        if (hasGroundContact)
        {
            groundColliders.Add(collision.collider);
        }
        else
        {
            groundColliders.Remove(collision.collider);
        }

        RefreshGroundedState();
    }

    private void RefreshGroundedState()
    {
        isGrounded = groundColliders.Count > 0;

        animator.SetBool("IsGrounded", isGrounded);
    }


    public void SetMovementEnabled(bool enabled)
    {
        movementEnabled = enabled;

        if (!enabled)
        {
            moveInput = Vector2.zero;

            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );
        }
    }

    public void SetCrouching(bool crouching)
    {
        isCrouching = crouching;

        if (isCrouching)
        {
            moveInput = Vector2.zero;

            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );

            animator.SetBool("IsMoving", false);
        }
    }
}