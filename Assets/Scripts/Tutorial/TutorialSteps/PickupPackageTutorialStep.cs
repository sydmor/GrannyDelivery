using System;

public class PickupPackageTutorialStep : ITutorialStep
{
    public Type CompletionEventType => typeof(CarryablePickedUpEvent);

    public void Enter(StateContext context)
    {
        string playerInstruction = "Pick up the deliverable.";
        string playerSubinstruction = "Approach the deliverable and press E.";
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