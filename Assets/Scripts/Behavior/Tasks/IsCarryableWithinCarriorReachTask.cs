// Contributor: Michael Klein

using UnityEngine;

/*
The purpose of this task is to evaluate whether or not the Carryable is within the Carrior's reach.
If so, then pass and continue sequence.  If not, then fail and stop sequence.
*/
public class IsCarryableWithinCarriorReachTask : Node
{
    private const string IS_OUT_OF_REACH_KEY = "isOutOfReach";

    public override void Enter(Blackboard blackboard)
    {
        Carrior carrior = blackboard.Actor.GetComponent<Carrior>();
        Carryable carryable = blackboard.Get<Carryable>("carryable");
        CarryPose carryPose = carryable.PreferredCarryPose;

        float leftHandReach = Vector3.Distance(carrior.LeftHand.transform.position, carryPose.LeftHandPlacement.transform.position);
        float rightHandReach = Vector3.Distance(carrior.RightHand.transform.position, carryPose.RightHandPlacement.transform.position);

        // If actor is not close enough to carry pose, then the task should fail.
        bool isOutOfReach = leftHandReach > carrior.MaxReachDist || rightHandReach > carrior.MaxReachDist;
        blackboard.Set(IS_OUT_OF_REACH_KEY, isOutOfReach, Blackboard.Scope.TASK);
    }
    public override NodeStatus Tick(Blackboard blackboard)
    {
        bool isOutOfReach = blackboard.Get<bool>(IS_OUT_OF_REACH_KEY, Blackboard.Scope.TASK);
        if (isOutOfReach)
            return NodeStatus.FAILURE;
        else
            return NodeStatus.SUCCESS;
    }
}