// Contributor: Michael Klein

public abstract class Node
{
    public bool HasEntered = false;
    public virtual void Enter(Blackboard blackboard) { }
    public abstract NodeStatus Tick(Blackboard blackboard);
    public virtual void Exit(Blackboard blackboard, NodeStatus status) { }
    public virtual Node GetRunningNode() => this;
}
