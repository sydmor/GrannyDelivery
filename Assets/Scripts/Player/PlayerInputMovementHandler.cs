using UnityEngine;
using UnityEngine.InputSystem;

// Unity's out of the box solution for player inputs is leveraged.  Documentation for this system
// can be found by the below link.
// https://docs.unity3d.com/Packages/com.unity.inputsystem@1.18/manual/Workflows.html

[RequireComponent(typeof(PlayerInput))]
public class PlayerInputMovementHandler : MonoBehaviour
{
    public Vector2 Movement { get; private set; }
    public Vector3 Direction { get; private set; }

    private PlayerInput _playerInput;

    public void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        if (!_playerInput)
            Debug.LogError("PlayerInput component is not attached to " + name);
    }

    public void OnMove(InputValue value)
    {
        MapMoveInputValue(value.Get<Vector2>());
    }

    /*
    Maps the input value (Vector2) for Move action to Movement and Direction vectors
    */
    private void MapMoveInputValue(Vector2 value)
    {
        Movement = value;
        Direction = new Vector3(value.x, 0f, value.y);
    }

    /*
    Enables input and ensure that current input value is mapped to Movement and Direction
    */
    public void EnableInput()
    {
        _playerInput.ActivateInput();
        // InputAction moveAction = _playerInput.actions["Move"];
        // MapMoveInputValue(moveAction.ReadValue<Vector2>());
    }

    /*
    Disables input and stops and changes to movement and direction
    */
    public void DisableInput()
    {
        _playerInput.DeactivateInput();
        Movement = Vector2.zero;
        Direction = Vector3.zero;
    }

}
