//Contributor: Xi Xia
// Contributor: Dev Patel
// Contributor: Sydney Morisoli

using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations;
using UnityEngine.Rendering.Universal.Internal;
using UnityEngine.InputSystem;

public class BullyAI : MonoBehaviour
{
    public enum AIState { Patrol, Intercept, Flee, Scared, Search}
    public AIState currentState = AIState.Patrol;

    [Header("Movement Settings")]
    public GameObject[] waypoints;
    public Transform player;
    public Transform exitPoint;
    public float waypointWaitTime = 4f;
    public float patrolSpeed = 1f;

    [Header("Intercept Settings")]
    public float catchDist = 2f;
    public float WaypointStopRange = 2f;
    public float brakeDistance = 3f;
    public int moneyStolen = 10;
    public float giveupDistance = 12f;
    public float chaseSpeed = 3f;
    public float fleeSpeed = 3f;

    [Header("Super Bully Settings")]
    public bool isSuperBully = false;
    private bool hasWarned = false;

    [Header("Search Settings")]
    public float searchDuration = 5f;
    public float sweepSpeed = 3f;
    public float sweepAngle = 90f;

    [Header("Steal Back Settings")]
    private bool isInStealZone = false;
    public bool hasStolenMoney = false;
    private int currentStolenAmount = 0;
    public float stealDistance = 2.5f;
    private float ignorePlayerTimer = 0f;
    public static float GracePeriodEndTime = 0f;

    private int currWaypoint = -1;
    private NavMeshAgent agent;
    private Animator anim;
    private float waitTimer = 0f;
    private FieldOfView fov;
    private float fleeGracePeriod = 0f;
    private float scaredTimer = 0f;
    private Vector3 scareSourcePosition;
    private const float scaredMoveDistance = 8f;
    private Quaternion searchStartRotation;
    public float searchTimer = 0f;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        fov = GetComponent<FieldOfView>();

        agent.updatePosition = false;
        agent.updateRotation = true;
        agent.isStopped = false;

