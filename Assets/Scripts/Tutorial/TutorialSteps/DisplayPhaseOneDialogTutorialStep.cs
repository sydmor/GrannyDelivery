// Contributor: Michael Klein

using System;

public class DisplayPhaseOneDialogTutorialStep : ITutorialStep
{

    public bool CanAdvance(GameEvent e)
    {
        if (e is DialogClosedEvent dialogClosedEvent)
        {
            return dialogClosedEvent.DialogName.Equals("NotificationDialog", StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }

    public void Enter(StateContext context)
    {
        UIButton button = new("Start", null);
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