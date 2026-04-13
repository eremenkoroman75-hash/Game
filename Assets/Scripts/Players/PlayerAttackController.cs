using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttackHandler : MonoBehaviour
{
    [SerializeField] private GameObject hitBox;
    private static readonly int IsAttacking = Animator.StringToHash("IsAttacking");
    [SerializeField] private Animator animator;
    private bool attackFlag;
    public bool IsAttackPerforming { get; private set; }

    public void OnAttackStart(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            attackFlag = true;
            animator.SetBool(IsAttacking, true);
            IsAttackPerforming = true;
        }
        else attackFlag = false;
    }

    public void OnAttackEnd()
    {
        hitBox.SetActive(false);
        if (attackFlag) return;
        animator.SetBool(IsAttacking, false);
        IsAttackPerforming = false;
    }

    public void Attack()
    {
        hitBox.SetActive(true);
    }
}