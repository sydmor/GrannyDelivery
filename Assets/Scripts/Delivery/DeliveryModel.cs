using UnityEngine;

public class DeliveryModel
{
    public DeliveryZone DeliveryLocation;
    public DeliveryStatus Status = DeliveryStatus.NOT_STARTED;
    public DeliveryItemType ItemType;
    public int RewardAmount;
    public Difficulty Difficulty;
    public float InitialTimeLimit;
    public float TimeRemaining;
    public float CompletionTime;
}