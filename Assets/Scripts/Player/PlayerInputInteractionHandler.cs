using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Interactor))]
public class PlayerInputInteractionHandler : MonoBehaviour
{
    private Interactor _interactor;

    void Awake()
    {
        _interactor = GetComponent<Interactor>();
        if (!_interactor)
            Debug.Log(name + " must have Interactor component attached!");
    }

    public void OnInteract(InputValue value)
    {
        _interactor.Interact();
    }
}
