using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations;

public class BullyAI : MonoBehaviour
{
    public enum AIState { Patrol, Intercept, Flee, Taunt, FleeMap }
    public AIState currentState = AIState.Patrol;

    [Header("Movement Settings")]
    public GameObject[] waypoints;
    public Transform player;
    public Transform exitPoint;
    public float waypointWaitTime = 4f;

    private int currWaypoint = -1;
    private NavMeshAgent agent;
    private Animator anim;
    private float waitTimer = 0f;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();

        agent.updatePosition = true;
        agent.updateRotation = true;

        //agent.baseOffset = 0.75f;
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
        }

        float speedPercent = agent.velocity.magnitude / agent.speed;
        anim.SetFloat("Speed", speedPercent);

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
        // check if he reaches current waypoint, idle for 4s at waypoint
        if (agent.hasPath && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            waitTimer += Time.deltaTime;
            //after 4s move to next
            if (waitTimer >= waypointWaitTime)
            {
                SetNextWaypoint();
                waitTimer = 0;
            }
        }

        agent.speed = 1f;

        //switch to intercept if player gets into the range
        if (Vector3.Distance(transform.position, player.position) < 7f)
        {
            currentState = AIState.Intercept;
            waitTimer = 0; //reset wait time if chasing
        }
    }

    void UpdateIntercept()
    {
        // move towards predicted location, not player location, look ahead 1s based on player destination
        Vector3 predictedPos = player.position + (player.forward * 2.0f);
        NavMeshHit hit;

        agent.speed = 3f;

        if (NavMesh.SamplePosition(predictedPos, out hit, 2.0f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }        

        //if player runs off, go back to patrol
        if (Vector3.Distance(transform.position, player.position) > 10f)
        {
            currentState = AIState.Patrol;
            SetNextWaypoint();
        }
    }

    void UpdateFlee()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.5f) //when bully outruns player, he will taunt
        {
            currentState = AIState.Taunt;
            agent.ResetPath();

            anim.SetBool("IsTaunting", true);
        }
    }

    void UpdateTaunt()
    {
        //if bully outruns player, he will taunt and flee(disappear), see UpdateFleeMap()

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

    private void OnCollisionEnter(Collision collision)
    {
        //if bully catches the player, he'll grab the package and flee
        if (collision.gameObject.CompareTag("Player"))
        {
            currentState = AIState.Flee;
            agent.speed = 6f;
            anim.SetBool("IsTaunting", false);
            agent.SetDestination(exitPoint.position);
        }
    }

    void GetTripped()
    {
        //bully fall onto the ground when hit by banana pill
        //trigger is in peel's script
        anim.SetTrigger("onSlipped");
        agent.isStopped = true;
        Invoke("Recover", 3.0f); // stay on the ground for 3s
    }

    void Recover() => agent.isStopped = false;

    public void PackageRetrieved()
    {
        //if player takes back the package, the bully goes back to patrol
        Debug.Log("Player got the package back!");
        currentState = AIState.Patrol;
        agent.speed = 3.5f;
        SetNextWaypoint();
    }

    void OnAnimatorMove()
    {
        if (agent == null) return;

        transform.position = agent.nextPosition;
    }


}
