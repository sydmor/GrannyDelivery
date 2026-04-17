// Contributor: Michael Klein

using UnityEngine;

public class TutorialStepCompletedEvent : GameEvent
{
    public ITutorialStep Step { get; }
    public TutorialStepCompletedEvent(GameObject source, ITutorialStep step) : base(source)
    {
        Step = step;
    }
}