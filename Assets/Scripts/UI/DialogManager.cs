// Contributor: Michael Klein

using System;
using UnityEngine;

public interface IDialog
{
    void Display();
    void Reset();
}

public class DialogManager : MonoBehaviour
{
    [SerializeField] private PlayerInputUIHandler _playerInputUIHandler;

    [Header("Dialogs")]
    [SerializeField] private YesNoDialog _yesNoDialog;
    [SerializeField] private DeliveryOptionsDialog _deliveryOptionsDialog;
    [SerializeField] private DeliveryCompletedDialog _deliveryCompletedDialog;
    [SerializeField] private NotificationDialog _notificationDialog;
    [SerializeField] private MapDialog _mapDialog;

    public IDialog CurrentDialog { get; private set; }

    private float nextAllowedMoveTime = 0f;
    [SerializeField] private float navigateCooldown = 0.3f;

    void LateUpdate()
    {
        if (CurrentDialog != null)
        {
            bool close = _playerInputUIHandler.Close;
            if (close)
            {
                CloseDialog();
                _playerInputUIHandler.ConsumeClose();
            }
        }
        if (CurrentDialog != null && CurrentDialog is INavigatable navigatable)
        {
            Vector2 direction = _playerInputUIHandler.Direction;
            if (direction != Vector2.zero)
            {
                if (Time.unscaledTime >= nextAllowedMoveTime)
                {
                    navigatable.OnNavigate(direction);
                    nextAllowedMoveTime = Time.unscaledTime + navigateCooldown;
                }
            }
        }
        if (CurrentDialog != null && CurrentDialog is ISubmittable submittable)
        {
            bool submit = _playerInputUIHandler.Submit;
            if (submit)
            {
                submittable.OnSubmit();
                _playerInputUIHandler.ConsumeSubmit();
            }
        }
    }

    private void DisplayDialog(IDialog dialog)
    {
        if (CurrentDialog != null)
        {
            CloseDialog();
        }
        GameContext.Instance.PlayerInputManager.EnterUIMode();
        CurrentDialog = dialog;
        CurrentDialog.Display();
        Time.timeScale = 0f;
    }

    public void CloseDialog()
    {
        CloseDialog("");
    }

    public void CloseDialog(string data)
    {
        if (CurrentDialog != null)
        {
            CurrentDialog.Reset();
            Time.timeScale = 1f;
            GameContext.Instance.PlayerInputManager.EnterPlayMode();
            GameEventBus.Instance.Emit(new DialogClosedEvent(gameObject, CurrentDialog.GetType().Name, data));
            CurrentDialog = null;
        }
    }

    public void DisplayYesNoDialog(string title, string message, Action onYes, Action onNo)
    {
        // To ensure dialog is reset before the action is invoked, we will wrap the action.
        Action wrappedYes = WrapAction(onYes, _yesNoDialog);
        Action wrappedNo = WrapAction(onNo, _yesNoDialog);
        YesNoDialogConfig config = new(title, message, wrappedYes, wrappedNo);
        _yesNoDialog.Build(config);
        DisplayDialog(_yesNoDialog);
    }

    public void DisplayDeliveryOptionsDialog()
    {
        _deliveryOptionsDialog.Build();
        DisplayDialog(_deliveryOptionsDialog);
    }

    public void DisplayDeliveryCompletedDialog()
    {
        _deliveryCompletedDialog.Build();
        DisplayDialog(_deliveryCompletedDialog);
    }

    public void DisplayNotificationDialog(string title, string message, UIButton button)
    {
        Action wrappedAction = WrapAction(button.Action, null);
        button.Action = wrappedAction;
        NotificationDialogConfig config = new(title, message, button);
        _notificationDialog.Build(config);
        DisplayDialog(_notificationDialog);
    }

    public void DisplayMapDialog()
    {
        DisplayDialog(_mapDialog);
    }

    private Action WrapAction(Action action, IDialog dialog)
    {
        Action wrapped = () =>
        {
            CloseDialog();
            action?.Invoke();
        };

        return wrapped;
    }


}
