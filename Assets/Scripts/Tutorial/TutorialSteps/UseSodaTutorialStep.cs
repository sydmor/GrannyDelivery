// Contributor: Michael Klein

using System;

public class UseSodaTutorialStep : ITutorialStep
{
    public bool CanAdvance(GameEvent e)
    {
        if (e is ItemUsedEvent itemUsedEvent)
        {
            return itemUsedEvent.Item.itemName.Equals("Speedy Soda", StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }
    public void Enter(StateContext context)
    {
        string playerInstruction = "Drink the Speedy Soda";
        string playerSubinstruction = "Click the on the Speedy Soda icon in your inventory at the bottom of the screen";
        DisplayTutorialMessageEvent e = new(context.GameObject, playerInstruction, playerSubinstruction);
        GameEventBus.Instance.Emit(e);
    }

    public void Exit(StateContext context)
    {

    }

    public void Tick(StateContext context)
    {

    }
}