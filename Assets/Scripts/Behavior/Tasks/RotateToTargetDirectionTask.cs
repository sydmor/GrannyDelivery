// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.AI;

/*
The purpose of this task is to rotate the actor to the target to the 
target rotation.
*/
public class RotateToTargetDirectionTask : Node
{
    private const string TARGET_DIRECTION_KEY = "targetDirection";

    public override NodeStatus Tick(Blackboard blackboard)
    {
        Vector3 targetDirection = blackboard.Get<Vector3>(TARGET_DIRECTION_KEY);
        GameObject actor = blackboard.Actor;

        float rotationSpeed = 120f; // TODO: Pull this from a configurable value (maybe RootMotion component)

        // If the actor is facing the correct direction, then complete task
        if (targetDirection == actor.transform.forward)
            return NodeStatus.SUCCESS;

        // Since target direction is a Vector3 and the actor's rotation is a Quaternion, the Vector3 needs to be change to a 
        // Quaternion (rotation, not direction).  See Unity Docs here = https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Quaternion.LookRotation.html
        // This will create a rotation where the forward axis points in the same direction.
        Quaternion rotation = Quaternion.LookRotation(targetDirection);
        // Using the above rotation, we can interpolate the actor rotation so it rotates smoothly.
        actor.transform.rotation = Quaternion.Slerp(actor.transform.rotation, rotation, Time.deltaTime * rotationSpeed);

        // Once the actor is facing the target direction, then complete the task.
        // To do this, we can calculate the angle between the two Quaternions.  Once the angle is 
        // small enough, then the actor is facing the correct direction.
        // See Unity Docs here = https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Quaternion.Angle.html
        if (Quaternion.Angle(actor.transform.rotation, rotation) < 0.01f)
            return NodeStatus.SUCCESS;

        return NodeStatus.RUNNING;
    }
}
