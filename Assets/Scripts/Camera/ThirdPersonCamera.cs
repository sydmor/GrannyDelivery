using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target; 
    [Header("View (Offset from target in target-space)")]
    public float distance = 9f;
    public float height = 7f;
    public float yawDegrees = 45f; // rotate around target for nice isometric-ish view

    [Header("Smoothing")]
    public float positionSmoothTime = 0.12f;
    public float rotationSmoothTime = 0.10f;

    [Header("Collision")]
    public bool enableCollision = true;
    public float collisionRadius = 0.35f;
    public LayerMask collisionLayers = ~0;

    Vector3 posVel;

    void LateUpdate()
    {
        if (!target) return;

        // Build desired offset: rotate around Y for an angled neighborhood view
        Quaternion yaw = Quaternion.Euler(0f, yawDegrees, 0f);
        Vector3 offset = yaw * new Vector3(0f, height, -distance);

        Vector3 desiredPos = target.position + offset;

        if (enableCollision)
        {
            Vector3 from = target.position;
            Vector3 to = desiredPos;
            Vector3 dir = (to - from);
            float dist = dir.magnitude;

            if (dist > 0.001f)
            {
                dir /= dist;
                if (Physics.SphereCast(from, collisionRadius, dir, out RaycastHit hit, dist, collisionLayers, QueryTriggerInteraction.Ignore))
                {
                    desiredPos = hit.point - dir * collisionRadius;
                }
            }
        }

        // Smooth position
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref posVel, positionSmoothTime);

        // Smooth rotation (look at target)
        Quaternion desiredRot = Quaternion.LookRotation((target.position - transform.position).normalized, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, 1f - Mathf.Exp(-rotationSmoothTime * 60f * Time.deltaTime));
    }
}
