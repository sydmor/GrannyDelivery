using UnityEngine;

public class DeliveryZonePicker : MonoBehaviour
{

    public static DeliveryZonePicker Instance;
    private DeliveryZone[] _deliveryZones;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("A DeliveryZonePicker already exists.");
        }
        else
        {
            Instance = this;
        }

        _deliveryZones = FindObjectsByType<DeliveryZone>(FindObjectsSortMode.None);
    }

    public DeliveryZone PickRandomDeliveryZone()
    {
        int randomIndex = Random.Range(0, _deliveryZones.Length);
        return _deliveryZones[randomIndex];
    }

}