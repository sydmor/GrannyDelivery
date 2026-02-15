using UnityEngine;

public class ShopTrigger : MonoBehaviour
{
    [SerializeField] private ShopManager shopManager;

    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            shopManager.OpenShop();
        }
    }
}