// Contributor: Michael Klein

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NavigateToWaypointState : IState
{
    public void Enter(StateContext context)
    {
        NavMeshAgent agent = context.Agent;
        Animator anim = context.Anim;
        List<GameObject> waypoints = context.GetData<List<GameObject>>("waypoints");
        GameObject waypoint = SelectTargetWaypoint(waypoints);

        agent.SetDestination(waypoint.transform.position);
        anim.SetBool("moving", true);
    }

    public void Exit(StateContext context)
    {
        Animator anim = context.Anim;
        anim.SetBool("moving", false);
    }

    public void Tick(StateContext context)
    {
        NavMeshAgent agent = context.Agent.GetComponent<NavMeshAgent>();
        if (agent.remainingDistance <= 0.1 && !agent.pathPending)
        {
            context.ChangeState.Invoke("idle");
        }
    }

    private GameObject SelectTargetWaypoint(List<GameObject> waypoints)
    {
        // Randomly select one waypoint
        int random = Random.Range(0, waypoints.Count);
        return waypoints[random];
    }
}