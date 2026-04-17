// Contributor: Michael Klein

using System;

public class DisplayPhaseTwoDialogTutorialStep : ITutorialStep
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
        string title = "Training - Phase 2";
        string message = "Great job!  Now let’s go over some items that will help you out!  You’ll learn:\n- How to rummage trashcans\n- How to purchase items\n- How to use items";
        GameContext.Instance.DialogManager.DisplayNotificationDialog(title, message, button);
    }

    public void Exit(StateContext context)
    {

    }

    public void Tick(StateContext context)
    {

    }
}