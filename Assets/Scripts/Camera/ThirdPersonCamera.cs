using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target; 
    public Transform followPoint;
    [Header("View (Offset from target in target-space)")]
    public float distance = 9f;
    public float yawDegrees = 45f;
    public float pitchDegrees = 35f;
    public float minPitchDegrees = 15f;
    public float maxPitchDegrees = 75f;
    public float minDistance = 4f;
    public float maxDistance = 12f;
    public float zoomStep = 2f;
    public float targetLookHeightOffset = 1.5f;

    [Header("Target Follow")]
    public bool smoothTargetVerticalMotion = true;
    public float targetVerticalSmoothTime = 0.12f;

    [Header("Input")]
    public bool rotateOnlyWhileRightMouseHeld = true;
    public float mouseSensitivity = 0.2f;
    public bool lockCursorWhileRotating = true;
    public float maxMouseDeltaPerFrame = 40f;

    [Header("Smoothing")]
    public float positionSmoothTime = 0.12f;
    public float rotatingPositionSmoothTime = 0.04f;
    public float rotationSmoothTime = 0.10f;
    public float orbitSmoothTime = 0.06f;
    public float zoomSmoothTime = 0.08f;
    public bool keepTargetCentered = true;

    [Header("Collision")]
    public bool enableCollision = true;
    public float collisionRadius = 0.35f;
    public LayerMask collisionLayers = ~0;

    Vector3 posVel;
    float targetYVel;
    float smoothedTargetY;
    float yawVel;
    float pitchVel;
    float distanceVel;
    float targetYaw;
    float targetPitch;
    float targetDistance;
    bool isRotating;
    bool hasInitializedTargetY;

    void Awake()
    {
        targetYaw = yawDegrees;
        targetPitch = pitchDegrees;
        targetDistance = Mathf.Clamp(distance, minDistance, maxDistance);
        distance = targetDistance;
    }

    void LateUpdate()
    {
        if (!target) return;

        UpdateCameraInput();

        Vector3 targetPoint = GetTargetPoint();
        if (smoothTargetVerticalMotion)
        {
            if (!hasInitializedTargetY)
            {
                smoothedTargetY = targetPoint.y;
                hasInitializedTargetY = true;
            }

            smoothedTargetY = Mathf.SmoothDamp(smoothedTargetY, targetPoint.y, ref targetYVel, targetVerticalSmoothTime);
            targetPoint.y = smoothedTargetY;
        }

        distance = Mathf.SmoothDamp(distance, targetDistance, ref distanceVel, zoomSmoothTime);

        // Build desired offset using orbit yaw/pitch around the target point
        Quaternion orbit = Quaternion.Euler(pitchDegrees, yawDegrees, 0f);
        Vector3 offset = orbit * new Vector3(0f, 0f, -distance);

        Vector3 desiredPos = targetPoint + offset;

        if (enableCollision)
        {
            Vector3 from = targetPoint;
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

        // Use tighter position smoothing while orbiting to reduce dizzy swing.
        float activePositionSmoothTime = isRotating ? rotatingPositionSmoothTime : positionSmoothTime;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref posVel, activePositionSmoothTime);

        // Rotation toward target
        Quaternion desiredRot = Quaternion.LookRotation((targetPoint - transform.position).normalized, Vector3.up);
        if (keepTargetCentered)
        {
            transform.rotation = desiredRot;
        }
        else
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, 1f - Mathf.Exp(-rotationSmoothTime * 60f * Time.deltaTime));
        }
    }

    void UpdateCameraInput()
    {
        bool rightMouseHeld = false;
        Vector2 lookDelta = Vector2.zero;
        float scrollDelta = 0f;

        #if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null)
        {
            rightMouseHeld = Mouse.current.rightButton.isPressed;
            lookDelta = Mouse.current.delta.ReadValue();
            scrollDelta = Mouse.current.scroll.ReadValue().y;
        }
        #elif ENABLE_LEGACY_INPUT_MANAGER
        rightMouseHeld = Input.GetMouseButton(1);
        lookDelta = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * 15f;
        scrollDelta = Input.mouseScrollDelta.y;
        #endif

        isRotating = rotateOnlyWhileRightMouseHeld ? rightMouseHeld : true;

        if (lockCursorWhileRotating)
        {
            Cursor.lockState = isRotating ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !isRotating;
        }

        if (isRotating)
        {
            lookDelta = Vector2.ClampMagnitude(lookDelta, maxMouseDeltaPerFrame);
            targetYaw += lookDelta.x * mouseSensitivity;
            targetPitch -= lookDelta.y * mouseSensitivity;
            targetPitch = Mathf.Clamp(targetPitch, minPitchDegrees, maxPitchDegrees);
        }

        if (Mathf.Abs(scrollDelta) > 0.001f)
        {
            targetDistance -= Mathf.Sign(scrollDelta) * zoomStep;
            targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);
        }

        // Always converge to target angles for stable settle behavior.
        yawDegrees = Mathf.SmoothDampAngle(yawDegrees, targetYaw, ref yawVel, orbitSmoothTime);
        pitchDegrees = Mathf.SmoothDampAngle(pitchDegrees, targetPitch, ref pitchVel, orbitSmoothTime);
    }

    Vector3 GetTargetPoint()
    {
        if (followPoint != null)
        {
            return followPoint.position;
        }

        return target.position + Vector3.up * targetLookHeightOffset;
    }
}
