// Contributor: Dev Patel
using UnityEngine;

public class GiftBoxOpener : MonoBehaviour
{
    [Header("Inventory")]
    [SerializeField] private PlayerWallet playerInventory;
    [SerializeField] private ShopItem soda;
    [SerializeField] private ShopItem firecracker;

    [Header("Probabilities")]
    [SerializeField] private int _sodaChance = 50;

    public void Open()
    {
        int roll = Random.Range(0, 100);
        string message;

        if (roll < _sodaChance)
        {
            message = "You found a Speedy Soda in the gift box!";
            playerInventory.TryAddToHotbar(soda);
        }
        else
        {
            message = "You found a Firecracker in the gift box!";
            playerInventory.TryAddToHotbar(firecracker);
        }

        GameContext.Instance.ToastService.Display(message, ToastType.INFO, 2.0f, true);
        gameObject.SetActive(false);
        Destroy(gameObject);
        GameEventBus.Instance.Emit(new GiftBoxSearchedEvent(gameObject));
    }
}