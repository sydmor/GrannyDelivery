using UnityEngine;

public class NormalPlayerMovementState : IState, IFixedUpdate, IOnAnimatorMove
{
    public void Enter(StateContext context)
    {

    }

    public void Tick(StateContext context)
    {
        PlayerInputMovementHandler playerInputMovementHandler = context.GameObject.GetComponent<PlayerInputMovementHandler>();
        if (playerInputMovementHandler.RollPressed)
        {
            context.ChangeState("roll");
        }
    }

    public void FixedUpdate(StateContext context)
    {
        Animator anim = context.Anim;
        PlayerInputMovementHandler playerInputMovementHandler = context.GameObject.GetComponent<PlayerInputMovementHandler>();

        PlayerAnimatorUtil.SetMoveForward(anim, playerInputMovementHandler.Movement.magnitude);
        PlayerAnimatorUtil.SetSprinting(anim, playerInputMovementHandler.IsSprintButtonPressed());
        PlayerAnimatorUtil.SetTurn(anim, context.GameObject.transform.forward, playerInputMovementHandler.Direction);
    }


    public void OnAnimatorMove(StateContext context)
    {
        Animator anim = context.Anim;
        Rigidbody rb = context.GameObject.GetComponent<Rigidbody>();
        PlayerMovementRootMotion playerMovementRootMotion = context.GameObject.GetComponent<PlayerMovementRootMotion>();
        PlayerInputMovementHandler playerInputMovementHandler = context.GameObject.GetComponent<PlayerInputMovementHandler>();

        float movementSpeedMultiplier = playerMovementRootMotion.rootMovementSpeed;
        float rotationSpeed = playerMovementRootMotion.rootRotationSpeed;

        PlayerAnimatorUtil.ApplyRootMotionRotation(rb, playerInputMovementHandler.Direction, rotationSpeed);
        PlayerAnimatorUtil.ApplyRootMotionMovement(anim, rb, movementSpeedMultiplier);
    }

    public void Exit(StateContext context)
    {

    }
}