// Contributor: Michael Klein

using UnityEngine;

public class StateManager
{
    public IState CurrentState { get; private set; }

    public void ChangeState(IState targetState, StateContext context)
    {
        //Debug.Log("Changing State from " + _currState?.GetType().Name + " to " + targetState.GetType().Name);
        CurrentState?.Exit(context);
        CurrentState = targetState;
        CurrentState.Enter(context);
    }

    public void Tick(StateContext context)
    {
        CurrentState.Tick(context);
    }
}