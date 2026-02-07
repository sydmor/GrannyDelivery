using UnityEngine;

/*
Selector Nodes will complete once one of its children completes.

Consider the following scenario.  A Selector Node had the following children:
1. IsHungryTask
2. IsAloneTask
3. IsNearDeathTask

It would first process IsHungryTask.  If IsHungryTask is completed, then the selector will complete.  No other task in the 
selector will be ran.

If the child fails, then the selector will move onto the next task.
*/
public class SelectorNode : CompositeNode
{
    protected override string Name { get; }

    public SelectorNode(string name)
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
                Debug.Log(childName + " FAILED.  Continuing Selector: " + Name);
                CurrentIndex += 1;
                break;

            case NodeStatus.SUCCESS:
                Debug.Log(childName + " SUCCEEDED.  Completing Selector: " + Name);
                Exit(blackboard, NodeStatus.SUCCESS);
                return NodeStatus.SUCCESS;
        }
        CurrentIndex = 0;
        return NodeStatus.FAILURE;
    }

    public override void Exit(Blackboard blackboard, NodeStatus status)
    {
        Debug.Log("Exiting Selector: " + Name);
        HasEntered = false;
    }

    protected override NodeStatus OnCompletionOfAllChildren(Blackboard blackboard)
    {
        Exit(blackboard, NodeStatus.FAILURE);
        return NodeStatus.FAILURE;
    }
}
