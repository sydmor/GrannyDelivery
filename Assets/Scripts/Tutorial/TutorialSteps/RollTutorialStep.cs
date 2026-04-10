using System;

public class RollTutorialStep : ITutorialStep
{
    public Type CompletionEventType => typeof(PlayerRollStartedEvent);

    public void Enter(StateContext context)
    {
        string playerInstruction = "Try rolling around.";
        string playerSubinstruction = "Press SPACE to roll.";
        DisplayTutorialMessageEvent e = new(context.GameObject, playerInstruction, playerSubinstruction);
        GameContext.Instance.GameEventBus.Emit(e);
    }

    public void Exit(StateContext context)
    {
        ClearBoundaryEvent e = new(context.GameObject, "zone1Boundary");
        GameContext.Instance.GameEventBus.Emit(e);


    }

    public void Tick(StateContext context)
    {


    }
}