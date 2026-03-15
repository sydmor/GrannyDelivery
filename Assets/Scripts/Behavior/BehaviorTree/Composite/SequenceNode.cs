// Contributor: Michael Klein
using UnityEngine;

/*
SequenceNode will run through all its children as long as the previous child was successful.

Consider the following scenario.  A sequence Node had the following children:
1. MoveToTargetTask
2. PlaceHandsOnCarryableTask
3. LiftCarryableToCarryAnchor

It would first process MoveToTargetTask.  Once successfully completed it will move on to PlaceHandsOnCarryableTask. A
Sequence Node will continue going through all tasks as long as the child is successful.

If at any point of the process a child node fails, the sequence will terminate.  Therefore, if MoveToTargetTask failed,
then the sequence would not run
*/
public class SequenceNode : CompositeNode
{
    protected override string Name { get; }

    public SequenceNode(string name)
    {
        Name = name;
    }

    protected override NodeStatus HandleChildStatus(Blackboard blackboard, NodeStatus status, string childName)
    {
        switch (status)
        {
            case NodeStatus.RUNNING:
                return NodeStatus.RUNNING;
            case NodeStatus.FAILURE:
                Debug.Log(childName + " FAILED.  Failing Sequence: " + Name);
                return NodeStatus.FAILURE;
            case NodeStatus.SUCCESS:
                Debug.Log(childName + " SUCCEEDED.  Continuing Sequence: " + Name);
                Exit(blackboard, NodeStatus.SUCCESS);
                CurrentIndex += 1;
                return NodeStatus.RUNNING;
            default:
                return NodeStatus.FAILURE;
        }
    }

    public override void Exit(Blackboard blackboard, NodeStatus status)
    {
        Debug.Log("Exiting Sequence: " + Name);
        HasEntered = false;
    }

    protected override NodeStatus OnCompletionOfAllChildren(Blackboard blackboard)
    {
        Debug.Log("No more children exist.  Completing Selector: " + Name);
        Exit(blackboard, NodeStatus.SUCCESS);
        return NodeStatus.SUCCESS;
    }
}
