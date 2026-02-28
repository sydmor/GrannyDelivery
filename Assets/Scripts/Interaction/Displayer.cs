using System;
using UnityEngine;

public class Displayer : MonoBehaviour
{
    public Displayable Displayable;

    private PlayerUIInteractionHandler _playerUIInteractionHandler;

    private Vector2 pendingDirection = Vector2.zero;
    private bool pendingSubmit = false;
    private bool pendingClose = false;

    private float nextAllowedMoveTime = 0f;
    [SerializeField] private float navigateCooldown = 0.3f;

    void Awake()
    {
        _playerUIInteractionHandler = GetComponent<PlayerUIInteractionHandler>();
        if (!_playerUIInteractionHandler)
            Debug.LogError("PlayerUIInteractionHandler component was not assigned to " + name);
    }

    void Update()
    {
        pendingDirection = _playerUIInteractionHandler.Direction;
        pendingSubmit = _playerUIInteractionHandler.Submit;
        pendingClose = _playerUIInteractionHandler.Close;
    }

    void LateUpdate()
    {
        if (Displayable == null) return;

        if (pendingDirection != Vector2.zero)
        {
            if (Time.unscaledTime >= nextAllowedMoveTime)
            {
                Displayable.NavigateEvent.Invoke(pendingDirection);

                nextAllowedMoveTime = Time.unscaledTime + navigateCooldown;
            }
        }

        if (pendingSubmit)
        {
            Displayable.SubmitEvent.Invoke();
            _playerUIInteractionHandler.ConsumeSubmit();
        }

        if (pendingClose)
        {
            Displayable.CloseEvent.Invoke();
            _playerUIInteractionHandler.ConsumeClose();
            _playerUIInteractionHandler.Disable();
        }
    }

    public void Display(Displayable displayable)
    {
        Displayable = displayable;
        _playerUIInteractionHandler.Enable();
        Action OnClose = () => _playerUIInteractionHandler.Disable();
        Displayable.DisplayEvent.Invoke(OnClose);
    }


}