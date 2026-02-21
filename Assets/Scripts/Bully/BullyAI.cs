using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations;
using UnityEngine.Rendering.Universal.Internal;

public class BullyAI : MonoBehaviour
{
    public enum AIState { Patrol, Intercept, Flee, Fall }
    public AIState currentState = AIState.Patrol;

    [Header("Movement Settings")]
    public GameObject[] waypoints;
    public Transform player;
    public Transform exitPoint;
    public float waypointWaitTime = 2f;
    public float detectRange = 8f;
    public float catchDist = 2f;
    public float fallRecoveryTime = 2f;
    public float stopRange = 2f;
    public float brakeDistance = 3f;

    private int currWaypoint = -1;
    private NavMeshAgent agent;
    private Animator anim;
    private float waitTimer = 0f;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        agent.updatePosition = false;
        agent.updateRotation = true;
        agent.isStopped = false;

        SetNextWaypoint();
    }

    // Update is called once per frame
    void Update()
    {
        switch (currentState)
        {
            case AIState.Patrol:
                UpdatePatrol();
                break;
            case AIState.Intercept:
                UpdateIntercept();
                break;
            case AIState.Flee:
                UpdateFlee();
                break;
            case AIState.Fall:
                // handled by Recover()
                break;
        }

        //movement and braking
        float forwardSpeed = agent.velocity.magnitude;
        forwardSpeed = Brake(forwardSpeed);
        anim.SetFloat("move_forward", forwardSpeed);

        //smooth turning
        Vector3 localVelocity = transform.InverseTransformDirection(agent.velocity);
        float turnvalue = localVelocity.x;
        float currTurn = anim.GetFloat("turn");
        float smoothTurn = Mathf.Lerp(currTurn, turnvalue, Time.deltaTime * 5f);
        anim.SetFloat("turn", smoothTurn);

        //debug logging
        // Debug.Log("on Nav: " + agent.isOnNavMesh
        //     + " | HasPath: " + agent.hasPath
        //     + " | Renaming: " + agent.remainingDistance
        //     + " | Vel: " + agent.velocity.magnitude);
    }

    void SetNextWaypoint()
    {
        if (waypoints.Length == 0) { return; }

        currWaypoint = (currWaypoint + 1) % waypoints.Length;
        agent.SetDestination(waypoints[currWaypoint].transform.position);
    }

    void UpdatePatrol()
    {
        // check if he reaches current waypoint, idle for 2s at waypoint
        if (!agent.pathPending && agent.remainingDistance <= stopRange)
        {
            waitTimer += Time.deltaTime;
            //after 2s move to next
            if (waitTimer >= waypointWaitTime)
            {
                SetNextWaypoint();
                waitTimer = 0;
            }
        }

        agent.speed = 1.5f;

        //switch to intercept if player gets into the range
        if (Vector3.Distance(transform.position, player.position) < detectRange)
        {
            currentState = AIState.Intercept;
            waitTimer = 0; //reset wait time if chasing
        }
    }

    void UpdateIntercept()
    {
        // move towards player location
        agent.isStopped = false;
        agent.speed = 3.5f;
        agent.SetDestination(player.position);

        float dist = Vector3.Distance(transform.position, player.position);

        // steal the package if he's close enough
        if(dist < catchDist)
        {
            Debug.Log("Stealing package! Switching to Flee.");
            currentState = AIState.Flee;
            agent.speed = 5.0f;
            agent.SetDestination(exitPoint.position);
        }

        //if player runs off, go back to patrol
        if(dist > 10f)
        {
            Debug.Log("Player ran off! Back to patrol.");
            currentState = AIState.Patrol;
            agent.speed = 1.5f;
            SetNextWaypoint();
        }
    }

    void UpdateFlee()
    {
        //running to exit
        if (agent.destination != exitPoint.position)
        {
            agent.SetDestination(exitPoint.position);
            agent.speed = 5.0f;
        }
        //check if player catches up
        float distToPlayer = Vector3.Distance(transform.position, player.position);
        if(distToPlayer < 1.5f)
        {
            PackageRetrieved();
            return;
        }

        //check if reached exit
        if(!agent.pathPending && agent.remainingDistance < stopRange)
        {
            Debug.Log("Bully escaped with package!");
            Destroy(gameObject);
        }

        // if bully is hit by banana peel, he falls and get_up, then continue to flee
    }

    public void GetTripped()
    {
        //bully fall onto the ground when hit by banana pill
        currentState = AIState.Fall;

        anim.SetTrigger("onSlipped");
        agent.isStopped = true;
        agent.ResetPath();

        // stay on the ground for 2s
        Invoke("Recover", fallRecoveryTime); 
    }

    void Recover()
    {
        agent.isStopped = false;
        // after he gets up, continue to flee
        currentState = AIState.Flee;
        agent.SetDestination(exitPoint.position);
    }

    public void PackageRetrieved()
    {
        //if player takes back the package, the bully goes back to patrol
        Debug.Log("Player got the package back!");
        currentState = AIState.Patrol;
        agent.speed = 1.5f;
        SetNextWaypoint();
    }

    // helper function to slow down and avoid orbiting
    float Brake(float currSpeed)
    { 
        // only brake when he patrols
        if (currentState != AIState.Patrol) return currSpeed;

        if (agent.pathPending) return currSpeed;

        if(agent.remainingDistance < brakeDistance)
        {
            float stopFactor = 1f - (agent.remainingDistance / brakeDistance);

            return Mathf.Lerp(currSpeed, 0f, stopFactor);
        }

        return currSpeed;
    }

    private void OnAnimatorMove()
    {
        transform.position += anim.deltaPosition;
        agent.nextPosition = transform.position;
    }
}
