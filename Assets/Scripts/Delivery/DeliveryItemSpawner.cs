// Contributor: Michael Klein

using UnityEngine;

public class DeliveryItemSpawner : MonoBehaviour
{

    private PickupPoint[] _pickupPoints;
    [SerializeField] private GameObject _player;

    //private Vector3 _spawnPosition;

    [SerializeField] private GameObject _boxPrefab;
    [SerializeField] private GameObject _bottlePrefab;
    [SerializeField] private GameObject _iceCreamPrefab;
    [SerializeField] private GameObject _basketPrefab;


    private void Awake()
    {
        _pickupPoints = FindObjectsByType<PickupPoint>(FindObjectsSortMode.None);
    }

    public Vector3 GetClosestSpawnPosition()
    {
        Vector3 closest = Vector3.zero;
        float closestDist = 10000;
        foreach (PickupPoint pickupPoint in _pickupPoints)
        {
            float distance = Vector3.Distance(pickupPoint.DeliveryItemSpawnLocation.position, _player.transform.position);
            if (distance < closestDist)
            {
                closestDist = distance;
                closest = pickupPoint.DeliveryItemSpawnLocation.position;
            }
        }
        return closest;
    }

    public GameObject Spawn(DeliveryItemType itemType)
    {
        GameObject prefab;
        if (itemType == DeliveryItemType.Box)
            prefab = _boxPrefab;
        else if (itemType == DeliveryItemType.Bottle)
            prefab = _bottlePrefab;
        else if (itemType == DeliveryItemType.IceCream)
            prefab = _iceCreamPrefab;
        else if (itemType == DeliveryItemType.Basket)
            prefab = _basketPrefab;
        else
        {
            Debug.Log("A Prefab for " + itemType + " has not been assigned. Defaulting to Basket");
            prefab = _basketPrefab;
        }

        Vector3 spawnPos = GetClosestSpawnPosition();
        return Instantiate(prefab, spawnPos, Quaternion.identity);
        // GameObject deliverable = Instantiate(prefab, _spawnPosition, Quaternion.identity);
        // _spawnPosition = Vector3.zero;
        // return deliverable;
    }
}