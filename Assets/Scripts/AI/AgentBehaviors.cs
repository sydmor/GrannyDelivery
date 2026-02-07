public static class AgentBehaviors
{
    public static SequenceNode PickupCarryable()
    {
        var sequence = new SequenceNode("PickupCarryable");
        sequence.AddChild(new PickClosestCarryPoseTask());
        sequence.AddChild(new CalcTargetPosAndRotFromCarryPoseTask());
        sequence.AddChild(new MoveToTargetTask());
        sequence.AddChild(new RotateToTargetDirectionTask());
        sequence.AddChild(new PlaceHandsOnCarryPoseTargets());
        sequence.AddChild(new LiftCarryableToCarryAnchor());
        return sequence;
    }
}