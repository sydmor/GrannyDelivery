// Contributor: Michael Klein

using System;

public class PickupPackageTutorialStep : ITutorialStep
{
    public bool CanAdvance(GameEvent e)
    {
        return e is CarryablePickedUpEvent;
    }

    public void Enter(StateContext context)
    {
        string playerInstruction = "Pick up the deliverable.";
        string playerSubinstruction = "Approach the deliverable and press E.";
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