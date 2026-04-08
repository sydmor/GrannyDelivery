using System;

public interface ITutorialStep : IState
{
    public Type CompletionEventType { get; }
}