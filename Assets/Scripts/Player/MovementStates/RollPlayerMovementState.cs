using UnityEngine;

public class RollPlayerMovementState : IState, IFixedUpdate, IOnAnimatorMove
{
    public void Enter(StateContext context)
    {
        PlayerInputMovementHandler playerInputMovementHandler = context.GameObject.GetComponent<PlayerInputMovementHandler>();
        Animator anim = context.Anim;
        playerInputMovementHandler.ConsumeRoll();
        PlayerAnimatorUtil.SetRoll(anim);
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
        PlayerAnimatorUtil.SetMoveForward(anim, playerInputMovementHandler.Movement.magnitude);
        PlayerAnimatorUtil.SetTurn(anim, context.GameObject.transform.forward, playerInputMovementHandler.Direction);
    }

    public void OnAnimatorMove(StateContext context)
    {

    }

    public void Exit(StateContext context)
    {

    }
}