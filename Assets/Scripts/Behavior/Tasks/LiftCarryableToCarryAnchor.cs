// Contributor: Michael Klein
using UnityEngine;

/*
The purpose of this task is to lift the box.  There are a few challenges.

1. Lift the box to the same position as Carrior.CarryAnchor.
2. Rotate the box so Carryable.transform.forward == Actor.transform.forward. 
3. Lift the hands along with the box by keeping hands in the Carryable.PreferredCarryPose's 
LeftHandPlacement and RightHandPlacement transforms.

This is not animation driven -- instead, we will leverage interpolation to move the 
Carryable and IK to keep the hands attached to the Carryable.
*/
public class LiftCarryableToCarryAnchor : Node, IIKNode
{
    private const string CARRYABLE_KEY = "carryable";
    private const string LIFT_DURATION = "liftDuration";
    private const string ACC_LIFT_TIME = "accumulatedLiftTime";

    public override void Enter(Blackboard blackboard)
    {
        blackboard.Set(LIFT_DURATION, 1f, Blackboard.Scope.TASK);
        blackboard.Set(ACC_LIFT_TIME, 0f, Blackboard.Scope.TASK);
    }

    public override NodeStatus Tick(Blackboard blackboard)
    {
        Carrior carrior = blackboard.Actor.GetComponent<Carrior>();
        Carryable carryable = blackboard.Get<Carryable>(CARRYABLE_KEY);
        Quaternion carryPoseRotation = carryable.PreferredCarryPose.ForwardRotation;
        Transform carryAnchor = carrior.CarryAnchor;
        float accumulatedLiftTime = blackboard.Get<float>(ACC_LIFT_TIME, Blackboard.Scope.TASK);
        float maxLiftDuration = blackboard.Get<float>(LIFT_DURATION, Blackboard.Scope.TASK);

        // Interpolate the position of the the carryable to the Carrior.CarryAnchor so that the carryable can be smoothly lifted up.
        Vector3 carryableLerpPos = Vector3.Lerp(carryable.transform.position, carryAnchor.position, Time.deltaTime * carrior.LiftSpeed);
        // Interpolate the rotation fo the carryable to the rotation set on the Carry Pose.  If rotation is not applied,
        // then the collider can wedge into the actor and cause jittering.
        Quaternion targetRotation = carryAnchor.rotation * carryPoseRotation;
        Quaternion carryableLerpRot = Quaternion.Slerp(carryable.transform.rotation, targetRotation, Time.deltaTime * carrior.LiftSpeed);

        // Lift and rotate the carryable by updating the transform with interpolated values.
        carryable.transform.position = carryableLerpPos;
        carryable.transform.rotation = carryableLerpRot;

        // Once the carryable's rotation and position is close enough to the rotation and position
        // of the Carrior.CarryAnchor, then complete the task.

        bool closeEnough = (
            Vector3.Distance(carryable.transform.position, carryAnchor.position) < 0.0075f &&
            Quaternion.Angle(carryable.transform.rotation, targetRotation) < 1f
        );

        // Lift will complete if (1) object's position and rotation are close enough to carry position
        // or (2) if lift has been occurring for over 1 second -- this will prevent the pick up from indefinitely hanging.
        if (closeEnough || HasLiftExceededDuration(accumulatedLiftTime, maxLiftDuration))
        {
            // Set Carryable on Carrior
            carrior
            carrior.CurrentCarryable = carryable;
            return NodeStatus.SUCCESS;
        }
        else
        {
            blackboard.Set(ACC_LIFT_TIME, accumulatedLiftTime + Time.deltaTime, Blackboard.Scope.TASK);
            return NodeStatus.RUNNING;
        }
    }

    private bool HasLiftExceededDuration(float accumulatedLiftTime, float duration)
    {
        return accumulatedLiftTime >= duration;
    }

    public void OnAnimatorIK(Blackboard blackboard)
    {
        Animator anim = blackboard.Actor.GetComponent<Animator>();
        Carryable carryable = blackboard.Get<Carryable>(CARRYABLE_KEY);
        CarryPose carryPose = carryable.PreferredCarryPose;

        // Leverage IK to keep the actor's hands placed on the carry poses hand placements.
        // This will make it look like the actor is lifting the box.
        anim.SetIKPositionWeight(AvatarIKGoal.LeftHand, 1f);
        anim.SetIKRotationWeight(AvatarIKGoal.LeftHand, 1f);
        anim.SetIKPosition(AvatarIKGoal.LeftHand, carryPose.LeftHandPlacement.position);
        anim.SetIKRotation(AvatarIKGoal.LeftHand, carryPose.LeftHandPlacement.rotation);

        anim.SetIKPositionWeight(AvatarIKGoal.RightHand, 1f);
        anim.SetIKRotationWeight(AvatarIKGoal.RightHand, 1f);
        anim.SetIKPosition(AvatarIKGoal.RightHand, carryPose.RightHandPlacement.position);
        anim.SetIKRotation(AvatarIKGoal.RightHand, carryPose.RightHandPlacement.rotation);
    }
}
