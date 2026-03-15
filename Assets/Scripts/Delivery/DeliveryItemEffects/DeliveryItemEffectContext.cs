// Contributor: Michael Klein

using UnityEngine;

public class DeliveryItemEffectContext
{
    public GameObject Player { get; private set; }
    public DeliveryModel Delivery { get; private set; }

    public DeliveryItemEffectContext(GameObject player, DeliveryModel delivery)
    {
        Player = player;
        Delivery = delivery;
    }
}