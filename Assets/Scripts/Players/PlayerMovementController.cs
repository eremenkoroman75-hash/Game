using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementController : MonoBehaviour
{
    private static readonly int IsRunning = Animator.StringToHash("IsRunning");
    private static readonly int IsJumping = Animator.StringToHash("IsJumping");
    private Animator animator;
    [SerializeField] private LayerMask Ground;
    [SerializeField] private Transform groundChecker;
    [SerializeField] private float speed = 10;
    [SerializeField] private float jumpForce = 7;
    [SerializeField] private float jumpTime = 0.3f;

    private new Rigidbody2D rigidbody;
    private Transform playerPosition;
    private bool jumpFlag;
    private float jumpCounter;
    private float moveSpeedX;
    private const float groundRadius = 0.2f;
    private PlayerAttackHandler attackHandler;

    public void Awake()
    {
        attackHandler = GetComponent<PlayerAttackHandler>();
        animator = GetComponent<Animator>();
        rigidbody = GetComponent<Rigidbody2D>();
        playerPosition = GetComponent<Transform>();
    }

    public void FixedUpdate()
    {
        rigidbody.linearVelocity = new Vector2(moveSpeedX, rigidbody.linearVelocity.y);
    }

    public void Update()
    {
        var isGrounded = IsGrounded();
        animator.SetBool(IsJumping, !IsGrounded() && !attackHandler.IsAttackPerforming);
        if (isGrounded) jumpCounter = 0;
        if (jumpFlag) TryJump();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        var axis = context.ReadValue<float>();
        var isAxisNotZero = axis != 0;
        if (isAxisNotZero) playerPosition.localScale = new Vector3(axis, 1f);
        animator.SetBool(IsRunning, isAxisNotZero);
        moveSpeedX = axis * speed * Time.fixedDeltaTime;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed) jumpFlag = true;
        else
        {
            jumpFlag = false;
            jumpCounter = float.MaxValue;
        }
    }

    private void TryJump()
    {
        if (jumpCounter >= jumpTime) return;
        rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, jumpForce);
        jumpCounter += Time.deltaTime;
    }

    private bool IsGrounded() =>
        Physics2D.OverlapCircle(groundChecker.position, groundRadius, Ground);
}