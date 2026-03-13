// Contributor: Sydney Morisoli
using UnityEngine;

public class ShopTrigger : MonoBehaviour
{
    [SerializeField] private ShopManager shopManager;
    [SerializeField] private ShopData shopData;

    private void OnTriggerEnter(Collider col)
    {
        Debug.Log("Collision!\n");
        if (col.CompareTag("Player"))
        {
            Debug.Log("Opening Shop\n");
            shopManager.OpenShop(shopData);
        }
    }
}