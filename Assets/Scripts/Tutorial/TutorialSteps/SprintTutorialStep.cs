// Contributor: Michael Klein

using System;

public class SprintTutorialStep : ITutorialStep
{

    public bool CanAdvance(GameEvent e)
    {
        return e is PlayerSprintStartedEvent;
    }

    public void Enter(StateContext context)
    {
        string playerInstruction = "Try sprinting to move faster.";
        string playerSubinstruction = "Hold LSHIFT while moving to sprint.";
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