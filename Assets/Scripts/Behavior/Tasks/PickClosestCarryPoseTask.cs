// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.AI;

/*
The purpose of this task is to compute which CarryPose on the carryable
should be used for picking up the item.
*/
public class PickClosestCarryPoseTask : Node
{
    private const string CARRYABLE_KEY = "carryable";

    public override void Enter(Blackboard blackboard)
    {
        GameObject actor = blackboard.Actor;
        NavMeshAgent agent = actor.GetComponent<NavMeshAgent>();
        Carryable carryable = blackboard.Get<Carryable>(CARRYABLE_KEY);

        CarryPose bestPose = null;
        float shortestDistance = Mathf.Infinity;

        // Evaluate which carry pose contains the shortest distance and store into bestPose
        foreach (CarryPose pose in carryable.CarryPoses)
        {
            float distance;
            // If actor is a NavMeshAgent, then use NavMesh to calculate path length
            if (agent != null)
            {
                distance = NavMeshUtils.CalculatePathLength(
                    agent.transform.position, pose.FeetPlacement.position);
            }
            // If actor is NOT a NavMeshAgent, then use Vector3.Distance()
            else
            {
                distance = Vector3.Distance(
                    actor.transform.position, pose.FeetPlacement.position);
            }

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                bestPose = pose;
            }
        }

        carryable.PreferredCarryPose = bestPose;
    }


    public override NodeStatus Tick(Blackboard blackboard)
    {
        Carryable carryable = blackboard.Get<Carryable>(CARRYABLE_KEY);
        // If the carryable does not have a PreferredCarryPose set, then fail the task.
        if (carryable.PreferredCarryPose == null)
            return NodeStatus.FAILURE;

        return NodeStatus.SUCCESS;
    }
}