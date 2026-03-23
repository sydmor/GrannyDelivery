using UnityEngine;

public class ShopDisplayable : MonoBehaviour, IDisplayable
{

    [SerializeField] private ShopManager _shopManager;

    public void Display()
    {
        ShopData shopData = GetComponent<ShopData>();
        _shopManager.OpenShop(shopData);
    }
}