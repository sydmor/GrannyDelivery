using System;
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
            _playerInput.onControlsChanged += OnControlsChanged;
            _interactAction = _playerInput.actions["Interact"];
            UpdateInteractBinding();
        }

    }

    public void OnInteract(InputValue value)
    {
        _interactor.Interact();
    }

    public void OnDestroy()
    {
        _playerInput.onControlsChanged -= OnControlsChanged;
    }

    private void OnControlsChanged(PlayerInput playerInput)
    {
        _interactAction = _playerInput?.actions["Interact"];
        if (_interactAction != null)
        {
            UpdateInteractBinding();
        }
    }

    private void UpdateInteractBinding()
    {
        string binding = _interactAction.GetBindingDisplayString();
        _interactor.UpdateInteractButtonBinding(binding);
    }
}
