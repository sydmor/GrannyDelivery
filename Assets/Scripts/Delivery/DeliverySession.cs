using Unity.VisualScripting;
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

    public DeliveryStatus Status = DeliveryStatus.COMPLETED;
    public DeliveryDetails CurrDelivery { get; private set; }

    public void OnDeliveryStart(DeliveryDetails deliveryDetails)
    {
        Status = DeliveryStatus.IN_PROGRESS;
        CurrDelivery = deliveryDetails;
    }

    public void OnDeliveryCompleted()
    {
        AddMoneyToPlayerWallet(CurrDelivery.rewards);
        IncreaseRating(1);
        Status = DeliveryStatus.COMPLETED;
        CurrDelivery = null;
    }


    private void IncreaseRating(int amount)
    {
        // TODO: Implement Rating Increase Here
    }

    private void DecreaseRating(int amount)
    {

    }

    private void AddMoneyToPlayerWallet(int rewardAmount)
    {
        if (PlayerWallet.Instance != null)
        {
            PlayerWallet.Instance.AddMoney(rewardAmount);
        }
        else
        {
            Debug.LogWarning("Delivery completed, but PlayerWallet.Instance was not found.");
        }
    }
}
