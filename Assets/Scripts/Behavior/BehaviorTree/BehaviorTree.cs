// Contributor: Michael Klein

/* 
BehaviorTree is meant to handle AI behavior flows.

COMPOSITE NODE:
All parent nodes are considered as composite nodes.  The two types of composite nodes
for this implementation are Selector nodes and Sequence nodes.  

SELECTOR NODE:
If a child node is successful, a selector node will complete.  If the child node fails,
the selector will move to the next child.  

SEQUENCE NODE:
If a child node is successful, a sequence node will move to the next child.  If a child node fails, 
the sequence node will stop and not act on the remaining child nodes

THE BLACKBOARD:
A Blackboard will be passed to each node and will act as the context for the behavior tree.  This decoupling 
allows for node reuse in different behavior flows.

Existing agent behaviors can be found

For more information regarding Behavior Trees, refer to the following page:
https://www.gamedeveloper.com/programming/behavior-trees-for-ai-how-they-work
*/
using UnityEngine;
public class BehaviorTree
{
    public NodeStatus Status { get; private set; } = NodeStatus.NOT_STARTED;
    private readonly Blackboard _blackboard;
    private Node _root;
    private Node _currentNode;

    public BehaviorTree(Node root, Blackboard blackboard)
    {
        _root = root;
        _blackboard = blackboard;
    }

    public void Tick()
    {
        try
        {
            if (Status == NodeStatus.NOT_STARTED)
            {
                _root.Enter(_blackboard);
            }

            Status = _root.Tick(_blackboard);
            _currentNode = _root.GetRunningNode();

            if (Status == NodeStatus.SUCCESS || Status == NodeStatus.FAILURE)
            {
                _root.Exit(_blackboard, Status);
                _root = null;
            }
        }
        catch (System.SystemException e)
        {
            Debug.LogError(e.Message);
            _root.Exit(_blackboard, Status);
            _root = null;
        }

    }

    public void HandleIK()
    {
        if (_currentNode is IIKNode ikNode)
        {
            ikNode.OnAnimatorIK(_blackboard);
        }
    }

}
