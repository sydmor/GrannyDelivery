// Contributor: Dev Patel
using UnityEngine;

[RequireComponent(typeof(Interactable))]
public class VendingMachine : MonoBehaviour, IDisplayable
{
    [SerializeField] private ShopManager shopManager;
    [SerializeField] private ShopData shopData;

    private void Awake()
    {
        Interactable interactable = GetComponent<Interactable>();
        if (string.IsNullOrEmpty(interactable.Name))
            interactable.Name = "Vending Machine";
        if (string.IsNullOrEmpty(interactable.HintTemplate))
            interactable.HintTemplate = "Press [BUTTON] to Access Vending Machine";
    }

    public void Display()
    {
        if (shopManager == null)
        {
            Debug.LogWarning($"VendingMachine '{name}': No ShopManager assigned!");
            return;
        }
        if (shopData == null)
        {
            Debug.LogWarning($"VendingMachine '{name}': No ShopData assigned!");
            return;
        }

        Debug.Log("Opening Vending Machine Shop\n");
        shopManager.OpenShop(shopData);
    }
}