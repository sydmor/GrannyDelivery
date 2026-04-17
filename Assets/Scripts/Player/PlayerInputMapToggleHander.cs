// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputMapToggleHander : MonoBehaviour
{

    public void OnMap(InputValue value)
    {
        DialogManager dialogManager = GameContext.Instance.DialogManager;
        if (dialogManager.CurrentDialog is MapDialog)
        {
            dialogManager.CloseDialog();
        }
        else
        {
            dialogManager.DisplayMapDialog();
        }

    }

}
