// Contributor: Michael Klein

public interface IState
{
    void Enter(StateContext context);
    void Tick(StateContext context);
    void Exit(StateContext context);
}