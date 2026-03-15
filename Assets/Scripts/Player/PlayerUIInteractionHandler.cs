// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerInputUIHandler : MonoBehaviour
{
    private PlayerInput _playerInput;

    public Vector2 Direction { get; private set; }
    public bool Close { get; private set; }
    public bool Submit { get; private set; }


    public void OnNavigate(InputValue value)
    {
        Direction = Vector2.zero;

        Vector2 input = value.Get<Vector2>();
        if (input.x < -0.50)
        {
            Direction = Vector2.left;
        }
        else if (input.x > 0.50)
        {
            Direction = Vector2.right;
        }
        else if (input.y < -0.50)
        {
            Direction = Vector2.down;
        }
        else if (input.y > 0.50)
        {
            Direction = Vector2.up;
        }
    }

    public void OnCancel(InputValue value)
    {
        Close = true;
    }

    public void ConsumeClose()
    {
        Close = false;
    }

    public void OnSubmit(InputValue value)
    {
        Debug.Log("Submitted");
        Submit = true;
    }

    public void ConsumeSubmit()
    {
        Submit = false;
    }

    public void Reset()
    {
        Submit = false;
        Close = false;
        Direction = Vector2.zero;
    }
}