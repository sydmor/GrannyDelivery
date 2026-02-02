using UnityEngine;

[RequireComponent(typeof(PlayerInputMovementHandler))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovementRootMotion : MonoBehaviour
{

    private Animator _anim;
    private Rigidbody _rb;
    private PlayerInputMovementHandler _playerInputMovementHandler;

    private Vector2 movementInput;
    private Vector3 directionInput;

    public float rootMovementSpeed = 1f;
    public float rootRotationSpeed = 10f;

    void Awake()
    {
        _anim = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody>();
        _playerInputMovementHandler = GetComponent<PlayerInputMovementHandler>();
    }

    // Update is called once per frame
    void Update()
    {
        if (_playerInputMovementHandler.enabled)
        {
            movementInput = _playerInputMovementHandler.Movement;
            directionInput = _playerInputMovementHandler.Direction;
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
}
