// Contributor: Dev Patel
// I based this on a StackOverflow thread about Roblox-style camera controls and built on top of it
// https://stackoverflow.com/questions/51237405/roblox-like-camera-controls-c-sharp 
// Main things I added: collision so the camera doesn't clip through walls,
// vertical smoothing so it doesn't bob up and down with every step,
// and tighter smoothing while orbiting so it doesn't feel laggy when rotating

using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public Transform followPoint; // optional override for where camera looks
    [Header("View (Offset from target in target-space)")]
    public float distance = 9f;
    public float yawDegrees = 45f;
    public float pitchDegrees = 35f;
    public float minPitchDegrees = 15f;
    public float maxPitchDegrees = 75f;
    public float minDistance = 4f;
    public float maxDistance = 12f;
    public float zoomStep = 2f;
    public float targetLookHeightOffset = 1.5f; // how high above target to look at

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

    [Header("Delivery Spawn Focus")]
    public float focusLerpInDuration = 0.8f; // to delivery
    public float focusHoldDuration = 2f; // on delivery
    public float focusLerpOutDuration = 0.8f; // back to player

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

    public static ThirdPersonCamera Instance { get; private set;}

    void Awake()
    {
        Instance = this;
        targetYaw = yawDegrees;
        targetPitch = pitchDegrees;
        targetDistance = Mathf.Clamp(distance, minDistance, maxDistance);
        distance = targetDistance;
    }

    void LateUpdate()
    {
        if (!target) return;

        if (IsSuspended())
        {
            isRotating = false;
            ResetSmoothingState();
            return;
        }

        SanitizeCameraState();

        UpdateCameraInput();

        Vector3 targetPoint = GetTargetPoint();
        if (!IsFinite(targetPoint))
        {
            ResetSmoothingState();
            return;
        }

        // Smooth out vertical movement so the camera doesn't bob up and down every step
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

        // orbit offset: rotate a backward vector by our pitch/yaw to get cam position
        Quaternion orbit = Quaternion.Euler(pitchDegrees, yawDegrees, 0f);
        Vector3 offset = orbit * new Vector3(0f, 0f, -distance);

        Vector3 desiredPos = targetPoint + offset;
        if (!IsFinite(desiredPos))
        {
            ResetSmoothingState();
            return;
        }

        // pushes camera closer if something is in the way
        if (enableCollision)
        {
            Vector3 from = targetPoint;
            Vector3 to = desiredPos;
            Vector3 dir = (to - from);
            float dist = dir.magnitude;

            if (dist > 0.001f)
            {
                dir /= dist;
                // SphereCast instead of Raycast so the camera doesn't clip through walls
                // plain ray is too thin and misses corners that the camera would hit
                if (Physics.SphereCast(from, collisionRadius, dir, out RaycastHit hit, dist, collisionLayers, QueryTriggerInteraction.Ignore))
                {
                    desiredPos = hit.point - dir * collisionRadius;
                }
            }
        }

        // tighter smoothing while rotating so it doesn't feel too slow
        float activePositionSmoothTime = isRotating ? rotatingPositionSmoothTime : positionSmoothTime;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref posVel, activePositionSmoothTime);
        if (!IsFinite(transform.position))
        {
            transform.position = desiredPos;
            posVel = Vector3.zero;
        }

        // Rotation toward target
        Vector3 lookDirection = targetPoint - transform.position;
        if (lookDirection.sqrMagnitude < 0.0001f || !IsFinite(lookDirection))
        {
            ResetSmoothingState();
            return;
        }

        Quaternion desiredRot = Quaternion.LookRotation(lookDirection.normalized, Vector3.up);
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
        if (IsSuspended() || _isFocusing)
        {
            isRotating = false;
            return;
        }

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

        bool wasRotating = isRotating;

        isRotating = rotateOnlyWhileRightMouseHeld ? rightMouseHeld : true;

        if (!wasRotating && isRotating)
        {
            Debug.Log("[Camera] Started rotating");

            GameEventBus.Instance.Emit(
                new CameraRotationStartedEvent(gameObject)
            );
        }
        else if (wasRotating && !isRotating)
        {
            Debug.Log("[Camera] Stopped rotating");

            GameEventBus.Instance.Emit(
                new CameraRotationFinishedEvent(gameObject)
            );
        }

        if (!IsFinite(lookDelta))
        {
            lookDelta = Vector2.zero;
        }

        if (!IsFinite(scrollDelta))
        {
            scrollDelta = 0f;
        }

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

        // smoothly catch up to where the mouse moved
        yawDegrees = Mathf.SmoothDampAngle(yawDegrees, targetYaw, ref yawVel, orbitSmoothTime);
        pitchDegrees = Mathf.SmoothDampAngle(pitchDegrees, targetPitch, ref pitchVel, orbitSmoothTime);
    }

    Vector3 GetTargetPoint()
    {
        Vector3 playerPoint = followPoint != null
            ? followPoint.position
            : target.position + Vector3.up * targetLookHeightOffset;

        if (_isFocusing)
        {
            Vector3 deliveryPoint = _focusTarget + Vector3.up * targetLookHeightOffset;
            return Vector3.Lerp(playerPoint, deliveryPoint, _focusBlend);
        }

        return playerPoint;
    }

    // pause support, stops camera from moving when game is frozen
    bool IsSuspended()
    {
        return Time.timeScale <= 0f;
    }

    // zeroes out velocities so SmoothDamp doesn't mess up after resuming the game
    void ResetSmoothingState()
    {
        posVel = Vector3.zero;
        targetYVel = 0f;
        yawVel = 0f;
        pitchVel = 0f;
        distanceVel = 0f;
    }

    // Added these guards to handle some NaN issues that occurred during testing
    void SanitizeCameraState()
    {
        targetYaw = SanitizeFloat(targetYaw, yawDegrees);
        targetPitch = Mathf.Clamp(SanitizeFloat(targetPitch, pitchDegrees), minPitchDegrees, maxPitchDegrees);
        targetDistance = Mathf.Clamp(SanitizeFloat(targetDistance, distance), minDistance, maxDistance);

        yawDegrees = SanitizeFloat(yawDegrees, targetYaw);
        pitchDegrees = Mathf.Clamp(SanitizeFloat(pitchDegrees, targetPitch), minPitchDegrees, maxPitchDegrees);
        distance = Mathf.Clamp(SanitizeFloat(distance, targetDistance), minDistance, maxDistance);

        smoothedTargetY = SanitizeFloat(smoothedTargetY, GetTargetPoint().y);
    }

    static float SanitizeFloat(float value, float fallback)
    {
        return IsFinite(value) ? value : fallback;
    }

    static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }

    static bool IsFinite(Vector2 value)
    {
        return IsFinite(value.x) && IsFinite(value.y);
    }

    static bool IsFinite(Vector3 value)
    {
        return IsFinite(value.x) && IsFinite(value.y) && IsFinite(value.z);
    }

    //private Vector3? _focusOverride = null;
    private Vector3 _focusTarget;
    private float _focusBlend = 0f;
    private bool _isFocusing = false;

    public void FocusOnPoint(Vector3 worldPos, System.Action onComplete = null)
    {
        StartCoroutine(FocusCoroutine(worldPos, onComplete));
    }

    private IEnumerator FocusCoroutine(Vector3 worldPos, System.Action onComplete)
    {
        _focusTarget = worldPos;
        _isFocusing = true;

        // player to delivery item
        float t = 0f;
        while (t < focusLerpInDuration)
        {
            t += Time.deltaTime;
            _focusBlend = Mathf.SmoothStep(0f, 1f, t / focusLerpInDuration);
            yield return null;
        }
        _focusBlend = 1f;

        // hold on delivery item
        yield return new WaitForSeconds(focusHoldDuration);

        // back to player
        t = 0f;
        while (t < focusLerpOutDuration)
        {
            t += Time.deltaTime;
            _focusBlend = Mathf.SmoothStep(1f, 0f, t / focusLerpOutDuration);
            yield return null;
        }
        _focusBlend = 0f;
        _isFocusing = false;

        onComplete?.Invoke();
    }
}