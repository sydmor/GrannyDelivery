// Contributor: Michael Klein

using System;

public class TransportDeliverableTutorialStep : ITutorialStep
{
    public bool CanAdvance(GameEvent e)
    {
        return e is PlayerReachedDeliveryDestinationEvent;
    }

    public void Enter(StateContext context)
    {
        string playerInstruction = "Transport Delivery to Granny's house.";
        string playerSubinstruction = "Hold LSHIFT to sprint.";
        DisplayTutorialMessageEvent e = new DisplayTutorialMessageEvent(context.GameObject, playerInstruction, playerSubinstruction);
        GameEventBus.Instance.Emit(e);
    }

    public void Exit(StateContext context)
    {

    }

    public void Tick(StateContext context)
    {

    }
}