using System;
using System.Collections.Generic;

public class TutorialStateManager : StateManager
{

    private List<ITutorialStep> _tutorialStates = new()
    {
        // new DisplayDiaryTutorialStep(),
        new DisplayPhaseOneDialogTutorialStep(),
        new MoveToTargetLocationTutorialStep(),
        new RotateCameraTutorialStep(),
        new SprintTutorialStep(),
        new RollTutorialStep(),
        new InteractWithMailboxStep(),
        new PickupPackageTutorialStep(),
        new TransportDeliverableTutorialStep(),
        new DropDeliverableInDeliveryZoneStep()
    };

    public TutorialStateManager(StateContext context)
    {
        context.SetData<Action>("Next", Next);
        _context = context;
        Next();
    }

    private int currIndex = -1;
    private StateContext _context;

    public void Next()
    {
        currIndex += 1;
        if (currIndex < _tutorialStates.Count)
        {
            UnityEngine.Debug.Log("Transitioning to next tutorial step: " + _tutorialStates[currIndex].GetType().Name);
            ChangeState(_tutorialStates[currIndex], _context);
        }
    }
}