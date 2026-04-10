using System;

public class DropDeliverableInDeliveryZoneStep : ITutorialStep
{
    public Type CompletionEventType => typeof(DeliveryCompletedEvent);

    public void Enter(StateContext context)
    {
        string playerInstruction = "Put delivery anywhere in Granny's yard.";
        string playerSubinstruction = "Press E to drop the deliverable.";
        DisplayTutorialMessageEvent e = new DisplayTutorialMessageEvent(context.GameObject, playerInstruction, playerSubinstruction);
        GameContext.Instance.GameEventBus.Emit(e);
    }

    public void Exit(StateContext context)
    {

    }

    public void Tick(StateContext context)
    {

    }
}