// Contributor: Michael Klein

using System;

public class DropDeliverableInDeliveryZoneStep : ITutorialStep
{
    public bool CanAdvance(GameEvent e)
    {
        return e is DeliveryCompletedEvent;
        // if (e is DialogClosedEvent dialogClosedEvent)
        // {
        //     return dialogClosedEvent.DialogName.Equals("DeliveryCompletedDialog", StringComparison.OrdinalIgnoreCase);
        // }


        // return false;
    }

    public void Enter(StateContext context)
    {
        string playerInstruction = "Put delivery anywhere in Granny's yard.";
        string playerSubinstruction = "Press E to drop the deliverable.";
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