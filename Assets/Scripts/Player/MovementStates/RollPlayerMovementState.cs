// Contributor: Michael Klein

using UnityEngine;

public class RollPlayerMovementState : IState, IFixedUpdate, IOnAnimatorMove
{
    public void Enter(StateContext context)
    {
        Animator anim = context.Anim;
        AudioSource audioSource = context.GameObject.GetComponent<AudioSource>();
        PlayerStamina playerStamina = context.GameObject.GetComponent<PlayerStamina>();

        AudioClip rollSound = context.GetData<AudioClip>("rollSound");

        PlayerAnimatorUtil.SetRoll(anim);
        playerStamina.ConsumeRoll();
        audioSource.PlayOneShot(rollSound);
        GameEventBus.Instance.Emit(new PlayerRollStartedEvent(context.GameObject));
    }

    public void Tick(StateContext context)
    {
        Animator anim = context.Anim;
        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        if (!stateInfo.IsTag("Roll"))
            context.ChangeState("normal");
    }

    public void FixedUpdate(StateContext context)
    {
        Animator anim = context.Anim;
        PlayerInputMovementHandler playerInputMovementHandler = context.GameObject.GetComponent<PlayerInputMovementHandler>();

        Vector3 targetDirection = PlayerCameraController.Instance.GetCameraRelativeDirection(playerInputMovementHandler.Movement);

        PlayerAnimatorUtil.SetMoveForward(anim, playerInputMovementHandler.Movement.magnitude);
        PlayerAnimatorUtil.SetTurn(anim, context.GameObject.transform.forward, targetDirection);
    }

    public void OnAnimatorMove(StateContext context)
    {
        Animator anim = context.Anim;
        Rigidbody rb = context.GameObject.GetComponent<Rigidbody>();
        PlayerMovementRootMotion playerMovementRootMotion = context.GameObject.GetComponent<PlayerMovementRootMotion>();
        PlayerInputMovementHandler playerInputMovementHandler = context.GameObject.GetComponent<PlayerInputMovementHandler>();

        Vector3 targetDirection = PlayerCameraController.Instance.GetCameraRelativeDirection(playerInputMovementHandler.Movement);

        float movementSpeedMultiplier = playerMovementRootMotion.RollSpeed;
        float rotationSpeed = playerMovementRootMotion.RotationSpeed;

        PlayerAnimatorUtil.ApplyRootMotionRotation(rb, targetDirection, rotationSpeed);
        PlayerAnimatorUtil.ApplyRootMotionMovement(anim, rb, movementSpeedMultiplier);
    }

    public void Exit(StateContext context)
    {
        GameEventBus.Instance.Emit(new PlayerRollEndedEvent(context.GameObject));
    }
}