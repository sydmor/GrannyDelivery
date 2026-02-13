using System;
using UnityEngine;

public class DeliverySession : MonoBehaviour
{

    public enum DeliveryStatus
    {
        IN_PROGRESS,
        COMPLETED
    }

    public DeliveryStatus Status = DeliveryStatus.IN_PROGRESS;

    // Display Delivery Recap Canvas
    public void OnDeliveryCompleted()
    {
        Status = DeliveryStatus.COMPLETED;
    }
}
