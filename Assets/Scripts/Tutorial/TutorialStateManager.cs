using System.Collections.Generic;

public class TutorialStateManager : StateManager
{

    private List<ITutorialStep> _tutorialStates = new List<ITutorialStep>
    {
        new MoveToTargetLocationTutorialStep()
    };

    private int currIndex = 0;

    public void Next()
    {
        currIndex += 1;
        if (currIndex < _tutorialStates.Count)
        {
            ChangeState(_tutorialStates[currIndex] as IState, null);
        }
    }
}