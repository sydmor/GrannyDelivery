// Contributor: Michael Klein

using System;

public class RummageTrashTutorialStep : ITutorialStep
{
    public bool CanAdvance(GameEvent e)
    {
        return e is TrashRummagedEvent;
    }

    public void Enter(StateContext context)
    {
        string playerInstruction = "Rummage the trash";
        string playerSubinstruction = "Approach the dumpster and press 'E'.";
        DisplayTutorialMessageEvent e = new(context.GameObject, playerInstruction, playerSubinstruction);
        GameEventBus.Instance.Emit(e);

        ThirdPersonCamera.Instance.FocusOnPoint(new UnityEngine.Vector3(-27.03f, 0, -24.11f));
    }

    public void Exit(StateContext context)
    {

    }

    public void Tick(StateContext context)
    {

    }
}