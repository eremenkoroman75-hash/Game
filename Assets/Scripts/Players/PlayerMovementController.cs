using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementController : MonoBehaviour
{
    private static readonly int IsRunning = Animator.StringToHash("IsRunning");
    private static readonly int IsJumping = Animator.StringToHash("IsJumping");
    public Animator animator;
    public LayerMask layerMask;
    public Transform groundChecker;
    public float speed = 20;
    public float jumpForce = 7;
    public float jumpTime = 0.5f;

    private new Rigidbody2D rigidbody;
    private InputSystem_Actions input;
    private SpriteRenderer spriteRenderer;
    private bool isJumping;
    private float jumpCounter;
    private float moveDirectionX;
    private float groundRadius = 0.2f;

    public void Awake()
    {
        input = new InputSystem_Actions();
        rigidbody = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        input.Player.Move.performed += ctx => Move(ctx.ReadValue<float>());
        input.Player.Move.canceled += _ => Move(0);
        input.Player.Jump.performed += _ => isJumping = IsGrounded();
        input.Player.Jump.canceled += _ => isJumping = false;
    }

    public void FixedUpdate()
    {
        // rigidbody.AddForce(new Vector2(moveDirectionX * speed * Time.fixedDeltaTime,
        //     rigidbody.linearVelocity.y));
        rigidbody.linearVelocity = new Vector2(moveDirectionX * speed * Time.fixedDeltaTime,
            rigidbody.linearVelocity.y);
    }

    public void Update()
    {
        var isGrounded = IsGrounded();
        animator.SetBool(IsJumping, !isGrounded);
        if (isGrounded) jumpCounter = 0;
        if (isJumping) TryJump();
    }

    private void Move(float axis)
    {
        spriteRenderer.flipX = axis < 0;
        animator.SetBool(IsRunning, axis != 0);
        moveDirectionX = axis * speed;
    }

    private void TryJump()
    {
        if (jumpCounter > jumpTime) return;
        rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, jumpForce);
        jumpCounter += Time.deltaTime;
    }

    private bool IsGrounded() => 
        Physics2D.OverlapCircle(groundChecker.position, groundRadius, layerMask);

    private void OnEnable() => input.Enable();
    private void OnDisable() => input.Disable();
}