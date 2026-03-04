using System;
using UnityEngine;

[Obsolete("This class is deprecated.  To display pickup dialog, please leverage DialogManager.DisplayDeliveryOptionsDialog")]
public class DeliverablePickup : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private CanvasGroup pickupCanvasGroup;
    [SerializeField] private GameObject minimapCanvas;
    private bool isOpen = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ClosePickupMenu();
    }

    private void OnTriggerEnter(Collider col)
    {
        Debug.Log("Collision!\n");
        if (col.CompareTag("Player"))
        {
            Debug.Log("Opening Shop\n");
            OpenPickupMenu();
        }
    }

    public void OpenPickupMenu()
    {
        Debug.Log("Opening Pickup Menu");
        if (isOpen) return;

        pickupCanvasGroup.alpha = 1f;
        pickupCanvasGroup.interactable = true;
        pickupCanvasGroup.blocksRaycasts = true;

        if (minimapCanvas != null)
            minimapCanvas.SetActive(false);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        isOpen = true;
    }

    public void ClosePickupMenu()
    {
        Debug.Log("Closing pickup menu" + name);
        pickupCanvasGroup.alpha = 0f;
        pickupCanvasGroup.interactable = false;
        pickupCanvasGroup.blocksRaycasts = false;

        if (minimapCanvas != null)
            minimapCanvas.SetActive(true);

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        isOpen = false;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
