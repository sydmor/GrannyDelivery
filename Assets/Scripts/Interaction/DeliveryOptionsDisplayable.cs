// Contributor: Michael Klein

using UnityEngine;

public class DeliveryOptionsDisplayable : MonoBehaviour, IDisplayable
{
    public void Display()
    {
        GameContext.Instance.DialogManager.DisplayDeliveryOptionsDialog();
    }
}