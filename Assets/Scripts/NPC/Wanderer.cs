using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Michael Halpin
/// 
/// Controls the logic of the wandering npcs in the scene. This includes moving on sidewalks only,
/// making sure they are in 'lanes', do not clump up, and generally simulate normal human behavior.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CapsuleCollider))]
public class Wanderer : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;
    private SkinnedMeshRenderer[] meshRenderers;

    private bool isVisible = true;
    private int sidewalkMask;
    private float laneOffset;

    [Header("NPC Movement")]
    public float rotationSpeed = 360f;
    public float checkAheadDistance = 10f;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        sidewalkMask = 1 << NavMesh.GetAreaFromName("Sidewalk");
        agent.areaMask = sidewalkMask;

        // will use root motion
        agent.updatePosition = false;
        agent.updateRotation = false;

        // make the crowd feel alive by changing radius and speed per NPC
        agent.radius = Random.Range(0.5f, 1.0f);
        agent.speed = Random.Range(1.8f, 2.2f);

        // make sure the collider radius matches the agent radius
        GetComponent<CapsuleCollider>().radius = agent.radius;

        meshRenderers = GetComponentsInChildren<SkinnedMeshRenderer>(true);
    }

    void Start()
    {
        // force the npcs to be on one side or the other of the sidewalk and not
        // clump up like ants (lane offset)
        laneOffset = Random.value > 0.5f ? 1.0f : -1.0f;
        PickForwardDestination();
    }

    void Update()
    {
        UpdateVisibility();

        if (!isVisible)
            return;

        HandleForward();
        HandleRotation();
        UpdateAnimation();
    }

    void OnAnimatorMove()
    {
        transform.position += animator.deltaPosition;

        // clamp to navmesh (sidewalk)
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 1.0f, sidewalkMask))
        {
            transform.position = hit.position;
        }

        agent.nextPosition = transform.position;
    }

    /// <summary>
    /// Check visibility of the NPCs for performance. If not visible the agent and animator
    /// should be disabled. If visible, make sure they are turned back on and keep moving.
    /// </summary>
    void UpdateVisibility()
    {
        bool currentlyVisible = false;

        foreach (SkinnedMeshRenderer renderer in meshRenderers)
        {
            if (renderer.isVisible)
            {
                currentlyVisible = true;
                break;
            }
        }

        if (currentlyVisible != isVisible)
        {
            isVisible = currentlyVisible;

            animator.enabled = isVisible;
            agent.enabled = isVisible;

            if (isVisible)
            {
                PickForwardDestination();
            }
        }
    }

    /// <summary>
    /// If close to the destination, pick a new forwards destination.
    /// </summary>
    void HandleForward()
    {
        if (!agent.pathPending && agent.remainingDistance < 2f)
        {
            PickForwardDestination();
        }
    }

    /// <summary>
    /// Pick a destination forwards relative to the NPC. This is to make them feel like 
    /// walking roads and less like ants. This is done by tweaking walk direction and
    /// using the lane offset to force the npcs into 'lanes' of the sidewalk so they
    /// dont clump up.
    /// </summary>
    void PickForwardDestination()
    {
        Vector3 forward = transform.forward;

        // randomly alter the direction
        forward += new Vector3(
            Random.Range(-0.3f, 0.3f),
            0f,
            Random.Range(-0.3f, 0.3f)
        );

        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

        Vector3 target =
            transform.position +
            forward.normalized * checkAheadDistance +
            right * laneOffset;

        NavMeshPath path = new();

        if (agent.CalculatePath(target, path) && path.corners.Length > 0)
        {
            agent.SetDestination(path.corners[^1]);
        }
        else
        {
            PickNewDirection();
        }
    }

    /// <summary>
    /// Pick a new direction to walk by picking a random angle and making sure its valid on navmesh.
    /// Will randomly decide on the size S M L of the turn and the direction of the turn will also
    /// be random.
    /// </summary>
    void PickNewDirection()
    {
        float angle;
        float choice = Random.value;

        // small turn
        if (choice < 0.6f)
        {
            angle = Random.Range(-45f, 45f);
        }
        // medium turn
        else if (choice < 0.9f)
        {
            angle = Random.Range(-90f, 90f);
        }
        // large turn
        else
        {
            angle = Random.Range(135f, 180f);
            // randomly flip direction for large turn
            if (Random.value > 0.5f)
            {
                angle = -angle;
            }
        }

        Vector3 newDirection = Quaternion.Euler(0, angle, 0) * transform.forward;
        Vector3 target = transform.position + newDirection * checkAheadDistance;

        if (NavMesh.SamplePosition(target, out NavMeshHit hit, checkAheadDistance, sidewalkMask))
        {
            agent.SetDestination(hit.position);
        }
    }

    /// <summary>
    /// Rotate NPC to face their moving direction.
    /// </summary>
    void HandleRotation()
    {
        Vector3 desiredVelocity = agent.desiredVelocity;
        desiredVelocity.y = 0f;

        if (desiredVelocity.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(desiredVelocity);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    /// <summary>
    /// Set the speed of the walk animation if the agent is moving, smooth it out.
    /// </summary>
    void UpdateAnimation()
    {
        float movingSpeed = agent.desiredVelocity.sqrMagnitude > 0.01f ? 1f : 0f;
        animator.SetFloat("Speed", movingSpeed, 0.15f, Time.deltaTime);
    }
}