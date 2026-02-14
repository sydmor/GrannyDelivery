using UnityEngine;

/*
DeliverySession class is responsible for managing the lifecycle of the 
current delivery.  
*/
public class DeliverySession : MonoBehaviour
{
    [SerializeField] private int completionReward = 10;

    public enum DeliveryStatus
    {
        IN_PROGRESS,
        COMPLETED
    }

    public DeliveryStatus Status = DeliveryStatus.IN_PROGRESS;

    public void OnDeliveryCompleted()
    {
        if (Status == DeliveryStatus.COMPLETED)
        {
            return;
        }

        Status = DeliveryStatus.COMPLETED;

        if (PlayerWallet.Instance != null)
        {
            PlayerWallet.Instance.AddMoney(completionReward);
        }
        else
        {
            Debug.LogWarning("Delivery completed, but PlayerWallet.Instance was not found.");
        }
    }
}
