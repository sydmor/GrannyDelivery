// Contributor: Michael Klein
using UnityEngine;

public abstract class GameEvent
{
    public GameObject Source { get; }
    public float TimeStamp { get; } = Time.time;
    public GameEvent(GameObject source)
    {
        Source = source;
    }
}