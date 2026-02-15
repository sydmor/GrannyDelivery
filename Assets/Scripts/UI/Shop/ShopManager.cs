using UnityEngine;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private CanvasGroup shopCanvasGroup;
    [SerializeField] private GameObject minimapCanvas;
    [SerializeField] private TextMeshProUGUI shopTitleText;

    private bool isOpen = false;

    private void Start()
    {
        CloseShopImmediate();
    }

    public void OpenShop(ShopData shopData)
    {
        if (isOpen) return;

        shopTitleText.text = shopData.shopName;

        shopCanvasGroup.alpha = 1f;
        shopCanvasGroup.interactable = true;
        shopCanvasGroup.blocksRaycasts = true;

        if (minimapCanvas != null)
            minimapCanvas.SetActive(false);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        isOpen = true;
    }

    public void CloseShop()
    {
        if (!isOpen) return;

        shopCanvasGroup.alpha = 0f;
        shopCanvasGroup.interactable = false;
        shopCanvasGroup.blocksRaycasts = false;

        if (minimapCanvas != null)
            minimapCanvas.SetActive(true);

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        isOpen = false;
    }

    private void CloseShopImmediate()
    {
        shopCanvasGroup.alpha = 0f;
        shopCanvasGroup.interactable = false;
        shopCanvasGroup.blocksRaycasts = false;

        if (minimapCanvas != null)
            minimapCanvas.SetActive(true);

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        isOpen = false;
    }
}