// Contributor: Michael Klein

using System;

public class RollTutorialStep : ITutorialStep
{
    public bool CanAdvance(GameEvent e)
    {
        return e is PlayerRollStartedEvent;
    }

    public void Enter(StateContext context)
    {
        string playerInstruction = "Try rolling around.";
        string playerSubinstruction = "Press SPACE to roll.";
        DisplayTutorialMessageEvent e = new(context.GameObject, playerInstruction, playerSubinstruction);
        GameEventBus.Instance.Emit(e);
    }

    public void Exit(StateContext context)
    {
        ClearBoundaryEvent e = new(context.GameObject, "zone1Boundary");
        GameEventBus.Instance.Emit(e);


    }

    public void Tick(StateContext context)
    {


    }
}