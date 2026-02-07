using UnityEngine;
using UnityEngine.AI;

/*
The purpose of this task is to use inverse kinematics (IK) to place the left and right hands
on the LeftHandPlacement and RightHandPlacement positions exposed by the Carryable.PreferredCarryPose.
The task uses linear interpolation so that the hands are placed on the Carryable smoothly.

NOTE: Due to the inability to find a free animation that would work for lifting up a box,
I chose to leverage IK here.  I found this Unity Docs useful here!
https://docs.unity3d.com/6000.3/Documentation/Manual/InverseKinematics.html.

NOTE: This class implements IIKNode to expose a hook that allows for IK.  Any IK methods called outside 
of OnAnimatorIK throw a warning.  In addition, the BehaviorTree will expose a method for handling IK so
it can be invoked appropriately in the Behavior component.
*/
public class PlaceHandsOnCarryPoseTargets : Node, IIKNode
{
    private const string CARRYABLE_KEY = "carryable";
    private const string LEFT_HAND_IK_POS = "leftHandIKPos";
    private const string RIGHT_HAND_IK_POS = "rightHandIKPos";
    private const string LEFT_HAND_IK_ROT = "leftHandIKRot";
    private const string RIGHT_HAND_IK_ROT = "rightHandIKRot";

    public override void Enter(Blackboard blackboard)
    {
        Carrior carrior = blackboard.Agent.GetComponent<Carrior>();
        blackboard.Set(LEFT_HAND_IK_POS, carrior.LeftHand.position);
        blackboard.Set(RIGHT_HAND_IK_POS, carrior.RightHand.position);
        blackboard.Set(LEFT_HAND_IK_ROT, carrior.LeftHand.rotation);
        blackboard.Set(RIGHT_HAND_IK_ROT, carrior.RightHand.rotation);
    }

    public override NodeStatus Tick(Blackboard blackboard)
    {
        Carrior carrior = blackboard.Agent.GetComponent<Carrior>();
        Carryable carryable = blackboard.Get<Carryable>("carryable");
        CarryPose carryPose = carryable.PreferredCarryPose;

        Vector3 leftHandIKPos = blackboard.Get<Vector3>(LEFT_HAND_IK_POS);
        Vector3 rightHandIKPos = blackboard.Get<Vector3>(RIGHT_HAND_IK_POS);
        Quaternion leftHandIKRot = blackboard.Get<Quaternion>(LEFT_HAND_IK_ROT);
        Quaternion rightHandIKRot = blackboard.Get<Quaternion>(RIGHT_HAND_IK_ROT);

        // Interpolate the position and rotation of the hands.  The target position and rotation are provided by 
        // the LeftHandPlacement and RightHandPlacement exposed by Carryable.PreferredCarryPose.
        leftHandIKPos = Vector3.Lerp(leftHandIKPos, carryPose.LeftHandPlacement.position, Time.deltaTime * carrior.GrabSpeed);
        rightHandIKPos = Vector3.Lerp(rightHandIKPos, carryPose.RightHandPlacement.position, Time.deltaTime * carrior.GrabSpeed);
        leftHandIKRot = Quaternion.Slerp(leftHandIKRot, carryPose.LeftHandPlacement.rotation, Time.deltaTime * carrior.GrabSpeed);
        rightHandIKRot = Quaternion.Slerp(rightHandIKRot, carryPose.RightHandPlacement.rotation, Time.deltaTime * carrior.GrabSpeed);

        // Store the newly interpolated position and rotations so that they can be used in OnAnimatorIK
        blackboard.Set(LEFT_HAND_IK_POS, leftHandIKPos);
        blackboard.Set(RIGHT_HAND_IK_POS, rightHandIKPos);
        blackboard.Set(LEFT_HAND_IK_ROT, leftHandIKRot);
        blackboard.Set(RIGHT_HAND_IK_ROT, rightHandIKRot);

        // Once the left hands and right position and rotations are close enough to the LeftHandPlacement and RightHandPlacement 
        // on the PreferredCarryPose, then complete the task.
        bool leftCloseEnough = Vector3.Distance(leftHandIKPos, carryPose.LeftHandPlacement.position) < 0.01f &&
                         Quaternion.Angle(leftHandIKRot, carryPose.LeftHandPlacement.rotation) < 1f;

        bool rightCloseEnough = Vector3.Distance(rightHandIKPos, carryPose.RightHandPlacement.position) < 0.01f &&
                          Quaternion.Angle(rightHandIKRot, carryPose.RightHandPlacement.rotation) < 1f;

        if (leftCloseEnough && rightCloseEnough)
        {
            // Once hands are on box, disable carving on NavMeshObstacle
            // Other NPC's should see this obstacle before being grabbed.
            NavMeshObstacle navMeshObstacle = carryable.GetComponent<NavMeshObstacle>();
            navMeshObstacle.enabled = false;
            return NodeStatus.SUCCESS;
        }
        else
            return NodeStatus.RUNNING;
    }

    public void OnAnimatorIK(Blackboard blackboard)
    {
        Animator anim = blackboard.Agent.GetComponent<Animator>();

        Vector3 leftHandIKPos = blackboard.Get<Vector3>(LEFT_HAND_IK_POS, anim.GetIKPosition(AvatarIKGoal.LeftHand));
        Vector3 rightHandIKPos = blackboard.Get<Vector3>(RIGHT_HAND_IK_POS, anim.GetIKPosition(AvatarIKGoal.RightHand));
        Quaternion leftHandIKRot = blackboard.Get<Quaternion>(LEFT_HAND_IK_ROT, anim.GetIKRotation(AvatarIKGoal.LeftHand));
        Quaternion rightHandIKRot = blackboard.Get<Quaternion>(RIGHT_HAND_IK_ROT, anim.GetIKRotation(AvatarIKGoal.RightHand));

        // Since interpolation is occurring after each frame, the hand should move to the position and rotation
        // that was calculated.  That is why PositionWeight and RotationWeight must be set at 1.
        anim.SetIKPositionWeight(AvatarIKGoal.LeftHand, 1f);
        anim.SetIKRotationWeight(AvatarIKGoal.LeftHand, 1f);
        anim.SetIKPosition(AvatarIKGoal.LeftHand, leftHandIKPos);
        anim.SetIKRotation(AvatarIKGoal.LeftHand, leftHandIKRot);

        anim.SetIKPositionWeight(AvatarIKGoal.RightHand, 1f);
        anim.SetIKRotationWeight(AvatarIKGoal.RightHand, 1f);
        anim.SetIKPosition(AvatarIKGoal.RightHand, rightHandIKPos);
        anim.SetIKRotation(AvatarIKGoal.RightHand, rightHandIKRot);
    }
}
