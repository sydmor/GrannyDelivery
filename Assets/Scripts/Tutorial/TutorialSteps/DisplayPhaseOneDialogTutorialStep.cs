using System;

public class DisplayPhaseOneDialogTutorialStep : ITutorialStep
{
    public Type CompletionEventType => typeof(BeginTutorialPhaseOneEvent);

    public void Enter(StateContext context)
    {
        void EmitPhaseOnePromptClose() => GameContext.Instance.GameEventBus.Emit(new BeginTutorialPhaseOneEvent(context.GameObject));

        UIButton button = new("Start", EmitPhaseOnePromptClose);
        string title = "Training - Phase 1";
        string message = "Hey, rookie! Welcome to your first training phase.\n\nLet's get you started. You'll learn:\n- How to move\n- How to deliver an item\n- How to open the map";
        GameContext.Instance.DialogManager.DisplayNotificationDialog(title, message, button);
    }

    public void Exit(StateContext context)
    {

    }

    public void Tick(StateContext context)
    {

    }
}