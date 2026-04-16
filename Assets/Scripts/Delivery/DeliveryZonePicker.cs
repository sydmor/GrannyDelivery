// Contributor: Michael Klein

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DeliveryZonePicker : MonoBehaviour
{

    public static DeliveryZonePicker Instance;
    [SerializeField] private DeliveryZone[] _deliveryZones;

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
    }

    private class ZoneDistancePair
    {
        public DeliveryZone Zone { get; private set; }
        public float Distance { get; private set; }

        public ZoneDistancePair(DeliveryZone zone, float distance)
        {
            Zone = zone;
            Distance = distance;
        }
    }

    public DeliveryZone PickDeliveryZone(Difficulty difficulty, Vector3 playerPosition)
    {
        List<ZoneDistancePair> zonesSortedByDistance = _deliveryZones
            .Select(zone => new ZoneDistancePair(zone, NavMeshUtils.CalculatePathLength(playerPosition, zone.transform.position)))
            .OrderBy(zoneDistancePair => zoneDistancePair.Distance)
            .ToList();

        // If less than 3 zones exist in scene, then just pick one at random.  This is needed for scenes like the tutorial where there will be less than 3 zones.
        // Otherwise, a out of index exception will be thrown.
        if (zonesSortedByDistance.Count < 3)
        {
            return PickRandomZoneFromList(zonesSortedByDistance.Select(zoneDistancePair => zoneDistancePair.Zone).ToList());
        }

        int oneThird = zonesSortedByDistance.Count / 3;

        if (difficulty == Difficulty.EASY)
        {
            List<DeliveryZone> easyZones = zonesSortedByDistance
                .GetRange(0, oneThird)
                .Select(zoneDistancePair => zoneDistancePair.Zone)
                .ToList();
            return PickRandomZoneFromList(easyZones);
        }
        else if (difficulty == Difficulty.MED)
        {
            List<DeliveryZone> medZones = zonesSortedByDistance
                .GetRange(oneThird, oneThird)
                .Select(zoneDistancePair => zoneDistancePair.Zone)
                .ToList();
            return PickRandomZoneFromList(medZones);
        }
        else
        {
            List<DeliveryZone> hardZones = zonesSortedByDistance
                .GetRange(2 * oneThird, oneThird)
                .Select(zoneDistancePair => zoneDistancePair.Zone)
                .ToList();
            return PickRandomZoneFromList(hardZones);
        }
    }

    private DeliveryZone PickRandomZoneFromList(List<DeliveryZone> zones)
    {
        int randomIndex = Random.Range(0, zones.Count);
        return zones[randomIndex];
    }

}