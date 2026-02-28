using UnityEngine;

[RequireComponent(typeof(PlayerUIInteractionHandler))]
public class Displayer : MonoBehaviour
{

    private PlayerUIInteractionHandler _playerUIInteractionHandler;

    public Displayable Displayable;

    public Vector2 pendingDirection = Vector2.zero;
    public bool pendingSubmit = false;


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
    }

    void LateUpdate()
    {
        if (Displayable == null) return;

        if (pendingDirection != Vector2.zero)
        {
            if (Time.unscaledTime >= nextAllowedMoveTime)
            {
                Displayable.Navigate(pendingDirection);

                nextAllowedMoveTime = Time.unscaledTime + navigateCooldown;
            }
        }

        if (pendingSubmit)
        {
            Displayable.Submit();
            _playerUIInteractionHandler.ConsumeSubmit();
        }
    }

    public void Display(Displayable displayable)
    {
        Debug.Log("THIS IS A TEST");
        Displayable = displayable;
        _playerUIInteractionHandler.Enable();
        Displayable.Display();
    }

    public void HideDisplay()
    {
        Displayable.gameObject.SetActive(false);
        Displayable = null;

        _playerUIInteractionHandler.Disable();
    }

}