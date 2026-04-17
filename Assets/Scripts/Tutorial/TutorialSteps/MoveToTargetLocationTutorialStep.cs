// Contributor: Michael Klein

using System;

public class MoveToTargetLocationTutorialStep : ITutorialStep
{

    public bool CanAdvance(GameEvent e)
    {
        return e is DestinationReachedEvent;
    }

    public void Enter(StateContext context)
    {
        string playerInstruction = "Move to the highlighted area.";
        string playerSubinstruction = "Move by pressing the WASD keys.";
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