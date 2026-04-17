// Contributor: Michael Klein

using System;

public class RotateCameraTutorialStep : ITutorialStep
{
    public bool CanAdvance(GameEvent e)
    {
        return e is CameraRotationFinishedEvent;
    }

    public void Enter(StateContext context)
    {
        string playerInstruction = "Take a look around.";
        string playerSubinstruction = "Move the camera by holding the right mouse button and dragging the mouse around.";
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