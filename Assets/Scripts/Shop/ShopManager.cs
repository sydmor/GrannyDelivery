// Contributor: Sydney Morisoli
// Contributor: Dev Patel

using UnityEngine;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private CanvasGroup shopCanvasGroup;
    [SerializeField] private GameObject minimapCanvas;
    [SerializeField] private GameObject buttonHint;
    [SerializeField] private TextMeshProUGUI shopTitleText;
    [SerializeField] private Transform itemsContainer;
    [SerializeField] private GameObject itemUIPrefab;

    // Player info (wallet/inventory)
    [SerializeField] private PlayerWallet playerInventory;

    private bool isOpen = false;

    private void Start()
    {
        CloseShopImmediate();
    }

    public void OpenShop(ShopData shopData)
    {
        if (isOpen) return;

        shopTitleText.text = shopData.shopName;

        // Clear previous items
        foreach (Transform child in itemsContainer)
        {
            Destroy(child.gameObject);
        }

        // Populate inventory
        foreach (ShopItem item in shopData.inventory)
        {
            GameObject newItem = Instantiate(itemUIPrefab, itemsContainer);
            Debug.Log("Setting up item ");
            ShopItemUI ui = newItem.GetComponent<ShopItemUI>();
            ui.Setup(item, this);
        }

        shopCanvasGroup.alpha = 1f;
        shopCanvasGroup.interactable = true;
        shopCanvasGroup.blocksRaycasts = true;

        if (minimapCanvas != null)
            minimapCanvas.SetActive(false);

        if (buttonHint != null)
            buttonHint.SetActive(false);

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

        if (buttonHint != null)
            buttonHint.SetActive(true);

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

    public void BuyItem(ShopItem item)
    {
        if (playerInventory.TryPurchaseItem(item))
        {
            Debug.Log("Purchased " + item.itemName);
        }
        else
        {
            // Just here for debugging purposes!
            Debug.Log("Could not afford " + item.itemName);
        }
    }
}
