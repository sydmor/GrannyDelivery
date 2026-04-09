// Contributor: Michael Klein
// Contributor: Dev Patel

using UnityEngine;
using System.Collections;

[RequireComponent(typeof(PlayerInputMovementHandler))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovementRootMotion : MonoBehaviour
{

    [Header("Skateboard Settings")]
    [SerializeField] private GameObject skateboardPrefab;
    [SerializeField] private Transform skateboardMount;
    [SerializeField] private AudioClip skatingSound;

    [Header("Speed Settings")]
    [SerializeField] private float rootMovementSpeed = 1f;
    [SerializeField] private float rootRotationSpeed = 10f;
    [SerializeField] private float skateboardSpeed = 5f;

    [Header("Roll Settings")]
    [SerializeField] private float rollSpeed = 3f;
    [SerializeField] private AudioClip rollSound;

    private Animator _anim;
    private Rigidbody _rb;
    private float defaultRootMovementSpeed;
    private float initialRootMovementSpeed;
    private float permanentSpeedMultiplier = 1f;
    private float activeTemporaryMultiplier = 1f;

    // Variables used for speed boost
    private Coroutine speedBoostCoroutine;

    private StateManager _stateManager = new();
    private StateContext _stateContext;
    private NormalPlayerMovementState _normalPlayerMovementState = new();
    private RollPlayerMovementState _rollPlayerMovementState = new();
    private SkateboardPlayerMovementState _skateboardPlayerMovementState = new();

    public void StartSkateboarding() => ChangeState("skateboard");
    public void EndSkateboarding() => ChangeState("normal");
    public float CurrentSpeed => rootMovementSpeed;
    public float BaseSpeed => defaultRootMovementSpeed;
    public float RotationSpeed => rootRotationSpeed;
    public float RollSpeed => rollSpeed;
    public float SkateSpeed => skateboardSpeed;


    void Awake()
    {
        _anim = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody>();
        defaultRootMovementSpeed = rootMovementSpeed;
        initialRootMovementSpeed = rootMovementSpeed;
        _stateContext = BuildStateContext();

        // Camera jitter is common when following a non-interpolated Rigidbody.
        if (_rb.interpolation == RigidbodyInterpolation.None)
        {
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

    }

    void Start()
    {
        _stateManager.ChangeState(_normalPlayerMovementState, _stateContext);
    }

    // Update is called once per frame
    void Update()
    {
        IState state = _stateManager.CurrentState;
        state.Tick(_stateContext);
    }

    private StateContext BuildStateContext()
    {
        StateContext stateContext = new(this.gameObject, ChangeState);
        stateContext.SetData("skateboardMountTransform", skateboardMount);
        stateContext.SetData("skateboardPrefab", skateboardPrefab);
        stateContext.SetData("skatingSound", skatingSound);
        stateContext.SetData("rollSound", rollSound);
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

    void FixedUpdate()
    {
        IState state = _stateManager.CurrentState;
        if (state is IFixedUpdate fixedUpdateState)
        {
            fixedUpdateState.FixedUpdate(_stateContext);
        }
    }


    void OnAnimatorMove()
    {
        IState state = _stateManager.CurrentState;
        if (state is IOnAnimatorMove onAnimMoveState)
        {
            onAnimMoveState.OnAnimatorMove(_stateContext);
        }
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
