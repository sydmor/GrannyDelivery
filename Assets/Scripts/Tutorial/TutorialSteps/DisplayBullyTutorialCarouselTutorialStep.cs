// Contributor: Michael Klein

using System;

public class DisplayBullyTutorialCarouselTutorialStep : ITutorialStep
{
    public bool CanAdvance(GameEvent e)
    {
        return e is CarouselClosedEvent;
    }

    public void Enter(StateContext context)
    {
        GameContext.Instance.CarouselManager.DisplayBullyTutorialCarousel(new(true, false));
    }

    public void Exit(StateContext context)
    {

    }

    public void Tick(StateContext context)
    {

    }
}