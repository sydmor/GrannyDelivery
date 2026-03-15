// Contributor: Michael Klein

using UnityEngine;

public class PreventPlayerDropDeliveryItemEffect : IDeliveryItemEffect
{
    public void Apply(DeliveryItemEffectContext context)
    {
        GameObject player = context.Player;
        Carrior carrior = player.GetComponent<Carrior>();

        if (carrior == null)
            return;

        string message = "You must be in the delivery zone to drop this item.";

        DropResult isPlayerStandingInDeliveryZone()
        {
            DropResult dropResult = new DropResult();
            dropResult.Allowed = context.Delivery.DeliveryLocation.IsPlayerInZone;
            dropResult.FailMessage = message;
            return dropResult;
        }

        carrior.CanDropCondition = isPlayerStandingInDeliveryZone;

        GameContext.Instance.ToastService.Display(message, ToastType.INFO, 2.0f);
    }

    public void Remove(DeliveryItemEffectContext context)
    {
        Carrior carrior = context.Player.GetComponent<Carrior>();

        if (carrior == null)
            return;

        carrior.CanDropCondition = () => new DropResult();
    }
}