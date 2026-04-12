using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementController : MonoBehaviour
{
    private static readonly int IsRunning = Animator.StringToHash("IsRunning");
    private static readonly int IsJumping = Animator.StringToHash("IsJumping");
    public Animator animator;
    public LayerMask Ground;
    public Transform groundChecker;
    public float speed = 20;
    public float jumpForce = 7;
    public float jumpTime = 0.3f;

    private new Rigidbody2D rigidbody;
    private Transform playerPosition;
    private bool jumpFlag;
    private float jumpCounter;
    private float moveDirectionX;
    private const float groundRadius = 0.2f;
    public PlayerAttackHandler attackHandler;

    public void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        playerPosition = GetComponent<Transform>();
    }

    public void FixedUpdate()
    {
        rigidbody.linearVelocity = new Vector2(moveDirectionX * speed * Time.fixedDeltaTime,
            rigidbody.linearVelocity.y);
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
        if (axis != 0) playerPosition.rotation = Quaternion.Euler(0, 90 * (1 - axis), 0);
        animator.SetBool(IsRunning, axis != 0);
        moveDirectionX = axis * speed;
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