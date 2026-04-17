// Contributor: Michael Klein

using System;

public class DisplayPhaseThreeDialogTutorialStep : ITutorialStep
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
        string title = "Training - Phase 3";
        string message = "Be careful of bullies! They’ll try to steal your money. Let’s learn how to deal with them.  You’ll learn:\n- How to recognize bullies\n- How to avoid them\n- How to escape\n- How to fight back";
        GameContext.Instance.DialogManager.DisplayNotificationDialog(title, message, button);
    }

    public void Exit(StateContext context)
    {

    }

    public void Tick(StateContext context)
    {

    }
}