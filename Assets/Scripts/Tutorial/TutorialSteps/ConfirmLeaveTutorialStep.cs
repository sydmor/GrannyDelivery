// Contributor: Michael Klein

using System;

public class ConfirmLeaveTutorialStep : ITutorialStep
{
    public bool CanAdvance(GameEvent e)
    {
        return false;
    }

    public void Enter(StateContext context)
    {

        string title = "Training Completed!";
        string message = "Would you like to leave the training?";
        Action onYes = () => SceneController.Instance.ChangeScene("PostTutorial");
        Action onNo = () => context.GetData<Action>("Back").Invoke();
        GameContext.Instance.DialogManager.DisplayYesNoDialog(title, message, onYes, onNo);
    }

    public void Exit(StateContext context)
    {

    }

    public void Tick(StateContext context)
    {

    }
}