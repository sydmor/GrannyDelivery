using System;

public class SprintTutorialStep : ITutorialStep
{
    public Type CompletionEventType => typeof(PlayerSprintStartedEvent);

    public void Enter(StateContext context)
    {
        string playerInstruction = "You're moving to slow!  Try sprinting.";
        string playerSubinstruction = "Hold LSHIFT while moving to sprint.";
        DisplayTutorialMessageEvent e = new(context.GameObject, playerInstruction, playerSubinstruction);
        GameContext.Instance.GameEventBus.Emit(e);
    }

    public void Exit(StateContext context)
    {

    }

    public void Tick(StateContext context)
    {
    }
}