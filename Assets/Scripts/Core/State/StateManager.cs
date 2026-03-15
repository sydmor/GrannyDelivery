// Contributor: Michael Klein

using UnityEngine;

public class StateManager
{
    private IState _currState;

    public void ChangeState(IState targetState, StateContext context)
    {
        //Debug.Log("Changing State from " + _currState?.GetType().Name + " to " + targetState.GetType().Name);
        _currState?.Exit(context);
        _currState = targetState;
        _currState.Enter(context);
    }

    public void Tick(StateContext context)
    {
        _currState.Tick(context);
    }
}