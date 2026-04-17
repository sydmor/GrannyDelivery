// Contributor: Michael Klein

public interface ITutorialStep : IState
{
    public bool CanAdvance(GameEvent e);
}