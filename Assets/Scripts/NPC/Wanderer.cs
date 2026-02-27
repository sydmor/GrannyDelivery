using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CapsuleCollider))]
public class Wanderer : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;
    private SkinnedMeshRenderer[] meshRenderers;

    private bool isVisible = true;

    [Header("NPC Movement")]
    public float rotationSpeed = 360f;
    public float checkAheadDistance = 100f;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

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

        // clamp to navmesh
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 1.0f, NavMesh.AllAreas))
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
    /// walking roads and less like ants.
    /// </summary>
    void PickForwardDestination()
    {
        Vector3 forwardTarget = transform.position + transform.forward * checkAheadDistance;
        NavMeshPath path = new NavMeshPath();

        if (agent.CalculatePath(forwardTarget, path) && path.corners.Length > 0)
        {
            agent.SetDestination(path.corners[path.corners.Length - 1]);
        }
        else
        {
            PickNewDirection();
        }
    }

    /// <summary>
    /// Pick a new direction to walk by picking a random angle and making sure its valid on navmesh.
    /// </summary>
    void PickNewDirection()
    {
        float angle = Random.Range(90f, 180f) * (Random.value > 0.5f ? 1 : -1);
        Vector3 newDirection = Quaternion.Euler(0, angle, 0) * transform.forward;
        Vector3 target = transform.position + newDirection * checkAheadDistance;

        if (NavMesh.SamplePosition(target, out NavMeshHit hit, checkAheadDistance, NavMesh.AllAreas))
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