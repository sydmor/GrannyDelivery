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

    public bool DisableInput = false;

    public void OnMove(InputValue value)
    {
        if (DisableInput)
        {
            Movement = Vector2.zero;
            Direction = Vector3.zero;
        }
        else
        {
            Movement = value.Get<Vector2>();
            Direction = new Vector3(Movement.x, 0f, Movement.y);
        }
    }

}
