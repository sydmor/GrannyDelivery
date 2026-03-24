// Contributor: Sydney Morisoli
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ShopItemUI : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI priceText;
    public TextMeshProUGUI descriptionText;
    public Button buyButton;

    private ShopItem itemData;
    private ShopManager shopManager;

    public void Setup(ShopItem data, ShopManager manager)
    {
        Debug.Log("setting up item " + data.itemName);
        itemData = data;
        shopManager = manager;

        nameText.text = data.itemName;
        priceText.text = "$" + data.price;
        descriptionText.text = data.description;

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(OnBuyClicked);
    }

    private void OnBuyClicked()
    {
        shopManager.BuyItem(itemData);
    }
}