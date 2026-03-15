// Contributor: Michael Klein
using System.Collections.Generic;
using UnityEngine;

/*
Composite Nodes are all nodes within a behavior tree that are not leaf nodes.  Composite Nodes
control's the flow of the tree.  The two types of composite nodes that have been implemented are...
1. SequenceNodes
2. SelectorNodes

For more information about these two specific nodes, please review SelectorNode and SequenceNode classes.
*/
public abstract class CompositeNode : Node
{
    protected readonly List<Node> Children = new();
    protected int CurrentIndex;
    protected abstract string Name { get; }
    protected abstract NodeStatus HandleChildStatus(Blackboard blackboard, NodeStatus status, string childName);
    protected abstract NodeStatus OnCompletionOfAllChildren(Blackboard blackboard);

    public CompositeNode AddChild(Node child)
    {
        Children.Add(child);
        return this;
    }

    public override void Enter(Blackboard blackboard)
    {
        Debug.Log("Entering " + GetType().Name + ": " + Name);
        HasEntered = true;
    }

    public override NodeStatus Tick(Blackboard blackboard)
    {
        if (CurrentIndex < Children.Count)
        {
            Node child = Children[CurrentIndex];

            if (!child.HasEntered)
            {
                blackboard.Reset(Blackboard.Scope.TASK); // Clear the task scoped data in blackboard
                Debug.Log("Entering Task: " + child.GetType().Name);
                child.Enter(blackboard);
                child.HasEntered = true;
            }

            NodeStatus childStatus = child.Tick(blackboard);

            NodeStatus compositeStatus = HandleChildStatus(blackboard, childStatus, child.GetType().Name);
            return compositeStatus;
        }
        else
        {
            return OnCompletionOfAllChildren(blackboard);
        }
    }

    public override Node GetRunningNode()
    {
        if (Children.Count == 0 || CurrentIndex >= Children.Count)
            return this;

        return Children[CurrentIndex].GetRunningNode();
    }
}
