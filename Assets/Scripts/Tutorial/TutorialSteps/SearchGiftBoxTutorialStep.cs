public class SearchGiftBoxTutorialStep : ITutorialStep
{
    public bool CanAdvance(GameEvent e)
    {
        return e is GiftBoxSearchedEvent;
    }

    public void Enter(StateContext context)
    {
        string playerInstruction = "Open the gift box.";
        string playerSubinstruction = "Approach the gift box and press 'E'.";
        DisplayTutorialMessageEvent e = new(context.GameObject, playerInstruction, playerSubinstruction);
        GameEventBus.Instance.Emit(e);

        ThirdPersonCamera.Instance.FocusOnPoint(new UnityEngine.Vector3(-42.17f, 0f, -24.81f));
    }

    public void Exit(StateContext context)
    {
    }

    public void Tick(StateContext context)
    {
    }
}