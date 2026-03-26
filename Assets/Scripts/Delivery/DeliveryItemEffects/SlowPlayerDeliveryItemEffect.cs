// Contributor: Michael Klein

using UnityEngine;

public class SlowPlayerDeliveryItemEffect : IDeliveryItemEffect
{
    private const float speedMultiplier = 0.75f;

    public void Apply(DeliveryItemEffectContext context)
    {
        GameObject player = context.Player;
        PlayerMovementRootMotion playerMovementRootMotion = player.GetComponent<PlayerMovementRootMotion>();

        if (playerMovementRootMotion == null)
            return;

        playerMovementRootMotion.SetSpeed(speedMultiplier);

        string message = "This item is heavy and will slow you down.";
        GameContext.Instance.ToastService.Display(message, ToastType.INFO, 2.0f);
    }

    public void Remove(DeliveryItemEffectContext context)
    {
        GameObject player = context.Player;
        PlayerMovementRootMotion playerMovementRootMotion = player.GetComponent<PlayerMovementRootMotion>();

        if (playerMovementRootMotion == null)
            return;

        playerMovementRootMotion.SetSpeed(1 / speedMultiplier);
    }
}