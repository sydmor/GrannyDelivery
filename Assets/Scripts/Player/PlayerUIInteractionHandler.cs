using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerUIInteractionHandler : MonoBehaviour
{
    private PlayerInput _playerInput;

    public Vector2 Direction { get; private set; }
    public bool Close { get; private set; }
    public bool Submit { get; private set; }

    void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        if (!_playerInput)
            Debug.LogError("PlayerInput component was not assigned to " + name);
    }

    public void Enable()
    {
        _playerInput.SwitchCurrentActionMap("UI");
    }

    public void Disable()
    {
        _playerInput.SwitchCurrentActionMap("Player");
    }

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
}