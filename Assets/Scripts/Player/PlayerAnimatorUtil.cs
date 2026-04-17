// Contributor: Michael Klein

using UnityEngine;

public static class PlayerAnimatorUtil
{
    public static void SetMoveForward(Animator animator, float normalizedMovementMagnitude)
    {
        animator.SetFloat("move_forward", normalizedMovementMagnitude);
    }

    public static void SetTurn(Animator animator, Vector3 currentPlayerDirection, Vector3 targetDirection)
    {
        if (targetDirection.sqrMagnitude > 0.0001)
        {
            float angleBetweenCurrAndTargetDirections = Vector3.SignedAngle(currentPlayerDirection, targetDirection.normalized, Vector3.up);
            float normalizedTurn = Mathf.Clamp(angleBetweenCurrAndTargetDirections / 180f, -1f, 1f);
            animator.SetFloat("turn", normalizedTurn);
        }
        else
        {
            animator.SetFloat("turn", 0f);
        }

    }

    public static void SetSprinting(Animator animator, bool sprinting)
    {
        animator.SetBool("sprinting", sprinting);
    }

    public static void SetRoll(Animator animator)
    {
        animator.SetTrigger("roll");

    }

    public static void ApplyRootMotionRotation(Rigidbody rb, Vector3 targetDirection, float rotationSpeed)
    {
        if (targetDirection.sqrMagnitude > 0.001)
        {
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection.normalized, Vector3.up);
            Quaternion newRootRotation = Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            rb.MoveRotation(newRootRotation);
        }
    }

    public static void ApplyRootMotionMovement(Animator anim, Rigidbody rb, float speedMultiplier)
    {
        Vector3 animDeltaPosition = anim.deltaPosition;
        rb.MovePosition(rb.position + animDeltaPosition * speedMultiplier);

    }
}