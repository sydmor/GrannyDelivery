using UnityEngine;

public class ReleaseCarryableTask : Node
{
    private const string LEFT_HAND_INIT_POS_KEY = "leftHandInitPos";
    private const string RIGHT_HAND_INIT_POS_KEY = "rightHandInitPos";
    private const string LEFT_HAND_INIT_ROT_KEY = "leftHandInitRot";
    private const string RIGHT_HAND_INIT_ROT_KEY = "rightHandInitRot";

    public override void Enter(Blackboard blackboard)
    {
        Carrior carrior = blackboard.Actor.GetComponent<Carrior>();
        Carryable carryable = carrior.CurrentCarryable;

        Vector3 leftHandPosAtRelease = carryable.PreferredCarryPose.LeftHandPlacement.position;
        Vector3 rightHandPosAtRelease = carryable.PreferredCarryPose.RightHandPlacement.position;
        Quaternion leftHandRotAtRelease = carryable.PreferredCarryPose.LeftHandPlacement.rotation;
        Quaternion rightHandRotAtRelease = carryable.PreferredCarryPose.RightHandPlacement.rotation;
        blackboard.Set(LEFT_HAND_INIT_POS_KEY, leftHandPosAtRelease);
        blackboard.Set(RIGHT_HAND_INIT_POS_KEY, rightHandPosAtRelease);
        blackboard.Set(LEFT_HAND_INIT_ROT_KEY, leftHandRotAtRelease);
        blackboard.Set(RIGHT_HAND_INIT_ROT_KEY, rightHandRotAtRelease);

        carryable.OnRelease();
        carrior.CurrentCarryable = null;
    }

    public override NodeStatus Tick(Blackboard blackboard)
    {
        return NodeStatus.SUCCESS;
    }
}