// Contributor: Michael Klein

using UnityEngine;

public class NormalPlayerMovementState : IState, IFixedUpdate, IOnAnimatorMove
{
    public void Enter(StateContext context)
    {
        context.SetData("isSprinting", false);
    }

    public void Tick(StateContext context)
    {
        PlayerInputMovementHandler playerInputMovementHandler = context.GameObject.GetComponent<PlayerInputMovementHandler>();
        if (playerInputMovementHandler.RollPressed)
        {
            playerInputMovementHandler.ConsumeRoll();

            PlayerStamina playerStamina = context.GameObject.GetComponent<PlayerStamina>();
            if (playerStamina.CanRoll())
            {
                context.ChangeState("roll");
            }
        }
    }

    public void FixedUpdate(StateContext context)
    {
        Animator anim = context.Anim;
        PlayerInputMovementHandler playerInputMovementHandler = context.GameObject.GetComponent<PlayerInputMovementHandler>();
        PlayerStamina playerStamina = context.GameObject.GetComponent<PlayerStamina>();

        Vector3 targetDirection = PlayerCameraController.Instance.GetCameraRelativeDirection(playerInputMovementHandler.Movement);

        PlayerAnimatorUtil.SetMoveForward(anim, playerInputMovementHandler.Movement.magnitude);
        if (playerStamina.CanSprint() && playerInputMovementHandler.IsSprintButtonPressed() && playerInputMovementHandler.Movement.magnitude > 0.01)
        {
            PlayerAnimatorUtil.SetSprinting(anim, true);
            playerStamina.DrainSprint(Time.deltaTime);
            if (!context.GetData<bool>("isSprinting"))
            {
                context.SetData("isSprinting", true);
                GameEventBus.Instance.Emit(new PlayerSprintStartedEvent(context.GameObject));
            }

        }
        else
        {
            if (context.GetData<bool>("isSprinting"))
            {
                context.SetData("isSprinting", false);
                GameEventBus.Instance.Emit(new PlayerSprintEndedEvent(context.GameObject));
            }
            PlayerAnimatorUtil.SetSprinting(anim, false);
        }
        PlayerAnimatorUtil.SetTurn(anim, context.GameObject.transform.forward, targetDirection);
    }


    public void OnAnimatorMove(StateContext context)
    {
        Animator anim = context.Anim;
        Rigidbody rb = context.GameObject.GetComponent<Rigidbody>();
        PlayerMovementRootMotion playerMovementRootMotion = context.GameObject.GetComponent<PlayerMovementRootMotion>();
        PlayerInputMovementHandler playerInputMovementHandler = context.GameObject.GetComponent<PlayerInputMovementHandler>();

        Vector3 targetDirection = PlayerCameraController.Instance.GetCameraRelativeDirection(playerInputMovementHandler.Movement);

        float movementSpeedMultiplier = playerMovementRootMotion.CurrentSpeed;
        float rotationSpeed = playerMovementRootMotion.RotationSpeed;

        PlayerAnimatorUtil.ApplyRootMotionRotation(rb, targetDirection, rotationSpeed);
        PlayerAnimatorUtil.ApplyRootMotionMovement(anim, rb, movementSpeedMultiplier);
    }

    public void Exit(StateContext context)
    {

    }
}