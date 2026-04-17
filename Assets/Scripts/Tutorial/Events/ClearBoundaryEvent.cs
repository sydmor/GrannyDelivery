// Contributor: Michael Klein

using UnityEngine;

public class ClearBoundaryEvent : GameEvent
{
    public string BoundaryId { get; }
    public ClearBoundaryEvent(GameObject source, string boundaryId) : base(source)
    {
        BoundaryId = boundaryId;
    }
}