using UnityEngine;
using UnityEngine.AI;

/*
The purpose of this task is to move the agent to the target position
across the NavMesh via the NavMeshAgent.
*/
public class MoveToTargetTask : Node
{
    private const string TARGET_POSITION_KEY = "targetPosition";
    
    public override void Enter(Blackboard blackboard)
    {
        Vector3 targetPos = blackboard.Get<Vector3>(TARGET_POSITION_KEY);
        NavMeshAgent agent = blackboard.Agent.GetComponent<NavMeshAgent>();

        // Tell the NavMeshAgent where to go.
        agent.SetDestination(targetPos);
    }

    public override NodeStatus Tick(Blackboard blackboard)
    {
        NavMeshAgent agent = blackboard.Agent.GetComponent<NavMeshAgent>();
        Animator anim = blackboard.Agent.GetComponent<Animator>();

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
