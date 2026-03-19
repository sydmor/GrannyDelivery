// Contributor: Michael Klein

using System.Collections.Generic;
using UnityEngine;

public class DeliveryModel
{
    public DeliveryZone DeliveryLocation;
    public DeliveryStatus Status = DeliveryStatus.NOT_STARTED;
    public DeliveryItemType ItemType;
    public List<IDeliveryItemEffect> DeliveryItemEffects = new();
    public int RewardAmount;
    public Difficulty Difficulty;
    public int InitialTimeLimit;
    public float TimeRemaining;
    public float CompletionTime;
}