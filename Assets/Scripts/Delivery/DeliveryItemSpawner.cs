using UnityEngine;

public class DeliveryItemSpawner : MonoBehaviour
{

    public static DeliveryItemSpawner Instance;
    private PickupPoint[] _pickupPoints;
    [SerializeField] private GameObject _player;

    private Vector3 _spawnPosition;

    [SerializeField] private GameObject _boxPrefab;
    [SerializeField] private GameObject _bottlePrefab;
    [SerializeField] private GameObject _iceCreamPrefab;
    [SerializeField] private GameObject _basketPrefab;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("A DeliveryItemSpawner already exists.");
        }
        else
        {
            Instance = this;
        }

        _pickupPoints = FindObjectsByType<PickupPoint>(FindObjectsSortMode.None);
    }

    public Vector3 GetClosestSpawnPosition()
    {
        float closestDist = 10000;
        foreach (PickupPoint pickupPoint in _pickupPoints)
        {
            float distance = Vector3.Distance(pickupPoint.DeliveryItemSpawnLocation.position, _player.transform.position);
            if (distance < closestDist)
            {
                closestDist = distance;
                _spawnPosition = pickupPoint.DeliveryItemSpawnLocation.position;
            }
        }
        return _spawnPosition;
    }

    public void Spawn(DeliveryItemType itemType)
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
            Debug.Log("A Prefab for " + itemType + " has not been assigned");
            return;
        }

        Instantiate(prefab, _spawnPosition, Quaternion.identity);
        _spawnPosition = Vector3.zero;
    }
}