public class DisablePlayerMovementInputTask : Node
{
    public override void Enter(Blackboard blackboard)
    {
        PlayerInputMovementHandler playerInputMovementHandler = blackboard.Actor.GetComponent<PlayerInputMovementHandler>();
        if (playerInputMovementHandler)
            playerInputMovementHandler.DisableInput = true;
    }

    public override NodeStatus Tick(Blackboard blackboard)
    {
        return NodeStatus.SUCCESS;
    }
}