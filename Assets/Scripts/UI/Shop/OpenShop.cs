using UnityEngine;

public class ShopTrigger : MonoBehaviour
{
    [SerializeField] private ShopManager shopManager;
    [SerializeField] private ShopData shopData;

    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            shopManager.OpenShop(shopData);
        }
    }
}