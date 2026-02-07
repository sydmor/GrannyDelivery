using System;
using UnityEngine;
using UnityEngine.AI;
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
[RequireComponent(typeof(NavMeshAgent))]
public class Behavior : MonoBehaviour
{
    [SerializeField]
    private bool IsNPC = true;

    private NavMeshAgent _agent;

    private BehaviorTree _behaviorTree;
    private Blackboard _blackboard;

    // Callbacks to be invoked upon completion of behavior tree;
    private Action _onSuccess;
    private Action _onFailure;

    void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        if (!_agent)
            Debug.Log(name + " needs to have the NavMeshAgent component.");
        _blackboard = new Blackboard(this.gameObject);
    }

    void Update()
    {
        if (_behaviorTree != null)
        {
            if (!IsNPC && _behaviorTree.Status == NodeStatus.NOT_STARTED)
            {
                /* 
                Since the player will leverage the behavior tree, the NavMeshAgent
                must be enabled since behaviors are reliant on the NavMeshAgent.
                */
                _agent.enabled = true;
            }

            _behaviorTree.Tick();

            if (_behaviorTree.Status == NodeStatus.SUCCESS || _behaviorTree.Status == NodeStatus.FAILURE)
            {
                // Invoke the appropriate callback after completing 
                if (_behaviorTree.Status == NodeStatus.SUCCESS)
                    _onSuccess?.Invoke();
                else
                    _onFailure?.Invoke();

                if (!IsNPC)
                    /* 
                    The NavMeshAgent must be disabled for the player once the behavior is completed
                    To ensure player is given back control.
                    */
                    _agent.enabled = false;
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
        SetBehaviorTree(AgentBehaviors.PickupCarryable(), onSuccess, onFailure);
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
        _behaviorTree = null;
        _onFailure = null;
        _onSuccess = null;
    }
}