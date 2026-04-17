// Contributor: Michael Klein

using System;

public class PurchaseSodaTutorialStep : ITutorialStep
{
    public bool CanAdvance(GameEvent e)
    {
        if (e is ItemPurchasedEvent itemPurchasedEvent)
        {
            return itemPurchasedEvent.Item.itemName.Equals("Speedy Soda", StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }

    public void Enter(StateContext context)
    {
        string playerInstruction = "Purchase a Soda";
        string playerSubinstruction = "Approach the vending machine and press 'E'.";
        DisplayTutorialMessageEvent e = new(context.GameObject, playerInstruction, playerSubinstruction);
        GameEventBus.Instance.Emit(e);

        ThirdPersonCamera.Instance.FocusOnPoint(new UnityEngine.Vector3(-33.87f, 0, -24.4f));
    }

    public void Exit(StateContext context)
    {
    }

    public void Tick(StateContext context)
    {
    }
}