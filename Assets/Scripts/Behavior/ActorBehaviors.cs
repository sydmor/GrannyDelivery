// Contributor: Michael Klein

public static class ActorBehaviors
{
    public static SelectorNode PickupCarryable()
    {

        SelectorNode selector = new SelectorNode("PickupCarryable");
        selector.AddChild(LiftCarryableNoMovement());
        selector.AddChild(LiftCarryableYesMovement());
        return selector;
    }
    private static SequenceNode LiftCarryableYesMovement()
    {
        SequenceNode moveAndLiftCarryableSeq = new("LiftCarryableYesMovement");
        moveAndLiftCarryableSeq.AddChild(new PickClosestCarryPoseTask());
        moveAndLiftCarryableSeq.AddChild(new CalcTargetPosAndRotFromCarryPoseTask());
        moveAndLiftCarryableSeq.AddChild(new MoveAgentToTargetTask());
        moveAndLiftCarryableSeq.AddChild(new RotateToTargetDirectionTask());
        moveAndLiftCarryableSeq.AddChild(new PlaceHandsOnCarryPoseTargets());
        moveAndLiftCarryableSeq.AddChild(new LiftCarryableToCarryAnchor());
        return moveAndLiftCarryableSeq;
    }
    private static SequenceNode LiftCarryableNoMovement()
    {
        SequenceNode liftCarryableSeq = new("LiftCarryableNoMovement");
        liftCarryableSeq.AddChild(new DisablePlayerMovementInputTask());
        liftCarryableSeq.AddChild(new PickClosestCarryPoseTask());
        liftCarryableSeq.AddChild(new IsCarryableWithinCarriorReachTask());
        liftCarryableSeq.AddChild(new CalcTargetPosAndRotFromCarryPoseTask());
        liftCarryableSeq.AddChild(new RotateToTargetDirectionTask());
        liftCarryableSeq.AddChild(new PlaceHandsOnCarryPoseTargets());
        liftCarryableSeq.AddChild(new LiftCarryableToCarryAnchor());
        return liftCarryableSeq;
    }

    public static SequenceNode ReleaseCarryable()
    {
        SequenceNode placeCarryableSeq = new("ReleaseCarryable");
        // Release carryable
        placeCarryableSeq.AddChild(new ReleaseCarryableTask());
        // Set Arms back to normal position
        placeCarryableSeq.AddChild(new ResetHandsTask());
        return placeCarryableSeq;
    }
}