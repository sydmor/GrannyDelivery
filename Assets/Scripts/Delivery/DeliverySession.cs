using UnityEngine;

/*
DeliverySession class is responsible for managing the lifecycle of the 
current delivery.  
*/
public class DeliverySession : MonoBehaviour
{

    public enum DeliveryStatus
    {
        IN_PROGRESS,
        COMPLETED
    }

    public DeliveryStatus Status = DeliveryStatus.IN_PROGRESS;

    public void OnDeliveryCompleted()
    {
        Status = DeliveryStatus.COMPLETED;
    }
}
