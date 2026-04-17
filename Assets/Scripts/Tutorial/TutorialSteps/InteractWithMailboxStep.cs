// Contributor: Michael Klein

using System;

public class InteractWithMailboxStep : ITutorialStep
{
    public bool CanAdvance(GameEvent e)
    {
        return e is DeliveryStartedEvent;
    }

    public void Enter(StateContext context)
    {
        string playerInstruction = "Start a delivery";
        string playerSubinstruction = "Walk up to the mailbox and press E";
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