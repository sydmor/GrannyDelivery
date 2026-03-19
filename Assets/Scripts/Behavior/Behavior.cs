// Contributor: Michael Klein

using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
/*
This component controls agent behavior through means of a Behavior Tree.

All public methods act as this components interface and should be used 
to initiate a behavior.  For example, in order to get the agent to pickup an item
simply invoke the following

`gameObject.PickupCarryable(carryable)`.

This will create the appropriate behavior tree and kick start the agent into the 
PickupCarryable behavior.

The available behaviors can be found in `Scripts/AI/AgentBehaviors.cs`

For information regarding BehaviorTree, please refer to the documentation
in `Scripts/AI/BehaviorTree/BehaviorTree`.
*/
public class Behavior : MonoBehaviour
{
    private BehaviorTree _behaviorTree;
    private Blackboard _blackboard;

    // Callbacks to be invoked upon completion of behavior tree;
    private Action _onSuccess;
    private Action _onFailure;

    private PlayerInputMovementHandler _playerInputMovementHandler;

    void Awake()
    {
        _blackboard = new Blackboard(this.gameObject);
        _playerInputMovementHandler = GetComponent<PlayerInputMovementHandler>();
    }

    void Update()
    {
        if (_behaviorTree != null)
        {
            _behaviorTree.Tick();

            if (_behaviorTree.Status == NodeStatus.SUCCESS || _behaviorTree.Status == NodeStatus.FAILURE)
            {
                // Invoke the appropriate callback after completing 
                if (_behaviorTree.Status == NodeStatus.SUCCESS)
                    _onSuccess?.Invoke();
                else
                    _onFailure?.Invoke();
                Reset();
            }
        }
    }

    void OnAnimatorIK(int layerIndex)
    {
        _behaviorTree?.HandleIK();
    }

    /// <summary>
    /// Invocation will cause the agent to pickup a carryable.
    /// </summary>
    /// <param name="carryable">The game object that will be picked up by the agent.</param>
    public void PickupCarryable(Carryable carryable)
    {
        PickupCarryable(carryable, null, null);
    }

    /// <summary>
    /// Invocation will cause the agent to pickup a carryable.
    /// </summary>
    /// <param name="carryable">The game object that will be picked up by the agent.</param>
    /// <param name="onSuccess">A callback that will be invoked if item pickup was successful.</param>
    /// <param name="onFailure">A callback that will be invoked if item pickup was failed.</param>
    public void PickupCarryable(Carryable carryable, Action onSuccess, Action onFailure)
    {
        Debug.Log("Starting PickupCarryable behavior for " + name);
        _blackboard.Set("carryable", carryable);
        SetBehaviorTree(ActorBehaviors.PickupCarryable(), onSuccess, onFailure);
    }

    public void DropCarryable()
    {
        Debug.Log("Starting DropCarryable behavior for " + name);
        SetBehaviorTree(ActorBehaviors.ReleaseCarryable());
    }

    /// <summary>
    /// Invocation will cause the agent stop its current behavior.
    /// </summary>
    public void StopBehavior(bool invokeFailureCallback)
    {
        if (invokeFailureCallback)
        {
            Debug.Log(name + "'s behavior was changed before it was completed.  Invoking failure callback");
            _onFailure?.Invoke();
        }
        Debug.Log("Stopping behavior for " + name);
        Reset();
    }

    private void SetBehaviorTree(Node rootNode)
    {
        SetBehaviorTree(rootNode, null, null);
    }

    private void SetBehaviorTree(Node rootNode, Action onSuccess, Action onFailure)
    {
        if (_behaviorTree != null && _behaviorTree.Status == NodeStatus.RUNNING)
        {
            StopBehavior(false);
        }

        _behaviorTree = new BehaviorTree(rootNode, _blackboard);
        _onSuccess = onSuccess;
        _onFailure = onFailure;
    }

    private void Reset()
    {
        if (_playerInputMovementHandler)
        {
            _playerInputMovementHandler.EnableInput();
        }
        _behaviorTree = null;
        _onFailure = null;
        _onSuccess = null;
    }
}