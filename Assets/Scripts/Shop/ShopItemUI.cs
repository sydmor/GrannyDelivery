using TMPro;
using UnityEngine;

public class ShopItemUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI priceText;

    public void Setup(ShopItem item)
    {
        itemNameText.text = item.itemName;
        priceText.text = "$" + item.price.ToString();
    }
}