// Contributor: Michael Klein

using System;

public class OpenMapTutorialStep : ITutorialStep
{
    public bool CanAdvance(GameEvent e)
    {
        if (e is DialogClosedEvent dialogClosedEvent)
        {
            return dialogClosedEvent.DialogName.Equals("MapDialog", StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }

    public void Enter(StateContext context)
    {
        string playerInstruction = "Open the Map";
        string playerSubinstruction = "Click the world icon on the right side of screen or press M to open the map.";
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