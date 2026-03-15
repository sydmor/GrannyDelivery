// Contributor: Michael Klein

using System;
using UnityEngine;

[Obsolete("Please use DialogManager.DisplayDeliveryConfirmationDialog instead.")]
public class DeliveryPopup : MonoBehaviour
{
    [SerializeField] private GameObject popupCanvas;

    private bool isShowing = false;

    public void Show()
    {
        if (isShowing) return;

        isShowing = true;

        popupCanvas.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Close()
    {
        isShowing = false;

        popupCanvas.SetActive(false);
        Time.timeScale = 1f;
    }
}