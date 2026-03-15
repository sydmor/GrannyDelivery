// Contributor: Michael Klein

using UnityEngine;

/*
The purpose of this task is to evaluate the target position and target
rotation for the agent using the PreferredCarryPose on the Carryable.  
These computed values will then be stored in the Blackboard.
*/
public class CalcTargetPosAndRotFromCarryPoseTask : Node
{
    private const string CARRYABLE_KEY = "carryable";
    private const string TARGET_POSITION_KEY = "targetPosition";
    private const string TARGET_DIRECTION_KEY = "targetDirection";

    public override void Enter(Blackboard blackboard)
    {
        GameObject actor = blackboard.Actor;
        Carryable carryable = blackboard.Get<Carryable>(CARRYABLE_KEY);
        CarryPose bestPose = carryable.PreferredCarryPose;

        // Set the targetPosition on the blackboard.  Target Position is directly 
        // exposed on the PreferredCarryPose.
        blackboard.Set(TARGET_POSITION_KEY, bestPose.FeetPlacement.position);

        // The Actor's target rotation should face the carryable.  To ensure this, the 
        // actor's target direction will be facing directly in the middle between the
        // positions of the LeftHandPlacement and RightHandPlacement exposed on the 
        // PreferredCarryPose.
        Vector3 carryPoseHandPlacementMidPoint = (bestPose.LeftHandPlacement.position + bestPose.RightHandPlacement.position) / 2;
        Vector3 currentActorPosition = actor.transform.position;

        // We can ignore the Y axis since the rotation is only along the X and Z axises.
        carryPoseHandPlacementMidPoint.y = 0f;
        currentActorPosition.y = 0f;

        // Calculate the target direction by subtracting the HandPlacementMidPoint position
        // from the actor's current position.  Then set the target directon on the blackboard.
        Vector3 targetDirection = (carryPoseHandPlacementMidPoint - currentActorPosition).normalized;
        blackboard.Set(TARGET_DIRECTION_KEY, targetDirection);
    }

    public override NodeStatus Tick(Blackboard blackboard)
    {
        return NodeStatus.SUCCESS;
    }
}