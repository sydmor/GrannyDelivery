// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.AI;

/*
The purpose of this task is to move the agent to the target position
across the NavMesh via the NavMeshAgent.
*/
public class MoveAgentToTargetTask : Node
{
    private const string TARGET_POSITION_KEY = "targetPosition";

    public override void Enter(Blackboard blackboard)
    {
        Vector3 targetPos = blackboard.Get<Vector3>(TARGET_POSITION_KEY);
        NavMeshAgent agent = blackboard.Actor.GetComponent<NavMeshAgent>();

        // Tell the NavMeshAgent where to go.
        if (agent != null)
            agent.SetDestination(targetPos);
    }

    public override NodeStatus Tick(Blackboard blackboard)
    {
        GameObject actor = blackboard.Actor;
        NavMeshAgent agent = actor.GetComponent<NavMeshAgent>();

        if (agent == null)
        {
            // This implementation is currently only implemented for NavMeshAgent.
            // If not agent is found 
            // TODO: Add impl for non AI. Be sure to update comments
            Debug.Log(actor + " is not a NavMeshAgent. " + GetType().Name + " has only been implemented for NavMeshAgent.");
            return NodeStatus.FAILURE;
        }
        
        Animator anim = blackboard.Actor.GetComponent<Animator>();

        // If the agent is within 0.05 units and the path was previously successfully
        // calculated, then complete the task.
        if (agent.remainingDistance <= 0.05 && !agent.pathPending)
        {
            return NodeStatus.SUCCESS;
        }

        // Utilize animation to move the component to ensure Root Motion.
        anim.SetFloat("move_forward", agent.velocity.magnitude / agent.speed);
        return NodeStatus.RUNNING;
    }

}
