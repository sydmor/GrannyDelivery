// Contributor: Michael Klein

public class CancelAfterDeliveryItemEffect : IDeliveryItemEffect
{
    public void Apply(DeliveryItemEffectContext context)
    {
        void toastAndCancel()
        {
            string message = "You failed to deliver item in time.";
            GameContext.Instance.ToastService.Display(message, ToastType.ERROR, 3.0f);
            GameContext.Instance.DeliveryService.CancelDelivery();
        }

        string message = "You must deliver this item before it melts";
        GameContext.Instance.ToastService.Display(message, ToastType.INFO, 2.0f);
        GameContext.Instance.TimerService.ChangeOnComplete(TimerKeys.DELIVERY, toastAndCancel);
    }

    public void Remove(DeliveryItemEffectContext context)
    {
        // Do nothing.  Once the player picks up the delivery item,
        // they must complete the delivery before the timer runs out.
    }
}