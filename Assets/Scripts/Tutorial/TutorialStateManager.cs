using System;
using System.Collections.Generic;

public class TutorialStateManager : StateManager
{

    private List<ITutorialStep> _tutorialStates = new()
    {
        new DisplayPhaseOneDialogTutorialStep(),
        new MoveToTargetLocationTutorialStep(),
        new RotateCameraTutorialStep(),
        new SprintTutorialStep(),
        new RollTutorialStep(),
        new InteractWithMailboxStep(),
        new PickupPackageTutorialStep(),
        new OpenMapTutorialStep(),
        new TransportDeliverableTutorialStep(),
        new DropDeliverableInDeliveryZoneStep(),
        new DisplayPhaseTwoDialogTutorialStep(),
        new RummageTrashTutorialStep(),
        new PurchaseSodaTutorialStep(),
        new UseSodaTutorialStep(),
        new MoveToTargetLocationTutorialStep(false),
        new DisplayPhaseThreeDialogTutorialStep(),
    };

    public TutorialStateManager(StateContext context)
    {
        context.SetData<Action>("Next", Advance);
        _context = context;
        Advance();
    }

    private int currIndex = -1;
    private StateContext _context;

    public void Advance()
    {
        currIndex += 1;
        if (currIndex < _tutorialStates.Count)
        {
            UnityEngine.Debug.Log("Transitioning to next tutorial step: " + _tutorialStates[currIndex].GetType().Name);
            ChangeState(_tutorialStates[currIndex], _context);
            if (currIndex > 0)
                GameEventBus.Instance.Emit(new TutorialStepCompletedEvent(_context.GameObject, _tutorialStates[currIndex - 1]));
        }
    }
}