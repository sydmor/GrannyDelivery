// Contributor: Michael Klein

public class EnterGateTutorialStep : ITutorialStep
{
    public bool CanAdvance(GameEvent e)
    {
        return e is DestinationReachedEvent;
    }

    public void Enter(StateContext context)
    {
        string playerInstruction = "Complete Training";
        string playerSubinstruction = "Enter the gate.";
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