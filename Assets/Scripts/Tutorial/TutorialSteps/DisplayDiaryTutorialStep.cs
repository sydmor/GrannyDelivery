using System;

public class DisplayDiaryTutorialStep : ITutorialStep
{
    public Type CompletionEventType => typeof(BeginTutorialPhaseOneEvent);

    public void Enter(StateContext context)
    {
        GameContext.Instance.CarouselManager.DisplayHowToPlayCarousel();
    }

    public void Exit(StateContext context)
    {

    }

    public void Tick(StateContext context)
    {

    }
}