using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations;

public class BullyAI : MonoBehaviour
{
    public enum AIState { Patrol, Intercept, Flee, Taunt, FleeMap, Fall }
    public AIState currentState = AIState.Patrol;

    [Header("Movement Settings")]
    public GameObject[] waypoints;
    public Transform player;
    public Transform exitPoint;
    public float waypointWaitTime = 2f;
    public float detectRange = 5f;
    public float catchDist = 1f;
    public float fallRecoveryTime = 2f;
    public float stopRange = 0.5f;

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
            case AIState.Taunt:
                UpdateTaunt();
                break;
            case AIState.FleeMap:
                UpdateFleeMap();
                break;
            case AIState.Fall:
                // handled by Recover()
                break;
        }

        float forwardSpeed = agent.velocity.magnitude;
        anim.SetFloat("move_forward", forwardSpeed);

        Vector3 localVelocity = transform.InverseTransformDirection(agent.velocity);
        float turnvalue = localVelocity.x;
        float currTurn = anim.GetFloat("turn");
        float smoothTurn = Mathf.Lerp(currTurn, turnvalue, Time.deltaTime * 5f);

        anim.SetFloat("turn", smoothTurn);


        Debug.Log("on Nav: " + agent.isOnNavMesh
            + " | HasPath: " + agent.hasPath
            + " | Renaming: " + agent.remainingDistance
            + " | Vel: " + agent.velocity.magnitude);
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
        //when bully outruns player, he will taunt
        if (!agent.pathPending && agent.remainingDistance < 0.5f) 
        {
            currentState = AIState.Taunt;
            agent.ResetPath();
            anim.SetBool("IsTaunting", true);
        }

        // if bully is hit by banana peel, he falls and get_up, then continue to flee
    }

    void UpdateTaunt()
    {
        //if bully outruns player, he will taunt and flee map(disappear), see UpdateFleeMap()
        AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);
        
        if (state.IsName("Taunt") && state.normalizedTime >= 0.95f)
        {
            anim.SetBool("IsTaunting", false);
            currentState = AIState.FleeMap;
            agent.speed = 6f;
            agent.SetDestination(exitPoint.position); 
        }
    }

    void UpdateFleeMap()
    {
        //after taunting the player, the bully disappears, end of life cycle
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            Destroy(gameObject);
        }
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

    private void OnAnimatorMove()
    {
        transform.position += anim.deltaPosition;
        agent.nextPosition = transform.position;
    }
}
