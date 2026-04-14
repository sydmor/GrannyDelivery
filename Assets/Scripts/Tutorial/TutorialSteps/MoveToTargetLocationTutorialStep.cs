using System;

public class MoveToTargetLocationTutorialStep : ITutorialStep
{
    private bool _displayInstruction;

    public MoveToTargetLocationTutorialStep(bool displayInstruction = true)
    {
        _displayInstruction = displayInstruction;
    }

    public bool CanAdvance(GameEvent e)
    {
        return e is DestinationReachedEvent;
    }

    public void Enter(StateContext context)
    {
        if (!_displayInstruction)
        {
            GameEventBus.Instance.Emit(new HideTutorialMessageEvent(context.GameObject));
            return;
        }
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