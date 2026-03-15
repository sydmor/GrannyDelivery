// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{

    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private PlayerInputInteractionHandler _interactionHandler;
    [SerializeField] private PlayerInputMovementHandler _movementHandler;
    [SerializeField] private PlayerInputUIHandler _uiHandler;

    public void EnterUIMode()
    {
        _playerInput.SwitchCurrentActionMap("UI");
        _uiHandler.enabled = true;
        _movementHandler.enabled = false;
        _interactionHandler.enabled = false;
    }

    public void EnterPlayMode()
    {
        _playerInput.SwitchCurrentActionMap("Player");
        _movementHandler.enabled = true;
        _interactionHandler.enabled = true;
        _uiHandler.enabled = false;
    }

    public void DisableMovementInput()
    {

    }
}
