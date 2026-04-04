// Contributor: Michael Klein
// Contributor: Dev Patel

using UnityEngine;
using System.Collections;
using UnityEditor.Build;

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
    private bool sprinting;
    private bool rollIntent;

    public float rootMovementSpeed = 1f;
    public float rootRotationSpeed = 10f;
    public float rollSpeed = 3f;
    public float skateboardSpeed;
    private float defaultRootMovementSpeed;
    private float initialRootMovementSpeed;
    private float permanentSpeedMultiplier = 1f;
    private float activeTemporaryMultiplier = 1f;

    [SerializeField] private GameObject skateboardPrefab;
    [SerializeField] private Transform skateboardMount;

    // private GameObject currentSkateboard;
    // public enum PlayerState
    // {
    //     NORMAL,
    //     SKATEBOARDING,
    //     ROLLING
    // }

    // public PlayerState CurrentState { get; private set; } = PlayerState.NORMAL;


    // Variables used for speed boost
    private Coroutine speedBoostCoroutine;

    public float CurrentSpeed => rootMovementSpeed;
    public float BaseSpeed => defaultRootMovementSpeed;

    private StateManager _stateManager = new();
    private StateContext _stateContext;
    private NormalPlayerMovementState _normalPlayerMovementState = new();
    private RollPlayerMovementState _rollPlayerMovementState = new();
    private SkateboardPlayerMovementState _skateboardPlayerMovementState = new();

    public void StartSkateboarding() => ChangeState("skateboard");

    void Awake()
    {
        _anim = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody>();
        _playerInputMovementHandler = GetComponent<PlayerInputMovementHandler>();
        defaultRootMovementSpeed = rootMovementSpeed;
        initialRootMovementSpeed = rootMovementSpeed;
        _stateContext = BuildStateContext();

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

    void Start()
    {
        _stateManager.ChangeState(_normalPlayerMovementState, _stateContext);
    }

    // Update is called once per frame
    void Update()
    {
        // if (_playerInputMovementHandler.enabled)
        // {
        //     movementInput = _playerInputMovementHandler.Movement;
        //     directionInput = GetCameraRelativeDirection(movementInput);
        //     sprinting = _playerInputMovementHandler.IsSprintButtonPressed();
        //     rollIntent = _playerInputMovementHandler.RollPressed;
        // }
        IState state = _stateManager.CurrentState;
        state.Tick(_stateContext);
    }

    private StateContext BuildStateContext()
    {
        StateContext stateContext = new(this.gameObject, ChangeState);
        stateContext.SetData("skateboardMountTransform", skateboardMount);
        stateContext.SetData("skateboardPrefab", skateboardPrefab);
        return stateContext;
    }

    private void ChangeState(string state)
    {
        if (string.Equals(state, "roll", System.StringComparison.OrdinalIgnoreCase))
        {
            _stateManager.ChangeState(_rollPlayerMovementState, _stateContext);
        }
        else if (string.Equals(state, "normal", System.StringComparison.OrdinalIgnoreCase))
        {
            _stateManager.ChangeState(_normalPlayerMovementState, _stateContext);
        }
        else if (string.Equals(state, "skateboard", System.StringComparison.OrdinalIgnoreCase))
        {
            _stateManager.ChangeState(_skateboardPlayerMovementState, _stateContext);
        }
        else
        {
            Debug.LogError(state + " does not have a proper state mapping.");
        }
    }

    // public void EnterSkateboard()
    // {
    //     CurrentState = PlayerState.SKATEBOARDING;

    //     // Spawn skateboard slightly above mount
    //     Vector3 skateboardPos = skateboardMount.position + Vector3.up * 0.1f;
    //     GameObject skateboard = Instantiate(skateboardPrefab, skateboardPos, skateboardMount.rotation);

    //     // Make skateboard kinematic to avoid physics push
    //     Rigidbody skateboardRb = skateboard.GetComponent<Rigidbody>();
    //     if (skateboardRb != null)
    //     {
    //         skateboardRb.isKinematic = true;
    //     }

    //     // Reset player velocity to prevent sudden launch
    //     _rb.linearVelocity = Vector3.zero;
    //     _rb.angularVelocity = Vector3.zero;

    //     // Snap player on top of skateboard mount
    //     transform.position = skateboardMount.position + Vector3.up * 0.05f;
    //     transform.rotation = skateboardMount.rotation;

    //     // Parent skateboard to player mount
    //     skateboard.transform.SetParent(skateboardMount);

    //     // Set animator
    //     _anim.SetBool("skateboard", true);
    //     _anim.SetTrigger("skateboardTrigger");
    // }

    // private void ExitSkateboard()
    // {
    //     if (currentSkateboard != null)
    //     {
    //         Destroy(currentSkateboard);
    //         currentSkateboard = null;
    //     }
    // }

    // private void EnterRoll()
    // {
    //     CurrentState = PlayerState.ROLLING;
    //     _anim.SetTrigger("roll");
    //     _playerInputMovementHandler.ConsumeRoll();
    // }

    void FixedUpdate()
    {
        IState state = _stateManager.CurrentState;
        if (state is IFixedUpdate fixedUpdateState)
        {
            fixedUpdateState.FixedUpdate(_stateContext);
        }
        // UpdateAnimatorParams();
    }

    // void UpdateAnimatorParams()
    // {
    // _anim.SetFloat("move_forward", movementInput.magnitude);
    // _anim.SetBool("sprinting", sprinting);
    // if (rollIntent)
    // {
    //     _anim.SetTrigger("roll");
    //     _playerInputMovementHandler.ConsumeRoll();
    // }

    // if (directionInput.sqrMagnitude > 0.0001)
    // {
    //     Vector3 currPlayerDirection = transform.forward;
    //     float angleBetweenCurrAndTargetDirections = Vector3.SignedAngle(currPlayerDirection, directionInput.normalized, Vector3.up);
    //     float normalizedTurn = Mathf.Clamp(angleBetweenCurrAndTargetDirections / 180f, -1f, 1f);
    //     _anim.SetFloat("turn", normalizedTurn);
    // }
    // else
    // {
    //     _anim.SetFloat("turn", 0f);
    // }

    // }

    void OnAnimatorMove()
    {
        IState state = _stateManager.CurrentState;
        if (state is IOnAnimatorMove onAnimMoveState)
        {
            onAnimMoveState.OnAnimatorMove(_stateContext);
        }
        // Apply root rotation
        // if (directionInput.sqrMagnitude > 0.001)
        // {
        //     Quaternion targetRotation = Quaternion.LookRotation(directionInput.normalized, Vector3.up);
        //     Quaternion newRootRotation = Quaternion.Slerp(_rb.rotation, targetRotation, rootRotationSpeed * Time.deltaTime);
        //     _rb.MoveRotation(newRootRotation);
        // }

        // Vector3 animDeltaPosition = _anim.deltaPosition;

        // float speedMultiplier = rootMovementSpeed;

        // if (CurrentState == PlayerState.ROLLING)
        //     speedMultiplier = rollSpeed;
        // else if (CurrentState == PlayerState.SKATEBOARDING)
        //     speedMultiplier *= skateboardSpeed;

        // // Apply root motion
        // _rb.MovePosition(_rb.position + animDeltaPosition * speedMultiplier);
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
        activeTemporaryMultiplier = multiplier;
        RefreshRootMovementSpeed();

        yield return new WaitForSeconds(duration);

        activeTemporaryMultiplier = 1f;
        RefreshRootMovementSpeed();
        speedBoostCoroutine = null;
    }

    public void SetSpeed(float mult)
    {
        permanentSpeedMultiplier *= mult;
        RefreshRootMovementSpeed();
    }

    public void AdjustBaseSpeedBy(float amount)
    {
        initialRootMovementSpeed = Mathf.Max(0.1f, initialRootMovementSpeed + amount);
        RefreshRootMovementSpeed();
    }

    public void ResetPowerupEffects()
    {
        if (speedBoostCoroutine != null)
        {
            StopCoroutine(speedBoostCoroutine);
            speedBoostCoroutine = null;
        }

        activeTemporaryMultiplier = 1f;
        permanentSpeedMultiplier = 1f;
        initialRootMovementSpeed = defaultRootMovementSpeed;
        RefreshRootMovementSpeed();
    }

    public void PlayItemUseAnimation(string triggerName)
    {
        if (_anim == null || string.IsNullOrWhiteSpace(triggerName))
        {
            return;
        }

        if (!HasAnimatorParameter(triggerName, AnimatorControllerParameterType.Trigger))
        {
            return;
        }

        _anim.SetTrigger(triggerName);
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

    private bool HasAnimatorParameter(string parameterName, AnimatorControllerParameterType parameterType)
    {
        foreach (AnimatorControllerParameter parameter in _anim.parameters)
        {
            if (parameter.type == parameterType && parameter.name == parameterName)
            {
                return true;
            }
        }

        return false;
    }

    private void RefreshRootMovementSpeed()
    {
        rootMovementSpeed = initialRootMovementSpeed * permanentSpeedMultiplier * activeTemporaryMultiplier;
    }
}
