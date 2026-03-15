// Contributor: Michael Klein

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

    private InputAction _moveAction;

    public void Awake()
    {
        PlayerInput playerInput = GetComponent<PlayerInput>();
        if (!playerInput)
            Debug.LogError("PlayerInput component is not attached to " + name);
        else
        {
            _moveAction = playerInput.actions["Move"];
            if (_moveAction == null)
                Debug.LogError("Move action does not exist for playerInput");
        }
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
    Enables move action and ensure that current input value is mapped to Movement and Direction
    */
    public void EnableInput()
    {
        _moveAction.Enable();
        MapMoveInputValue(_moveAction.ReadValue<Vector2>());
    }

    /*
    Disables move action and stops and changes to movement and direction
    */
    public void DisableInput()
    {
        _moveAction.Disable();
        Movement = Vector2.zero;
        Direction = Vector3.zero;
    }

}
