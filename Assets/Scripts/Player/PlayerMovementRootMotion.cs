using UnityEngine;
using System.Collections;

[RequireComponent(typeof(PlayerInputMovementHandler))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovementRootMotion : MonoBehaviour
{
    [Header("Camera Relative Movement")]
    [SerializeField] private Transform cameraTransform;

    private Animator _anim;
    private Rigidbody _rb;
    private PlayerInputMovementHandler _playerInputMovementHandler;

    private Vector2 movementInput;
    private Vector3 directionInput;

    public float rootMovementSpeed = 1f;
    public float rootRotationSpeed = 10f;

    // Variables used for speed boost
    private float originalSpeed;
    private Coroutine speedBoostCoroutine;

    // Do not change this to change character speed.  It is used to determine appropriate time length for delivery.
    public float BaseRootMovementSpeed { get; private set; }

    void Awake()
    {
        BaseRootMovementSpeed = rootMovementSpeed;
        _anim = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody>();
        _playerInputMovementHandler = GetComponent<PlayerInputMovementHandler>();

        // Camera jitter is common when following a non-interpolated Rigidbody.
        if (_rb.interpolation == RigidbodyInterpolation.None)
        {
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (_playerInputMovementHandler.enabled)
        {
            movementInput = _playerInputMovementHandler.Movement;
            directionInput = GetCameraRelativeDirection(movementInput);
        }
    }

    void FixedUpdate()
    {
        UpdateAnimatorParams();
    }

    void UpdateAnimatorParams()
    {
        _anim.SetFloat("move_forward", movementInput.magnitude);

        if (directionInput.sqrMagnitude > 0.0001)
        {
            Vector3 currPlayerDirection = transform.forward;
            float angleBetweenCurrAndTargetDirections = Vector3.SignedAngle(currPlayerDirection, directionInput.normalized, Vector3.up);
            float normalizedTurn = Mathf.Clamp(angleBetweenCurrAndTargetDirections / 180f, -1f, 1f);
            _anim.SetFloat("turn", normalizedTurn);
        }
        else
        {
            _anim.SetFloat("turn", 0f);
        }

    }

    void OnAnimatorMove()
    {
        // Apply root rotation
        if (directionInput.sqrMagnitude > 0.001)
        {
            Quaternion targetRotation = Quaternion.LookRotation(directionInput.normalized, Vector3.up);
            Quaternion newRootRotation = Quaternion.Slerp(_rb.rotation, targetRotation, rootRotationSpeed * Time.deltaTime);
            _rb.MoveRotation(newRootRotation);
        }

        // Apply root motion
        _rb.MovePosition(_rb.position + _anim.deltaPosition * rootMovementSpeed);
    }

    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        if (input.sqrMagnitude <= 0.0001f)
        {
            return Vector3.zero;
        }

        // Fallback to world-relative movement if camera reference is missing.
        if (cameraTransform == null)
        {
            return new Vector3(input.x, 0f, input.y).normalized;
        }

        Vector3 camForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 camRight = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        return (camForward * input.y + camRight * input.x).normalized;
    }

    // Coroutine used for speed boost
    private IEnumerator SpeedBoostRoutine(float multiplier, float duration)
    {
        originalSpeed = rootMovementSpeed;

        rootMovementSpeed *= multiplier;

        yield return new WaitForSeconds(duration);

        rootMovementSpeed = originalSpeed;
        speedBoostCoroutine = null;
    }

    public void SetSpeed(float mult)
    {
        rootMovementSpeed *= mult;
    }

    // Item gives speed boost to character - calls this function
    public void ActivateSpeedBoost(float multiplier, float duration)
    {
        // If already boosted, reset timer instead of stacking
        if (speedBoostCoroutine != null)
        {
            StopCoroutine(speedBoostCoroutine);
        }

        speedBoostCoroutine = StartCoroutine(SpeedBoostRoutine(multiplier, duration));
    }
}
