using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public enum PlayerState
    {
        Idle = 0,
        Walk = 1,
        Jump = 2
    }

    private Animator animator;
    private CharacterController controller;
    private Transform spriteRoot;

    public Transform GroundCheck;

    [Header("Movement")]
    public float moveSpeed = 7f;
    public float jumpForce = 8f;
    public float gravity = -20f;

    [Header("Runtime")]
    public PlayerState currentState = PlayerState.Idle;

    Vector2 moveInput;
    float verticalVelocity;
    bool isGrounded;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        spriteRoot = transform;
    }

    void Update()
    {
        isGrounded = Physics.CheckSphere(GroundCheck.position, 0.1f, LayerMask.GetMask("Ground"));

        if (isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f; // keeps controller grounded

        // gravity
        verticalVelocity += gravity * Time.deltaTime;

        // movement vector
        Vector3 move = new Vector3(moveInput.x * moveSpeed, verticalVelocity, 0f);
        controller.Move(move * Time.deltaTime);

        UpdateAnimator();
    }

    // ---------- INPUT ----------

    public void OnMoveInput(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();


        if (Mathf.Abs(moveInput.x) > 0.01f)
        {
            if (moveInput.x > 0)
            {
                spriteRoot.rotation = Quaternion.Euler(0f, 90f, 0f);
            }
            else
            {
                spriteRoot.rotation = Quaternion.Euler(0f, -90f, 0f);
            }
        }

        if (isGrounded)
        {
            if (Mathf.Abs(moveInput.x) > 0.01f)
                SetState(PlayerState.Walk);
            else
                SetState(PlayerState.Idle);
        }
    }

    public void OnJumpInput(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        if (isGrounded)
        {
            verticalVelocity = jumpForce;
            SetState(PlayerState.Jump);
        }
    }

    // ---------- STATE / ANIMATION ----------

    public void SetState(PlayerState newState)
    {
        if (newState == currentState) return;
        currentState = newState;

        if (animator != null)
            animator.SetInteger("state", (int)currentState);
    }

    void UpdateAnimator()
    {
        if (animator == null) return;

        if (isGrounded)
        {
            if (Mathf.Abs(moveInput.x) > 0.1f)
                SetState(PlayerState.Walk);
            else
                SetState(PlayerState.Idle);
        }
        else
        {
            SetState(PlayerState.Jump);
        }
    }
}
