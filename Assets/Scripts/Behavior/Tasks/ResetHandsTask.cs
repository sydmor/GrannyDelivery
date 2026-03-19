// Contributor: Michael Klein

using UnityEngine;
/*
The purpose of this task is to ensure smooth animation of arms from initial state to current animation state.
It works by LERPing the IKWeight from 1 to 0.  1 means that IK fully controls position of IKTarget (hand in this case)
and 0 means that animation fully controls position of the IKTarget.
*/
public class ResetHandsTask : Node, IIKNode
{
    private const string IK_WEIGHT_KEY = "IKWeight";
    private const string LEFT_HAND_INIT_POS_KEY = "leftHandInitPos";
    private const string RIGHT_HAND_INIT_POS_KEY = "rightHandInitPos";
    private const string LEFT_HAND_INIT_ROT_KEY = "leftHandInitRot";
    private const string RIGHT_HAND_INIT_ROT_KEY = "rightHandInitRot";

    public override NodeStatus Tick(Blackboard blackboard)
    {
        float lowerHandSpeed = blackboard.Actor.GetComponent<Carrior>().LowerHandSpeed;
        /*
        To smoothly reset the hand position from IK target to current animation, we will LERP
        the IKWeight.  This will initially be 1 to allow for IK to fully control hand position.
        As IKWeight approaches 0, the animation will position the hands instead of IK.
        */
        float ikWeight = blackboard.Get<float>(IK_WEIGHT_KEY, 1, Blackboard.Scope.TASK);
        float interpolatedIKWeight = Mathf.Lerp(ikWeight, 0, lowerHandSpeed * 10 * Time.deltaTime);
        blackboard.Set(IK_WEIGHT_KEY, interpolatedIKWeight, Blackboard.Scope.TASK);
        
        // Once the hands are close enough, then complete the task.
        if (interpolatedIKWeight < 0.01)
            return NodeStatus.SUCCESS;
            
        return NodeStatus.RUNNING;
    }

    public void OnAnimatorIK(Blackboard blackboard)
    {
        Animator anim = blackboard.Actor.GetComponent<Animator>();
        float ikWeight = blackboard.Get<float>(IK_WEIGHT_KEY, 1, Blackboard.Scope.TASK);

        anim.SetIKPosition(AvatarIKGoal.LeftHand, blackboard.Get<Vector3>(LEFT_HAND_INIT_POS_KEY));
        anim.SetIKPosition(AvatarIKGoal.RightHand, blackboard.Get<Vector3>(RIGHT_HAND_INIT_POS_KEY));
        anim.SetIKRotation(AvatarIKGoal.LeftHand, blackboard.Get<Quaternion>(LEFT_HAND_INIT_ROT_KEY));
        anim.SetIKRotation(AvatarIKGoal.RightHand, blackboard.Get<Quaternion>(RIGHT_HAND_INIT_ROT_KEY));

        anim.SetIKPositionWeight(AvatarIKGoal.LeftHand, ikWeight);
        anim.SetIKRotationWeight(AvatarIKGoal.LeftHand, ikWeight);
        anim.SetIKPositionWeight(AvatarIKGoal.RightHand, ikWeight);
        anim.SetIKRotationWeight(AvatarIKGoal.RightHand, ikWeight);
    }
}