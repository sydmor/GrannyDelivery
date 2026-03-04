using System;
using UnityEngine;

public interface IDialog
{
    void Display();
    void Reset();
}

public interface INavigatable
{
    void OnNavigate(Vector2 direction);
}


public class DialogManager : MonoBehaviour
{
    [SerializeField] private PlayerUIInteractionHandler _playerUIInteractionHandler;

    [SerializeField] private YesNoDialog _yesNoDialog;

    private IDialog _currentDialog;

    void LateUpdate()
    {
        if (_currentDialog != null)
        {
            bool close = _playerUIInteractionHandler.Close;
            if (close)
            {
                CloseDialog();
            }
        }
        if (_currentDialog != null && _currentDialog is INavigatable navigatable)
        {
            Vector2 direction = _playerUIInteractionHandler.Direction;
            if (direction != Vector2.zero)
            {
                navigatable.OnNavigate(direction);
            }
        }
    }

    private void DisplayDialog(IDialog dialog)
    {
        _currentDialog = dialog;
        _playerUIInteractionHandler.Enable();
        _currentDialog.Display();
    }

    public void CloseDialog()
    {
        if (_currentDialog != null)
        {
            _currentDialog.Reset();
            _playerUIInteractionHandler.Disable();
            _currentDialog = null;
        }
    }

    public void DisplayYesNoDialog(string title, string message, Action onYes, Action onNo)
    {
        // To ensure dialog is reset before the action is invoked, we will wrap the action.
        Action wrappedYes = WrapAction(onYes, _yesNoDialog);
        Action wrappedNo = WrapAction(onNo, _yesNoDialog);
        YesNoDialogConfig config = new(title, message, onYes, onNo);
        _yesNoDialog.Build(config);
        DisplayDialog(_yesNoDialog);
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