        SetNextWaypoint();
    }

    // Update is called once per frame
    void Update()
    {
        if(ignorePlayerTimer > 0) ignorePlayerTimer -= Time.deltaTime;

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
            case AIState.Scared:
                UpdateScared();
                break;  
            case AIState.Search:
                UpdateSearch();
                break;
        }

        //alwyas listen to player's sneak attack
        CheckStealBack();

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
        if (!agent.pathPending && agent.remainingDistance <= WaypointStopRange)
        {
            waitTimer += Time.deltaTime;
            //after 2s move to next
            if (waitTimer >= waypointWaitTime)
            {
                SetNextWaypoint();
                waitTimer = 0;
            }
        }

        agent.speed = patrolSpeed;

        //switch to intercept if player gets into field of view, not on cooldown, and not in grace period
        if (fov.canSeePlayer && ignorePlayerTimer <= 0 && Time.time > GracePeriodEndTime)
        {
            currentState = AIState.Intercept;
            waitTimer = 0;
            BullyMusicManager.Instance.AddBully();

            // super bully toast warning
            //if(isSuperBully && !hasWarned)
            //{
            //    string warningMsg = "OH NO! It's your big sister! She runs faster and takeS more money! RUN and HIDE!";
            //    GameContext.Instance.ToastService.Display(warningMsg, ToastType.WARN, 5.0f);
            //    hasWarned = true;
            //}
          
        }
    }

    void UpdateIntercept()
    {
        // move towards player location
        agent.isStopped = false;
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);

        float dist = Vector3.Distance(transform.position, player.position);

        // steal the money if he's close enough
        if (dist < catchDist)
        {
            Debug.Log("Caught the player! Checking wallet...");
            BullyMusicManager.Instance.RemoveBully();

            if(PlayerWallet.Instance.CurrentMoney <= 0)
            {
                string toastMessage = "Ouch! You didn't have any money. The bully took pity on you!";
                GameContext.Instance.ToastService.Display(toastMessage, ToastType.INFO, 3.0f);
            }
            else
            {
                //check how much does player has
                int actualStolen = Mathf.Min(PlayerWallet.Instance.CurrentMoney, moneyStolen);

                PlayerWallet.Instance.LoseMoney(actualStolen);
                string toastMsg = "The bully stole $" + actualStolen + " from you!";
                GameContext.Instance.ToastService.Display(toastMsg, ToastType.WARN, 3.0f);

                hasStolenMoney = true;
                currentStolenAmount += actualStolen;
            }

            currentState = AIState.Flee;
            fleeGracePeriod = 2.0f;
            agent.speed = fleeSpeed;
            agent.SetDestination(exitPoint.position);

        }
        else if (dist > giveupDistance)  //if player runs off, go back to patrol
        {
            Debug.Log("Player outran! Back to patrol.");

            BullyMusicManager.Instance.RemoveBully();

            currentState = AIState.Patrol;
            agent.speed = patrolSpeed;
            SetNextWaypoint();
        }
        else if (!fov.canSeePlayer) //if player hides from view, bully stop and search
        {
            Debug.Log("Player hid! Searching...");
            currentState = AIState.Search;
            searchTimer = 0;
            searchStartRotation = transform.rotation; //save the current facing direction
            agent.isStopped = true;
        }
    }

    void UpdateFlee()
    {
        if (fleeGracePeriod > 0)
        {
            fleeGracePeriod -= Time.deltaTime;
        }
        //running to exit
        if (agent.destination != exitPoint.position)
        {
            agent.SetDestination(exitPoint.position);
            agent.speed = fleeSpeed;
        }
        //check if player catches up
        float distToPlayer = Vector3.Distance(transform.position, player.position);
        if (distToPlayer < 1.5f && fleeGracePeriod <= 0)
        {
            PackageRetrieved();
            return;
        }

        //check if reached exit
        if (!agent.pathPending && agent.remainingDistance < WaypointStopRange)
        {
            Debug.Log("Bully reached exit! Starting patrol with stolen money...");
            ignorePlayerTimer = 3f;

            currentState = AIState.Patrol;
            agent.speed = patrolSpeed;
            SetNextWaypoint();
        }

    }

    void UpdateScared()
    {
        agent.isStopped = false;
        agent.speed = fleeSpeed;

        scaredTimer -= Time.deltaTime;
        if (!agent.hasPath || agent.remainingDistance <= WaypointStopRange)
        {
            SetScaredDestination();
        }

        if (scaredTimer <= 0f)
        {
            if (fov.canSeePlayer)
            {
                currentState = AIState.Intercept;
                agent.SetDestination(player.position);
            }
            else
            {
                currentState = AIState.Patrol;
                agent.speed = patrolSpeed;
                SetNextWaypoint();
            }
        }
    }

    void UpdateSearch()
    {
        searchTimer += Time.deltaTime;

        //sweep rotation from left to right
        float currentAngle = Mathf.Sin(searchTimer * sweepSpeed) * sweepAngle;
        transform.rotation = searchStartRotation * Quaternion.Euler(0, currentAngle, 0);

        //if bully spots the player again, resume the chase
        if (fov.canSeePlayer)
        {
            currentState = AIState.Intercept;
            agent.isStopped = false;
            return;
        }

        if(searchTimer >= searchDuration)
        {
            Debug.Log("Couldn't find player. Back to patol.");
            BullyMusicManager.Instance.RemoveBully();

            currentState = AIState.Patrol;
            agent.isStopped = false;
            SetNextWaypoint();
        }
    }

    public void ScareFrom(Vector3 sourcePosition, float duration)
    {
        if (currentState == AIState.Flee)
        {
            return;
        }

        scareSourcePosition = sourcePosition;
        scaredTimer = Mathf.Max(scaredTimer, duration);
        currentState = AIState.Scared;
        SetScaredDestination();
    }

    public void PackageRetrieved()
    {
        //if player takes back the package, the bully goes back to patrol
        Debug.Log("Player got the package back!");
        currentState = AIState.Patrol;
        agent.speed = patrolSpeed;
        SetNextWaypoint();
    }

    // helper function to slow down and avoid orbiting
    float Brake(float currSpeed)
    {
        // only brake when he patrols
        if (currentState != AIState.Patrol) return currSpeed;

        if (agent.pathPending) return currSpeed;

        if (agent.remainingDistance < brakeDistance)
        {
            float stopFactor = 1f - (agent.remainingDistance / brakeDistance);

            return Mathf.Lerp(currSpeed, 0f, stopFactor);
        }

        return currSpeed;
    }

    void SetScaredDestination()
    {
        Vector3 fleeDirection = (transform.position - scareSourcePosition);
        fleeDirection.y = 0f;

        if (fleeDirection.sqrMagnitude < 0.001f)
        {
            fleeDirection = transform.forward;
        }

        Vector3 desiredPosition = transform.position + fleeDirection.normalized * scaredMoveDistance;
        if (NavMesh.SamplePosition(desiredPosition, out NavMeshHit hit, scaredMoveDistance, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
        else
        {
            agent.SetDestination(transform.position + fleeDirection.normalized * (scaredMoveDistance * 0.5f));
        }
    }

    private void OnAnimatorMove()
    {
        transform.position += anim.deltaPosition;
        agent.nextPosition = transform.position;
    }

    void CheckStealBack()
    {
        if (!hasStolenMoney) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if(dist <= stealDistance)
        {
            //checking if the player is behind bully
            Vector3 directionToPlayer = (player.position - transform.position).normalized;
            float angle = Vector3.Angle(transform.forward, directionToPlayer);

            if(angle > 135f)
            {
                if (!isInStealZone)
                {
                    GameContext.Instance.ToastService.Display("Press E to steal back!", ToastType.INFO, 2.0f);
                    isInStealZone = true;
                }

                if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    Debug.Log("Player stole their money back!");

                    PlayerWallet.Instance.AddMoney(currentStolenAmount);

                    string toastMsg = "Sneaky! You snatched your $" + currentStolenAmount + " back!";
                    GameContext.Instance.ToastService.Display(toastMsg, ToastType.INFO, 3.0f);

                    hasStolenMoney = false;
                    currentStolenAmount = 0;

                    ScareFrom(player.position, 4f);
                }
            }
            else
            {
                isInStealZone = false;
            }
        }
        else
        {
            isInStealZone = false;
        }
    }

    //private System.Collections.IEnumerator SuperBullyWarningRoutine()
    //{
             
    //    hasWarned = true;

    //    //show the warning
    //    string warningMsg = "OH NO! It's your big sister! She runs faster and will take more money from you! HIDE and RUN!";
    //    GameContext.Instance.ToastService.Display(warningMsg, ToastType.WARN, 5.0f);

    //    yield return new WaitForSeconds(0.15f);


    //    //freeze the game so player can read  
    //    Time.timeScale = 0f;
    //    yield return new WaitForSecondsRealtime(2f);        

    //    Time.timeScale = 1f;
    //    currentState = AIState.Intercept;
    //    waitTimer = 0;
    //    BullyMusicManager.Instance.AddBully();
    //}

    //private System.Collections.IEnumerator CatchPlayerRoutine()
    //{
    //    currentState = AIState.Pause;
    //    agent.isStopped = true;

    //    Debug.Log("Caught the player! Checking wallet...");
    //    BullyMusicManager.Instance.RemoveBully();

    //    if (PlayerWallet.Instance.CurrentMoney <= 0)
    //    {
    //        string toastMessage = "Ouch! You didn't have any money. The bully took pity on you!";
    //        GameContext.Instance.ToastService.Display(toastMessage, ToastType.INFO, 3.0f);
    //    }
    //    else
    //    {
    //        PlayerWallet.Instance.LoseMoney(moneyStolen);
    //        string toastMsg = "The bully stole $" + moneyStolen + " from you!";
    //        GameContext.Instance.ToastService.Display(toastMsg, ToastType.WARN, 3.0f);
    //    }
    //    //pause for 1s before switch to flee
    //    yield return new WaitForSeconds(1f);

    //    currentState = AIState.Flee;
    //    fleeGracePeriod = 2.0f;
    //    agent.speed = fleeSpeed;
    //    agent.isStopped = false;
    //    agent.SetDestination(exitPoint.position);
    //}

}
