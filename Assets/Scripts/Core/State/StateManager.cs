// Contributor: Michael Klein

using UnityEngine;

public class StateManager
{
    public IState CurrState;

    public void ChangeState(IState targetState, StateContext context)
    {
        //Debug.Log("Changing State from " + _currState?.GetType().Name + " to " + targetState.GetType().Name);
        CurrState?.Exit(context);
        CurrState = targetState;
        CurrState.Enter(context);
    }

    public void Tick(StateContext context)
    {
        CurrState.Tick(context);
    }
}