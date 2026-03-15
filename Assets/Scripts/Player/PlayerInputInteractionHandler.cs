// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Interactor))]
public class PlayerInputInteractionHandler : MonoBehaviour
{
    private Interactor _interactor;
    private PlayerInput _playerInput;
    private InputAction _interactAction;

    void Awake()
    {
        _interactor = GetComponent<Interactor>();
        if (!_interactor)
        {
            Debug.Log(name + " must have Interactor component attached!");
        }

        _playerInput = GetComponent<PlayerInput>();
        if (!_playerInput)
        {
            Debug.Log(name + " must have PlayerInput component attached!");
        }
        else
        {
            // Subscribe to OnControlsChanged upon script Awake
            _playerInput.onControlsChanged += OnControlsChanged;
            // Set _interactAction with 'Interact' input action.
            _interactAction = _playerInput.actions["Interact"];
        }

        if (_interactor && _playerInput && _interactAction != null)
        {
            // Invoke to ensure Interactor component is set with the correct
            // button binding for button hint..
            UpdateInteractBinding();
        }

    }

    public void OnInteract(InputValue value)
    {
        _interactor.Interact();
    }

    public void OnDestroy()
    {
        // To prevent a memory leak, OnControlsChanged needs to be unsubscribed
        _playerInput.onControlsChanged -= OnControlsChanged;
    }

    /*
        The below method will invoked when the controls 
        change (from keyboard to gamepad or vice verse).
        When controls change, the binding for Interact action
        will need to be updated so Interactor displays correct
        button hint.
    */
    private void OnControlsChanged(PlayerInput playerInput)
    {
        _interactAction = _playerInput?.actions["Interact"];
        if (_interactAction != null)
        {
            UpdateInteractBinding();
        }
    }

    // When invoked, Interactor component will be updated with
    // the correct Interact button binding.  This is needed for the
    // button hint.
    private void UpdateInteractBinding()
    {
        string binding = _interactAction.GetBindingDisplayString();
        _interactor.UpdateInteractButtonBinding(binding);
    }
}
